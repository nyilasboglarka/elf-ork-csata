using Elf.Exceptions;
using Elf.Gyar;
using Elf.Harcosok;
using Elf.Harcosok.Orkok;

namespace Elf;

/// <summary>
/// Fájlkezelő osztály: szövegfájlból olvassa be a harcosokat.
/// Formátum soronként: [név] [faj: e|o] [típus] [kincs – csak orkoknál]
/// </summary>
public class FajlKezelo
{
    private readonly string _fajlNev;
    private readonly ElfGyar _elfGyar;
    private readonly OrkGyar _orkGyar;

    /// <summary>A betöltendő fájl neve.</summary>
    public string FajlNev => _fajlNev;

    /// <summary>Fájlkezelő konstruktora.</summary>
    /// <param name="fajlNev">A betöltendő fájl elérési útja.</param>
    public FajlKezelo(string fajlNev)
    {
        _fajlNev = fajlNev;
        _elfGyar = new ElfGyar();
        _orkGyar = new OrkGyar();
    }

    /// <summary>
    /// Betölti a harcosokat a szövegfájlból.
    /// </summary>
    /// <returns>A beolvasott harcosok listája.</returns>
    /// <exception cref="FajlBetoltesiException">Ha a fájl nem található.</exception>
    public List<Harcos> HarcosokBetolt()
    {
        if (!File.Exists(_fajlNev))
        {
            throw new FajlBetoltesiException($"A fájl nem található: {_fajlNev}");
        }

        List<Harcos> harcosok = new List<Harcos>();
        string[] sorok = File.ReadAllLines(_fajlNev);

        foreach (string sor in sorok)
        {
            string trimelt = sor.Trim();
            if (string.IsNullOrWhiteSpace(trimelt)) continue;

            string[] mezok = trimelt.Split(' ');

            string nev = mezok[0];
            string faj = mezok[1];   // "e" = elf, "o" = ork
            string tipus = mezok[2]; // elf: v/u/b; ork: v/r/o

            if (faj == "e")
            {
                Harcos harcos = _elfGyar.Letrehoz(nev, tipus);
                harcosok.Add(harcos);
            }
            else if (faj == "o")
            {
                Harcos harcos = _orkGyar.Letrehoz(nev, tipus);
                int kincs = int.Parse(mezok[3]);
                ((Ork)harcos).SetKezdoKincs(kincs);
                harcosok.Add(harcos);
            }
        }

        return harcosok;
    }
}
