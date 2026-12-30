# PixelMint · AI background remover for Windows

[![Windows build and tests](https://github.com/ksrflexy/PixelMint/actions/workflows/windows.yml/badge.svg)](https://github.com/ksrflexy/PixelMint/actions/workflows/windows.yml)

**Your photos stay on your PC.** Remove backgrounds offline, brush back missing details and export multiple transparent PNGs with Windows ML.

**Fotoğrafların bilgisayarında kalır.** Arka planı kaldır, kenarları fırçayla düzelt veya birden çok fotoğrafı topluca PNG olarak kaydet.

**[Download for Windows x64 · ZIP](https://github.com/ksrflexy/PixelMint/raw/refs/heads/main/PixelMint-win-x64.zip)** · [Türkçe](#başlangıç) · [English](#english) · [SHA-256](SHA256SUMS.txt) · [Releases](https://github.com/ksrflexy/PixelMint/releases)

<sub>v0.2.0 preview · .NET Framework 4.8 · Unsigned · TR / EN</sub>

![PixelMint · WinForms preview](preview.png)

*UI captured on Mono using a sample mask. Windows rendering may differ. Sample photo by Rachel Michetti via scikit-image (CC0).*

## Başlangıç

1. En fazla 24 megapiksellik bir JPG veya PNG seç. Arka planı kaldır düğmesine bas.
2. İlk işlemde onay verirsen GitHub’dan 4,4 MB u2netp.onnx indirilir. Uygulama SHA-256 değerini kontrol eder ve modeli sonraki kullanımlar için saklar. Görsel gönderilmez.
3. Fare tekerleğiyle yakınlaştır, sağ tuşla sürükleyerek gezin. Yüzde düğmesi görüntüyü pencereye sığdırır.
4. Sil veya Geri getir aracını seç. Fırça çapını ayarla ve sol tuşla boya. Ctrl+Z ile son fırça darbesini geri al. Önce / sonra ile karşılaştır ve yeni bir PNG adı seç.
5. Toplu işlem için birden çok dosya ve bir hedef klasör seç. Her dosya sıfırdan işlenir. Ekrandaki fırça düzenlemeleri diğer fotoğraflara uygulanmaz. Durdur düğmesi mevcut görselden sonra işlemi bitirir. Aynı ad varsa sayısal ek kullanılır.

Windows 10 2004 veya üzeri gerekir. Maske 320 × 320 işlenir. İnce saç, cam ve karmaşık kenarlarda hata olabilir.

## English

Open a photo and select Remove background. Approve the one-time model download, compare the result and save to a new PNG. Images stay local.

- Scroll to zoom, right-drag to pan, click the percentage to fit. Choose Erase or Restore and drag with the left mouse button. Restore respects the original alpha. Ctrl+Z undoes a stroke (up to 20 strokes or 48 MB). Running the model again resets edits.
- Batch export reads selected originals one at a time with a shared model session. Choose an output folder. Files use `-cutout.png`, then `-cutout-2.png` and so on. Stop takes effect between files. Failed files are counted separately.
- The model predicts a 320 × 320 mask. Fine hair or glasses may need manual cleanup. Maximum 24 MP and 32,767 pixels per side. Choose a non-synced folder if you want the exports stored on this PC only.

## Windows

Windows 10/11 x64 · .NET Framework 4.8 · Türkçe / English · 0.2.0 preview

ZIP’i tamamen ayıkla. PixelMint.exe dosyasını normal kullanıcı olarak aç. Bu sürüm imzasızdır. Windows güvenlik ayarlarını açık tut. Dil değişikliği yeniden açınca geçerlidir.

Extract the whole ZIP. Run PixelMint.exe as a standard user. Unsigned preview. Keep Windows protections enabled. Restart to switch languages. Local data is stored under %LOCALAPPDATA%\PixelMint.

Model • [U²-Net](https://github.com/xuebinqin/U-2-Net) · [rembg u2netp.onnx](https://github.com/danielgatis/rembg/releases/download/v0.0.0/u2netp.onnx)

SHA-256 · `309c8469258dda742793dce0ebea8e6dd393174f89934733ecc8b14c76f4ddd8`

Batuhan Keser · https://github.com/ksrflexy

## Build and test

Open PixelMint.csproj in Visual Studio 2022 with .NET desktop development or run the following in PowerShell with a .NET SDK and the .NET Framework 4.8 targeting pack.

```powershell
dotnet build PixelMint.csproj -c Release
$p = Start-Process .\bin\Release\net48\PixelMint.exe -ArgumentList '--test' -Wait -PassThru
if ($p.ExitCode -ne 0) { throw "Self-test failed" }
```

Checks mask endpoints, brush strokes, transparency, undo, batch collisions, invalid inputs and cancellation. The Windows workflow also checks the model digest and runs two inferences in one session on a synthetic sample.

Preview built with Roslyn against the .NET Framework 4.8 reference assemblies. Logic checks and UI smoke tests ran on Mono. Physical Windows testing is pending.

## Changes

[0.2.0 · Manual edge refinement and batch export](CHANGELOG.md). [Report a problem](https://github.com/ksrflexy/PixelMint/issues) with the app name and Windows version. Omit personal paths and data.
