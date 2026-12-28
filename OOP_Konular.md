# Nesne Yönelimli Programlama: Temel Konular

Önce iki kelime: **Sınıf** kalıptır (kurabiye kalıbı), **nesne** o kalıptan çıkan şeydir (kurabiye).

Örnekleri çalıştırmak için proje klasöründe: `dotnet run --project Ornekler`

## 1. Interface (Arayüz)
- Bir **sözleşmedir**: sınıfın *ne* yapacağını söyler, *nasıl* yapacağını söylemez.
- Günlük hayattan: priz. Fişi uyan her cihaz takılabilir.
- Kod: `Ornekler/01_Interface.cs` (`Odev` ve `AlisverisListesi` ikisi de `Yazdir()` yazmak zorunda)

## 2. Inheritance (Kalıtım)
- Bir sınıf, başka sınıfın özellik ve metotlarını **hazır alır**.
- Günlük hayattan: çocuğun göz rengini ailesinden alması.
- Kod: `Ornekler/02_Kalitim.cs` (`Ogrenci : Kisi`)

## 3. Abstract Class (Soyut Sınıf)
- **Yarım taslaktır**: kendisinden nesne üretilemez, alt sınıflar tamamlar.
- Günlük hayattan: "şekil" diye bir şey çizemezsin; kare ya da daire çizersin.
- Interface'ten farkı: hazır kod da içerebilir; bir sınıf tek sınıftan miras alır ama birçok interface uygulayabilir.
- Kod: `Ornekler/03_SoyutSinif.cs`

## 4. Constructor (Yapıcı Metot)
- Nesne oluşturulurken (`new`) **otomatik çalışır**, başlangıç değerlerini verir.
- Adı sınıfla aynıdır, dönüş tipi yoktur.
- Günlük hayattan: yeni telefonun fabrika ayarlarıyla gelmesi.
- Kod: `Ornekler/04_Constructor.cs`

## 5. base
- Alt sınıftan **üst sınıfa** ulaşmayı sağlar.
- `: base(...)` üst sınıfın constructor'ını, `base.Metot()` üst sınıfın metodunu çağırır.
- Günlük hayattan: "Önce ailemin tarifini yapayım, sonra üstüne kendi sosumu ekleyeyim."
- Kod: `Ornekler/05_Base.cs`

## 6. Override
- Üst sınıftaki metodu alt sınıfta **yeniden yazmaktır**.
- Üstte `virtual` (veya `abstract`), altta `override` yazılır.
- Günlük hayattan: her hayvan ses çıkarır ama kedi "miyav", köpek "hav" der.
- Kod: `Ornekler/06_Override.cs`

## 7. Property (Özellik)
- Veriye **kontrollü erişim** sağlar: `get` okur, `set` değiştirir.
- Günlük hayattan: banka gişesi. Kasaya elini sokamazsın, görevli kontrol eder.
- Kod: `Ornekler/07_Property.cs` (puan 0-100 dışındaysa kabul edilmez)

## 8. Method Overloading (Metot Aşırı Yükleme)
- **Aynı isimli** metodun farklı parametrelerle birkaç kez yazılmasıdır.
- Parametre sayısı veya tipi farklı olmalı; sadece dönüş tipini değiştirmek yetmez.
- Günlük hayattan: "ödeme yap": nakitle, kartla, telefonla.
- Kod: `Ornekler/08_Overloading.cs`

## Sık karıştırılanlar

| | Override | Overloading |
|---|---|---|
| Nerede? | Üst ve alt sınıf arasında | Genelde aynı sınıfta |
| İsim | Aynı | Aynı |
| Parametreler | Aynı | Farklı |

