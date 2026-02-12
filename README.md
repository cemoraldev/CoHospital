# 🏥 CoHospital — Hastane Yönetim Sistemi

> **Clean Architecture** prensiplerine uygun, **.NET 10** tabanlı full-stack hastane yönetim uygulaması.

![.NET 10](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white)
![EF Core](https://img.shields.io/badge/EF%20Core-10.0-purple?logo=dotnet)
![MediatR](https://img.shields.io/badge/MediatR-CQRS-blue)
![FluentValidation](https://img.shields.io/badge/FluentValidation-✓-green)
![SQL Server](https://img.shields.io/badge/SQL%20Server-LocalDB-CC2927?logo=microsoftsqlserver&logoColor=white)

---

## 📋 Proje Hakkında

CoHospital, bir hastanenin temel operasyonlarını yönetmek için geliştirilmiş full-stack bir uygulamadır. Hasta kaydı, randevu yönetimi, muayene, reçete ve fatura süreçlerini uçtan uca kapsar.

### Öne Çıkan Özellikler

- **🏗️ Clean Architecture** — Domain, Application, Infrastructure, API ve Web katmanları net şekilde ayrılmıştır
- **📨 CQRS Pattern** — MediatR ile Command/Query ayrımı
- **✅ FluentValidation** — Pipeline behavior ile otomatik validasyon
- **🔄 Domain Events** — Muayene kaydı oluşturulduğunda otomatik fatura oluşturma
- **🌐 Çift Arayüz** — REST API (Swagger) + Razor Pages Web UI
- **🎨 Modern UI** — Bootstrap 5 + Bootstrap Icons ile hastane temalı arayüz

---

## 🏛️ Mimari

```
CoHospital.slnx
│
├── CoHospital.Domain          # Entity'ler, Enum'lar (sıfır bağımlılık)
├── CoHospital.Application     # CQRS, DTO'lar, Validasyon, Interface'ler
├── CoHospital.Infrastructure  # EF Core DbContext, Migration'lar, DI
├── CoHospital.API             # REST API Controller'ları, Swagger, Middleware
└── CoHospital.Web             # Razor Pages UI (hastane temalı)
```

### Katman Bağımlılık Akışı

```
Domain  ←  Application  ←  Infrastructure
                ↑                ↑
               API              Web
```

---

## 🗃️ Domain Modeli

| Entity | Açıklama |
|--------|----------|
| **Patient** | Hasta bilgileri (TC, ad-soyad, iletişim) |
| **Doctor** | Doktor bilgileri ve bölüm ilişkisi |
| **Department** | Hastane bölümleri |
| **Appointment** | Randevu (hasta ↔ doktor, tarih/saat, çakışma kontrolü) |
| **MedicalRecord** | Muayene kaydı (tanı, tedavi planı) |
| **Prescription** | Reçete |
| **PrescriptionItem** | Reçetedeki ilaç kalemleri |
| **Medicine** | İlaç tanımları (ad, fiyat) |
| **Billing** | Fatura (otomatik oluşturma, ödeme durumu) |

---

## 🛠️ Kullanılan Teknolojiler

| Katman | Teknoloji |
|--------|-----------|
| **Framework** | .NET 10 |
| **ORM** | Entity Framework Core 10 |
| **CQRS** | MediatR 14 |
| **Validasyon** | FluentValidation 12 |
| **Veritabanı** | SQL Server (LocalDB) |
| **API Docs** | Swagger / Swashbuckle |
| **Web UI** | Razor Pages + Bootstrap 5 + Bootstrap Icons |

---

## 🚀 Kurulum

### Gereksinimler

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- SQL Server LocalDB (Visual Studio ile birlikte gelir)

### Adımlar

```bash
# 1. Repo'yu klonla
git clone https://github.com/<KULLANICI_ADIN>/CoHospital.git
cd CoHospital

# 2. Veritabanını oluştur (migration zaten mevcut)
dotnet ef database update --project CoHospital.Infrastructure --startup-project CoHospital.API

# 3a. API'yi çalıştır
dotnet run --project CoHospital.API
# Swagger UI → https://localhost:<port>/swagger

# 3b. Web UI'ı çalıştır
dotnet run --project CoHospital.Web
# Tarayıcıda → https://localhost:<port>
```

---

## 📡 API Endpoints

| Modül | Endpoint | Açıklama |
|-------|----------|----------|
| **Hastalar** | `POST /api/patients` | Yeni hasta oluştur |
| | `GET /api/patients/by-tc/{tcNo}` | TC ile hasta ara |
| | `GET /api/patients/{id}/history` | Hasta geçmişi |
| **Doktorlar** | `POST /api/doctors` | Yeni doktor ekle |
| | `GET /api/doctors` | Doktor listesi |
| **Bölümler** | `POST /api/departments` | Yeni bölüm ekle |
| | `GET /api/departments` | Bölüm listesi |
| **Randevular** | `POST /api/appointments` | Randevu oluştur |
| | `DELETE /api/appointments/{id}` | Randevu iptal |
| | `GET /api/appointments/today` | Bugünün randevuları |
| **Muayene** | `POST /api/medicalrecords` | Muayene kaydı oluştur |
| **Reçete** | `POST /api/prescriptions` | Reçete oluştur |
| **İlaçlar** | `POST /api/medicines` | İlaç tanımla |
| | `GET /api/medicines` | İlaç listesi |
| **Faturalar** | `GET /api/billing/pending` | Bekleyen faturalar |
| | `PUT /api/billing/{id}/pay` | Fatura öde |

---

## 🖥️ Web UI Sayfaları

| Sayfa | Özellikler |
|-------|------------|
| **Ana Sayfa** | Günlük özet istatistikleri, bugünün randevuları, bekleyen faturalar |
| **Hastalar** | TC ile arama, yeni hasta kaydı, hasta geçmişi görüntüleme |
| **Randevular** | Hasta bul → doktor seç → randevu oluştur, iptal etme |
| **Muayene** | Tıbbi kayıt + reçete oluşturma (tek ekranda) |
| **Faturalar** | Bekleyen faturaları listeleme, ödeme işleme |

---

## 📂 Proje Yapısı (Detaylı)

```
CoHospital.Application/
├── Appointments/
│   ├── Commands/       # CreateAppointment, CancelAppointment
│   ├── Dtos/           # AppointmentDto
│   └── Queries/        # GetTodayAppointments
├── Billing/
│   ├── Commands/       # CreateBillForAppointment, PayBill
│   ├── Dtos/           # BillingDto
│   └── Queries/        # GetPendingBills
├── Common/
│   ├── Behaviors/      # ValidationBehavior (MediatR Pipeline)
│   └── Interfaces/     # ICoHospitalDbContext
├── Departments/
├── Doctors/
├── Medicines/
├── MedicalRecords/
├── Patients/
│   ├── Commands/       # CreatePatient, UpdatePatientContact
│   ├── Dtos/           # PatientDto, MedicalRecordHistoryDto, ...
│   └── Queries/        # GetPatientByTc, GetPatientHistory
└── Prescriptions/
```

---

## 🔑 Tasarım Kararları

1. **CQRS ile Sorumluluk Ayrımı** — Her command/query kendi handler'ına sahiptir; tek sorumluluk ilkesine uyar
2. **Pipeline Validation** — `ValidationBehavior<TRequest, TResponse>` sayesinde her request otomatik valide edilir
3. **Exception Middleware** — API katmanında merkezi hata yönetimi
4. **Otomatik Faturalama** — `CreateMedicalRecord` komutu işlendiğinde arka planda fatura otomatik oluşturulur
5. **Çakışma Kontrolü** — Aynı doktora aynı saatte randevu verilemez

---

## 📄 Lisans

Bu proje eğitim ve portfolyo amaçlıdır.
