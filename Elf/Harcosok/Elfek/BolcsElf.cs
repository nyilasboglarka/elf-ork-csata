using Elf.Visitors;

namespace Elf.Harcosok.Elfek;

/// <summary>
/// Bölcs elf: max 60 ÉP, 10 támadás, 10 pajzs.
/// Gyógyuláskor minden kincsét elixírre váltja, majd amennyire lehet, feltölti az életerejét.
/// </summary>
public class BolcsElf : Elf
{
    private const int Tamadoertek = 10;

    /// <summary>Bölcs elf konstruktora.</summary>
    /// <param name="nev">Az elf neve.</param>
    public BolcsElf(string nev) : base(nev, 60, 10) { }

    /// <inheritdoc/>
    protected override int Tamad(Harcos ellenfel) => Tamadoertek;

    /// <inheritdoc/>
    public override void Gyogyul()
    {
        Elixir += Kincs;
        Kincs = 0;

        while (Eletero < EleteroMax && Elixir > 0)
        {
            Eletero++;
            Elixir--;
        }
    }

    /// <inheritdoc/>
    public override void Accept(IHarcosVisitor visitor) => visitor.Visit(this);
}