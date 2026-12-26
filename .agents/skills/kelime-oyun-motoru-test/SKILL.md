---
name: kelime-oyun-motoru-test
description: Wordle tarzı 5 harfli Türkçe kelime eşleştirme algoritması, tekrar eden harf kuralları ve xUnit test senaryolarını tanımlar.
---

# Kelime Oyun Motoru ve Test Rehberi

Bu skill, **KelimeAvcisi** oyun çekirdeğinin doğruluğunu ve xUnit ile test edilebilirliğini garanti altına alır.

## 1. İki Aşamalı Harf Değerlendirme Algoritması

Tekrar eden harflerde yanlış renk verilmesini önlemek için değerlendirme **iki geçişte (two-pass)** yapılmalıdır:

1. **Birinci Geçiş (Tam Eşleşme - `Correct` / Yeşil)**:
   - `guess[i] == target[i]` olan tüm indeksler `Correct` olarak işaretlenir ve hedef kelimedeki ilgili harf tüketilir (kalan harf sayacından düşülür).
2. **İkinci Geçiş (Yanlış Yer - `Present` / Sarı ve Yok - `Absent` / Gri)**:
   - Birinci geçişte eşleşmeyen her `i` indeksi için: eğer `guess[i]` harfinin hedef kelimede henüz tüketilmemiş kalan sayısı > 0 ise `Present` işaretlenir ve sayaç 1 azaltılır; aksi halde `Absent` işaretlenir.

## 2. Türkçe Kültür Desteği (`tr-TR`)

- Karşılaştırmalar ve büyük/küçük harf normalizasyonu mutlaka `new CultureInfo("tr-TR")` ile yapılmalıdır (`i -> İ`, `ı -> I` hatalarını önlemek için `ToUpperInvariant()` kullanılmaz).

## 3. Zorunlu xUnit Test Senaryoları

- Tam doğru tahmin (5 × `Correct`, oyun kazanıldı).
- Tamamen yanlış tahmin (5 × `Absent`).
- Tekrar eden harf testleri (ör. hedef `KALEM`, tahmin `KELEK` veya hedef `ARABA`, tahmin `AAAAA`).
- Türkçe karakter normalizasyonu (`çilek` / `ÇİLEK`, `ışık` / `IŞIK` uzunluk/büyük harf tutarlılığı).
- Geçersiz girişler (4 veya 6 harf, sözlükte olmayan kelime, tamamlanmış oturuma yeni tahmin gönderme).
