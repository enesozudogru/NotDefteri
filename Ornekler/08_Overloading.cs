namespace Ornekler;

// Aynı isim, farklı parametreler. Hangisinin çalışacağına verdiğin değerler karar verir.
class HesapMakinesi
{
    public int Topla(int a, int b) => a + b;

    public int Topla(int a, int b, int c) => a + b + c;

    public double Topla(double a, double b) => a + b;
}

static class OverloadingOrnegi
{
    public static void Goster()
    {
        Console.WriteLine("\n--- 8) Method Overloading ---");

        var hesap = new HesapMakinesi();
        Console.WriteLine(hesap.Topla(2, 3));
        Console.WriteLine(hesap.Topla(2, 3, 4));
        Console.WriteLine(hesap.Topla(2.5, 3.1));
    }
}
