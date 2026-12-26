---
name: responsive-oyun-ui
description: Mobil öncelikli Wordle tahtası, Türkçe sanal klavye, API istemci entegrasyonu ve erişilebilirlik standartlarını tanımlar.
---

# Responsive Oyun Arayüzü Rehberi

Bu skill, **KelimeAvcisi** ön yüzünün mobil ve masaüstü cihazlarda tutarlı, hızlı ve erişilebilir olmasını sağlar.

## 1. Mobil Öncelikli (Mobile-First) Düzen

- Oyun ekranı tek bakışta (kaydırma gerektirmeden `100dvh` içinde) üst çubuk, 6×5 tahmin tahtası ve Türkçe sanal klavyeyi sığdıracak şekilde tasarlanır.
- Hücre boyutları `clamp()` ve CSS `aspect-ratio: 1 / 1` ile ekran genişliğine göre orantılı ölçeklenir.
- Dokunmatik klavye tuşları mobil cihazlarda rahat basılabilir boyutta (minimum `44px` yükseklik) ve `touch-action: manipulation` ile çift dokunma gecikmesiz olmalıdır.

## 2. Türkçe Sanal ve Fiziksel Klavye

- Türkçe Q klavye satırları (`E R T Y U I O P Ğ Ü`, `A S D F G H J K L Ş İ`, `ENTER Z C V B N M Ö Ç SİL`) desteklenir.
- Fiziksel klavyeden gelen harfler `tr-TR` kurallarına göre büyütülür (`i -> İ`, `ı -> I`).
- Klavye tuşlarının renk önceliği korunur: `Correct` (Yeşil) > `Present` (Sarı) > `Absent` (Gri); bir tuş daha yüksek öncelikli bir duruma geçtikten sonra asla geriye düşürülmez.

## 3. API İstemcisi ve Geri Bildirim

- Tahmin gönderimi sırasında çift tıklamayı önlemek için geçici kilit (`isSubmitting`) uygulanır.
- API'den dönen doğrulama hataları (ör. "Kelime sözlükte bulunamadı") sarsıntı animasyonu ve `aria-live="polite"` bildirim alanı (toast) ile gösterilir.
