namespace Ornekler;

// Soyut sınıf: yarım kalmış taslak. Kendisinden nesne oluşturulamaz.
abstract class Sekil
{

    String Ad; // Ortak alan, tüm şekillerin adı var.
    public abstract double Alan(); // Her şekil kendi alanını hesaplamak zorunda.

    public void AlaniYaz() => Console.WriteLine($"Alan: {Alan():F2}"); // Ortak, hazır kod
}


class Kare : Sekil
{
    public double Kenar = 4;

    public override double Alan() => Kenar * Kenar;
}

class Daire : Sekil
{
    public double Yaricap = 3;

    public override double Alan() => Math.PI * Yaricap * Yaricap;
}

static class SoyutSinifOrnegi
{
    public static void Goster()
    {
        Console.WriteLine("\n--- 3) Abstract Class (Soyut Sınıf) ---");

        // var s = new Sekil();  // HATA! Yorumu kaldırıp öğrenciye gösterebilirsin.
        new Kare().AlaniYaz();
        new Daire().AlaniYaz();
    }
}



abstract class Hayvan
{
    public abstract void SesCikar(); // Her hayvan kendi sesini çıkarır.
}

class Kedi : Hayvan
{
    public override void SesCikar() => Console.WriteLine("Miyav");
}