namespace Elf.Exceptions;

/// <summary>
/// Fájl betöltési hiba esetén dobandó kivétel.
/// </summary>
public class FajlBetoltesiException : HarcosJatekException
{
    /// <summary>Fájl betöltési kivétel konstruktora.</summary>
    /// <param name="uzenet">A hiba leírása.</param>
    public FajlBetoltesiException(string uzenet)
        : base("Fájl betöltési hiba: "+uzenet) { }
}

