<div align="center">

# 🌍 RouteCraft

### **Planla. Keşfet. Paylaş.**

*Kullanıcıların etkileşimli haritalar üzerinde özel seyahat rotaları oluşturmasını, keşfetmesini ve toplulukla paylaşmasını sağlayan kapsamlı bir web uygulaması.*

[![License](https://img.shields.io/badge/License-All%20Rights%20Reserved-red.svg)](#-lisans--license)
[![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-8.0-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![Next.js](https://img.shields.io/badge/Next.js-15-000000?logo=nextdotjs&logoColor=white)](https://nextjs.org/)
[![SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927?logo=microsoftsqlserver&logoColor=white)](https://www.microsoft.com/sql-server)
[![Mapbox](https://img.shields.io/badge/Mapbox-000000?logo=mapbox&logoColor=white)](https://www.mapbox.com/)

<br/>

<img src="src/pictures/routecraft-landing.jpg" width="90%" alt="RouteCraft Ana Sayfa" />

</div>

---

> **🇹🇷 Türkçe** · [🇬🇧 English](#-routecraft-1)

---

## 🎓 Proje Bilgileri

Bu proje, **Girne Amerikan Üniversitesi (GAÜ) Bilgisayar Mühendisliği Bölümü** mezuniyet projesi olarak geliştirilmiştir.

| Rol | İsim |
|---|---|
| 👨‍💻 Geliştirici | **Oğuz Gürkan ALTUNOK** |
| 👨‍💻 Geliştirici | **Ali Can ALTUN** |
| 👨‍💻 Geliştirici | **Özgür EVECEN** |
| 👨‍🏫 Danışman | **Elvin BACI** |

---

## ✨ Özellikler

### 🗺️ İnteraktif Harita & Rota Oluşturma
Google Places API ve Mapbox entegrasyonu ile kullanıcılar harita üzerinde durak noktaları seçerek, sürükle-bırak yöntemiyle özel seyahat ve yürüyüş rotaları oluşturabilir. Zorluk seviyesi, mesafe ve süre otomatik hesaplanır.

### 🌤️ Gerçek Zamanlı Hava Durumu
OpenWeatherMap API entegrasyonu sayesinde, rota detay sayfasında rotanın bulunduğu konumun anlık hava durumu bilgisi gösterilir.

### 🛡️ Yapay Zeka Destekli İçerik Moderasyonu
HuggingFace'in `toxic-bert` modeli kullanılarak kullanıcı yorumları otomatik olarak toksisite analizi yapılır ve küfür/hakaret içeren yorumlar filtrelenir.

### 👥 Grup Yönetimi & Etkinlikler
Kullanıcılar gruplar oluşturabilir, arkadaşlarını davet edebilir, grup etkinlikleri planlayabilir ve grup sohbetleri ile iletişim kurabilir.

### ⭐ Keşfet & Sosyal Özellikler
Kullanıcılar diğer kullanıcıları takip edebilir, rotaları favorilere ekleyebilir, yorum yapabilir, puanlayabilir ve aktivite akışından topluluk hareketlerini takip edebilir.

### 📊 Kapsamlı Admin Paneli
Kullanıcı, rota, grup ve yorum yönetimi; istatistikler ve moderasyon araçları ile tam kontrol.

### ✉️ E-posta Bildirimleri
Kayıt doğrulama, grup davetleri ve önemli güncellemeler için otomatik e-posta bildirimleri.

---

## 📸 Ekran Görüntüleri

### 🏠 Ana Sayfa
> Şehir slider'ı, öne çıkan rotalar, akıllı planlama özellikleri ve topluluk rotalarını keşfetme arayüzü.

<div align="center">
<img src="src/pictures/routecraft-landing.jpg" width="95%" alt="Ana Sayfa" />
</div>

<br/>

### 🔍 Keşfet Sayfası
> Kullanıcı arama, takip sistemi ve topluluk aktivite akışı ile sosyal keşif deneyimi.

<div align="center">
<img src="src/pictures/routecraft-discover.jpg" width="95%" alt="Keşfet Sayfası" />
</div>

<br/>

### 🗺️ Rota Oluşturma
> Harita üzerinde durak noktaları seçerek, zorluk seviyesi ve görünürlük ayarları ile rota oluşturma arayüzü.

<div align="center">
<img src="src/pictures/routecraft-route-create.png" width="95%" alt="Rota Oluşturma" />
</div>

<br/>

### 📍 Rota Detayları
> İnteraktif harita, durak listesi, hava durumu widget'ı, puanlama ve yorum sistemi ile zengin rota detay sayfası.

<div align="center">
<img src="src/pictures/routecraft-route-detail.jpg" width="49%" alt="Rota Detay — Edirne" />
<img src="src/pictures/routecraft-routes-list.jpg" width="49%" alt="Rota Detay — Bursa" />
</div>

<br/>

### 👥 Grup Yönetimi
> Grup etkinlikleri, üye listesi ve rota bağlantıları ile topluluk yönetim arayüzü.

<div align="center">
<img src="src/pictures/routecraft-groups.jpg" width="95%" alt="Grup Sayfası" />
</div>

<br/>

### 📊 Admin Paneli
> Kullanıcı, rota, yorum ve grup istatistikleri ile kapsamlı yönetim dashboard'u.

<div align="center">
<img src="src/pictures/routecraft-admin.png" width="95%" alt="Admin Paneli" />
</div>

<br/>

### 🗄️ Veritabanı Şeması
> Entity Framework Core ile oluşturulan ilişkisel veritabanı modeli.

<div align="center">
<img src="src/pictures/routecraft-home.jpg" width="95%" alt="Veritabanı ER Diyagramı" />
</div>

---

## 🏗️ Mimari

Proje, **Clean Architecture** prensiplerine uygun olarak 4 katmanlı bir yapıda geliştirilmiştir:

```
RouteCraft/
├── src/
│   ├── RouteCraft.API/              # Sunum Katmanı (Controllers, Middleware)
│   ├── RouteCraft.Application/      # İş Mantığı Katmanı (DTOs, Interfaces)
│   ├── RouteCraft.Domain/           # Alan Modeli Katmanı (Entities, Enums)
│   ├── RouteCraft.Infrastructure/   # Altyapı Katmanı (EF Core, Services)
│   └── routecraft-web/              # Frontend (Next.js + TypeScript)
```

---

## 🛠️ Teknoloji Yığını

### Backend
| Teknoloji | Kullanım |
|---|---|
| **C# / ASP.NET Core 8** | Web API |
| **Entity Framework Core** | ORM & Veritabanı İşlemleri |
| **SQL Server** | İlişkisel Veritabanı |
| **JWT** | Kimlik Doğrulama & Yetkilendirme |
| **Clean Architecture** | Mimari Desen |

### Frontend
| Teknoloji | Kullanım |
|---|---|
| **Next.js 15** | React Framework (App Router) |
| **TypeScript** | Tip Güvenli JavaScript |
| **Tailwind CSS** | UI Tasarım |
| **Mapbox GL JS** | Harita Görselleştirme |

### Harici API'ler
| API | Kullanım |
|---|---|
| **Mapbox** | Harita, Yönlendirme & Geocoding |
| **Google Places** | Konum Verisi & Arama |
| **OpenWeatherMap** | Hava Durumu Bilgisi |
| **HuggingFace** | Toksisite Analizi (`toxic-bert`) |

---

## ⚙️ Kurulum

### Gereksinimler
- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- [Node.js 18+](https://nodejs.org/)
- [SQL Server](https://www.microsoft.com/sql-server)

### Backend

```bash
# Repoyu klonlayın
git clone https://github.com/gurkanaltunok/RouteCraft.git
cd RouteCraft/src

# API anahtarlarını yapılandırın
# appsettings.Development.json dosyasında kendi API anahtarlarınızı girin

# Veritabanı migration'larını uygulayın
cd RouteCraft.API
dotnet ef database update

# API'yi başlatın
dotnet run
```

### Frontend

```bash
# Frontend dizinine gidin
cd src/routecraft-web

# Bağımlılıkları yükleyin
npm install

# Ortam değişkenlerini yapılandırın
# .env.local dosyasında API URL ve Mapbox token'ını girin

# Geliştirme sunucusunu başlatın
npm run dev
```

### Ortam Değişkenleri

Projeyi çalıştırmak için aşağıdaki API anahtarlarına ihtiyacınız vardır:

| Değişken | Açıklama |
|---|---|
| `Mapbox AccessToken` | Harita ve rotalama için |
| `Google Places ApiKey` | Konum arama için |
| `OpenWeatherMap ApiKey` | Hava durumu verisi için |
| `HuggingFace ApiToken` | İçerik moderasyonu için |
| `SMTP Credentials` | E-posta bildirimleri için |

---

## 📄 Lisans

Bu proje tescilli ve kapalı kaynaklıdır.

**Copyright © 2026 Oğuz Gürkan ALTUNOK, Ali Can ALTUN, Özgür EVECEN.**

Tüm hakları saklıdır. Yazarların açık izni olmadan bu projenin herhangi bir kısmını kopyalayamaz, çoğaltamaz, dağıtamaz, yayınlayamaz veya değiştiremezsiniz. Daha fazla bilgi için [LICENSE](LICENSE) dosyasına bakınız.

---

<br/>

<div align="center">

# 🌍 RouteCraft

### **Plan. Discover. Share.**

*A comprehensive web application that allows users to create, discover, and share custom travel routes on interactive maps with a global community.*

</div>

---

> [🇹🇷 Türkçe](#-routecraft) · **🇬🇧 English**

---

## 🎓 Project Information

This project was developed as a graduation project for the **Computer Engineering Department** at **Girne American University (GAU)**.

| Role | Name |
|---|---|
| 👨‍💻 Developer | **Oğuz Gürkan ALTUNOK** |
| 👨‍💻 Developer | **Ali Can ALTUN** |
| 👨‍💻 Developer | **Özgür EVECEN** |
| 👨‍🏫 Supervisor | **Elvin BACI** |

---

## ✨ Features

### 🗺️ Interactive Maps & Route Creation
Using Google Places API and Mapbox integration, users can create custom travel and hiking routes by selecting waypoints on the map with a drag-and-drop interface. Difficulty level, distance, and duration are calculated automatically.

### 🌤️ Real-Time Weather
With OpenWeatherMap API integration, live weather information for the route's location is displayed on the route detail page.

### 🛡️ AI-Powered Content Moderation
User comments are automatically analyzed for toxicity using HuggingFace's `toxic-bert` model, filtering out profanity and abusive content.

### 👥 Group Management & Events
Users can create groups, invite friends, plan group events linked to specific routes, and communicate via group chats.

### ⭐ Discover & Social Features
Users can follow other users, add routes to favorites, comment, rate, and track community activity through the activity feed.

### 📊 Comprehensive Admin Panel
Full control with user, route, group, and comment management, along with platform-wide statistics and moderation tools.

### ✉️ Email Notifications
Automated email notifications for registration verification, group invitations, and important updates.

---

## 📸 Screenshots

### 🏠 Home Page
> City slider, featured routes, smart planning features, and community route discovery interface.

<div align="center">
<img src="src/pictures/routecraft-landing.jpg" width="95%" alt="Home Page" />
</div>

<br/>

### 🔍 Discover Page
> User search, follow system, and community activity feed for a social discovery experience.

<div align="center">
<img src="src/pictures/routecraft-discover.jpg" width="95%" alt="Discover Page" />
</div>

<br/>

### 🗺️ Route Creation
> Create routes by selecting waypoints on the map with difficulty level and visibility settings.

<div align="center">
<img src="src/pictures/routecraft-route-create.png" width="95%" alt="Route Creation" />
</div>

<br/>

### 📍 Route Details
> Rich route detail page with interactive map, stop list, weather widget, rating and comment system.

<div align="center">
<img src="src/pictures/routecraft-route-detail.jpg" width="49%" alt="Route Detail — Edirne" />
<img src="src/pictures/routecraft-routes-list.jpg" width="49%" alt="Route Detail — Bursa" />
</div>

<br/>

### 👥 Group Management
> Group events, member list, and route connections for community management.

<div align="center">
<img src="src/pictures/routecraft-groups.jpg" width="95%" alt="Group Page" />
</div>

<br/>

### 📊 Admin Dashboard
> Comprehensive management dashboard with user, route, comment, and group statistics.

<div align="center">
<img src="src/pictures/routecraft-admin.png" width="95%" alt="Admin Dashboard" />
</div>

<br/>

### 🗄️ Database Schema
> Relational database model created with Entity Framework Core.

<div align="center">
<img src="src/pictures/routecraft-home.jpg" width="95%" alt="Database ER Diagram" />
</div>

---

## 🏗️ Architecture

The project is built following **Clean Architecture** principles with a 4-layer structure:

```
RouteCraft/
├── src/
│   ├── RouteCraft.API/              # Presentation Layer (Controllers, Middleware)
│   ├── RouteCraft.Application/      # Business Logic Layer (DTOs, Interfaces)
│   ├── RouteCraft.Domain/           # Domain Model Layer (Entities, Enums)
│   ├── RouteCraft.Infrastructure/   # Infrastructure Layer (EF Core, Services)
│   └── routecraft-web/              # Frontend (Next.js + TypeScript)
```

---

## 🛠️ Tech Stack

### Backend
| Technology | Usage |
|---|---|
| **C# / ASP.NET Core 8** | Web API |
| **Entity Framework Core** | ORM & Database Operations |
| **SQL Server** | Relational Database |
| **JWT** | Authentication & Authorization |
| **Clean Architecture** | Architectural Pattern |

### Frontend
| Technology | Usage |
|---|---|
| **Next.js 15** | React Framework (App Router) |
| **TypeScript** | Type-Safe JavaScript |
| **Tailwind CSS** | UI Styling |
| **Mapbox GL JS** | Map Visualization |

### External APIs
| API | Usage |
|---|---|
| **Mapbox** | Maps, Routing & Geocoding |
| **Google Places** | Location Data & Search |
| **OpenWeatherMap** | Weather Information |
| **HuggingFace** | Toxicity Analysis (`toxic-bert`) |

---

## ⚙️ Installation

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- [Node.js 18+](https://nodejs.org/)
- [SQL Server](https://www.microsoft.com/sql-server)

### Backend

```bash
# Clone the repository
git clone https://github.com/gurkanaltunok/RouteCraft.git
cd RouteCraft/src

# Configure API keys
# Enter your own API keys in appsettings.Development.json

# Apply database migrations
cd RouteCraft.API
dotnet ef database update

# Start the API
dotnet run
```

### Frontend

```bash
# Navigate to the frontend directory
cd src/routecraft-web

# Install dependencies
npm install

# Configure environment variables
# Enter API URL and Mapbox token in .env.local

# Start the development server
npm run dev
```

### Environment Variables

The following API keys are required to run the project:

| Variable | Description |
|---|---|
| `Mapbox AccessToken` | For maps and routing |
| `Google Places ApiKey` | For location search |
| `OpenWeatherMap ApiKey` | For weather data |
| `HuggingFace ApiToken` | For content moderation |
| `SMTP Credentials` | For email notifications |

---

## 📄 License

This project is proprietary and closed-source.

**Copyright © 2026 Oğuz Gürkan ALTUNOK, Ali Can ALTUN, Özgür EVECEN.**

All Rights Reserved. You may not copy, reproduce, distribute, publish, display, perform, modify, create derivative works, transmit, or in any way exploit any part of this project without explicit permission from the authors. See the [LICENSE](LICENSE) file for more information.

---

<div align="center">

**Girne American University · Computer Engineering Department · 2026**

</div>
