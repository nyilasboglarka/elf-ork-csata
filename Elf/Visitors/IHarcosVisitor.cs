using Elf.Harcosok.Elfek;
using Elf.Harcosok.Orkok;

namespace Elf.Visitors;

/// <summary>
/// Visitor interfész – a látogató tervezési minta alapja.
/// Lehetővé teszi a különböző harcos típusokon végzett műveletek kibővíthetőségét.
/// </summary>
public interface IHarcosVisitor
{
    /// <summary>Vakmerő elfet látogat meg.</summary>
    void Visit(VakmeroElf harcos);

    /// <summary>Ügyes elfet látogat meg.</summary>
    void Visit(UgyesElf harcos);

    /// <summary>Bölcs elfet látogat meg.</summary>
    void Visit(BolcsElf harcos);

    /// <summary>Vérengző orkot látogat meg.</summary>
    void Visit(VerengzoOrk harcos);

    /// <summary>Ravasz orkot látogat meg.</summary>
    void Visit(RavaszOrk harcos);

    /// <summary>Óvatos orkot látogat meg.</summary>
    void Visit(OvatosOrk harcos);
}