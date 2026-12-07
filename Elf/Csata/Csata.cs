using Elf.Harcosok.Orkok;
using Elf.Visitors;

namespace Elf.Csata;

/// <summary>
/// A csata szimulációját irányító osztály. Elfek és orkok csapatát kezeli,
/// menetenként szimulálja a küzdelmet, és minden menet után kiírja az életben maradtakat.
/// </summary>
public class Csata
{
    private readonly List<Harcosok.Elfek.Elf> _elfCsapat = new();
    private readonly List<Ork> _orkCsapat = new();

    /// <summary>Hozzáad egy elfet az elf csapathoz.</summary>
    /// <param name="elf">A hozzáadandó elf.</param>
    public void ElfetHozzaad(Harcosok.Elfek.Elf elf) => _elfCsapat.Add(elf);

    /// <summary>Hozzáad egy orkot az ork csapathoz.</summary>
    /// <param name="ork">A hozzáadandó ork.</param>
    public void OrkotHozzaad(Ork ork) => _orkCsapat.Add(ork);

    /// <summary>
    /// Elindítja a csata szimulációját. A csata addig tart, amíg az egyik csapat összes tagja meg nem hal.
    /// </summary>
    public void Elindit()
    {
        AllapotKiroVisitor visitor = new AllapotKiroVisitor();

        while (VanEloElf() && VanEloOrk())
        {
            foreach (Harcosok.Elfek.Elf elf in _elfCsapat)
            {
                if (elf.MegHalte())
                {
                    continue;
                }

                Ork? celOrk = ElsoEloOrk();
                if (celOrk == null)
                {
                    break;
                }

                elf.Harcol(celOrk);

                if (!celOrk.MegHalte())
                {
                    celOrk.Harcol(elf);
                }

                if (!elf.MegHalte())
                {
                    elf.Gyogyul();
                }
            }

            KiirAllapot(visitor);
            
        }

        KiirGyoztes();
    }

    /// <summary>Megadja, hogy van-e még élő elf.</summary>
    /// <returns><c>true</c>, ha van élő elf.</returns>
    public bool VanEloElf() => _elfCsapat.Any(e => !e.MegHalte());

    /// <summary>Megadja, hogy van-e még élő ork.</summary>
    /// <returns><c>true</c>, ha van élő ork.</returns>
    public bool VanEloOrk() => _orkCsapat.Any(o => !o.MegHalte());

    private Ork? ElsoEloOrk() => _orkCsapat.FirstOrDefault(o => !o.MegHalte());

    private void KiirAllapot(AllapotKiroVisitor visitor)
    { 

        Console.WriteLine("Életben maradt elfek:");
        foreach (Harcosok.Elfek.Elf elf in _elfCsapat.Where(e => !e.MegHalte()))
        {
            elf.Accept(visitor);
        }

        Console.WriteLine("Életben maradt orkok:");
        foreach (Ork ork in _orkCsapat.Where(o => !o.MegHalte()))
        {
            ork.Accept(visitor);
        }

        Console.WriteLine();
    }

    private void KiirGyoztes()
    {
        if (VanEloElf())
        {
            Console.WriteLine("Az elfek győztek!");
        }
        else if (VanEloOrk())
        {
            Console.WriteLine("Az orkok győztek!");
        }
        else
        {
            Console.WriteLine("Döntetlen – mindenki elesett!");
        }
    }
}