# Flappy Bird

Klavye ile yönetilen, yer çekimi ve engel çarpışması içeren Windows Forms oyunu.

## Öğrenci

**Nursena Karaduman — 250541046**
Nesne Tabanlı Programlama (YMH219)

## Teknolojiler

C# / .NET 10 / Windows Forms / System.Windows.Forms.Timer. Harici NuGet paketi yoktur.

## Kurulum ve çalıştırma

- Windows 10/11 x64, .NET 10 SDK ve Visual Studio 2026 (.NET masaüstü geliştirme) gerekir. Visual Studio 2022 yerine .NET 10 destekleyen Visual Studio kullanın.
- Depoyu klonlayın veya ZIP içeriğini bir klasöre çıkarın.
- `FlappyBird.slnx` dosyasını Visual Studio ile açın; NuGet geri yüklemesi tamamlanınca F5 ile çalıştırın.
- Alternatif olarak `Calistir.cmd` dosyasına çift tıklayın. İlk NuGet geri yüklemesi internet gerektirir.

```powershell
dotnet run --project src/FlappyBird/FlappyBird.csproj
```

## Temel özellikler

- Boşluk veya Yukarı ile zıplama; yer çekimiyle düşüş.
- Üç hareketli engel çifti ve ekran dışındaki engelin yeniden konumlanması.
- Engel, zemin veya tavan çarpışmasında Game Over.
- Her engelden bir kez skor; skorla sınırlı hız artışı.
- Yeni Oyun düğmesi veya R ile yeniden başlatma.

## Kullanım

1. Yeni Oyun düğmesine bas.
2. Boşluk veya Yukarı tuşuna kısa kısa basarak aralıklardan geç.
3. Çarpışınca R ile yeniden başlat.
4. F12 ile ekran görüntüsünü kaydet.

## Sınıf düzeni

| Dosya | Görevi |
|---|---|
| `src/FlappyBird/Game.cs` | Bird: konum ve hız; PipePair: engel dikdörtgenleri; Game: skor, durum ve Tick döngüsü. |
| `src/FlappyBird/MainForm.cs` | Timer ve klavye olaylarını modele bağlar; GameCanvas oyunu çizer. |
| `src/FlappyBird/Ui.cs` | Ortak görünüm, UI iş parçacığına dönüş ve F12 yerel PNG kaydı. |

## Ekran görüntüleri

Aşağıdaki görüntüler çalışan WinForms arayüzünden alınmıştır. Test verileri kullanılmıştır; kişisel yüz fotoğrafı içermez.

**Başlangıç ekranı**
![Başlangıç ekranı](docs/screenshots/01-hazir.png)

**Çarpışma sonrası Game Over**
![Çarpışma sonrası Game Over](docs/screenshots/02-oyun-sonu.png)

## Bilinen sınırlamalar ve geliştirme notları

Fizik 16 ms zamanlayıcı adımına bağlıdır; yoğun sistem yükünde oyun yavaşlayabilir. Ses efekti ve kalıcı rekor yoktur; föyde isteğe bağlıdır.

## Kontrol

Derleme: `dotnet build` komutunu proje klasöründe çalıştırın.
Otomatik kontroller: `dotnet run --project tests`. Testler ilave test paketi gerektirmez.
Manuel kontroller için [TEST_PLANI.md](docs/TEST_PLANI.md) dosyasını inceleyin.

## Git ve teslim

`bin/`, `obj/`, `.vs/`, kişisel `local-data/` ve çalışma kayıtları `.gitignore` ile dışarıda tutulur. Commitler gerçek geliştirme adımlarını kaydeder. Son teslim: **30 Kasım 2026, 23.59 (Türkiye)**. Classroom’a yalnızca kendi GitHub profil bağlantısı teslim edilir.
