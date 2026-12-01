# Not Defteri (C# WinForms + Guna.UI2)

Arayüz hazır; `// TODO [Seviye N - konu]` satırlarını sırayla doldur.
Kodları bulmak için Visual Studio'da `Ctrl+Shift+F` ile `TODO [Seviye` ara.

| Seviye | Dosya | Konu |
|---|---|---|
| 1 | `Logic/NoteHelper.cs`: `IsValid`, `GetCategoryColor`; `MainForm.cs`: `UpdateCharCounter` | if/else, switch, string |
| 2 | `Logic/NoteHelper.cs`: `FilterNotes`, `SortNotes`; `MainForm.cs`: `TogglePin` | foreach, bool, sıralama |
| 3 | `Data/Database.cs`, `Data/NoteRepository.cs`; `NoteHelper.ExportToCsv` | SQLite, dosya işlemleri |
| 4 | `NoteHelper.CountByCategory` | Dictionary |

## Çalıştırma
.NET 8 SDK ve Visual Studio 2022 (veya `dotnet run`) gerekir. İlk açılışta NuGet paketleri (Guna.UI2.WinForms, Microsoft.Data.Sqlite) otomatik yüklenir.

Guna.UI2 deneme sürümünde pencere altında filigran/uyarı çıkabilir; lisans için gunaui.com.
