# Mapbox Harita Geliştirme Önerileri

## 🎯 Mevcut Durum
- Basit rota çizimi (başlangıç-bitiş)
- Mesafe ve süre gösterimi
- Marker'lar (yeşil: başlangıç, kırmızı: bitiş)

## 🚀 Önerilen Geliştirmeler

### 1. **Kaydedilmiş Rotaları Haritada Gösterme**
- Veritabanındaki tüm rotaları haritada marker olarak göster
- Rota çizgilerini haritada görüntüle
- Popup ile rota detaylarını göster (başlık, zorluk, mesafe, puan)

### 2. **Rota Oluşturma ve Kaydetme**
- Haritada çizilen rotayı veritabanına kaydet
- Rota formu (başlık, açıklama, tip, zorluk seviyesi)
- Çoklu nokta ekleme (waypoint'ler)
- Rota düzenleme özelliği

### 3. **Gelişmiş Rota Özellikleri**
- **Çoklu nokta ekleme**: Ara noktalar (waypoint'ler) ekleme
- **Rota türleri**: 
  - Yürüyüş (walking)
  - Bisiklet (cycling)
  - Araba (driving)
  - Trekking (hiking)
- **Alternatif rotalar**: Mapbox Directions API'den alternatif rotaları göster
- **Rota optimizasyonu**: Noktaları otomatik sıralama

### 4. **Harita Kontrolleri ve Navigasyon**
- **Geolocation**: Kullanıcının konumunu göster
- **Arama kutusu**: Adres/yer arama (Geocoding API)
- **Zoom kontrolleri**: Yakınlaştır/uzaklaştır butonları
- **Harita stilleri**: Farklı harita temaları (satellite, dark, outdoor)
- **Tam ekran modu**: Fullscreen toggle

### 5. **Etkileşimli Özellikler**
- **Marker popup'ları**: Marker'a tıklayınca detay göster
- **Rota seçimi**: Haritadan rota seçip detaylarını görüntüle
- **Filtreleme**: Rota tipine, zorluk seviyesine göre filtrele
- **Arama**: Rota adına göre arama

### 6. **Görsel İyileştirmeler**
- **Renk kodlaması**: Zorluk seviyesine göre farklı renkler
- **Animasyonlar**: Rota çizim animasyonu
- **Elevation profile**: Yükseklik grafiği gösterimi
- **3D görünüm**: 3D terrain görünümü

### 7. **Sosyal Özellikler**
- **Favori rotalar**: Favorilere eklenen rotaları işaretle
- **Yakın rotalar**: Kullanıcının konumuna yakın rotaları göster
- **Popüler rotalar**: En çok beğenilen rotaları vurgula
- **Rota paylaşımı**: Rota linkini paylaş

### 8. **Performans Optimizasyonları**
- **Clustering**: Çok sayıda marker için clustering
- **Lazy loading**: Rotaları sayfalama ile yükle
- **Caching**: Harita tile'larını cache'le
- **Debouncing**: Arama ve filtreleme için debounce

## 📋 Uygulama Öncelikleri

### Yüksek Öncelik (Hemen Yapılabilir)
1. ✅ Kaydedilmiş rotaları haritada gösterme
2. ✅ Rota oluşturma ve kaydetme formu
3. ✅ Marker popup'ları ile rota detayları
4. ✅ Arama kutusu (adres/yer arama)
5. ✅ Geolocation (kullanıcı konumu)

### Orta Öncelik
6. Çoklu nokta ekleme (waypoint'ler)
7. Farklı rota türleri seçimi
8. Harita stil değiştirme
9. Filtreleme özellikleri
10. Rota düzenleme

### Düşük Öncelik (Gelecek)
11. 3D görünüm
12. Elevation profile
13. Alternatif rotalar
14. Rota optimizasyonu
15. Clustering

## 🛠️ Teknik Detaylar

### Mapbox API'leri Kullanılacak
- **Directions API**: Rota hesaplama
- **Geocoding API**: Adres/yer arama
- **Isochrone API**: Erişilebilirlik analizi
- **Matrix API**: Çoklu nokta arası mesafe

### Gerekli Paketler
```bash
npm install @mapbox/mapbox-gl-geocoder  # Arama kutusu için
npm install mapbox-gl-directions        # Rota yönlendirme için
```

### Örnek Kod Yapısı
```typescript
// components/Map.tsx
- TravelPlan[] state'i ekle
- useEffect ile API'den rotaları çek
- Her rota için Marker ve Source/Layer ekle
- Popup component'i oluştur
- Rota oluşturma modal'ı ekle
```

## 📝 Notlar
- Mapbox ücretsiz planında aylık 50,000 istek limiti var
- Production'da rate limiting eklenmeli
- Token güvenliği için environment variable kullanılmalı
- Mobile responsive tasarım önemli


