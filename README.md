<p align="center">
  <img src="https://capsule-render.vercel.app/api?type=waving&color=0:111827,100:2563EB&height=230&section=header&text=IDENTITY%20MAIL&fontSize=48&fontColor=FFFFFF&fontAlignY=40&desc=Mesajla%C5%9Fma%20ve%20Y%C3%B6netim%20Platformu&descAlignY=60&descSize=16" width="100%" alt="Identity Mail" />
</p>

<h1 align="center">Identity Mail</h1>

<p align="center">
  ASP.NET Core MVC ve .NET 8 kullanılarak geliştirilen, kullanıcıların uygulama içerisinde mesajlarını yönetebildiği web tabanlı mesajlaşma uygulaması.
</p>

<p align="center">
  <img src="https://img.shields.io/badge/.NET-8.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" />
  <img src="https://img.shields.io/badge/ASP.NET%20Core-MVC-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" />
  <img src="https://img.shields.io/badge/Entity%20Framework-Core-68217A?style=for-the-badge" />
  <img src="https://img.shields.io/badge/SQL%20Server-Database-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white" />
</p>

<p align="center">
  <img src="https://img.shields.io/badge/C%23-239120?style=flat-square&logo=csharp&logoColor=white" />
  <img src="https://img.shields.io/badge/Identity-Authentication-512BD4?style=flat-square" />
  <img src="https://img.shields.io/badge/Razor-Views-512BD4?style=flat-square" />
  <img src="https://img.shields.io/badge/JavaScript-F7DF1E?style=flat-square&logo=javascript&logoColor=black" />
  <img src="https://img.shields.io/badge/Bootstrap-7952B3?style=flat-square&logo=bootstrap&logoColor=white" />
</p>

<p align="center">
  <a href="#proje-hakkında">Proje Hakkında</a> •
  <a href="#özellikler">Özellikler</a> •
  <a href="#teknolojiler">Teknolojiler</a> •
  <a href="#ekran-görüntüleri">Ekran Görüntüleri</a> •
  <a href="#kurulum">Kurulum</a> •
  <a href="#güvenlik">Güvenlik</a>
</p>

✨ Proje Hakkında

Identity Mail, kullanıcıların platform içerisinde birbirlerine mesaj gönderebildiği, gelen ve giden mesajlarını yönetebildiği, taslaklarını saklayabildiği ve mesajlarını kişisel kategorilerle düzenleyebildiği web tabanlı bir uygulamadır.

ASP.NET Core MVC ve Entity Framework Core kullanılarak geliştirilen projede, kullanıcı işlemleri ASP.NET Core Identity üzerinden yönetilir. Kullanıcıların mesajlaşma süreçlerinin yanı sıra yönetici tarafında kullanıcı yönetimi ve istatistiklerin takip edilebildiği ayrı bir admin paneli bulunmaktadır.

Modern ve sade arayüzüyle hem masaüstü hem de mobil cihazlarda kullanılabilecek şekilde tasarlanmıştır.

🧩 Özellikler

<table>
  <tr>
    <td width="50%" valign="top">
      <h3>👤 Kullanıcı ve Hesap Yönetimi</h3>
      <ul>
        <li>Kullanıcı kayıt ve giriş işlemleri</li>
        <li>ASP.NET Core Identity ile kimlik doğrulama</li>
        <li>Şifremi unuttum ve e-posta ile şifre yenileme</li>
        <li>Profil bilgisi ve profil fotoğrafı yönetimi</li>
        <li>Şifre değiştirme</li>
        <li>Rol tabanlı yetkilendirme</li>
      </ul>
    </td>
    <td width="50%" valign="top">
      <h3>✉️ Mesaj Yönetimi</h3>
      <ul>
        <li>Gelen kutusu ve gönderilen mesajlar</li>
        <li>Önemli mesajları işaretleme</li>
        <li>Mesaj yanıtlama</li>
        <li>Okundu ve okunmadı durumları</li>
        <li>Taslak mesaj oluşturma ve düzenleme</li>
        <li>Mesaj arama, filtreleme ve sıralama</li>
      </ul>
    </td>
  </tr>
  <tr>
    <td width="50%" valign="top">
      <h3>🏷️ Kategori Yönetimi</h3>
      <ul>
        <li>Kategori oluşturma, düzenleme ve silme</li>
        <li>Kategori adı ve açıklaması belirleme</li>
        <li>Kategorilere özel renk seçimi</li>
        <li>Mesajlara kategori atama</li>
        <li>Taslak mesajlarda kategori yönetimi</li>
      </ul>
    </td>
    <td width="50%" valign="top">
      <h3>🗑️ Çöp Kutusu</h3>
      <ul>
        <li>Gönderen ve alıcı için bağımsız silme durumu</li>
        <li>Silinen mesajları geri yükleme</li>
        <li>Mesajların silinme tarihlerini takip etme</li>
        <li>30 günlük süre takibi ve kalan süre uyarıları</li>
        <li>Arka plan servis yapısı</li>
      </ul>
    </td>
  </tr>
  <tr>
    <td width="50%" valign="top">
      <h3>🛠️ Yönetici Paneli</h3>
      <ul>
        <li>Genel yönetim paneli ve istatistikler</li>
        <li>Kullanıcı listeleme ve arama</li>
        <li>Kullanıcı detaylarını görüntüleme</li>
        <li>Kullanıcı rollerini yönetme</li>
        <li>Hesapları aktifleştirme ve pasifleştirme</li>
        <li>Yönetici yetkilerini korumaya yönelik kontroller</li>
      </ul>
    </td>
    <td width="50%" valign="top">
      <h3>📱 Arayüz ve Kullanılabilirlik</h3>
      <ul>
        <li>Duyarlı (responsive) tasarım</li>
        <li>Masaüstü ve mobil uyumlu ekranlar</li>
        <li>Dinamik kategori seçimi</li>
        <li>Kullanıcı dostu mesaj detay ekranları</li>
        <li>Tekrarlanan arayüz bileşenlerinin yeniden kullanımı</li>
      </ul>
    </td>
  </tr>
</table>

🛠️ Teknoloji Yığını

<div align="center">

<img src="https://skillicons.dev/icons?i=dotnet,cs,html,css,js,bootstrap,git,github,visualstudio" alt="Kullanılan teknolojiler">

</div>

<br>

📸 Ekran Görüntüleri

🔐 Kimlik Doğrulama

<table> <tr> <td width="50%" align="center"> <strong>Giriş Yap</strong><br><br> <img src="docs/images/Giris-yap.png" alt="Giriş Yap" width="100%"> </td> <td width="50%" align="center"> <strong>Kayıt Ol</strong><br><br> <img src="docs/images/Kayit-ol.png" alt="Kayıt Ol" width="100%"> </td> </tr> <tr> <td colspan="2" align="center"> <strong>Şifre Yenileme</strong><br><br> <img src="docs/images/yeni%20%C5%9Fifre%20g%C3%B6rseli.png" alt="Şifre Yenileme" width="100%"> </td> </tr> <tr> <td colspan="2" align="center"> <strong>Şifre Yenileme E-postası</strong><br><br> <img src="docs/images/Gelen-mail.png" alt="E-posta Görseli" width="100%"> </td> </tr> </table>

✉️ Mesaj Yönetimi

<table> <tr> <td width="100%" align="center"> <strong>Gelen Kutusu</strong><br><br> <img src="docs/images/Gelen-kutusu.png" alt="Gelen Kutusu" width="100%"> </td> </tr> <tr> <td width="100%" align="center"> <strong>Mesaj Detayı</strong><br><br> <img src="docs/images/Gelen-kutusu-detay.png" alt="Mesaj Detayı" width="100%"> </td> </tr> <tr> <td width="100%" align="center"> <strong>Yeni Mesaj Oluşturma</strong><br><br> <img src="docs/images/Yeni-mesaj.png" alt="Yeni Mesaj" width="100%"> </td> </tr> <tr> <td width="100%" align="center"> <strong>Gönderilen Mesajlar</strong><br><br> <img src="docs/images/Gonderilenler.png" alt="Gönderilenler" width="100%"> </td> </tr> <tr> <td width="100%" align="center"> <strong>Taslak Detayı</strong><br><br> <img src="docs/images/Taslak-detay.png" alt="Taslak Detayı" width="100%"> </td> </tr> <tr> <td width="100%" align="center"> <strong>Çöp Kutusu</strong><br><br> <img src="docs/images/Cop-kutusu.png" alt="Çöp Kutusu" width="100%"> </td> </tr> </table>

🗂️ Kategori ve Hesap Yönetimi

<table> <tr> <td width="50%" align="center"> <strong>Kategori Ekleme</strong><br><br> <img src="docs/images/Kategori-ekleme.png" alt="Kategori Ekleme" width="100%"> </td> <td width="50%" align="center"> <strong>Hesabım</strong><br><br> <img src="docs/images/Hesab%C4%B1m.png" alt="Hesabım" width="100%"> </td> </tr> </table>

🛡️ Admin Paneli

<table>
<tr>
<td width="100%" align="center">
<strong>Admin Dashboard</strong><br><br>
<img src="docs/images/Admin-dashboard.png" alt="Admin Dashboard" width="100%">
</td>
</tr>
<tr>
<td width="100%" align="center">
<strong>Kullanıcı Yönetimi</strong><br><br>
<img src="docs/images/Admin-kullanicilar.png" alt="Admin Kullanıcılar" width="100%">
</td>
</tr>
<tr>
<td width="100%" align="center">
<strong>Kullanıcı Detayı</strong><br><br>
<img src="docs/images/Admin-kullanici-detay.png" alt="Admin Kullanıcı Detayı" width="100%">
</td>
</tr>
</table>

⚙️ Kurulum

<details open>
<summary><strong>1. Projeyi klonla</strong></summary>

git clone https://github.com/epatayb/MyAcademy_IdentiyMailProject.git

cd MyAcademy_IdentiyMailProject

</details>

<details> <summary><strong>2. Gereksinimleri kontrol et</strong></summary>

Projeyi çalıştırmak için aşağıdaki araçlara ihtiyaç vardır:

.NET 8 SDK

Microsoft SQL Server

Visual Studio 2022 veya Visual Studio Code

Bağımlılıkları yüklemek için:

dotnet restore

</details>

<details>
<summary><strong>3. Veritabanı bağlantısını yapılandır</strong></summary>

IdentiyMail.Web/appsettings.json içerisinde bağlantı cümlesini kendi SQL Server ortamına göre düzenle:

{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=IdentityMailDb;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}

</details>

<details>
<summary><strong>4. SMTP ayarlarını yapılandır</strong></summary>

Şifre sıfırlama e-postalarının gönderilebilmesi için SMTP ayarlarının yapılması gerekir.

appsettings.json içerisinde:

{
  "Smtp": {
    "Host": "smtp.gmail.com",
    "Port": 587,
    "FromName": "Identity Mail",
    "FromEmail": "your-email@gmail.com",
    "EnableSsl": true
  }
}

Kullanıcı adı ve şifre gibi gizli bilgileri User Secrets üzerinden tanımla:

dotnet user-secrets set "Smtp:UserName" "your-email@gmail.com" --project IdentiyMail.Web

dotnet user-secrets set "Smtp:Password" "your-app-password" --project IdentiyMail.Web

Gmail hesabının normal şifresi yerine Google tarafından oluşturulan uygulama şifresini kullan.

</details>

<details>
<summary><strong>5. Migration'ları uygula</strong></summary>

dotnet ef database update --project IdentiyMail.Web --startup-project IdentiyMail.Web

</details>

<details>
<summary><strong>6. Uygulamayı çalıştır</strong></summary>

dotnet run --project IdentiyMail.Web

Uygulama varsayılan olarak giriş ekranıyla açılır.

</details>

Not: Uygulama başlangıcında User ve Admin rolleri oluşturulur. Ancak Admin hesabı otomatik oluşturulmaz. Yönetici olarak kullanılacak hesabın Admin rolüne ayrıca atanması gerekir.

🔒 Güvenlik Yaklaşımı

Kullanıcı kimlik doğrulaması ASP.NET Core Identity üzerinden gerçekleştirilir.

Kullanıcı parolaları güvenli hash mekanizmasıyla saklanır.

Cookie Authentication kullanılır.

Admin işlemleri rol tabanlı yetkilendirme ile korunur.

POST işlemlerinde Anti-Forgery Token kullanılır.

Şifre sıfırlama bağlantıları süreli token yapısıyla oluşturulur.

SMTP kullanıcı adı ve şifresi User Secrets içerisinde saklanır.

Mesajlar kullanıcı bazında kontrol edilerek listelenir ve yönetilir.

📊 Projede Kazanılan Deneyimler

✔ ASP.NET Core MVC ile web uygulaması geliştirme
✔ ASP.NET Core Identity ve rol tabanlı yetkilendirme
✔ Entity Framework Core ve Code First yaklaşımı
✔ İlişkisel veritabanı tasarımı ve migration yönetimi
✔ LINQ ile dinamik sorgular ve filtreleme
✔ Service Layer ve Dependency Injection
✔ ViewModel ve DTO kullanımı
✔ ViewComponent ile yeniden kullanılabilir arayüzler
✔ SMTP entegrasyonu ve şifre sıfırlama akışı
✔ BackgroundService ile arka plan görevleri
✔ Kullanıcı bazlı veri yönetimi
✔ Responsive arayüz geliştirme
✔ Admin dashboard ve istatistik ekranları

<div align="center">

👨‍💻 Geliştirici

<a href="https://github.com/epatayb">
    <img src="https://img.shields.io/badge/GitHub-epatayb-181717?style=for-the-badge&logo=github&logoColor=white" />
  </a>


<br>

Projeyi beğendiysen yıldız vererek destek olabilirsin. ⭐

<br>

<img src="https://capsule-render.vercel.app/api?type=waving&color=0:2563eb,50:4f46e5,100:0f172a&height=120&section=footer" width="100%">

</div>
