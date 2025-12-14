# Ali Can Altun - Görev Listesi

**Tarih:** 8 Aralık 2025  
**Durum:** Aktif Geliştirme  
**Rol:** Full-Stack Developer: UI/UX & Social Interaction Module

---

## 📋 Proje Rolü ve Sorumluluklar

**Kaynak:** [Project Role Assignment](./Project%20Role%20Assignment2.pdf)

Ali Can Altun projede şu sorumluluklara sahiptir:

### Frontend (UI/UX):
- Next.js (React) uygulamasının genel layout, styling (Tailwind CSS) ve responsive design geliştirme
- Mapbox GL JS harita arayüzü kodlama (rotaları gösterme, pin yerleştirme)

### Full-Stack Feature (Social Interaction Module):
- **Backend:** .NET 8 API endpoints (Controllers) ve business logic (Application layer services/handlers) yazma:
  - Plan Ratings (TravelPlanRatings)
  - Plan Comments (TravelPlanComments)
  - Favorites (UserFavoriteTrips)
- **Frontend:** Bu backend servislerini kullanan React component'leri oluşturma:
  - Star rating component
  - Comment box component
  - Favorite button component

---

## ⚠️ ÖNEMLİ KURALLAR

### 1. .NET Versiyonu
- **PROJE .NET 8.0 İLE ÇALIŞMAKTADIR**
- **ASLA .NET 9.0 veya başka bir versiyona yükseltme yapma!**
- Tüm `.csproj` dosyalarında `TargetFramework` değeri `net8.0` olmalı
- Bu proje standardıdır ve değiştirilemez

### 2. Git Workflow
- Yeni özellikler için **yeni branch** oluştur: `feature/ali-<özellik-adi>`
- Commit mesajlarını açıklayıcı yaz
- Pull request oluşturmadan önce main branch'i güncelle
- Merge conflict'leri dikkatli çöz

### 3. Code Standards
- Clean Architecture prensiplerine uy
- Backend: C# coding conventions
- Frontend: TypeScript + React best practices
- Her yeni özellik için test yaz (mümkünse)

---

## 📋 Güncel Görevler

### 🔴 Yüksek Öncelik (Hemen Yapılmalı)

> **Not:** Bu görevler Project Role Assignment'a göre Ali Can Altun'un sorumluluklarıdır.

---

#### 1. Projeyi Çalıştırma ve Test Etme
- [ ] Backend'i çalıştır (`dotnet run` - RouteCraft.API)
- [ ] Frontend'i çalıştır (`npm run dev` - routecraft-web)
- [ ] Tüm mevcut özellikleri test et:
  - [ ] Login/Register işlemleri
  - [ ] Rota oluşturma
  - [ ] Rota görüntüleme
  - [ ] Harita özellikleri
  - [ ] Filtreleme
  - [ ] Arama özelliği

---

#### 2. Frontend UI/UX Geliştirmeleri (Ali Can'ın Sorumluluğu)

##### 2.1. Genel Layout ve Styling
- [ ] Next.js (React) uygulamasının genel layout'unu iyileştir
- [ ] Tailwind CSS ile responsive design iyileştirmeleri yap
- [ ] Mobile-first yaklaşım ile responsive tasarım
- [ ] Tüm sayfalarda tutarlı UI/UX sağla
- [ ] Loading states ve error states ekle
- [ ] Toast notifications sistemi ekle

##### 2.2. Mapbox GL JS Harita Arayüzü
- [ ] Harita component'ini optimize et
- [ ] Rota görselleştirmesini iyileştir
- [ ] Marker'ların görünümünü iyileştir
- [ ] Pin yerleştirme özelliklerini geliştir
- [ ] Harita kontrollerini iyileştir
- [ ] Performance optimizasyonları yap

---

#### 3. Social Interaction Module - Backend (Ali Can'ın Sorumluluğu)

##### 3.1. TravelPlanRatings API (Plan Ratings)
**Dosya Yapısı:**
```
src/RouteCraft.API/Controllers/RatingsController.cs
src/RouteCraft.Application/DTOs/RatingDto.cs
src/RouteCraft.Application/Features/Ratings/Commands/
src/RouteCraft.Application/Features/Ratings/Queries/
```

**Yapılacaklar:**
- [ ] **DTOs Oluştur:**
  - [ ] `TravelPlanRatingDto` (RatingID, Stars, Timestamp, UserID, UserName, TravelPlanID)
  - [ ] `CreateTravelPlanRatingDto` (TravelPlanID, Stars)
  - [ ] `UpdateTravelPlanRatingDto` (RatingID, Stars)

- [ ] **Application Layer - Commands:**
  - [ ] `CreateTravelPlanRatingCommand` + Handler
    - Kullanıcı bir rotaya puan verir (1-5 yıldız)
    - Bir kullanıcı bir rotaya sadece bir kez puan verebilir (unique constraint)
    - Puan verildikten sonra TravelPlan'in AverageRating ve TotalRatings güncellenmeli
  - [ ] `UpdateTravelPlanRatingCommand` + Handler
    - Kullanıcı kendi puanını güncelleyebilir
    - TravelPlan'in AverageRating'i yeniden hesaplanmalı
  - [ ] `DeleteTravelPlanRatingCommand` + Handler
    - Kullanıcı kendi puanını silebilir (soft delete)
    - TravelPlan'in AverageRating'i yeniden hesaplanmalı

- [ ] **Application Layer - Queries:**
  - [ ] `GetTravelPlanRatingsQuery` + Handler
    - Bir rotanın tüm puanlarını getirir
  - [ ] `GetUserRatingForTravelPlanQuery` + Handler
    - Kullanıcının belirli bir rota için verdiği puanı getirir

- [ ] **API Controller:**
  - [ ] `RatingsController` oluştur
    - [ ] `GET /api/ratings/travel-plan/{travelPlanId}` - Rota puanlarını getir
    - [ ] `GET /api/ratings/travel-plan/{travelPlanId}/user` - Kullanıcının puanını getir
    - [ ] `POST /api/ratings/travel-plan` - Yeni puan ver (Authorize gerekli)
    - [ ] `PUT /api/ratings/{ratingId}` - Puanı güncelle (Authorize, sadece kendi puanı)
    - [ ] `DELETE /api/ratings/{ratingId}` - Puanı sil (Authorize, sadece kendi puanı)

**Önemli Notlar:**
- JWT token'dan UserID alınmalı: `User.FindFirstValue(ClaimTypes.NameIdentifier)`
- AverageRating hesaplaması: Tüm puanların ortalaması
- Unique constraint: (UserID, TravelPlanID) - Bir kullanıcı bir rotaya sadece bir kez puan verebilir

##### 3.2. TravelPlanComments API (Plan Comments)
**Durum:** CommentsController mevcut ama Ali Can'ın sorumluluğunda

**Yapılacaklar:**
- [ ] Mevcut `CommentsController`'ı gözden geçir
- [ ] JWT token'dan UserID almayı düzelt (şu an placeholder var)
- [ ] `User.Identity?.Name` yerine `User.FindFirstValue(ClaimTypes.NameIdentifier)` kullan
- [ ] Endpoint'leri test et:
  - [ ] `GET /api/comments/travel-plan/{travelPlanId}` - Rota yorumlarını getir
  - [ ] `POST /api/comments/travel-plan` - Yeni yorum ekle (Authorize gerekli)
- [ ] Toxicity service entegrasyonunun çalıştığını doğrula
- [ ] Comment status (Pending, Approved, Rejected) yönetimini kontrol et

##### 3.3. UserFavoriteTrips API (Favorites)
**Dosya Yapısı:**
```
src/RouteCraft.API/Controllers/FavoritesController.cs
src/RouteCraft.Application/DTOs/FavoriteDto.cs
src/RouteCraft.Application/Features/Favorites/Commands/
src/RouteCraft.Application/Features/Favorites/Queries/
```

**Yapılacaklar:**
- [ ] **DTOs Oluştur:**
  - [ ] `UserFavoriteTripDto` (UserID, TravelPlanID, FavoritedAt, TravelPlanTitle)
  - [ ] `CreateFavoriteDto` (TravelPlanID)

- [ ] **Application Layer - Commands:**
  - [ ] `AddFavoriteCommand` + Handler
    - Kullanıcı bir rotayı favorilere ekler
    - Unique constraint: (UserID, TravelPlanID) - Aynı rota tekrar eklenemez
  - [ ] `RemoveFavoriteCommand` + Handler
    - Kullanıcı bir rotayı favorilerden çıkarır

- [ ] **Application Layer - Queries:**
  - [ ] `GetUserFavoritesQuery` + Handler
    - Kullanıcının tüm favori rotalarını getirir
  - [ ] `IsFavoriteQuery` + Handler
    - Belirli bir rotanın kullanıcının favorilerinde olup olmadığını kontrol eder

- [ ] **API Controller:**
  - [ ] `FavoritesController` oluştur
    - [ ] `GET /api/favorites` - Kullanıcının favorilerini getir (Authorize gerekli)
    - [ ] `GET /api/favorites/{travelPlanId}/check` - Favori mi kontrol et (Authorize gerekli)
    - [ ] `POST /api/favorites` - Favorilere ekle (Authorize gerekli)
    - [ ] `DELETE /api/favorites/{travelPlanId}` - Favorilerden çıkar (Authorize gerekli)

**Önemli Notlar:**
- JWT token'dan UserID alınmalı
- Composite key: (UserID, TravelPlanID)
- Soft delete yok, direkt silme yapılır

---

#### 4. Social Interaction Module - Frontend (Ali Can'ın Sorumluluğu)

##### 4.1. Star Rating Component
**Dosya:** `src/routecraft-web/app/components/StarRating.tsx`

**Yapılacaklar:**
- [ ] Star rating component'i oluştur
- [ ] Özellikler:
  - [ ] 5 yıldız gösterimi
  - [ ] Tıklanabilir yıldızlar (1-5 arası seçim)
  - [ ] Hover efekti
  - [ ] Ortalama puan gösterimi (örn: 4.5/5)
  - [ ] Toplam puan sayısı gösterimi (örn: "42 değerlendirme")
  - [ ] Kullanıcının verdiği puanı göster (eğer varsa)
  - [ ] Puan verme/güncelleme fonksiyonları
- [ ] API entegrasyonu:
  - [ ] `GET /api/ratings/travel-plan/{id}` - Puanları getir
  - [ ] `POST /api/ratings/travel-plan` - Puan ver
  - [ ] `PUT /api/ratings/{id}` - Puanı güncelle
  - [ ] `DELETE /api/ratings/{id}` - Puanı sil
- [ ] Loading ve error states
- [ ] Toast notifications

##### 4.2. Comment Box Component
**Dosya:** `src/routecraft-web/app/components/CommentBox.tsx`

**Yapılacaklar:**
- [ ] Comment box component'i oluştur
- [ ] Özellikler:
  - [ ] Yorum yazma textarea
  - [ ] Yorum gönderme butonu
  - [ ] Yorum listesi gösterimi
  - [ ] Her yorum için:
    - [ ] Yazar adı
    - [ ] Yorum metni
    - [ ] Tarih/saat
    - [ ] Kullanıcı kendi yorumunu silebilir (eğer backend'de varsa)
  - [ ] Pagination (çok sayıda yorum için)
  - [ ] Loading states
- [ ] API entegrasyonu:
  - [ ] `GET /api/comments/travel-plan/{id}` - Yorumları getir
  - [ ] `POST /api/comments/travel-plan` - Yorum ekle
- [ ] Toxicity kontrolü sonucu gösterimi (eğer reddedildiyse)
- [ ] Toast notifications

##### 4.3. Favorite Button Component
**Dosya:** `src/routecraft-web/app/components/FavoriteButton.tsx`

**Yapılacaklar:**
- [ ] Favorite button component'i oluştur
- [ ] Özellikler:
  - [ ] Kalp ikonu (dolu/boş)
  - [ ] Tıklanabilir
  - [ ] Animasyon (favoriye eklenince)
  - [ ] Favori sayısı gösterimi (opsiyonel)
  - [ ] Loading state
- [ ] API entegrasyonu:
  - [ ] `GET /api/favorites/{travelPlanId}/check` - Favori mi kontrol et
  - [ ] `POST /api/favorites` - Favorilere ekle
  - [ ] `DELETE /api/favorites/{travelPlanId}` - Favorilerden çıkar
- [ ] Toast notifications

##### 4.4. Component Entegrasyonu
- [ ] `RoutePopup.tsx` component'ine ekle:
  - [ ] Star rating component
  - [ ] Favorite button
  - [ ] Comment box (veya link)
- [ ] Rota detay sayfası oluştur (eğer yoksa):
  - [ ] `app/travel-plans/[id]/page.tsx`
  - [ ] Tüm social interaction component'lerini göster
- [ ] Map component'te popup'a entegre et

---

#### 5. Test ve Doğrulama
- [ ] Backend API'leri test et (Swagger veya Postman)
- [ ] Frontend component'leri test et
- [ ] End-to-end test yap:
  - [ ] Puan verme akışı
  - [ ] Yorum ekleme akışı
  - [ ] Favori ekleme/çıkarma akışı
- [ ] Authentication kontrolü yap (JWT token)
- [ ] Error handling test et
- [ ] Responsive design test et (mobile, tablet, desktop)

---

### 🟡 Orta Öncelik (Bu Hafta)

#### 4. Yeni Özellikler Geliştirme

##### 4.1. Rota Yönetimi İyileştirmeleri
- [ ] Rota favorilere ekleme özelliği
- [ ] Rota paylaşma özelliği (link oluşturma)
- [ ] Rota kopyalama özelliği
- [ ] Rota yorumları (eğer backend'de varsa)

##### 4.2. Harita Özellikleri
- [ ] Elevation profile gösterimi (yükseklik grafiği)
- [ ] 3D terrain görünümü
- [ ] Alternatif rotalar gösterimi
- [ ] Rota optimizasyonu (noktaları otomatik sıralama)
- [ ] Clustering (çok sayıda marker için)

##### 4.3. Kullanıcı Deneyimi
- [ ] Loading states iyileştirme
- [ ] Error handling iyileştirme
- [ ] Toast notifications ekleme
- [ ] Responsive design iyileştirmeleri
- [ ] Mobile optimizasyonları

#### 5. Backend İyileştirmeleri
- [ ] API response caching ekleme
- [ ] Rate limiting ekleme
- [ ] Input validation iyileştirme
- [ ] Error handling standardizasyonu
- [ ] Logging iyileştirmeleri

---

### 🟢 Düşük Öncelik (Gelecek)

#### 6. Gelişmiş Özellikler
- [ ] Offline mode desteği
- [ ] PWA (Progressive Web App) özellikleri
- [ ] Push notifications
- [ ] Social media entegrasyonu
- [ ] Export/Import özellikleri (GPX, KML)

#### 7. Test ve Dokümantasyon
- [ ] Unit testler yazma
- [ ] Integration testler yazma
- [ ] API dokümantasyonu güncelleme
- [ ] Code comments ekleme
- [ ] README güncelleme

---

## 🛠️ Teknik Görevler

### Backend (C# / .NET 8.0)

#### Yapılacaklar:
1. **TravelPlanService İyileştirmeleri**
   - [ ] Pagination ekleme
   - [ ] Sorting ekleme
   - [ ] Advanced filtering
   - [ ] Search functionality

2. **Yeni Controller'lar**
   - [ ] UserProfileController (kullanıcı profili)
   - [ ] FavoriteController (favori rotalar)
   - [ ] CommentController (rota yorumları - eğer yoksa)

3. **Service Layer**
   - [ ] Caching mekanizması
   - [ ] Background jobs (ör: rota istatistikleri)
   - [ ] Email service (bildirimler için)

#### Dikkat Edilmesi Gerekenler:
- Clean Architecture prensiplerine uy
- Dependency Injection kullan
- Async/await pattern'lerini doğru kullan
- Exception handling ekle
- Logging ekle

### Frontend (TypeScript / React / Next.js)

#### Yapılacaklar:
1. **Component İyileştirmeleri**
   - [ ] Map component'i optimize et
   - [ ] Loading states ekle
   - [ ] Error boundaries ekle
   - [ ] Skeleton loaders ekle

2. **State Management**
   - [ ] Context API optimizasyonu
   - [ ] Zustand veya Redux ekleme (gerekirse)
   - [ ] React Query ekleme (API caching için)

3. **UI/UX**
   - [ ] Dark mode ekleme
   - [ ] Animasyonlar ekleme
   - [ ] Accessibility iyileştirmeleri
   - [ ] Internationalization (i18n) ekleme

#### Dikkat Edilmesi Gerekenler:
- TypeScript type safety
- Component reusability
- Performance optimization
- SEO optimization
- Mobile-first design

---

## 📝 Günlük Rutin

### Her Gün Yapılacaklar:
1. ✅ Main branch'i pull et: `git pull origin main`
2. ✅ Projeyi çalıştır ve test et
3. ✅ Yeni değişiklikleri commit et
4. ✅ Push et: `git push origin feature/ali-<özellik>`
5. ✅ Pull request oluştur (hazırsa)

### Haftalık Yapılacaklar:
1. ✅ Code review yap
2. ✅ Bug'ları düzelt
3. ✅ Dokümantasyonu güncelle
4. ✅ Takım ile sync ol

---

## 🐛 Bilinen Sorunlar (Çözülmesi Gereken)

### Backend:
- [ ] Mapbox API rate limiting kontrolü yapılmalı
- [ ] Error messages daha açıklayıcı olmalı
- [ ] Validation mesajları iyileştirilmeli

### Frontend:
- [ ] Map component performansı optimize edilmeli
- [ ] Loading states daha iyi olmalı
- [ ] Error handling iyileştirilmeli

---

## 📚 Öğrenilmesi Gerekenler

### Backend:
- [ ] Mapbox API dokümantasyonu
- [ ] .NET 8.0 best practices
- [ ] Entity Framework Core advanced features
- [ ] Clean Architecture patterns

### Frontend:
- [ ] Mapbox GL JS advanced features
- [ ] React performance optimization
- [ ] Next.js 14 App Router
- [ ] TypeScript advanced types

---

## 🎯 Sprint Hedefleri

### Bu Hafta:
1. ✅ Projeyi çalıştır ve test et
2. ✅ Map Service entegrasyonunu doğrula
3. ✅ Bug'ları tespit et ve düzelt
4. ✅ En az 2 yeni özellik ekle

### Bu Ay:
1. ✅ Tüm yüksek öncelikli görevleri tamamla
2. ✅ Orta öncelikli görevlerin %50'sini tamamla
3. ✅ Code review ve refactoring yap
4. ✅ Test coverage'ı artır

---

## 🔗 Yararlı Linkler

### Dokümantasyon:
- [Development Report](./DEVELOPMENT_REPORT.md)
- [Project Changes Log](./PROJECT_CHANGES_LOG.md)
- [Map and Login Changes](./MAP_AND_LOGIN_CHANGES.md)
- [Mapbox Geliştirme Önerileri](./MAPBOX_GELISTIRME_ONERILERI.md)

### API Dokümantasyonu:
- Backend Swagger: `http://localhost:5007/swagger`
- Mapbox API: https://docs.mapbox.com/
- Next.js Docs: https://nextjs.org/docs

### Proje Yapısı:
```
RouteCraft/
├── src/
│   ├── RouteCraft.API/          # Backend API
│   ├── RouteCraft.Application/   # Application Layer
│   ├── RouteCraft.Domain/        # Domain Layer
│   ├── RouteCraft.Infrastructure/# Infrastructure Layer
│   └── routecraft-web/           # Frontend (Next.js)
```

---

## 💡 İpuçları

1. **Git Kullanımı:**
   ```bash
   # Yeni branch oluştur
   git checkout -b feature/ali-<özellik-adi>
   
   # Değişiklikleri commit et
   git add .
   git commit -m "feat: <açıklama>"
   
   # Push et
   git push origin feature/ali-<özellik-adi>
   ```

2. **Backend Çalıştırma:**
   ```bash
   cd src/RouteCraft.API
   dotnet run
   ```

3. **Frontend Çalıştırma:**
   ```bash
   cd src/routecraft-web
   npm run dev
   ```

4. **Environment Variables:**
   - Backend: `appsettings.json` veya `appsettings.Development.json`
   - Frontend: `.env.local`

---

## 📞 İletişim

Soruların veya yardıma ihtiyacın olursa:
- Takım ile iletişime geç
- GitHub Issues kullan
- Code review iste

---

**Son Güncelleme:** 8 Aralık 2025  
**Hazırlayan:** Development Team  
**Durum:** ✅ Aktif

