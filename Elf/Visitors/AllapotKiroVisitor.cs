using Elf.Harcosok.Elfek;
using Elf.Harcosok.Orkok;

namespace Elf.Visitors;

/// <summary>
/// Látogató, amely kiírja egy harcos aktuális állapotát a konzolra.
/// </summary>
public class AllapotKiroVisitor : IHarcosVisitor
{
    /// <inheritdoc/>
    public void Visit(VakmeroElf harcos)
    {
        Console.WriteLine(
            $"[VakmerőElf] {harcos.Nev}: ÉP={harcos.Eletero}, Pajzs={harcos.Pajzs}, " +
            $"Kincs={harcos.Kincs}, Elixír={harcos.Elixir}");
    }

    /// <inheritdoc/>
    public void Visit(UgyesElf harcos)
    {
        Console.WriteLine(
            $"[ÜgyesElf] {harcos.Nev}: ÉP={harcos.Eletero}, Pajzs={harcos.Pajzs}, " +
            $"Kincs={harcos.Kincs}, Elixír={harcos.Elixir}");
    }

    /// <inheritdoc/>
    public void Visit(BolcsElf harcos)
    {
        Console.WriteLine(
            $"[BölcsElf] {harcos.Nev}: ÉP={harcos.Eletero}, Pajzs={harcos.Pajzs}, " +
            $"Kincs={harcos.Kincs}, Elixír={harcos.Elixir}");
    }

    /// <inheritdoc/>
    public void Visit(VerengzoOrk harcos)
    {
        Console.WriteLine(
            $"[VérengzőOrk] {harcos.Nev}: ÉP={harcos.Eletero}, Pajzs={harcos.Pajzs}, Kincs={harcos.Kincs}");
    }

    /// <inheritdoc/>
    public void Visit(RavaszOrk harcos)
    {
        Console.WriteLine(
            $"[RavaszOrk] {harcos.Nev}: ÉP={harcos.Eletero}, Pajzs={harcos.Pajzs}, Kincs={harcos.Kincs}");
    }

    /// <inheritdoc/>
    public void Visit(OvatosOrk harcos)
    {
        Console.WriteLine(
            $"[ÓvatosOrk] {harcos.Nev}: ÉP={harcos.Eletero}, Pajzs={harcos.Pajzs}, Kincs={harcos.Kincs}");
    }
}