using IdentiyMail.Web.Context;
using IdentiyMail.Web.DTOs.UserMessageDtos;
using IdentiyMail.Web.Entities;
using IdentiyMail.Web.Services;
using IdentiyMail.Web.ViewModels.CategoryViewModels;
using IdentiyMail.Web.ViewModels.MessageViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using IdentiyMail.Web.ViewModels.Common;

namespace IdentiyMail.Web.Controllers
{
    [Authorize]
    public class MessageController(UserManager<AppUser> _userManager, AppDbContext _context, ICategoryService _categoryService, IMessageQueryService _messageQueryService) : Controller
    {
        #region Gelen kutusu listeleme ve filtreleme
        public async Task<IActionResult> Index(string status = "all", int page = 1)
        {
            var userId = GetCurrentUserId();

            const int pageSize = 10;

            #region Gelen kutusu temel sorgusu

            var inboxQuery = _context.UserMessages
                .AsNoTracking()
                .Where(x => x.ReceiverId == userId && !x.IsDeletedByReceiver);

            var totalCount = await inboxQuery.CountAsync();

            var unreadCount = await inboxQuery.CountAsync(x => !x.IsRead);

            #endregion

            #region Okunma durumuna göre filtreleme

            status = status?.ToLowerInvariant() switch
            {
                "unread" => "unread",
                "read" => "read",
                _ => "all"
            };

            var filteredQuery = status switch
            {
                "unread" => inboxQuery.Where(x => !x.IsRead),
                "read" => inboxQuery.Where(x => x.IsRead),
                _ => inboxQuery
            };

            #endregion

            #region Sayfalama

            var filteredCount = await filteredQuery.CountAsync();

            var totalPages = filteredCount == 0
                ? 0
                : (int)Math.Ceiling(filteredCount / (double)pageSize);

            page = totalPages == 0
                ? 1
                : Math.Clamp(page, 1, totalPages);

            var pagedQuery = filteredQuery
                .OrderByDescending(x => x.SendDate)
                .ThenByDescending(x => x.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize);

            #endregion

            var messageViewModels = await GetInboxMessageItemsAsync(pagedQuery, userId);

            #region Gelen kutusu ekran modelini hazırlama

            var model = new InboxViewModel
            {
                Messages = messageViewModels,
                TotalCount = totalCount,
                UnreadCount = unreadCount,
                Status = status,

                Pagination = new MailPaginationViewModel
                {
                    Action = nameof(Index),
                    CurrentPage = page,
                    PageSize = pageSize,
                    TotalCount = filteredCount,

                    RouteValues = new Dictionary<string, string>
                    {
                        ["status"] = status,
                    }
                }
            };

            #endregion

            return View(model);
        }
        #endregion

        #region Mesaj Arama ve filtreleme
        [HttpGet]
        public async Task<IActionResult> Search(
            string? q,
            string scope = "all",
            string status = "all",
            int? categoryId = null,
            string sort = "newest",
            int page = 1)
        {
            var userId = GetCurrentUserId();

            var query = q?.Trim() ?? string.Empty;

            scope = scope?.ToLowerInvariant() switch
            {
                "incoming" => "incoming",
                "sent" => "sent",
                _ => "all"
            };

            status = status?.ToLowerInvariant() switch
            {
                "unread" => "unread",
                "read" => "read",
                _ => "all"
            };

            sort = sort?.ToLowerInvariant() == "oldest"
                ? "oldest"
                : "newest";

            page = page < 1
                ? 1
                : page;

            const int pageSize = 10;

            if (categoryId.HasValue)
            {
                var categoryIsValid = await _categoryService.IsOwnedByUserAsync(userId, categoryId.Value);

                if (!categoryIsValid)
                {
                    categoryId = null;
                }
            }

            var model = new MessageSearchViewModel
            {
                Query = query,
                Scope = scope,
                Status = status,
                Sort = sort,
                CategoryId = categoryId,

                CurrentPage = page,
                PageSize = pageSize,

                Categories = await _categoryService.GetOptionsAsync(userId)
            };
            
            if (model.HasSearchCriteria)
            {
                var result = await _messageQueryService.SearchAsync(
                    userId,
                    query,
                    scope,
                    status,
                    categoryId,
                    sort,
                    page,
                    pageSize);

                model.Messages = result.Items;

                model.TotalCount = result.TotalCount;

                model.CurrentPage = result.Page;
            }

            return View(model);
        }
        #endregion

        #region Mesaj gönderme işlemi
        public async Task<IActionResult> SendMail()
        {
            var userId = GetCurrentUserId();

            var model = await BuildComposeModelAsync(userId);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SendMail(ComposeMessageViewModel model)
        {
            var senderId = GetCurrentUserId();

            var form = model.Form;

            if (!ModelState.IsValid)
            {
                var pageModel = await BuildComposeModelAsync(senderId, form);

                return View(pageModel);
            }

            if (form.CategoryId.HasValue)
            {
                var categoryIsValid = await _categoryService.IsOwnedByUserAsync(senderId, form.CategoryId.Value);

                if (!categoryIsValid)
                {
                    ModelState.AddModelError(string.Empty, "Seçilen kategori geçersiz.");

                    var pageModel = await BuildComposeModelAsync(senderId, form);

                    return View(pageModel);
                }
            }

            var receiver = await _userManager.FindByEmailAsync(form.ReceiverMail.Trim());

            if (receiver is null)
            {
                ModelState.AddModelError(string.Empty, "Alıcı maili bulunamadı.");

                var pageModel = await BuildComposeModelAsync(senderId, form);

                return View(pageModel);
            }

            var newMessage = new UserMessage
            {
                SendDate = DateTime.Now,
                ReceiverId = receiver.Id,
                SenderId = senderId,
                Subject = form.Subject.Trim(),
                Body = form.Body,
                IsRead = false,
                IsImportant = false
            };

            _context.UserMessages.Add(newMessage);

            if (form.CategoryId.HasValue)
            {
                var assignment = new MessageCategoryAssignment
                {
                    UserId = senderId,

                    CategoryId = form.CategoryId.Value,

                    Message = newMessage
                };

                _context.MessageCategoryAssignments.Add(assignment);
            }

            if (form.DraftId.HasValue)
            {
                var draft = await _context.DraftMessages
                        .FirstOrDefaultAsync(x => x.Id == form.DraftId.Value && x.SenderId == senderId);

                if (draft is not null)
                {
                    _context.DraftMessages.Remove(draft);
                }
            }

            await _context.SaveChangesAsync();

            TempData["MessageSuccess"] = "Mesajınız başarıyla gönderildi.";

            return RedirectToAction(nameof(Sent));
        }
        #endregion

        #region Gelen mesaj detayı
        [HttpGet]
        public async Task<IActionResult> MailDetail(int id, string? returnUrl = null)
        {
            var userId = GetCurrentUserId();

            var message = await _context.UserMessages
                .Include(x => x.Sender)
                .FirstOrDefaultAsync(x => x.Id == id && x.ReceiverId == userId && !x.IsDeletedByReceiver && !x.IsPermanentlyDeletedByReceiver);

            if (message is null)
            {
                return NotFound();
            }

            if (!message.IsRead)
            {
                message.IsRead = true;
                await _context.SaveChangesAsync();
            }

            var categoryId = await _categoryService
                .GetMessageCategoryIdAsync(userId, message.Id);

            var categories = await _categoryService
                .GetOptionsAsync(userId);

            var model = new MessageDetailViewModel
            {
                Id = message.Id,
                ContactFullName = $"{message.Sender.FirstName} {message.Sender.LastName}".Trim(),
                ContactEmail = message.Sender.Email ?? string.Empty,
                ContactProfileImageUrl = message.Sender.ProfileImageUrl,
                ContactInitials = CreateInitials(message.Sender.FirstName, message.Sender.LastName),
                Subject = message.Subject,
                Body = message.Body,
                SendDate = message.SendDate,
                IsIncoming = true,
                IsRead = message.IsRead,
                IsImportant = message.IsImportant,
                CategoryId = categoryId,
                Categories = categories,
                ReturnUrl = !string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl)
                    ? returnUrl
                    : Url.Action(nameof(Index)) ?? "/Message/Index"
            };

            return View(model);
        }
        #endregion

        #region Gönderilen mesajları listeleme
        [HttpGet]
        public async Task<IActionResult> Sent(int page = 1)
        {
            var userId = GetCurrentUserId();

            const int pageSize = 10;

            var sentQuery = _context.UserMessages
                .AsNoTracking()
                .Where(x =>
                    x.SenderId == userId &&
                    !x.IsDeletedBySender &&
                    !x.IsPermanentlyDeletedBySender);

            var totalCount = await sentQuery.CountAsync();

            var totalPages = totalCount == 0
                ? 0
                : (int)Math.Ceiling(totalCount / (double)pageSize);

            page = totalPages == 0
                ? 1
                : Math.Clamp(page, 1, totalPages);

            var messages = await sentQuery
                .OrderByDescending(x => x.SendDate)
                .ThenByDescending(x => x.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new
                {
                    x.Id,
                    ReceiverFirstName = x.Receiver.FirstName,
                    ReceiverLastName = x.Receiver.LastName,
                    ReceiverEmail = x.Receiver.Email,
                    x.Receiver.ProfileImageUrl,
                    x.Subject,
                    x.Body,
                    x.SendDate,
                    x.IsRead,
                    CategoryName = x.CategoryAssignments
                        .Where(a => a.UserId == userId)
                        .Select(a => a.Category.Name)
                        .FirstOrDefault(),

                    CategoryColor = x.CategoryAssignments
                        .Where(a => a.UserId == userId)
                        .Select(a => a.Category.ColorHex)
                        .FirstOrDefault()
                })
                .ToListAsync();

            var model = new SentMessagesViewModel
            {
                Messages = messages
                    .Select(x => new SentMessageViewModel
                    {
                        Id = x.Id,
                        ReceiverFullName = $"{x.ReceiverFirstName} {x.ReceiverLastName}".Trim(),
                        ReceiverEmail = x.ReceiverEmail ?? string.Empty,
                        ReceiverProfileImageUrl = x.ProfileImageUrl,
                        ReceiverInitials = CreateInitials(x.ReceiverFirstName, x.ReceiverLastName),
                        Subject = x.Subject,
                        Preview = CreateMessagePreview(x.Body),
                        SendDate = x.SendDate,
                        IsRead = x.IsRead,
                        Category = string.IsNullOrWhiteSpace(x.CategoryName)
                            ? null
                            : new CategoryBadgeViewModel
                            {
                                Name = x.CategoryName,
                                ColorHex = x.CategoryColor ?? "#667085"
                            }
                    })
                    .ToList(),

                Pagination = new MailPaginationViewModel
                {
                    Action = nameof(Sent),
                    CurrentPage = page,
                    PageSize = pageSize,
                    TotalCount = totalCount,
                }

            };
            return View(model);
        }
        #endregion

        #region Gönderilen mesaj detayı
        [HttpGet]
        public async Task<IActionResult> SentMailDetail(int id, string? returnUrl = null)
        {
            var userId = GetCurrentUserId();

            var message = await _context.UserMessages
                .AsNoTracking()
                .Include(x => x.Receiver)
                .FirstOrDefaultAsync(x => x.Id == id && x.SenderId == userId && !x.IsDeletedBySender && !x.IsPermanentlyDeletedBySender);

            if (message is null)
            {
                return NotFound();
            }

            var categoryId = await _categoryService
                .GetMessageCategoryIdAsync(userId, message.Id);

            var categories = await _categoryService
                .GetOptionsAsync(userId);

            var model = new MessageDetailViewModel
            {
                Id = message.Id,
                ContactFullName = $"{message.Receiver.FirstName} {message.Receiver.LastName}".Trim(),
                ContactEmail = message.Receiver.Email ?? string.Empty,
                ContactProfileImageUrl = message.Receiver.ProfileImageUrl,
                ContactInitials = CreateInitials(message.Receiver.FirstName, message.Receiver.LastName),
                Subject = message.Subject,
                Body = message.Body,
                SendDate = message.SendDate,
                IsIncoming = false,
                IsRead = message.IsRead,
                CategoryId = categoryId,
                Categories = categories,
                ReturnUrl = !string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl)
                    ? returnUrl
                    : Url.Action(nameof(Sent)) ?? "/Message/Sent"
            };

            return View(model);
        }
        #endregion

        #region Mesaj yanıtlama işlemi
        [HttpGet]
        public async Task<IActionResult> Reply(int id)
        {
            var userId = GetCurrentUserId();

            var message = await _context.UserMessages
                .AsNoTracking()
                .Include(x => x.Sender)
                .FirstOrDefaultAsync(x => x.Id == id && x.ReceiverId == userId && !x.IsDeletedByReceiver && !x.IsPermanentlyDeletedByReceiver);

            if (message is null) { return NotFound(); }

            var subject = message.Subject.StartsWith("RE:", StringComparison.OrdinalIgnoreCase) ? message.Subject : $"RE: {message.Subject}";

            var form = new SendMailDto
            {
                ReceiverMail = message.Sender.Email ?? string.Empty,

                Subject = subject,
            };

            var model = await BuildComposeModelAsync(userId, form);

            return View("SendMail", model);
        }
        #endregion

        #region Çöp kutusundaki mesajları listeleme
        [HttpGet]
        public async Task<IActionResult> Trash(int page = 1)
        {
            var userId = GetCurrentUserId();

            const int pageSize = 10;

            var trashMessagesQuery = _context.UserMessages
                .AsNoTracking()
                .Where(x =>
                    (
                        x.ReceiverId == userId &&
                        x.IsDeletedByReceiver &&
                        !x.IsPermanentlyDeletedByReceiver
                    )
                    ||
                    (
                        x.SenderId == userId &&
                        x.IsDeletedBySender &&
                        !x.IsPermanentlyDeletedBySender
                    ));

            var totalCount = await trashMessagesQuery.CountAsync();

            var totalPages = totalCount == 0
                ? 0
                : (int)Math.Ceiling(totalCount / (double)pageSize);

            page = totalPages == 0
                ? 1
                : Math.Clamp(page, 1, totalPages);

            var messages = await trashMessagesQuery
                .OrderByDescending(x => x.SendDate)
                .ThenByDescending(x => x.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new
                {
                    x.Id,
                    x.Subject,
                    x.Body,
                    x.SendDate,
                    x.IsRead,

                    x.SenderId,
                    x.ReceiverId,

                    SenderFirstName = x.Sender.FirstName,
                    SenderLastName = x.Sender.LastName,
                    SenderEmail = x.Sender.Email,
                    SenderProfileImageUrl = x.Sender.ProfileImageUrl,

                    ReceiverFirstName = x.Receiver.FirstName,
                    ReceiverLastName = x.Receiver.LastName,
                    ReceiverEmail = x.Receiver.Email,
                    ReceiverProfileImageUrl = x.Receiver.ProfileImageUrl,

                    x.DeletedBySenderAt,
                    x.DeletedByReceiverAt,
                    x.IsDeletedBySender,
                    x.IsDeletedByReceiver,
                    x.IsPermanentlyDeletedBySender,
                    x.IsPermanentlyDeletedByReceiver
                })
                .ToListAsync();

            var messageItems = messages
                .Select(x =>
                {
                    var isIncoming = x.ReceiverId == userId && x.IsDeletedByReceiver && !x.IsPermanentlyDeletedByReceiver;

                    var firstName = isIncoming
                        ? x.SenderFirstName
                        : x.ReceiverFirstName;

                    var lastName = isIncoming
                        ? x.SenderLastName
                        : x.ReceiverLastName;

                    var deletedAt = isIncoming
                            ? x.DeletedByReceiverAt
                            : x.DeletedBySenderAt;

                    int? daysUntilDeletion = null;

                    if (deletedAt.HasValue)
                    {
                        var permanentDeleteDate = deletedAt.Value.Date.AddDays(30);
                        daysUntilDeletion = (permanentDeleteDate - DateTime.Now.Date).Days;
                    }

                    return new TrashMessageViewModel
                    {
                        Id = x.Id,

                        ContactFullName = $"{firstName} {lastName}".Trim(),

                        ContactEmail = isIncoming
                            ? x.SenderEmail ?? string.Empty
                            : x.ReceiverEmail ?? string.Empty,

                        ContactProfileImageUrl = isIncoming
                            ? x.SenderProfileImageUrl
                            : x.ReceiverProfileImageUrl,

                        ContactInitials = CreateInitials(firstName, lastName),

                        Subject = x.Subject,
                        Preview = CreateMessagePreview(x.Body),
                        SendDate = x.SendDate,
                        IsIncoming = isIncoming,
                        IsRead = x.IsRead,
                        DeletedAt = deletedAt,
                        DaysUntilDeletion = daysUntilDeletion,
                    };
                })
                .ToList();

            var model = new TrashMessagesViewModel
            {
                Messages = messageItems,

                Pagination = new MailPaginationViewModel
                {
                    Action = nameof(Trash),
                    CurrentPage = page,
                    PageSize = pageSize,
                    TotalCount = totalCount
                }
            };

            return View(model);
        }
        #endregion

        #region Taslak mesajları listeleme

        [HttpGet]
        public async Task<IActionResult> Drafts(int page = 1)
        {
            var userId = GetCurrentUserId();

            const int pageSize = 10;

            var draftsQuery = _context.DraftMessages
                .AsNoTracking()
                .Where(x => x.SenderId == userId);

            var totalCount = await draftsQuery.CountAsync();

            var totalPages = totalCount == 0
                ? 0
                : (int)Math.Ceiling(totalCount / (double)pageSize);

            page = totalPages == 0
                ? 1
                : Math.Clamp(page, 1, totalPages);

            var drafts = await draftsQuery
                .OrderByDescending(x => x.UpdatedAt)
                .ThenByDescending(x => x.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new
                {
                    x.Id,
                    x.ReceiverMail,
                    x.Subject,
                    x.Body,
                    x.UpdatedAt
                })
                .ToListAsync();

            var messageItems = drafts
                .Select(x => new DraftMessageViewModel
                {
                    Id = x.Id,
                    ReceiverMail = string.IsNullOrWhiteSpace(x.ReceiverMail)
                        ? "Alıcı belirtilmedi"
                        : x.ReceiverMail,
                    Subject = string.IsNullOrWhiteSpace(x.Subject)
                        ? "(Konu yok)"
                        : x.Subject,
                    Preview = CreateMessagePreview(x.Body),
                    UpdatedAt = x.UpdatedAt
                })
                .ToList();

            var model = new DraftMessagesViewModel
            {
                Messages = messageItems,

                Pagination = new MailPaginationViewModel
                {
                    Action = nameof(Drafts),
                    CurrentPage = page,
                    PageSize = pageSize,
                    TotalCount = totalCount
                }
            };

            return View(model);
        }
        #endregion

        #region Taslak mesaj düzenleme
        [HttpGet]
        public async Task<IActionResult> EditDraft(int id)
        {
            var userId = GetCurrentUserId();

            var draft = await _context.DraftMessages
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id && x.SenderId == userId);

            if (draft is null)
            {
                return NotFound();
            }

            var form = new SendMailDto
            {
                DraftId = draft.Id,
                CategoryId = draft.CategoryId,
                ReceiverMail = draft.ReceiverMail ?? string.Empty,
                Subject = draft.Subject ?? string.Empty,
                Body = draft.Body ?? string.Empty
            };

            var model = await BuildComposeModelAsync(userId, form);

            return View("SendMail", model);
        }
        #endregion

        #region Taslak mesaj kaydetme ve güncelleme

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveDraft(ComposeMessageViewModel model)
        {
            var userId = GetCurrentUserId();

            var form = model.Form;

            if (form.CategoryId.HasValue)
            {
                var categoryIsValid = await _categoryService.IsOwnedByUserAsync(userId, form.CategoryId.Value);

                if (!categoryIsValid)
                {
                    return BadRequest("Geçersiz kategori seçimi.");
                }
            }

            if (form.DraftId.HasValue)
            {
                var draft = await _context.DraftMessages
                    .FirstOrDefaultAsync(x => x.Id == form.DraftId.Value && x.SenderId == userId);

                if (draft is null)
                {
                    return NotFound();
                }

                draft.ReceiverMail = string.IsNullOrWhiteSpace(form.ReceiverMail)
                    ? null
                    : form.ReceiverMail.Trim();

                draft.Subject = string.IsNullOrWhiteSpace(form.Subject)
                    ? null
                    : form.Subject.Trim();

                draft.Body = string.IsNullOrWhiteSpace(form.Body)
                    ? null
                    : form.Body.Trim();

                draft.CategoryId = form.CategoryId;

                draft.UpdatedAt = DateTime.Now;
            }
            else
            {
                var draft = new DraftMessage
                {
                    SenderId = userId,

                    ReceiverMail = string.IsNullOrWhiteSpace(form.ReceiverMail)
                        ? null
                        : form.ReceiverMail.Trim(),

                    Subject = string.IsNullOrWhiteSpace(form.Subject)
                        ? null
                        : form.Subject.Trim(),

                    Body = string.IsNullOrWhiteSpace(form.Body)
                        ? null
                        : form.Body.Trim(),

                    CategoryId = form.CategoryId,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now,                    
                };

                _context.DraftMessages.Add(draft);
            }

            await _context.SaveChangesAsync();

            TempData["DraftSuccess"] = "Taslak başarıyla kaydedildi.";

            return RedirectToAction(nameof(Drafts));
        }
        #endregion

        #region Taslak mesaj silme

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteDraft(int id)
        {
            var userId = GetCurrentUserId();

            var draft = await _context.DraftMessages
                .FirstOrDefaultAsync(x => x.Id == id && x.SenderId == userId);

            if (draft is null)
            {
                return NotFound();
            }

            _context.DraftMessages.Remove(draft);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Drafts));
        }
        #endregion

        #region Mesaj önemli durumunu değiştirme
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleImportant(int id, string? returnUrl)
        {
            var userId = GetCurrentUserId();

            var message = await _context.UserMessages
                .FirstOrDefaultAsync(x => x.Id == id && x.ReceiverId == userId && !x.IsDeletedByReceiver);

            if (message is null)
            {
                return NotFound();
            }

            message.IsImportant = !message.IsImportant;

            await _context.SaveChangesAsync();

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return LocalRedirect(returnUrl);
            }

            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region Önemli mesajları listeleme
        public async Task<IActionResult> Important(int page = 1)
        {
            var userId = GetCurrentUserId();

            const int pageSize = 10;

            var query = _context.UserMessages
                .AsNoTracking()
                .Where(x => x.ReceiverId == userId && x.IsImportant && !x.IsDeletedByReceiver);

            var totalCount = await query.CountAsync();

            var totalPages = totalCount == 0
                ? 0
                : (int)Math.Ceiling(totalCount / (double)pageSize);

            page = totalPages == 0
                ? 1
                : Math.Clamp(page, 1, totalPages);

            var pagedQuery = query
                .OrderByDescending(x => x.SendDate)
                .ThenByDescending(x => x.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize);

            var messages = await GetInboxMessageItemsAsync(pagedQuery, userId);

            var model = new ImportantMessagesViewModel
            {
                Messages = messages,

                Pagination = new MailPaginationViewModel
                {
                    Action = nameof(Important),
                    CurrentPage = page,
                    PageSize = pageSize,
                    TotalCount = totalCount
                }
            };

            return View(model);
        }
        #endregion

        #region Mesajı çöp kutusuna taşıma
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MoveToTrash(int id, string side, string? returnUrl)
        {
            var userId = GetCurrentUserId();

            var message = await _context.UserMessages
                .FirstOrDefaultAsync(x => x.Id == id);

            if (message is null) { return NotFound(); }

            var deletedAt = DateTime.Now;

            if (side == "receiver")
            {
                if (message.ReceiverId != userId || message.IsPermanentlyDeletedByReceiver)
                { return NotFound(); }

                if (!message.IsDeletedByReceiver)
                {
                    message.IsDeletedByReceiver = true;
                    message.DeletedByReceiverAt = deletedAt;
                }
            }
            else if (side == "sender")
            {
                if (message.SenderId != userId || message.IsPermanentlyDeletedBySender)
                { return NotFound(); }

                if (!message.IsDeletedBySender)
                {
                    message.IsDeletedBySender = true;
                    message.DeletedBySenderAt = deletedAt;
                }
            }
            else
            {
                return BadRequest();
            }

            await _context.SaveChangesAsync();
            
            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return LocalRedirect(returnUrl);
            }

            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region Mesajı çöp kutusundan geri yükleme
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RestoreFromTrash(int id, string side, string? returnUrl)
        {
            var userId = GetCurrentUserId();

            var message = await _context.UserMessages
                .FirstOrDefaultAsync(x => x.Id == id);

            if (message is null)
            {
                return NotFound();
            }

            if (side == "receiver")
            {
                if (message.ReceiverId != userId || !message.IsDeletedByReceiver || message.IsPermanentlyDeletedByReceiver)
                { return NotFound(); }

                message.IsDeletedByReceiver = false;
                message.DeletedByReceiverAt = null;
            }
            else if (side == "sender")
            {
                if (message.SenderId != userId || !message.IsDeletedBySender || message.IsPermanentlyDeletedBySender)
                { return NotFound(); }

                message.IsDeletedBySender = false;
                message.DeletedBySenderAt = null;
            }
            else
            {
                return BadRequest();
            }

            await _context.SaveChangesAsync();

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return LocalRedirect(returnUrl);
            }

            return RedirectToAction(nameof(Trash));
        }
        #endregion

        #region Mesajı çöp kutusundan silme
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteFromTrash(int id, string side, string? returnUrl)
        {
            var userId = GetCurrentUserId();

            var message = await _context.UserMessages
                .FirstOrDefaultAsync(x => x.Id == id);

            if (message is null) { return NotFound(); }

            if (side == "receiver")
            {
                if (message.ReceiverId != userId || !message.IsDeletedByReceiver || message.IsPermanentlyDeletedByReceiver)
                {
                    return NotFound();
                }

                message.IsPermanentlyDeletedByReceiver = true;
            }
            else if (side == "sender")
            {
                if (message.SenderId != userId || !message.IsDeletedBySender || message.IsPermanentlyDeletedBySender)
                {
                    return NotFound();
                }

                message.IsPermanentlyDeletedBySender = true;
            }
            else
            {
                return BadRequest();
            }

            await _context.SaveChangesAsync();

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return LocalRedirect(returnUrl);
            }

            return RedirectToAction(nameof(Trash));
        }
        #endregion

        #region Mesaj kategorisi değiştirme

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeCategory(int id, int? categoryId, string? returnUrl)
        {
            var userId = GetCurrentUserId();

            var result = await _categoryService.AssignToMessageAsync(userId, id, categoryId);

            if (!result.Success)
            {
                TempData["CategoryError"] = result.ErrorMessage ?? "Kategori değiştirilemedi.";
            }
            else
            {
                TempData["CategorySuccess"] = categoryId.HasValue ? "Mesaj kategorisi güncellendi." : "Mesaj kategorisi kaldırıldı.";
            }

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return LocalRedirect(returnUrl);
            }

            return RedirectToAction(nameof(Index));
        }

        #endregion

        #region Kategoriye göre mesajları listeleme
        [HttpGet]
        public async Task<IActionResult> ByCategory(int id, int page = 1)
        {
            var userId = GetCurrentUserId();

            const int pageSize = 10;

            var category = await _categoryService.GetByIdAsync(userId, id);

            if (category is null)
            {
                return NotFound();
            }

            var categoryMessagesQuery = _context.MessageCategoryAssignments
                .AsNoTracking()
                .Where(x =>
                    x.UserId == userId &&
                    x.CategoryId == id &&
                    (
                        (
                            x.Message.SenderId == userId &&
                            !x.Message.IsDeletedBySender &&
                            !x.Message.IsPermanentlyDeletedBySender
                        )
                        ||
                        (
                            x.Message.ReceiverId == userId &&
                            !x.Message.IsDeletedByReceiver &&
                            !x.Message.IsPermanentlyDeletedByReceiver
                        )
                    ));

            var totalCount = await categoryMessagesQuery.CountAsync();

            var totalPages = totalCount == 0
                ? 0
                : (int)Math.Ceiling(totalCount / (double)pageSize);

            page = totalPages == 0
                ? 1
                : Math.Clamp(page, 1, totalPages);

            var messages = await categoryMessagesQuery
                .OrderByDescending(x => x.Message.SendDate)
                .ThenByDescending(x => x.Message.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)                
                .Select(x => new
                {
                    x.Message.Id,
                    x.Message.Subject,
                    x.Message.Body,
                    x.Message.SendDate,
                    x.Message.IsRead,
                    x.Message.SenderId,
                    x.Message.ReceiverId,

                    SenderFirstName = x.Message.Sender.FirstName,
                    SenderLastName = x.Message.Sender.LastName,
                    SenderEmail = x.Message.Sender.Email,
                    SenderProfileImageUrl = x.Message.Sender.ProfileImageUrl,

                    ReceiverFirstName = x.Message.Receiver.FirstName,
                    ReceiverLastName = x.Message.Receiver.LastName,
                    ReceiverEmail = x.Message.Receiver.Email,
                    ReceiverProfileImageUrl = x.Message.Receiver.ProfileImageUrl,
                })
                .ToListAsync();

            var messageItems = messages
                .Select(x =>
                {
                    var isIncoming = x.ReceiverId == userId;

                    var firstName = isIncoming
                        ? x.SenderFirstName
                        : x.ReceiverFirstName;

                    var lastName = isIncoming
                        ? x.SenderLastName
                        : x.ReceiverLastName;

                    return new CategoryMessageItemViewModel
                    {
                        Id = x.Id,
                        ContactFullName = $"{firstName} {lastName}".Trim(),
                        ContactEmail = isIncoming
                            ? x.SenderEmail ?? string.Empty
                            : x.ReceiverEmail ?? string.Empty,
                        ContactProfileImageUrl = isIncoming
                            ? x.SenderProfileImageUrl
                            : x.ReceiverProfileImageUrl,
                        ContactInitials = CreateInitials(firstName, lastName),
                        Subject = x.Subject,
                        Preview = CreateMessagePreview(x.Body),
                        SendDate = x.SendDate,
                        IsIncoming = isIncoming,
                        IsRead = x.IsRead,
                    };
                })
                .ToList();

            var model = new CategoryMessagesViewModel
            {
                CategoryId = category.Id,
                CategoryName = category.Name,
                ColorHex = category.ColorHex,
                Messages = messageItems,

                Pagination = new MailPaginationViewModel
                {
                    Action = nameof(ByCategory),
                    CurrentPage = page,
                    PageSize = pageSize,
                    TotalCount = totalCount,
                    
                    RouteValues = new Dictionary<string, string>
                    {
                        ["id"] = id.ToString()
                    }
                }
            };

            return View(model);
        }
        #endregion

        #region Giriş yapan kullanıcı bilgileri
        private int GetCurrentUserId()
        {
            var userId = _userManager.GetUserId(User);

            if (!int.TryParse(userId, out var currentUserId))
            {
                throw new InvalidOperationException("Giriş yapan kullanıcının kimliği alınamadı.");
            }

            return currentUserId;
        }
        #endregion

        #region Mesaj Listeleme Yardımcı Metotları
        private static string CreateInitials(string firstName, string lastName)
        {
            var firstNameInitial = string.IsNullOrWhiteSpace(firstName)
                ? string.Empty
                : firstName[..1].ToUpper();

            var lastNameInitial = string.IsNullOrWhiteSpace(lastName)
                ? string.Empty
                : lastName[..1].ToUpper();

            return $"{firstNameInitial}{lastNameInitial}";
        }

        private static string CreateMessagePreview(string? body)
        {
            if (string.IsNullOrWhiteSpace(body))
            {
                return "Mesaj içeriği bulunmuyor.";
            }
            
            var normalizedBody = string.Join(" ", body.Split(new[] { ' ', '\r', '\n', '\t'}, StringSplitOptions.RemoveEmptyEntries));

            const int maxLength = 110;

            return normalizedBody.Length <= maxLength
                ? normalizedBody
                : $"{normalizedBody[..maxLength]}...";
        }

        private async Task<List<InboxMessageViewModel>> GetInboxMessageItemsAsync(IQueryable<UserMessage> query, int userId)
        {
            var messages = await query
                .AsNoTracking()
                .OrderByDescending(x => x.SendDate)
                .Select(x => new
                {
                    x.Id,

                    SenderFirstName = x.Sender.FirstName,
                    SenderLastName = x.Sender.LastName,
                    SenderEmail = x.Sender.Email,
                    x.Sender.ProfileImageUrl,

                    x.Subject,
                    x.Body,
                    x.SendDate,
                    x.IsImportant,
                    x.IsRead,

                    CategoryName = x.CategoryAssignments
                        .Where(x => x.UserId == userId)
                        .Select(x => x.Category.Name)
                        .FirstOrDefault(),

                    CategoryColor = x.CategoryAssignments
                        .Where(x => x.UserId == userId)
                        .Select(x => x.Category.ColorHex)
                        .FirstOrDefault(),
                })
                .ToListAsync();

            return messages
                .Select(x => new InboxMessageViewModel
                {
                    Id = x.Id,
                    SenderFullName = $"{x.SenderFirstName} {x.SenderLastName}".Trim(),
                    SenderEmail = x.SenderEmail ?? string.Empty,
                    SenderProfileImageUrl = x.ProfileImageUrl,
                    SenderInitials = CreateInitials(x.SenderFirstName, x.SenderLastName),
                    Subject = x.Subject,
                    Preview = CreateMessagePreview(x.Body),
                    SendDate = x.SendDate,
                    IsRead = x.IsRead,
                    IsImportant = x.IsImportant,
                    Category = string.IsNullOrWhiteSpace(x.CategoryName)
                        ? null
                        : new CategoryBadgeViewModel
                        {
                            Name = x.CategoryName,

                            ColorHex = x.CategoryColor ?? "#667085"
                        }
                })
                .ToList();
        }

        #endregion

        #region Mesaj oluşturma ekran modeli
        private async Task<ComposeMessageViewModel> BuildComposeModelAsync(int userId, SendMailDto? form = null)
        {
            return new ComposeMessageViewModel
            {
                Form = form ?? new SendMailDto(),

                Categories = await _categoryService.GetOptionsAsync(userId)
            };
        }
        #endregion
    }
}
