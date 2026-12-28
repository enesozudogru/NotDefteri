namespace Ornekler;

class SinavSonucu
{
    public string Ders { get; set; } = ""; // Kısa yazım: oku ve değiştir

    private int _puan; // Asıl değer gizli

    public int Puan
    {
        get { return _puan; } // Okurken çalışır
        set                   // Değer verirken çalışır
        {
            if (value >= 0 && value <= 100)
                _puan = value;
            else
                Console.WriteLine($"{value} geçersiz! Puan 0-100 arası olmalı.");
        }
    }
}

static class PropertyOrnegi
{
    public static void Goster()
    {
        Console.WriteLine("\n--- 7) Property (Özellik) ---");

        var sonuc = new SinavSonucu { Ders = "Matematik",  }; // set çalışır
        sonuc.Puan = 85;  // set çalışır
        sonuc.Puan = 150; // set reddeder
        Console.WriteLine($"{sonuc.Ders}: {sonuc.Puan}"); // get çalışır
    }
}


####################


class Ogrenci {
    
    public String Ad;
}

Ogrenci ogrenci = new Ogrenci();
ogrenci.Ad = "Ahmet"; // set çalışır


ogremci.Ad = "Mehmet"; // set çalışır
