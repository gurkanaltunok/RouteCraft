# Ali'nin Yapması Gerekenler

**Tarih:** 8 Aralık 2025  
**Durum:** Aktif Geliştirme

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

#### 1. Projeyi Çalıştırma ve Test Etme
- [ ] Backend'i çalıştır (`dotnet run` - RouteCraft.API)
- [ ] Frontend'i çalıştır (`npm run dev` - routecraft-web)
- [ ] Tüm özellikleri test et:
  - [ ] Login/Register işlemleri
  - [ ] Rota oluşturma
  - [ ] Rota görüntüleme
  - [ ] Harita özellikleri
  - [ ] Filtreleme
  - [ ] Arama özelliği

#### 2. Map Service Entegrasyonunu Test Etme
- [ ] Mapbox token'ının yapılandırıldığını kontrol et
- [ ] Rota oluştururken Mapbox API'nin çalıştığını test et
- [ ] Fallback mekanizmasını test et (Mapbox API kapalıyken)
- [ ] Mesafe ve yükseklik hesaplamalarının doğru olduğunu kontrol et

#### 3. Bug Fix ve İyileştirmeler
- [ ] Mevcut bug'ları tespit et ve düzelt
- [ ] Console error'larını kontrol et ve düzelt
- [ ] UI/UX iyileştirmeleri yap
- [ ] Performance optimizasyonları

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

