namespace Ornekler;

// Interface = sözleşme. "Bunu imzalayan sınıf bu metodu yazmak ZORUNDA."
interface IYazdirilabilir
{
    void Yazdir(); // Gövde yok, sadece ne yapılacağı belli.
}

class Odev : IYazdirilabilir
{
    public void Yazdir() => Console.WriteLine("Ödev: Matematik, sayfa 42");
}

class AlisverisListesi : IYazdirilabilir
{
    public void Yazdir() => Console.WriteLine("Alışveriş: süt, ekmek");
}

static class InterfaceOrnegi
{
    public static void Goster()
    {
        Console.WriteLine("\n--- 1) Interface ---");

        IYazdirilabilir odev = new Odev();
        IYazdirilabilir liste = new AlisverisListesi();

        odev.Yazdir();
        liste.Yazdir();
    }
}

#####################################

interface IHayvan
{
    void SesCikar();
}

class Kedi : IHayvan
{
    public void SesCikar() => Console.WriteLine("Miyav");
}

class Kopek : IHayvan
{
    public void SesCikar() => Console.WriteLine("Hav");
}

class Kus : IHayvan
{
    public void SesCikar() => Console.WriteLine("Cik cik");
}

######################################


interface Sekil
{
    void Ciz();
    void AlanHesapla();
}

class Kare : Sekil
{
    public int kenar;

    public Kare(int alinanKenar)
    {
        kenar = alinanKenar;
    }

    // public void Ciz() => Console.WriteLine("Kare çizildi.");
    // public void AlanHesapla() => Console.WriteLine("Kare alanı hesaplandı. Kenar: {kenar}, Alan: {kenar * kenar}");
}

class Daire : Sekil
{
    public int yaricap;

    public Daire(int yaricap) => yaricap = yaricap;

    public void Ciz() => Console.WriteLine("Daire çizildi.");
    public void AlanHesapla() => Console.WriteLine("Daire alanı hesaplandı. Alan: {Math.PI * yaricap * yaricap}");
}


