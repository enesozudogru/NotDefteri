using NotDefteri.Models;

namespace NotDefteri.Logic;

// Arayüzden bağımsız mantık burada. Doldurulması gereken yerler TODO ile işaretli.
public static class NoteHelper
{
    // ---------- SEVİYE 1: if/else, switch, string ----------

    public static bool IsValid(string title, string content, out string error)
    {
        // TODO [Seviye 1 - if/else]: Başlık boşsa error = "Başlık boş olamaz." yaz ve false döndür.
        // TODO [Seviye 1 - if/else]: İçerik boşsa error = "İçerik boş olamaz." yaz ve false döndür.
        // İpucu: string.IsNullOrWhiteSpace(title)
        error = "";
        return true;
    }

    public static Color GetCategoryColor(Category category)
    {
        // TODO [Seviye 1 - switch]: Kategoriye göre satır rengini döndür (ör. Okul = açık mavi, Is = açık sarı, Kisisel = açık yeşil, Genel = beyaz).
        // İpucu: Color.FromArgb(220, 235, 255)
        return Color.White;
    }

    // ---------- SEVİYE 2: döngü, karşılaştırma, sıralama ----------

    public static List<Note> FilterNotes(List<Note> notes, string search, string categoryFilter)
    {
        // TODO [Seviye 2 - foreach]: Başlığında veya içeriğinde "search" geçen notları bir yeni listeye ekle (büyük/küçük harf fark etmesin).
        // TODO [Seviye 2 - if]: categoryFilter "Tümü" değilse sadece o kategoriyi bırak.
        // İpucu: note.Title.Contains(search, StringComparison.OrdinalIgnoreCase), note.Category.ToString() == categoryFilter
        return notes;
    }

    public static List<Note> SortNotes(List<Note> notes)
    {
        // TODO [Seviye 2 - sıralama]: Önce sabitlenmiş (IsPinned) notlar, sonra önceliği yüksek olanlar, sonra yeni tarihliler gelsin.
        // İpucu: notes.OrderByDescending(n => n.IsPinned).ThenByDescending(n => n.Priority)... veya notes.Sort((a, b) => ...)
        return notes;
    }

    // ---------- SEVİYE 3: dosya ----------

    public static void ExportToCsv(List<Note> notes, string path)
    {
        // TODO [Seviye 3 - dosya]: Notları path konumuna CSV olarak yaz. İlk satır başlık: Id;Baslik;Icerik;Kategori;Oncelik;Tarih
        // İpucu: using var writer = new StreamWriter(path); writer.WriteLine(...); foreach ile her not için bir satır.
        // Dikkat: içerikteki ';' ve satır sonu karakterlerini temizle (Replace).
    }

    // ---------- SEVİYE 4: Dictionary ----------

    public static Dictionary<Category, int> CountByCategory(List<Note> notes)
    {
        // TODO [Seviye 4 - Dictionary]: Her kategoride kaç not olduğunu say ve sözlükte döndür.
        // İpucu: if (counts.ContainsKey(c)) counts[c]++; else counts[c] = 1;
        return new Dictionary<Category, int>();
    }
}
