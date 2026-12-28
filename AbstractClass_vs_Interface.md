# Abstract Class ve Interface Farkı

Kısaca:

- **Abstract class:** "Sen **nesin**?" (Araba bir *araçtır*.)
- **Interface:** "Sen **ne yapabilirsin**?" (Elektrikli araba *şarj edilebilir*.)

## Gerçek hayattan benzetme

**Abstract class = yarım hazırlanmış kimlik.**
"Araç" diye tek başına bir şey satın alamazsın; araba ya da motosiklet alırsın.
Ama hepsinin ortak şeyleri vardır: plakası olur, kontağı açılır. Bunlar bir kez yazılır.
Her aracın nasıl hareket ettiği ise farklıdır, onu alt sınıf tamamlar.

**Interface = belge / yetenek.**
"Şarj edilebilir" olmak bir aile bağı değildir. Elektrikli araba da telefon da şarj edilir,
ama biri araç, diğeri değildir. Ortak olan tek şey verdikleri söz: "Beni şarja takabilirsin."

## Fark tablosu

| Soru | Abstract Class | Interface |
|---|---|---|
| Gerçek hayattaki karşılığı | Aile, tür ("araç") | Yetenek, belge ("şarj edilebilir") |
| Bir sınıf kaç tane alabilir? | **Sadece 1** (tek anne kalıbı) | **İstediği kadar** (birden çok belge) |
| Hazır kod verebilir mi? | Evet | Normalde hayır, sadece söz verir * |
| Değişken (field) tutabilir mi? | Evet (plaka) | Hayır |
| Constructor olur mu? | Evet | Hayır |
| `new` ile nesne üretilir mi? | Hayır | Hayır |
| Alt sınıfta `override` gerekir mi? | Evet (`abstract` metotlarda) | Hayır |

\* C# 8 ile interface'e varsayılan metot gövdesi yazılabiliyor, ama başlangıç seviyesinde
"interface sözleşmedir" diye düşünmek yeterli.

## Kod örneği

```csharp
// Birbiriyle alakasız iki şey aynı yeteneğe sahip olabilir.
var araba = new ElektrikliAraba("34 ABC 123");
var telefon = new Telefon();

araba.KontakAc();   // abstract class'tan hazır geldi
araba.HareketEt();  // arabanın kendi yazdığı

ISarjEdilebilir[] prizdekiler = { araba, telefon };
foreach (var cihaz in prizdekiler)
    cihaz.SarjEt();

// NE OLDUĞU: ortak bilgi ve hazır kod burada.
abstract class Arac
{
    public string Plaka;

    public Arac(string plaka) => Plaka = plaka;

    public void KontakAc() => Console.WriteLine($"{Plaka}: kontak açıldı"); // hepsinde aynı

    public abstract void HareketEt(); // her araç kendine göre yazar
}

// NE YAPABİLDİĞİ: sadece söz.
interface ISarjEdilebilir
{
    void SarjEt();
}

// Önce tek sınıf (Arac), sonra istediğin kadar interface.
class ElektrikliAraba : Arac, ISarjEdilebilir
{
    public ElektrikliAraba(string plaka) : base(plaka) { }

    public override void HareketEt() => Console.WriteLine("Sessizce yola çıktı");

    public void SarjEt() => Console.WriteLine("Araba şarj oluyor");
}

// Telefon bir araç değil, ama şarj edilebilir.
class Telefon : ISarjEdilebilir
{
    public void SarjEt() => Console.WriteLine("Telefon şarj oluyor");
}
```

## Hangisini seçmeliyim?

- Sınıflar **aynı ailedense** ve **ortak kod** paylaşacaksa: abstract class.
- **Alakasız** sınıflara aynı yeteneği kazandıracaksan: interface.

Deneme cümlesi: "X bir Y'dir" diyebiliyorsan abstract class, "X şunu yapabilir" diyorsan interface.
