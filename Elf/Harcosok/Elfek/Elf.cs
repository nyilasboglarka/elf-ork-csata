using Elf.Harcosok.Orkok;

namespace Elf.Harcosok.Elfek;

/// <summary>
/// Az elfek absztrakt ősosztálya.
/// Tartalmazza az elixír kezelését és a gyógyulás sablonát.
/// </summary>
public abstract class Elf : Harcos
{
    /// <summary>Az elf maximális életereje.</summary>
    public int EleteroMax { get; }

    /// <summary>Az elf aktuális életelixír mennyisége.</summary>
    public int Elixir { get; protected set; }

    /// <summary>Elf konstruktora.</summary>
    /// <param name="nev">Az elf neve.</param>
    /// <param name="eleteroMax">Maximális (és kezdeti) életerő.</param>
    /// <param name="pajzs">Pajzs értéke (konstans típusonként).</param>
    protected Elf(string nev, int eleteroMax, int pajzs)
        : base(nev, eleteroMax, pajzs)
    {
        EleteroMax = eleteroMax;
        Elixir = 0;
    }

    /// <summary>
    /// Sebzés elszenvedése: az ellenfél nyers értékéből levonódik a pajzs, a különbség csökkenti az életerőt.
    /// </summary>
    /// <param name="ertek">Nyers sebzés értéke.</param>
    protected override void Sebzodik(int ertek)
    {
        int tenylegesSebzes = ertek - Pajzs;
        if (tenylegesSebzes > 0)
        {
            Eletero -= tenylegesSebzes;
        }
    }

    /// <summary>
    /// Lootol: egy megölt orkból átveszi a kincsét.
    /// </summary>
    /// <param name="ellenfel">A legyőzött harcos (csak Ork esetén releváns).</param>
    protected override void Loot(Harcos ellenfel)
    {
        if (ellenfel is Ork ork)
        {
            Kincs += ork.KincsetAd();
        }
    }

    /// <summary>
    /// Gyógyulási logika – minden elf altípus a saját szabályai szerint implementálja.
    /// </summary>
    public abstract void Gyogyul();
}