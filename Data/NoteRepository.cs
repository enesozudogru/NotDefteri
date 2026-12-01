using NotDefteri.Models;

namespace NotDefteri.Data;

// Şimdilik notlar bellekte (List) tutuluyor; uygulama kapanınca silinir.
public class NoteRepository
{
    private readonly List<Note> _notes = new();
    private int _nextId = 1;

    public NoteRepository()
    {
        Add(new Note { Title = "Matematik ödevi", Content = "Sayfa 42, soru 1-10", Category = Category.Okul, Priority = Priority.Yuksek });
        Add(new Note { Title = "Alışveriş", Content = "Süt, ekmek, yumurta", Category = Category.Kisisel, Priority = Priority.Dusuk });
        Add(new Note { Title = "Proje toplantısı", Content = "Cuma 15:00", Category = Category.Is, Priority = Priority.Orta });
    }

    public List<Note> GetAll() => new(_notes);

    public void Add(Note note)
    {
        note.Id = _nextId++;
        _notes.Add(note);
    }

    public void Update(Note note)
    {
        // Bellekte nesne zaten güncel olduğu için yapılacak bir şey yok.
        // TODO [Seviye 3 - DB]: SQLite'a geçince burada UPDATE sorgusu çalıştır.
    }

    public void Delete(int id) => _notes.RemoveAll(n => n.Id == id);

    // TODO [Seviye 3 - DB]: GetAll, Add, Update ve Delete metotlarını List yerine SQLite (SELECT / INSERT / UPDATE / DELETE) kullanacak şekilde yeniden yaz.
    // İpucu: Database.ConnectionString ile SqliteConnection aç, SqliteCommand + parametre (@title) kullan.
}
