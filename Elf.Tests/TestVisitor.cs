using Elf.Harcosok.Elfek;
using Elf.Harcosok.Orkok;
using Elf.Visitors;

namespace Elf.Tests;

/// <summary>
/// Teszt segéd visitor: rögzíti, melyik típusra hívódott a Visit.
/// </summary>
internal sealed class TestVisitor : IHarcosVisitor
{
    /// <summary>A legutóbb meglátogatott harcos típusának neve.</summary>
    public string? LatogatottTipus { get; private set; }

    public void Visit(VakmeroElf harcos) => LatogatottTipus = nameof(VakmeroElf);
    public void Visit(UgyesElf harcos) => LatogatottTipus = nameof(UgyesElf);
    public void Visit(BolcsElf harcos) => LatogatottTipus = nameof(BolcsElf);
    public void Visit(VerengzoOrk harcos) => LatogatottTipus = nameof(VerengzoOrk);
    public void Visit(RavaszOrk harcos) => LatogatottTipus = nameof(RavaszOrk);
    public void Visit(OvatosOrk harcos) => LatogatottTipus = nameof(OvatosOrk);
}
