# YMH219-FlappyBird

Windows Forms ile yazılmış basit bir **Flappy Bird** tarzı oyun. Kuş klavyeyle zıplatılır, borulara çarpmadan ilerledikçe skor artar; çarpınca oyun biter ve yeniden başlatılabilir. En yüksek skor dosyada saklanır, skor arttıkça oyun hızlanır.

Fırat Üniversitesi, Nesne Tabanlı Programlama (YMH 219) dersi, ek uygulama ödevi.

## Kullanılan Teknolojiler

- **Dil:** C#
- **Platform:** .NET 10 (`net10.0-windows`)
- **Arayüz:** Windows Forms
- **Çizim:** `System.Drawing` (`Graphics`, formun `Paint` olayı, `DoubleBuffered`)
- **Oyun döngüsü:** `System.Windows.Forms.Timer` (20 ms aralık, yaklaşık 50 kare/saniye)
- **Dosya işlemleri:** `System.IO` (`File`, `Directory`, `Path`)
- **Geliştirme ortamı:** Visual Studio 2026
- **NuGet paketleri:** Yok. Projede yalnızca .NET'in kendi kütüphaneleri kullanılıyor.

## Kurulum ve Çalıştırma

**Gereksinimler:** Windows ve .NET 10 SDK (veya daha yeni bir SDK).

### Visual Studio ile

1. Repoyu klonlayın:
   ```bash
   git clone https://github.com/mhmdcngz/YMH219-FlappyBird.git
   ```
2. `YMH219-FlappyBird.slnx` dosyasını Visual Studio 2026 ile açın.
3. **F5** ile (veya *Başlat* düğmesiyle) çalıştırın.

### Komut satırı ile

```bash
git clone https://github.com/mhmdcngz/YMH219-FlappyBird.git
cd YMH219-FlappyBird
dotnet run
```

## Kontroller

| Tuş | İşlev |
|---|---|
| **Space** | Başlangıç ekranında oyunu başlatır, oyun sırasında kuşu zıplatır. |
| **R** | Yeni oyun başlatır (başlangıç ekranına döner). |

## Temel Özellikler

- **Yer çekimi ve zıplama:** Kuşun dikey hızı her karede yer çekimi kadar artar, böylece hızlanarak düşer. Space'e basıldığında hızı sabit bir yukarı değere eşitlenir.
- **Hareketli borular:** İki boru çifti sağdan sola kayar. Ekrandan çıkan boru silinmez; sağa, diğer borunun arkasına geri taşınır ve boşluğu rastgele yeni bir yüksekliğe alınır.
- **Çarpışma kontrolü:** Kuşun dikdörtgeni borularla, zeminle ve ekranın üst kenarıyla karşılaştırılır (`Rectangle.IntersectsWith`). Çarpınca oyun durur ve **Game Over** yazısı gösterilir.
- **Skor:** Kuş bir boruyu geçtiğinde skor bir artar. Her boru yalnızca bir kez sayılır.
- **Oyun durumları:** Oyun `Ready` (başlamayı bekliyor), `Playing` (oynanıyor) ve `GameOver` (bitti) durumlarından birindedir. Her durumda ekranda ne yapılacağı yazılır.
- **Yeniden başlatma:** R tuşu kuşu, boruları, skoru ve hızı başlangıç değerlerine döndürür.
- **En yüksek skor:** `%AppData%\YMH219-FlappyBird\highscore.txt` dosyasında saklanır, ekranın sol üstünde gösterilir ve uygulama kapatılıp açıldığında korunur.
- **Hızlanma:** Her 5 puanda borular 0,5 piksel/kare hızlanır (3'ten başlar, en fazla 7).
- **Hata yönetimi:**
  - Skor dosyası yoksa en yüksek skor 0 kabul edilir.
  - Dosyanın içeriği bozuksa (sayı değilse veya negatifse) uygulama çökmez, en yüksek skor 0 kabul edilir.
  - Okuma veya yazma hataları (`IOException`, `UnauthorizedAccessException`) yakalanır. Kayıt başarısız olursa Game Over ekranında kullanıcıya uyarı gösterilir.

## Proje Yapısı

| Dosya | Görevi |
|---|---|
| `Bird.cs` | Kuş: konum, hız, `Flap()` (zıplama), `Update()` (yer çekimi), `Reset()`, `Draw()`. |
| `Pipe.cs` | Bir boru çifti (üst + alt): `Move()`, `Reset()`, `Hits()` (çarpışma), `IsOffScreen`, `Passed` (skor için), `Draw()`. |
| `GameState.cs` | Oyun durumları: `Ready`, `Playing`, `GameOver`. |
| `Game.cs` | Oyunun kuralları ve durumu: skor, hız, en yüksek skor, çarpışma kontrolü, yeniden başlatma ve tüm ekranın çizimi. |
| `HighScoreStore.cs` | En yüksek skoru dosyadan okuma (`Load`) ve dosyaya yazma (`Save`), hata kontrolleriyle. |
| `MainForm.cs` | Form: Timer'ın her tick'inde `Game.Update()` çağırıp ekranı yeniler, `Paint`'te `Game.Draw()` çağırır, tuşları `Game`'e iletir. |
| `MainForm.Designer.cs` | Visual Studio Designer'ın oluşturduğu form ve Timer ayarları. |
| `Program.cs` | Uygulamanın giriş noktası. |

Oyun mantığı formdan ayrı tutulur: form yalnızca Timer, çizim ve klavye olaylarını `Game` sınıfına iletir. Her nesne (`Bird`, `Pipe`) kendi konumunu günceller ve kendini çizer.

## Ekran Görüntüleri

### Oyun sırasında
![Oyun sırasında](docs/oyun.png)

### Game Over
![Game Over](docs/game-over.png)

## Bilinen Sınırlamalar ve Geliştirme Notları

- Kuş, borular ve zemin basit şekillerle (elips, dikdörtgen) çizilir. Resim veya ses efekti yok.
- Kuş oval çizilir ama çarpışma dikdörtgenle kontrol edilir. Bu yüzden kuşun köşesi boruya çok yakın geçerken çarpmış sayılabilir.
- Oyunun hızı kare sayısına bağlıdır. Bilgisayar yavaşlar veya Timer gecikirse oyun da yavaşlar.
- Space basılı tutulursa Windows tuş tekrarı nedeniyle kuş art arda zıplar.
- Pencere boyutu sabittir (400×600), büyütülemez.
- Oyunu duraklatma (pause) özelliği yok.
- En yüksek skor düz metin dosyasında tutulur, elle değiştirilebilir.
- Uygulama yalnızca Windows'ta çalışır (Windows Forms).

**Olası geliştirmeler:** kuş ve borular için resimler, ses efektleri, duraklatma, zorluk seviyesi seçimi, kare süresinden bağımsız hareket.

## Geliştirici

- **Ad Soyad:** Muhammed Cengiz
- **Öğrenci Numarası:** 250541037
