using Elf.Harcosok;

namespace Elf.Gyar;

/// <summary>
/// Absztrakt gyár a harcosok létrehozásához (Abstract Factory / Template Method minta).
/// </summary>
public abstract class HarcosGyar
{
    /// <summary>
    /// Létrehoz egy harcost a megadott névvel és típussal.
    /// </summary>
    /// <param name="nev">A harcos neve.</param>
    /// <param name="tipus">A típust jelölő karakter(ek).</param>
    /// <returns>Az új harcos példánya.</returns>
    public abstract Harcos Letrehoz(string nev, string tipus);
}
