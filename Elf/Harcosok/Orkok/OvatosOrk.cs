using Elf.Visitors;

namespace Elf.Harcosok.Orkok;

/// <summary>Óvatos ork: max 80 ÉP, 10 támadás, 15 pajzs.</summary>
public class OvatosOrk : Ork
{
    private const int Tamadoertek = 10;

    /// <summary>Óvatos ork konstruktora.</summary>
    /// <param name="nev">Az ork neve.</param>
    public OvatosOrk(string nev) : base(nev, 80, 15) { }

    /// <inheritdoc/>
    protected override int Tamad(Harcos ellenfel) => Tamadoertek;

    /// <inheritdoc/>
    public override void Accept(IHarcosVisitor visitor) => visitor.Visit(this);
}