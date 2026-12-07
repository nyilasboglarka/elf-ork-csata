using Elf.Exceptions;
using Elf.Visitors;

namespace Elf.Harcosok;

/// <summary>
/// Az összes harcos absztrakt ősosztálya.
/// A <see cref="Harcol"/> a sablonfüggvény (template method): rögzíti a küzdelem vázát,
/// az egyes lépéseket (<see cref="Tamad"/>, <see cref="Sebzodik"/>, <see cref="Loot"/>)
/// a leszármazottak töltik ki.
/// </summary>
public abstract class Harcos
{
    /// <summary>A harcos neve.</summary>
    public string Nev { get; protected set; }

    /// <summary>A harcos aktuális életereje.</summary>
    public int Eletero { get; protected set; }

    /// <summary>A harcos pajzsának értéke.</summary>
    public int Pajzs { get; protected set; }

    /// <summary>A harcos által birtokolt kincs mennyisége.</summary>
    public int Kincs { get; protected set; }

    /// <summary>Harcos konstruktora.</summary>
    /// <param name="nev">A harcos neve.</param>
    /// <param name="eletero">Kezdeti életerő (= maximum).</param>
    /// <param name="pajzs">Pajzs értéke.</param>
    protected Harcos(string nev, int eletero, int pajzs)
    {
        Nev = nev;
        Eletero = eletero;
        Pajzs = pajzs;
        Kincs = 0;
    }

    /// <summary>
    /// A harcos típusától függő nyers támadóérték (a pajzs levonása előtt).
    /// </summary>
    /// <param name="ellenfel">A megtámadott harcos.</param>
    /// <returns>A nyers sebzés értéke.</returns>
    protected abstract int Tamad(Harcos ellenfel);

    /// <summary>Elszenved egy nyers sebzést (a pajzs levonása az alosztályban történik).</summary>
    /// <param name="ertek">A nyers sebzés értéke.</param>
    protected abstract void Sebzodik(int ertek);

    /// <summary>Lootol egy legyőzött ellenfelet (kincsét elveszi).</summary>
    /// <param name="ellenfel">A legyőzött harcos.</param>
    protected abstract void Loot(Harcos ellenfel);

    /// <summary>
    /// Sablonfüggvény: megküzd egy ellenféllel. Először a hívó támad, ha az ellenfél meghal, lootol.
    /// Ha a hívó már halott, <see cref="HarcosMarHalottException"/> kivételt dob.
    /// Ha az ellenfél már halott, nem történik semmi.
    /// </summary>
    /// <param name="ellenfel">A cél harcos.</param>
    /// <exception cref="HarcosMarHalottException">Ha ez a harcos már halott.</exception>
    public void Harcol(Harcos ellenfel)
    {
        if (MegHalte())
        {
            throw new HarcosMarHalottException(Nev);
        }

        if (ellenfel.MegHalte())
        {
            return;
        }

        int sebzes = Tamad(ellenfel);
        ellenfel.Sebzodik(sebzes);

        if (ellenfel.MegHalte())
        {
            Loot(ellenfel);
        }
    }

    /// <summary>Megadja, hogy a harcos meghalt-e (életerő ≤ 0).</summary>
    /// <returns><c>true</c>, ha az életerő nulla vagy kevesebb.</returns>
    public bool MegHalte() => Eletero <= 0;

    /// <summary>Visitor minta Accept metódusa.</summary>
    /// <param name="visitor">A látogató példánya.</param>
    public abstract void Accept(IHarcosVisitor visitor);
}