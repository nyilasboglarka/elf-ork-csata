using Elf.Visitors;

namespace Elf.Harcosok.Orkok;

/// <summary>Ravasz ork: max 90 ÉP, 15 támadás, 20 pajzs.</summary>
public class RavaszOrk : Ork
{
    private const int Tamadoertek = 15;

    /// <summary>Ravasz ork konstruktora.</summary>
    /// <param name="nev">Az ork neve.</param>
    public RavaszOrk(string nev) : base(nev, 90, 20) { }

    /// <inheritdoc/>
    protected override int Tamad(Harcos ellenfel) => Tamadoertek;

    /// <inheritdoc/>
    public override void Accept(IHarcosVisitor visitor) => visitor.Visit(this);
}