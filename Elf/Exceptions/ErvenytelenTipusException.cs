namespace Elf.Exceptions;

/// <summary>
/// Érvénytelen harcos típus esetén dobandó kivétel.
/// </summary>
public class ErvenytelenTipusException : HarcosJatekException
{
    /// <summary>Érvénytelen típus kivétel konstruktora.</summary>
    /// <param name="tipus">Az érvénytelen típus jelölője.</param>
    public ErvenytelenTipusException(string tipus)
        : base("Érvénytelen harcos típus: "+ tipus) { }
}