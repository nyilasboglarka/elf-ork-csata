namespace Elf.Exceptions;

/// <summary>
/// Akkor dobandó, ha egy már halott harcos próbál harcolni.
/// </summary>
public class HarcosMarHalottException : HarcosJatekException
{
    /// <summary>Halott harcos kivétel konstruktora.</summary>
    /// <param name="nev">A halott harcos neve.</param>
    public HarcosMarHalottException(string nev)
        : base("A harcos már halott: "+nev) { }
}
