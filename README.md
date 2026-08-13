# 📬 Postiva — Proje Tanımı ve Güvenlik Mimarisi

**Postiva**, ASP.NET Core 9 MVC mimarisiyle geliştirilmiş; kullanıcıların platform içi mesajlaşabildiği, forum üzerinde etkileşim kurabildiği ve yönetici kadrosunun tüm sistemi rol bazlı yetkilerle kontrol edebildiği **e-posta, topluluk ve yönetim platformudur.**

Proje; modern bir iletişim arayüzü sunmanın yanı sıra **uçtan uca güvenlik**, **kimlik doğrulama**, **API koruması** ve **yapay zeka destekli içerik moderasyon sistemlerini** odağına alarak geliştirilmiştir.

---

## 🎯 1. Projenin Amacı ve Temel İşlevleri

Postiva, kullanıcıların kendi aralarında güvenli bir şekilde iletişim kurmasını ve forumda içerik paylaşmasını sağlayan uçtan uca bir sistemdir:

* **E-Posta & Mesajlaşma:** Gelen Kutusu, Giden Kutusu ve Çöp Kutusu yönetimi. Mesajları kategorilere göre filtreleme, önemli mesajları yıldızlama, okundu bilgisi (`IsRead`) ve sil/geri al akışları.
* **Forum Akışı:** Kullanıcıların konu başlıkları altında yorum paylaşabildiği topluluk alanı.
* **Yönetim Paneli (Dashboard):** Sistem istatistiklerinin role göre dinamik olarak görüntülendiği; kategori, kullanıcı ve rol yönetiminin yapıldığı panel.
* **Üç Kademeli Yetki Modeli:** `SuperAdmin`, `Admin` ve `Kullanıcı` olmak üzere 3 farklı yetki seviyesi.

---

## 🛡️ 2. Projede Uygulanan Güvenlik Sistemleri

Postiva'nın mimarisinde verilerin gizliliğini, bütünlüğünü ve erişim güvenliğini sağlamak amacıyla endüstri standardı güvenlik protokolleri katmanlı bir şekilde uygulanmıştır:

### 🔑 A. Kimlik Doğrulama ve Oturum Güvenliği (Identity & OAuth 2.0)
* **Hesap Aktivasyonu & E-Posta Doğrulaması:** Kullanıcı kaydolduğunda MailKit/SMTP entegrasyonu üzerinden doğrulama kodu gönderilir. Doğrulanmayan hesaplar aktifleştirilmez.
* **Google OAuth 2.0 (Harici Kimlik Doğrulama):** Kullanıcılar şifre paylaşmadan Google hesaplarıyla güvenli bir şekilde oturum açabilir.
* **Şifre Güvenliği & Hashleme:** Şifreler veritabanında asla açık metin olarak saklanmaz; Identity mekanizması ile güçlü hash algoritmalarıyla korunur. Şifre değiştirme işlemlerinde mevcut şifre doğrulaması zorunludur.

### 🔐 B. API ve Servis Güvenliği (JWT - JSON Web Token)
* **JWT Korumalı REST API:** Platformun dışa açık servisleri (örneğin `/api/categories`) JWT ile koruma altına alınmıştır.
* **Token Doğrulama:** İstemci tarafında geçerli bir Bearer Token taşımayan istekler `401 Unauthorized` hatası ile reddedilir. Kullanıcı ID ve rol bilgileri token içerisindeki imzalı *Claim* yapılarında güvenli biçimde taşınır.

### 🛡️ C. Rol Bazlı İki Katmanlı Yetkilendirme (RBAC)
* **Çift Katmanlı Koruma:** Yetki denetimi sadece arayüzde (menü/buton gizleme) bırakılmamış, Controller ve Action seviyesinde `[Authorize]` öznitelikleriyle arka planda zorunlu kılınmıştır.
* **URL Manipülasyon Engeli:** Yetkisiz bir kullanıcı doğrudan URL yazarak erişim sağlamaya çalıştığında sistem işlemi `403 Forbidden` kodu ile engeller.

### 🤖 D. Yapay Zeka Destekli İçerik Moderasyonu (Toxic-BERT)
* **Otomatik Küfür & Toksik İçerik Tespiti:** Forum yorumları veritabanına kaydedilirken **HuggingFace (Toxic-BERT)** yapay zeka modelinden geçer.
* **Yönetici Onay Mekanizması:** Saldırgan, nefret söylemi veya küfür içeren yorumlar otomatik olarak `Toksik Yorum` şeklinde etiketlenir ve yönetici onayından geçmeden platformda yayınlanmaz.

### 🔒 E. Veri Bütünlüğü ve Sistem Güvenliği
* **CSRF / XSRF Koruması:** Tüm formlarda `@Html.AntiForgeryToken()` kullanılarak sahte isteklerin (Cross-Site Request Forgery) önüne geçilir.
* **SQL Injection Koruması:** Entity Framework Core ORM mimarisi kullanılarak tüm veritabanı sorguları parametreli olarak çalıştırılır.
* **Veritabanı Kısıtları (Constraints):** Veritabanı seviyesinde tanımlı `Unique Email` ve `Foreign Key` ilişkileri sayesinde geçersiz veya tutarsız veri girişleri engellenir.
* **User Secrets Yönetimi:** API anahtarları, SMTP şifreleri ve bağlantı dizeleri (connection string) koda gömülmez; yerel gizli anahtar deposunda (*user-secrets*) saklanır.

---

## 👥 3. Rol ve Yetki Matrisi

| İşlem / Modül | SuperAdmin | Admin | Kullanıcı |
| :--- | :---: | :---: | :---: |
| Mesajlaşma, Forum & Profil İşlemleri | ✅ | ✅ | ✅ |
| Kategori & Kullanıcı Yönetimi | ✅ | ✅ | ❌ |
| Rol Yönetimi & Kullanıcıya Rol Atama | ✅ | ❌ | ❌ |

---

## 🛠️ 4. Teknolojik Altyapı

* **Framework:** ASP.NET Core 9 (MVC)
* **Güvenlik Mimarisi:** ASP.NET Core Identity, JWT (JSON Web Token), Google OAuth 2.0
* **Veritabanı & ORM:** MS SQL Server & Entity Framework Core (Code-First)
* **Yapay Zeka & Moderasyon:** HuggingFace Inference API (Toxic-BERT)
* **Konteynerizasyon:** Docker & Portainer
* **Arayüz & Tema:** Razor Views, ViewComponents, Custom CSS
