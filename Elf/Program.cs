using Elf;
using Elf.Csata;
using Elf.Harcosok;
using Elf.Harcosok.Elfek;
using Elf.Harcosok.Orkok;

string fajlNev = "harcosok.txt";

// Ha nem létezik a fájl, létrehozunk egy alapértelmezett példát
if (!File.Exists(fajlNev))
{
    File.WriteAllLines(fajlNev, new[]
    {
        "Falánk o v 7",
        "Sudár e u",
        "Köpcös o v 4",
        "Nyúlánk e v",
        "Gonosz o r 10",
        "Bölcsike e b"
    });
    Console.WriteLine($"'{fajlNev}' nem található, mintafájl létrehozva.");
}

try
{
    FajlKezelo kezelo = new FajlKezelo(fajlNev);
    List<Harcos> harcosok = kezelo.HarcosokBetolt();

    Csata csata = new Csata();

    foreach (Harcos h in harcosok)
    {
        if (h is Elf.Harcosok.Elfek.Elf elf)
        {
            csata.ElfetHozzaad(elf);
            Console.WriteLine($"Elf csapathoz adva: {elf.Nev}");
        }
        else if (h is Ork ork)
        {
            csata.OrkotHozzaad(ork);
            Console.WriteLine($"Ork csapathoz adva: {ork.Nev}");
        }
    }

    Console.WriteLine();
    csata.Elindit();
}
catch (Exception ex)
{
    Console.WriteLine($"Hiba: {ex.Message}");
}