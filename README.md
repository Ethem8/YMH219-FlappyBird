# YMH219 - Flappy Bird

Windows Forms ile geliştirilmiş Flappy Bird benzeri bir masaüstü oyunu. Oyun döngüsü `Timer` ile çalışır. Kuş klavyeyle kontrol edilir, borular sağdan sola akar. Çarpışma kontrolü, skor, seviye/hız artışı ve rekor kaydı nesne tabanlı sınıflarla yönetilir.

> YMH 219 Nesne Tabanlı Programlama dersi, Ek Uygulama Ödevi 1

## Kullanılan teknolojiler

- C# / .NET 8 (`net8.0-windows`)
- Windows Forms (GDI+ ile çizim, çift tamponlu panel)
- Harici NuGet paketi yok

## Kurulum ve çalıştırma

1. Depoyu klonlayın: `git clone https://github.com/Ethem8/YMH219-FlappyBird.git`
2. `YMH219-FlappyBird.sln` dosyasını Visual Studio 2022 ile açın (".NET masaüstü geliştirme" iş yükü kurulu olmalı).
3. **F5** ile derleyip çalıştırın.

Komut satırından: `dotnet run --project FlappyBird`

## Kontroller

| Tuş | İşlem |
|---|---|
| Boşluk / ↑ / W | Oyunu başlat, zıpla |
| P / Esc | Duraklat / devam et |
| R | Yeni oyun |
| Enter | Game Over ekranında yeniden başlat |

## Özellikler

- Kuş tuşla yukarı zıplar, yer çekimi etkisiyle aşağı düşer. Hıza göre burnu yukarı ya da aşağı döner.
- Ekranda aynı anda 3 boru çifti sağdan sola hareket eder. Ekrandan çıkan boru, rastgele bir boşluk yüksekliğiyle en sağa yeniden yerleştirilir.
- Boruya ya da zemine çarpınca oyun durur ve **Game Over** ekranı çıkar.
- Geçilen her boru için skor 1 artar.
- **Yeni Oyun** butonu ve R tuşu ile oyun sıfırlanır. Ayrıca Duraklat/Devam seçeneği var.
- *(İsteğe bağlı)* Her 5 puanda seviye atlanır ve oyun hızlanır.
- *(İsteğe bağlı)* En yüksek skor `%AppData%\YMH219-FlappyBird\highscore.txt` dosyasına kaydedilir.

## Sınıf yapısı

| Sınıf | Görevi |
|---|---|
| `Game/Bird` | Kuşun konumu, dikey hızı, yer çekimi, zıplama ve çizimi |
| `Game/PipePair` | Üst/alt boru çifti: hareket, yeniden konumlanma, çarpışma kontrolü |
| `Game/GameEngine` | Oyun kuralları: güncelleme döngüsü, skor, seviye/hız, durum geçişleri, olaylar (`ScoreChanged`, `StateChanged`) |
| `Game/GameState` | `Ready`, `Playing`, `Paused`, `GameOver` durumları |
| `Game/HighScoreStore` | Rekoru dosyadan okur/yazar (dosya hatalarında oyun çökmez) |
| `GamePanel` | Titremesiz çizim için double-buffered panel |
| `MainForm` | Timer, klavye olayları (`ProcessCmdKey`), butonlar ve durum çubuğu |

## Ekran görüntüleri

| Oyun sırasında | Game Over |
|---|---|
| ![Oyun](screenshots/oyun.png) | ![Game Over](screenshots/gameover.png) |

## Bilinen sınırlamalar / geliştirme notları

- Ses efekti yok.
- Oyun alanı sabit boyutta (400×600). Pencere büyütülemiyor.
- Çarpışma kontrolü dikdörtgen tabanlı. Kuşun çarpışma kutusu, adil olsun diye birkaç piksel küçültüldü.

## Öğrenci

**İbrahim Ethem Erkan** · 240541010
