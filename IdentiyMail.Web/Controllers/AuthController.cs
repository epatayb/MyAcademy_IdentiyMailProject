using IdentiyMail.Web.DTOs.UserDtos;
using IdentiyMail.Web.Entities;
using IdentiyMail.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace IdentiyMail.Web.Controllers
{
    public class AuthController(UserManager<AppUser> _userManager,
                                SignInManager<AppUser> _signInManager,
                                IMailService _mailService,
                                ILogger<AuthController> _logger) : Controller
    {
        [AllowAnonymous]
        [HttpGet]
        public IActionResult Register()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Message");
            }

            return View();
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterDto model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = new AppUser
            {
                Email = model.Email.Trim(),
                FirstName = model.FirstName.Trim(),
                LastName = model.LastName.Trim(),
                UserName = model.UserName.Trim(),
                ProfileImageUrl = model.ProfileImageUrl
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(error.Code, error.Description);
                }
                return View(model);
            }    
            
            var roleResult = await _userManager.AddToRoleAsync(user, "User");

            if (!roleResult.Succeeded)
            {
                await _userManager.DeleteAsync(user);

                foreach (var error in roleResult.Errors)
                {
                    ModelState.AddModelError(error.Code, error.Description);
                }
                return View(model);
            }

            return RedirectToAction("Login");
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Login()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Message");
            }

            return View();
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginDto model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            
            var email = model.Email.Trim();

            var user = await _userManager.FindByEmailAsync(email);

            if (user is null) 
            {
                ModelState.AddModelError(string.Empty, "Bu email sistemde kayıtlı değil.");
                return View(model);
            }

            if (!user.IsActive)
            {
                ModelState.AddModelError(string.Empty, "Hesabınız devre dışı bırakılmış. Yöneticiyle iletişime geçebilirsiniz.");
                return View(model);
            }

            var result = await _signInManager.PasswordSignInAsync(
                user, 
                model.Password, 
                isPersistent: false, 
                lockoutOnFailure: false);

            if (!result.Succeeded)
            {
                ModelState.AddModelError(string.Empty,"Email veya şifre hatalı");
                return View(model);
            }
            return RedirectToAction("Index", "Message");
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordDto model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var email = model.Email.Trim();
            var user = await _userManager.FindByEmailAsync(email);

            if (user is not null)
            {
                try
                {
                    var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                    var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));

                    var resetLink = Url.Action(
                        nameof(ResetPassword),
                        "Auth",
                        new
                        {
                            email = user.Email,
                            token = encodedToken
                        },
                        Request.Scheme);

                    if (!string.IsNullOrWhiteSpace(resetLink))
                    {
                        const int tokenLifetimeMinutes = 30;

                        var safeFirstName = WebUtility.HtmlEncode(user.FirstName);
                        var safeResetLink = WebUtility.HtmlEncode(resetLink);

                        var body = $"""                            
                            <!DOCTYPE html>                            
                            <html lang="tr">
                            <head>
                                <meta charset="UTF-8">
                                <meta name="viewport" content="width=device-width, initial-scale=1.0">
                                <title>Şifre Yenileme</title>
                            </head>
                            <body style="margin:0; padding:30px 15px; background-color:#f5f7fb; font-family:Arial,sans-serif; color:#172033;">

                                <table width="100%" cellpadding="0" cellspacing="0" border="0">
                                    <tr>
                                        <td align="center">

                                            <table width="560" cellpadding="0" cellspacing="0" border="0"
                                                   style="max-width:560px; width:100%; background:#ffffff; border:1px solid #e5e9f0; border-radius:12px;">

                                                <tr>
                                                    <td style="padding:30px;">

                                                        <div style="margin-bottom:30px; font-size:20px; font-weight:bold; color:#1d4ed8;">
                                                            ✉ Identity Mail
                                                        </div>

                                                        <p style="margin:0 0 10px; color:#1d4ed8; font-size:11px; font-weight:bold; letter-spacing:1px;">
                                                            HESAP GÜVENLİĞİ
                                                        </p>

                                                        <h1 style="margin:0 0 20px; font-size:25px; color:#172033;">
                                                            Şifrenizi yenileyin
                                                        </h1>

                                                        <p style="font-size:14px; line-height:1.7;">
                                                            Merhaba {safeFirstName},
                                                        </p>

                                                        <p style="font-size:13px; line-height:1.8; color:#667085;">
                                                            Identity Mail hesabınız için bir şifre yenileme talebi aldık.
                                                            Yeni bir şifre belirlemek için aşağıdaki butona tıklayabilirsiniz.
                                                        </p>

                                                        <div style="margin:28px 0;">
                                                            <a href="{safeResetLink}"
                                                               style="display:inline-block; padding:13px 24px; background:#1d4ed8; color:#ffffff; border-radius:7px; text-decoration:none; font-size:13px; font-weight:bold;">
                                                                Şifremi Yenile
                                                            </a>
                                                        </div>

                                                        <div style="padding:14px; background:#f3f6ff; border:1px solid #dce5ff; border-radius:8px;">
                                                            <p style="margin:0; font-size:12px; line-height:1.7; color:#344054;">
                                                                <strong>Önemli:</strong> Bu bağlantı
                                                                {tokenLifetimeMinutes} dakika boyunca geçerlidir.
                                                                Güvenliğiniz için bağlantıyı kimseyle paylaşmayın.
                                                            </p>
                                                        </div>

                                                        <p style="margin:25px 0 8px; font-size:11px; color:#667085;">
                                                            Buton çalışmıyorsa aşağıdaki bağlantıyı tarayıcınıza kopyalayabilirsiniz:
                                                        </p>

                                                        <a href="{safeResetLink}"
                                                           style="font-size:11px; color:#1d4ed8; word-break:break-all;">
                                                            {safeResetLink}
                                                        </a>

                                                        <hr style="margin:25px 0; border:0; border-top:1px solid #e5e9f0;">

                                                        <p style="margin:0; font-size:11px; line-height:1.7; color:#667085;">
                                                            Bu talebi siz oluşturmadıysanız e-postayı dikkate almayabilirsiniz.
                                                            Şifreniz, siz yenileme işlemini tamamlamadıkça değişmez.
                                                        </p>

                                                    </td>
                                                </tr>
                                            </table>

                                            <p style="margin-top:20px; font-size:10px; color:#98a2b3;">
                                                Identity Mail · Otomatik bilgilendirme e-postası
                                            </p>

                                        </td>
                                    </tr>
                                </table>

                            </body>
                            </html>
                            """;

                        await _mailService.SendAsync(email, "Identity Mail | Şifre Yenileme", body);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Şifre yenileme maili gönderilirken bir hata oluştu.");                    
                }
            }

            TempData["ForgotPasswordSuccess"] = "Email adresiniz sistemde kayıtlıysa şifre yenileme bağlantısı gönderildi.";

            return RedirectToAction(nameof(ForgotPassword));
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult ResetPassword(string email, string token)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(token))
            {
                return BadRequest();
            }

            var model = new ResetPasswordDto
            {
                Email = email,
                Token = token
            };

            return View(model);
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordDto model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.FindByEmailAsync(model.Email);

            if (user is null) {
                TempData["AuthSuccess"] = "Şifreniz güncellendiyse yeni şifrenizle giriş yapabilirsiniz.";
                return RedirectToAction(nameof(Login));
            }

            string token;

            try
            {
                token = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(model.Token));
            }
            catch 
            {
                ModelState.AddModelError(string.Empty, "Şifre yenileme bağlantısı geçersiz.");
                return View(model);
            }

            var result = await _userManager.ResetPasswordAsync(user, token, model.NewPassword);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(error.Code, error.Description);
                }
                return View(model);
            }

            TempData["AuthSuccess"] = "Şifreniz başarıyla yenilendi. Yeni şifrenizle giriş yapabilirsiniz.";

            return RedirectToAction(nameof(Login));
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login");
        }
    }
}
