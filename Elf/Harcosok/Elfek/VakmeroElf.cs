using Elf.Visitors;

namespace Elf.Harcosok.Elfek;

/// <summary>
/// Vakmerő elf: max 100 ÉP, 30 támadás, 10 pajzs.
/// Gyógyuláskor az elixírjéből csak annyit használ, hogy életereje ne essen 30 alá.
/// Kincsét soha nem váltja elixírre (így gyakorlatilag nincs miből gyógyulnia).
/// </summary>
public class VakmeroElf : Elf
{
    private const int Tamadoertek = 30;
    private const int GyogyulasKuszob = 30;

    /// <summary>Vakmerő elf konstruktora.</summary>
    /// <param name="nev">Az elf neve.</param>
    public VakmeroElf(string nev) : base(nev, 100, 10) { }

    /// <inheritdoc/>
    protected override int Tamad(Harcos ellenfel) => Tamadoertek;

    /// <inheritdoc/>
    public override void Gyogyul()
    {
        while (Eletero < GyogyulasKuszob && Elixir > 0)
        {
            Eletero++;
            Elixir--;
        }
    }

    /// <inheritdoc/>
    public override void Accept(IHarcosVisitor visitor) => visitor.Visit(this);
}