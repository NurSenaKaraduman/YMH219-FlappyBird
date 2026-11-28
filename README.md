# Flappy Bird

Klavye ile yönetilen, yer çekimi ve engel çarpışması içeren Windows Forms oyunu.

## Öğrenci

**Nursena Karaduman — 250541046**
Nesne Tabanlı Programlama (YMH219)

## Teknolojiler

C# / .NET 10 / Windows Forms / `System.Windows.Forms.Timer`. Harici NuGet paketi yok.

## Kurulum ve çalıştırma

- Windows 10/11 x64, .NET 10 SDK ve Visual Studio 2026 (.NET masaüstü geliştirme) gerekir.
- Depoyu klonla, `FlappyBird.slnx` dosyasını Visual Studio ile aç ve F5 ile çalıştır. İlk açılışta NuGet paketlerini indirmek için internet gerekir.
- Alternatif: `Calistir.cmd` dosyasına çift tıkla ya da terminalde:

```powershell
dotnet run --project src/FlappyBird/FlappyBird.csproj
```

## Temel özellikler

- Boşluk veya Yukarı ok ile zıplama; yer çekimiyle düşüş.
- Üç hareketli engel çifti; ekran dışına çıkan engel yeniden konumlandırılır.
- Engele, zemine veya tavana çarpınca Game Over.
- Her engel geçildiğinde skor artar; skorla birlikte hız da (sınırlı) artar.
- Yeni Oyun düğmesi veya R tuşu ile yeniden başlatma.

## Sınıf düzeni (`src/FlappyBird/`)

| Dosya | Görevi |
|---|---|
| `Game.cs` | `Bird` (konum, hız), `PipePair` (engel dikdörtgenleri), `Game` (skor, durum, Tick döngüsü) |
| `MainForm.cs` | Timer ve klavye olaylarını oyuna bağlar; `GameCanvas` oyunu çizer |
| `Ui.cs` | Ortak form görünümü ve F12 ile ekran görüntüsü |

## Ekran görüntüleri

**Oyun sırasında (skor 2)**

![Oyun sırasında](docs/screenshots/01-hazir.png)

**Oyun sonu (skor 1)**

![Oyun sonu](docs/screenshots/02-oyun-sonu.png)

## Nasıl test ettim

Oyunu elle oynayarak denedim: zıplama, çarpışma, skor, hız artışı, Yeni Oyun düğmesi ve R ile yeniden başlatma. Uygulamayı çarpınca kapatıp `Calistir.cmd` ile aynı terminalde tekrar açmaya çalışırken hata veriyordu; bu düzeltildi, artık aynı terminalde art arda açıp kapatabiliyorum. Ayrıca skor yazısının üstünün kesik görünmesi ve Game Over kutusundaki iki satırın üst üste binmesi fark edildi; `MainForm.cs` içinde skor etiketinin yüksekliği ve Game Over yazılarının konumu ayarlanarak düzeltildi, ekran görüntüleri düzeltmeden sonra yeniden alındı.

## Bilinen sınırlamalar ve geliştirme notları

Fizik 16 ms'lik zamanlayıcıya bağlı; bilgisayar çok yüklüyse oyun yavaşlayabilir. Ses efekti ve kalıcı rekor yok (föyde isteğe bağlı).

## Geliştirme süreci ve yapay zeka kullanımı

Bu projede ChatGPT'den yardım aldım: proje iskeleti, dosya yapısı ve kodun büyük kısmı onunla, yaptıklarını açıklatarak hazırlandı. Uygulamayı kendi bilgisayarımda çalıştırıp denedim; denerken fark ettiğim sorunlar düzeltildi (ayrıntılar yukarıda). İlk sürüm 27 Kasım 2026'da yüklendi; sonraki commitler test sonrası düzeltmeleri, ekran görüntülerini ve belgeleri içerir.

## Kontrol

Derleme: `dotnet build`. Otomatik kontroller: `dotnet run --project tests`. Elle test maddeleri için [TEST_PLANI.md](docs/TEST_PLANI.md) dosyasına bak.
