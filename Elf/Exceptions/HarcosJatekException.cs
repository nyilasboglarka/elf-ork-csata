namespace Elf.Exceptions;

/// <summary>
/// Az alap kivételosztály
/// </summary>
public class HarcosJatekException : Exception
{
    /// <summary>Alap kivételosztály  konstruktora.</summary>
    public HarcosJatekException(string message) : base(message) { }
}
