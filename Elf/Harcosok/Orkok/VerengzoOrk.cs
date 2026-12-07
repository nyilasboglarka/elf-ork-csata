using Elf.Visitors;

namespace Elf.Harcosok.Orkok;

/// <summary>Vérengző ork: max 100 ÉP, 30 támadás, 5 pajzs.</summary>
public class VerengzoOrk : Ork
{
    private const int Tamadoertek = 30;

    /// <summary>Vérengző ork konstruktora.</summary>
    /// <param name="nev">Az ork neve.</param>
    public VerengzoOrk(string nev) : base(nev, 100, 5) { }

    /// <inheritdoc/>
    protected override int Tamad(Harcos ellenfel) => Tamadoertek;

    /// <inheritdoc/>
    public override void Accept(IHarcosVisitor visitor) => visitor.Visit(this);
}