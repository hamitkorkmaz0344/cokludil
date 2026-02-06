# Git Push Komutları

## 1. Dosyaları Staging Area'ya Ekle
```bash
git add .
```

## 2. İlk Commit'i Yap
```bash
git commit -m "İlk commit: Çoklu Dil Çeviri uygulaması eklendi"
```

## 3. GitHub'da Yeni Repository Oluştur
- GitHub'a gidin: https://github.com
- "New repository" butonuna tıklayın
- Repository adını girin (örn: `CokluDilCeviri`)
- Public veya Private seçin
- "Create repository" butonuna tıklayın

## 4. Remote Repository'yi Ekleyin
```bash
git remote add origin https://github.com/KULLANICI_ADINIZ/CokluDilCeviri.git
```
**Not:** `KULLANICI_ADINIZ` yerine kendi GitHub kullanıcı adınızı yazın.

## 5. Ana Branch'i Main Olarak Ayarlayın (Gerekirse)
```bash
git branch -M main
```

## 6. İlk Push'u Yapın
```bash
git push -u origin main
```

---

## Sonraki Değişiklikler İçin

Değişiklik yaptıktan sonra:

```bash
git add .
git commit -m "Değişiklik açıklaması"
git push
```

---

## SSH Kullanıyorsanız

Remote eklerken SSH URL'i kullanın:
```bash
git remote add origin git@github.com:KULLANICI_ADINIZ/CokluDilCeviri.git
```
