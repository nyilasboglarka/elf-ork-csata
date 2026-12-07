using Elf.Visitors;

namespace Elf.Harcosok.Orkok;

/// <summary>
/// Az orkok absztrakt ősosztálya.
/// </summary>
public abstract class Ork : Harcos
{
    /// <summary>Az ork maximális életereje.</summary>
    public int EleteroMax { get; }

    /// <summary>Ork konstruktora.</summary>
    /// <param name="nev">Az ork neve.</param>
    /// <param name="eleteroMax">Maximális (és kezdeti) életerő.</param>
    /// <param name="pajzs">Pajzs értéke.</param>
    protected Ork(string nev, int eleteroMax, int pajzs)
        : base(nev, eleteroMax, pajzs)
    {
        EleteroMax = eleteroMax;
    }

    /// <summary>
    /// Az ork odaadja a kincsét (ha meghal): visszaadja az értékét, majd nullázza.
    /// </summary>
    /// <returns>Az átadott kincs mennyisége.</returns>
    public int KincsetAd()
    {
        int atadott = Kincs;
        Kincs = 0;
        return atadott;
    }

    /// <summary>Beállítja az ork kezdeti kincsét (fájlból való beolvasáshoz).</summary>
    /// <param name="kincs">A kezdeti kincs értéke.</param>
    public void SetKezdoKincs(int kincs)
    {
        Kincs = kincs;
    }

    /// <summary>
    /// Sebzés elszenvedése: az ellenfél nyers értékéből levonódik a pajzs,
    /// a különbség csökkenti az életerőt.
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
    /// Lootol: egy megölt ellenfél kincsét átveszi.
    /// </summary>
    /// <param name="ellenfel">A legyőzött harcos.</param>
    protected override void Loot(Harcos ellenfel)
    {
        if (ellenfel is Ork ork)
        {
            Kincs += ork.KincsetAd();
        }
        else if (ellenfel is Elfek.Elf elf)
        {
            // Az elf kincsét elvesszük; az elf Kincs property-je protected set,
            // az ork nem hívhat KincsetAd()-ot, ezért a kincs értékét olvassuk le.
            Kincs += elf.Kincs;
        }
    }

    /// <inheritdoc/>
    public abstract override void Accept(IHarcosVisitor visitor);
}