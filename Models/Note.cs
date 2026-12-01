namespace NotDefteri.Models;

public enum Category { Genel, Okul, Is, Kisisel }

public enum Priority { Dusuk, Orta, Yuksek }

public class Note
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Content { get; set; } = "";
    public Category Category { get; set; }
    public Priority Priority { get; set; }
    public bool IsPinned { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
