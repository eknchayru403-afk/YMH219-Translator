# \# YMH 219 - Çok Dilli Sözlük ve Çeviri Uygulaması (API)

# 

# \- \*\*Öğrenci Adı Soyadı:\*\* Hayrunnisa Ekinci

# \- \*\*Öğrenci Numarası:\*\* 240541043

# \- \*\*Ders:\*\* YMH 219 - Nesne Tabanlı Programlama

# 

# \## Proje Hakkında

# 

# Bu proje, C# Windows Forms (.NET 10.0) kullanılarak geliştirilmiş; `HttpClient` ile dış bir web servisine asenkron (`async/await`) istek gönderen ve dönen JSON yanıtını `System.Text.Json` ile çözümleyerek çok dilli metin çevirisi yapan nesne yönelimli bir \*\*Sözlük ve Çeviri Uygulamasıdır\*\*.

# 

# \## Kullanılan Teknoloji ve Kütüphaneler

# 

# \- \*\*Programlama Dili:\*\* C#

# \- \*\*Arayüz Çatısı:\*\* Windows Forms (.NET 10.0)

# \- \*\*Ağ İletişimi \& JSON Çözümleme:\*\* `System.Net.Http` (`HttpClient`), `System.Text.Json` (`JsonDocument`) — .NET 10.0 yerleşik kütüphaneleri kullanıldığından harici NuGet paketi gerektirmez.

# \- \*\*Kullanılan Web API:\*\* \*\*MyMemory Translation API\*\* (`https://api.mymemory.translated.net/get`) — Ücretsiz ve API anahtarı (API Key) gerektirmeyen RESTful çeviri servisi tercih edilmiştir.

# 

# \## Uygulamanın Temel Özellikleri

# 

# \- \*\*Hazır Dil Listesi ve Veri Modelleri (`DilSecenegi` \& `CeviriKaydi`):\*\* Türkçe (`tr`), İngilizce (`en`), Almanca (`de`), Fransızca (`fr`), İspanyolca (`es`), İtalyanca (`it`), Rusça (`ru`) ve Arapça (`ar`) dilleri ile çeviri geçmişi kayıtları nesne yönelimli sınıflarda modellenmiştir.

# \- \*\*Asenkron Çeviri Servisi (`CeviriServisi` Sınıfı):\*\* API isteği (`CevirAsync`), URL kodlama (`Uri.EscapeDataString`), JSON ayrıştırma ve ağ/zaman aşımı hata yakalama işlemleri kullanıcı arayüzünden ayrı bir servis sınıfında kapsüllenmiştir.

# \- \*\*Bloklamayan Arayüz ve Tek Tıkla Dil Değişimi (`⇄`):\*\* `async/await` mimarisi sayesinde API isteği sürerken arayüz donmaz; kullanıcı tek tuşla kaynak ve hedef dilleri yer değiştirebilir, sonucu panoya kopyalayabilir.

# \- \*\*Çeviri Geçmişi ve Dosyaya Aktarma:\*\* Yapılan tüm çeviriler saat bilgisi ve dil yönüyle `DataGridView` üzerinde listelenir ve istenildiğinde `.txt` raporu olarak diske kaydedilebilir.

# \- \*\*Ağ ve Girdi Hata Yönetimi:\*\* Boş metin girişi, aynı kaynak/hedef dil seçimi, internet bağlantısı kopması (`HttpRequestException`) ve zaman aşımı (`TaskCanceledException`) durumlarında kullanıcıya anlaşılır hata mesajları gösterilir.

# 

# \## Ekran Görüntüleri

# 

# \### 1. Türkçe - İngilizce Çeviri ve Geçmiş Kaydı Görünümü

# !\[Türkçe - İngilizce Çeviri](ekran1.png)

# 

# \### 2. İngilizce - İspanyolca Çeviri Görünümü

# !\[İngilizce - İspanyolca Çeviri](ekran2.png)

# 

# \### 3. İspanyolca - Fransızca Çok Dilli Zincirleme Çeviri ve Geçmiş Listesi

# !\[İspanyolca - Fransızca Çeviri](ekran3.png)

# 

# \### 4. Çevrimdışı Durumda Ağ Bağlantısı Hata Yönetimi Görünümü

# !\[Çevrimdışı Hata Mesajı](ekran4.png)

# 

# \## Bilinen Sınırlamalar ve Geliştirme Notları

# 

# \- Ücretsiz MyMemory API anonim kullanımlarda günlük belirli bir kelime/istek kotasına sahiptir ve tek seferde en fazla 500 karakterlik metin parçalarını çevirebilmektedir.

# \- İlerleyen sürümlerde çevrilen metni sesli okutma (`System.Speech`) ve favori kelimeleri yerel veritabanında saklama özellikleri eklenebilir.

# 

# \## Kurulum ve Çalıştırma Adımları

# 

# 1\. \*\*Depoyu Bilgisayarınıza İndirin (Clone):\*\*

# &#x20;  - Terminal veya PowerShell üzerinde `git clone https://github.com/eknchayru403-afk/YMH219-Translator.git` komutunu çalıştırın.

# &#x20;  - Alternatif olarak GitHub sayfasında sağ üstteki \*\*Code\*\* -> \*\*Download ZIP\*\* seçeneğiyle projeyi arşiv olarak indirip klasöre çıkartın.

# 

# 2\. \*\*Visual Studio ile Açın:\*\*

# &#x20;  - İndirdiğiniz klasörün içindeki çözüm (`.slnx` / `.sln`) veya proje (`.csproj`) dosyasına çift tıklayarak projeyi \*\*Visual Studio 2026\*\* (.NET 10.0) ile açın.

# 

# 3\. \*\*Projeyi Derleyin ve Başlatın:\*\*

# &#x20;  - Harici NuGet paketi kurulumu gerekmez; \*\*F5\*\* tuşuna basarak uygulamayı doğrudan derleyip çalıştırın.

# &#x20;  - Kaynak ve hedef dilleri seçip metninizi yazdıktan sonra \*\*Çevir (API)\*\* butonuna basarak çeviri yapabilir, \*\*Geçmişi Dosyaya Kaydet (.txt)\*\* butonuyla kayıtları dışa aktarabilirsiniz.

