namespace Ornekler;

class Hayvan
{
    // virtual: "Alt sınıflar isterse bunu değiştirebilir."
    public virtual void SesCikar() => Console.WriteLine("Miyavvv");
    public void Yuru() => Console.WriteLine("Yürüyor");
}

class Kedi : Hayvan
{
    // override: "Üst sınıftakini değil, benimkini kullan."
    public override void SesCikar() => Console.WriteLine("Miyav");
}

class Kopek : Hayvan
{
    public override void SesCikar() => Console.WriteLine("Hav hav");
}

static class OverrideOrnegi
{
    public static void Goster()
    {
        Console.WriteLine("\n--- 6) Override ---");

        new Hayvan().SesCikar();
        new Kedi().SesCikar();
        new Kopek().SesCikar();
        new Kopek().Yuru(); // override olmayan metotlar üst sınıftan gelir.
    }
}
