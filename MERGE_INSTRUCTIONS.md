# Merge İşlemi Talimatları

## 🎯 feature/ali → main Merge İşlemi

### Yöntem 1: Pull Request (Önerilen) ⭐

Bu yöntem code review için en iyisidir:

1. **GitHub'da Pull Request Oluştur:**
   ```
   - GitHub repository'ye git: https://github.com/gurkanaltunok/RouteCraft
   - "Pull requests" sekmesine tıkla
   - "New pull request" butonuna tıkla
   - Base: main ← Compare: feature/ali
   - PR başlığı ve açıklama yaz
   - "Create pull request" tıkla
   - Review için bekle veya kendin merge et
   ```

2. **PR Merge Et:**
   - PR sayfasında "Merge pull request" butonuna tıkla
   - "Confirm merge" tıkla
   - Local'de main branch'i güncelle (aşağıdaki adımlar)

### Yöntem 2: Local Merge (Doğrudan)

Eğer doğrudan merge etmek istersen:

```bash
# 1. Önce main branch'ine geç
git checkout main

# 2. Main branch'i güncelle (remote'dan son değişiklikleri al)
git pull origin main

# 3. feature/ali branch'ini main'e merge et
git merge feature/ali

# 4. Eğer conflict varsa çöz, sonra:
git add .
git commit -m "Merge feature/ali into main"

# 5. Main branch'i remote'a push et
git push origin main

# 6. Tekrar feature/ali branch'ine dön (isteğe bağlı)
git checkout feature/ali
```

### Yöntem 3: Rebase (Daha Temiz Geçmiş)

Eğer daha temiz bir commit geçmişi istersen:

```bash
# 1. Main branch'ine geç
git checkout main

# 2. Main'i güncelle
git pull origin main

# 3. feature/ali'yi rebase et
git checkout feature/ali
git rebase main

# 4. Eğer conflict varsa çöz, sonra:
git add .
git rebase --continue

# 5. Main'e geç ve merge et
git checkout main
git merge feature/ali

# 6. Push et
git push origin main
```

---

## ⚠️ Önemli Notlar

1. **Merge Öncesi:**
   - Tüm değişikliklerin commit edildiğinden emin ol
   - Test ettiğinden emin ol
   - Main branch'in güncel olduğundan emin ol

2. **Conflict Çözümü:**
   - Eğer merge sırasında conflict olursa:
     ```bash
     # Conflict'leri görmek için:
     git status
     
     # Dosyaları düzenle, sonra:
     git add <dosya-adi>
     git commit -m "Resolve merge conflicts"
     ```

3. **Merge Sonrası:**
   - Main branch'de test et
   - Remote'a push et
   - İsteğe bağlı: feature/ali branch'ini silebilirsin

---

## 📋 Hızlı Komutlar

### Pull Request Oluştur (Önerilen):
```bash
# Sadece push yap, GitHub'da PR oluştur
git push origin feature/ali
# Sonra GitHub'da PR oluştur
```

### Doğrudan Merge:
```bash
git checkout main && \
git pull origin main && \
git merge feature/ali && \
git push origin main
```

---

## 🔍 Mevcut Durum

- **Current Branch:** feature/ali
- **Target Branch:** main
- **Last Commit:** 64332ad - "feat: Backend ve frontend entegrasyonu tamamlandı"
- **Status:** ✅ Tüm değişiklikler commit edildi ve push edildi

---

## 💡 Öneri

**Pull Request yöntemini kullanmanı öneririm** çünkü:
- Code review yapılabilir
- Değişiklikler gözden geçirilebilir
- Geçmiş daha temiz kalır
- Takım çalışması için daha uygun


