# UI Responsive ve Test Kuralları

1. **Mobil Öncelikli Tasarım (Mobile-First)**:
   - Arayüz önce dar mobil ekranlar (`320px–480px`) için tasarlanır, ardından tablet ve masaüstü kırılımları (`@media (min-width: ...)`) eklenir.
   - Oyun tahtası ve sanal klavye dikey kaydırma gerektirmeden tek ekrana (`100dvh`) sığmalıdır.
2. **Erişilebilirlik ve Türkçe Desteği**:
   - Renk kodları (`Correct`, `Present`, `Absent`) yüksek kontrastlı olmalı; yalnızca renge değil görsel/metinsel ipuçlarına da (ör. `aria-label` durum bilgisi) yer verilmelidir.
   - Sanal ve fiziksel klavye Türkçe karakterleri (`Ç, Ğ, İ, Ö, Ş, Ü`) eksiksiz ve `tr-TR` büyük harf kurallarına uygun işlemelidir.
3. **Test Zorunluluğu**:
   - Her iş mantığı değişikliğinde `dotnet test` çalıştırılır ve tüm testlerin geçtiği doğrulanır.
   - Oyun motorundaki tekrar eden harf, Türkçe karakter ve oturum sonu senaryoları için xUnit birim testleri yazılmadan görev tamamlanmaz.
