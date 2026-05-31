## English

### About

A network security management system designed with Zero Trust architecture principles, featuring real-time threat detection and automated response capabilities. Every user, device, and access request is continuously verified and evaluated based on a risk score.

### Core Principles

While classic security considers network entry sufficient, Zero Trust verifies at every step. No user or device is trusted by default.

### Features

- Risk Score Calculation — Real-time risk analysis for every access request
- Anomaly Detection — Detection of deviations from normal user behavior profiles
- Automated Response — Warn, lock, or quarantine based on risk level
- Behavior Profile — Normal usage profile created for each user
- Real-Time Monitoring — Live security status broadcasting via SignalR
- Background Service — System monitors automatically 24/7
- JWT Authentication — Role-based authorization system
- Dashboard and Reporting — Real-time security statistics

### Risk Levels

| Score | Level | Decision |
|---|---|---|
| 0 - 30 | Low | Allow |
| 31 - 60 | Medium | Allow and monitor |
| 61 - 80 | High | Require additional verification |
| 81 - 100 | Critical | Quarantine |

### Anomaly Types

| Anomaly | Risk Points |
|---|---|
| Access outside working hours | +20 |
| Connection from different IP address | +25 |
| Consecutive failed login attempts | +30 |
| Excessive request count | +35 |
| Access to sensitive resource | +15 |
| Connection from different country | +40 |

### User Roles

| Role | Permission |
|---|---|
| Admin | Full access |
| SecurityOfficer | Alert management and reporting |
| Employee | Basic resource access |

### Network Resources

| Resource | Path | Sensitive |
|---|---|---|
| HR Database | /hr/database | Yes |
| Finance System | /finance/system | Yes |
| General File Server | /files/general | No |
| Admin Panel | /admin/panel | Yes |
| Project Management System | /projects | No |

### Tech Stack

| Technology | Purpose |
|---|---|
| .NET 8 | ASP.NET Core Web API |
| Entity Framework Core | ORM |
| SQLite | Database |
| SignalR | Real-time communication |
| JWT Bearer | Authentication |
| ASP.NET Core Identity | User management |
| Swagger / OpenAPI | API documentation |


## Türkçe

### Proje Hakkında

Sıfır Güven mimarisi prensipleriyle tasarlanmış, gerçek zamanlı tehdit tespiti ve otomatik müdahale özelliklerine sahip bir ağ güvenlik yönetim sistemidir. Her kullanıcı, cihaz ve erişim talebi sürekli olarak doğrulanır ve risk skoruna göre değerlendirilir.

### Temel Prensipler

Klasik güvenlik anlayışı ağa girişi yeterli görürken, Zero Trust her adımda doğrulama yapar. Hiçbir kullanıcı veya cihaz varsayılan olarak güvenilir kabul edilmez.

### Özellikler

- Risk Skoru Hesaplama — Her erişim talebinde anlık risk analizi yapılır
- Anomali Tespiti — Kullanıcının normal davranış profilinden sapma tespiti
- Otomatik Müdahale — Risk seviyesine göre uyar, kilitle veya karantinaya al
- Davranış Profili — Her kullanıcı için normal kullanım profili oluşturulur
- Gerçek Zamanlı İzleme — SignalR ile anlık güvenlik durumu yayını
- Background Service — Sistem 7/24 otomatik izleme yapar
- JWT Authentication — Rol bazlı yetkilendirme sistemi
- Dashboard ve Raporlama — Anlık güvenlik istatistikleri

### Risk Seviyeleri

| Puan | Seviye | Karar |
|---|---|---|
| 0 - 30 | Düşük | İzin ver |
| 31 - 60 | Orta | İzin ver ve izle |
| 61 - 80 | Yüksek | Ek doğrulama iste |
| 81 - 100 | Kritik | Karantinaya al |

### Anomali Türleri

| Anomali | Risk Puanı |
|---|---|
| Mesai saati dışı erişim | +20 |
| Farklı IP adresinden bağlanma | +25 |
| Ardışık başarısız giriş denemesi | +30 |
| Aşırı istek sayısı | +35 |
| Hassas kaynağa erişim | +15 |
| Farklı ülkeden bağlanma | +40 |

### Kullanıcı Rolleri

| Rol | Yetki |
|---|---|
| Admin | Tüm işlemler |
| SecurityOfficer | Alarm yönetimi ve raporlama |
| Employee | Temel kaynak erişimi |

### Ağ Kaynakları

| Kaynak | Yol | Hassas |
|---|---|---|
| HR Veritabanı | /hr/database | Evet |
| Finans Sistemi | /finance/system | Evet |
| Genel Dosya Sunucusu | /files/general | Hayır |
| Yönetim Paneli | /admin/panel | Evet |
| Proje Yönetim Sistemi | /projects | Hayır |

### Teknolojiler

| Teknoloji | Kullanım Amacı |
|---|---|
| .NET 8 | ASP.NET Core Web API |
| Entity Framework Core | ORM |
| SQLite | Veritabanı |
| SignalR | Gerçek zamanlı iletişim |
| JWT Bearer | Authentication |
| ASP.NET Core Identity | Kullanıcı yönetimi |
| Swagger / OpenAPI | API dokümantasyonu |
