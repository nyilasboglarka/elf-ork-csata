using Elf.Visitors;

namespace Elf.Harcosok.Elfek;

/// <summary>
/// Ügyes elf: max 80 ÉP, 20 támadás, 20 pajzs.
/// Gyógyuláskor kincse felét elixírre váltja, majd annyit használ, hogy életereje ne essen 50 alá.
/// </summary>
public class UgyesElf : Elf
{
    private const int Tamadoertek = 20;
    private const int GyogyulasKuszob = 50;

    /// <summary>Ügyes elf konstruktora.</summary>
    /// <param name="nev">Az elf neve.</param>
    public UgyesElf(string nev) : base(nev, 80, 20) { }

    /// <inheritdoc/>
    protected override int Tamad(Harcos ellenfel) => Tamadoertek;

    /// <inheritdoc/>
    public override void Gyogyul()
    {
        if (Kincs > 0)
        {
            int atvaltott = Kincs / 2;
            Elixir += atvaltott;
            Kincs -= atvaltott;
        }

        while (Eletero < GyogyulasKuszob && Elixir > 0)
        {
            Eletero++;
            Elixir--;
        }
    }

    /// <inheritdoc/>
    public override void Accept(IHarcosVisitor visitor) => visitor.Visit(this);
}