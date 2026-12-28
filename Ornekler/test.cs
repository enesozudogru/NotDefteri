    public interface ıkademeli
    {
        double ortalamahesapla(int[] notlar);
    }

    

    public abstract class kisi
    {
        public string Ad;
        public string Soyad;
        public kisi(string ad, string soyad)  
        {
            Ad = ad;
            Soyad = soyad;
        }
        public abstract void ekranbilgisi();

    }


    
    public class ogrenci : kisi, ıkademeli
    {
        public int[] Notlar { get; set; }
        public ogrenci(string ad, string soyad, int[] notlar) : base(ad, soyad)
        {
            Notlar = notlar;
        }
        public override void ekranbilgisi()
        {
            Console.WriteLine($"ğgrenci: {Ad}{Soyad}");
        }
        public double ortalamahesapla(int[] notlar)
        {
            return notlar.Average();

        }

  
        public double ortalamahesapla(int[] notlar, double[] agirlikliklar)
        {
            double toplam = 0;
            double agirliklitoplam = 0;
            for (int i = 0; i < notlar.Length; i++)
            {
                toplam += notlar[i] * agirlikliklar[i];
                agirliklitoplam += agirlikliklar[i];
            }
            return toplam / agirliklitoplam;
        }
        //50
        //65
    }

    public class ogretmen : kisi
    {
        public string Ders { get; set; }
        public ogretmen(string ad, string soyad, string ders) : base(ad, soyad) 
        {
            Ders = ders;

        }
        public override void ekranbilgisi()
        {

            Console.WriteLine($"öğretmen {Ad}{Soyad}{Ders}");
        }
        public void OgrenciDegerlendirme(ogrenci ogr )
        
        {

           double ort = ogr.ortalamahesapla(ogr.Notlar);
           Console.WriteLine($"ortalama: {ort}");
           if (ort >= 50)
           {
               Console.WriteLine("geçti");

           }
           else 
           {
               Console.WriteLine("kaldı");

           }
      }
    }



internal class Program
{

    static void Main(string[] args)
    {
        Console.Write("öğrencinin adının giriniz");
        string ad = Console.ReadLine();

        Console.Write("öğrencinin soyad giriniz");
        string soyad = Console.ReadLine();

        Console.Write("öğrencinin notunu giriniz");
        int sayi = int.Parse(Console.ReadLine());

        int[] notlar = new int[sayi];

        for (int i = 0; i < sayi; i++)
        {
            Console.Write($"not {i}:");
            notlar[i] = int.Parse(Console.ReadLine());
        }
        ogrenci ogrenci = new ogrenci(ad, soyad, notlar);
        ogrenci.ekranbilgisi();

        Console.Write("öğretmenin adını giriniz");
        string ogretmenAd = Console.ReadLine();

        Console.Write("öğretmenin soyadını giriniz");
        string ogretmenSoyad = Console.ReadLine();

        Console.Write("öğretmenin dersini giriniz");
        string ogretmenDers = Console.ReadLine();

        ogretmen ogretmen = new ogretmen(ogretmenAd, ogretmenSoyad, ogretmenDers);
        ogretmen.ekranbilgisi();
        ogretmen.OgrenciDegerlendirme(ogrenci);

    }

}