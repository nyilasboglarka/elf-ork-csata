using Elf.Exceptions;
using Elf.Harcosok;
using Elf.Harcosok.Elfek;

namespace Elf.Gyar;

/// <summary>
/// Elfeket létrehozó gyár. Típusjelölők: "v" = vakmerő, "u" = ügyes, "b" = bölcs.
/// </summary>
public class ElfGyar : HarcosGyar
{
    /// <summary>
    /// Létrehoz egy elfet a megadott névvel és típussal.
    /// </summary>
    /// <param name="nev">Az elf neve.</param>
    /// <param name="tipus">"v" = vakmerő, "u" = ügyes, "b" = bölcs.</param>
    /// <returns>Az új elf példánya.</returns>
    /// <exception cref="ErvenytelenTipusException">Ha a típus ismeretlen.</exception>
    public override Harcos Letrehoz(string nev, string tipus)
    {
        return tipus switch
        {
            "v" => new VakmeroElf(nev),
            "u" => new UgyesElf(nev),
            "b" => new BolcsElf(nev),
            _ => throw new ErvenytelenTipusException(tipus)
        };
    }
}
