# SMTP_Example - ASP.NET Core MVC Email Doğrulamalı Kayıt Sistemi

Bu proje, **ASP.NET Core MVC** ve **Database First** yaklaşımı kullanılarak geliştirilmiş bir kullanıcı kayıt ve giriş sistemidir.  
Kullanıcılar kayıt olurken e-posta doğrulaması için SMTP ile doğrulama kodu (OTP) gönderilir.  


## Özellikler

- Kullanıcı kayıt ve giriş işlemleri  
- E-posta adresine OTP (doğrulama kodu) gönderme  
- Doğrulama kodu ile kayıt tamamlama  
- Database First yöntemi ile var olan veritabanı şeması kullanımı  
- Entity Framework Core ile veri yönetimi
- 
## Kullanılan Teknolojiler

- ASP.NET Core MVC  
- Entity Framework Core (Database First)  
- SQL Server (Veritabanı)  
- SMTP (Gmail üzerinden e-posta gönderimi)  
- Visual Studio  

## Proje Kurulumu

1. **Repository'yi Klonla veya İndir**
   ```bash
   git clone https://github.com/kullaniciadi/SMTP_Example.git
   cd SMTP_Example
   
2. **Veritabanını Oluştur**

DatabaseScript.sql dosyasını SQL Server Management Studio veya başka bir SQL aracında çalıştırarak veritabanını ve tabloları oluşturun.

3.**Connection String'i Güncelle**

appsettings.json dosyasında veritabanı bağlantı bilgilerinizi (server, database, user, password) doğru şekilde güncelleyin.

4.**SMTP Ayarlarını Yapılandır**

HomeController içindeki SendEmail metodunda bulunan fromEmail ve appPassword değişkenlerini kendi Gmail adresiniz ve uygulama şifreniz ile değiştirin.

5.**Session Desteğini Aktifleştir**

Startup.cs veya Program.cs dosyasında ASP.NET Core session middleware'in etkin olduğundan emin olun.

6.**Projeyi Çalıştır**

Visual Studio'da projeyi açıp çalıştırın.

**Önemli Notlar**
Gmail SMTP kullanımı için Gmail Uygulama Şifresi oluşturmanız gerekmektedir.

Kullanıcı şifreleri bu örnekte düz metin olarak saklanmaktadır. Gerçek projelerde şifrelerin hashlenerek saklanması önerilir.

Session ile OTP doğrulaması yapılmaktadır; proje basit örnek amaçlıdır.

**Proje Yapısı**
Controllers/HomeController.cs: Ana kontrolcü, kayıt, giriş ve doğrulama işlemleri burada yapılır.

Models/User.cs: Kullanıcı model sınıfı.

Views/: Razor view dosyaları (RegisterPage, LoginPage, VerifyCodePage, HomePage).

DatabaseScript.sql: Veritabanı oluşturma scripti.


**FEVZİ GÜLER**
