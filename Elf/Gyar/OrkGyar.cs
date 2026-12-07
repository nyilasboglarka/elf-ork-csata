using Elf.Exceptions;
using Elf.Harcosok;
using Elf.Harcosok.Orkok;

namespace Elf.Gyar;

/// <summary>
/// Orkokat létrehozó gyár. Típusjelölők: "v" = vérengző, "r" = ravasz, "o" = óvatos.
/// </summary>
public class OrkGyar : HarcosGyar
{
    /// <summary>
    /// Létrehoz egy orkot a megadott névvel és típussal.
    /// </summary>
    /// <param name="nev">Az ork neve.</param>
    /// <param name="tipus">"v" = vérengző, "r" = ravasz, "o" = óvatos.</param>
    /// <returns>Az új ork példánya.</returns>
    /// <exception cref="ErvenytelenTipusException">Ha a típus ismeretlen.</exception>
    public override Harcos Letrehoz(string nev, string tipus)
    {
        return tipus switch
        {
            "v" => new VerengzoOrk(nev),
            "r" => new RavaszOrk(nev),
            "o" => new OvatosOrk(nev),
            _ => throw new ErvenytelenTipusException(tipus)
        };
    }
}