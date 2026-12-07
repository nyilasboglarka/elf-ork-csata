using Elf.Exceptions;
using Elf.Gyar;
using Elf.Harcosok;
using Elf.Harcosok.Elfek;

namespace Elf.Tests;

/// <summary>ElfGyar osztály egységtesztjei.</summary>
[TestClass]
public sealed class ElfGyarTest
{
    private static readonly ElfGyar BasicGyar = new ElfGyar();
    private const string BasicNev = "TesztNev";

    #region Letrehoz

    [TestMethod]
    public void Letrehoz_VakmeroTipus_VakmeroElfetAdVissza()
    {
        // Arrange & Act
        Harcos eredmeny = BasicGyar.Letrehoz(BasicNev, "v");

        // Assert
        Assert.IsInstanceOfType<VakmeroElf>(eredmeny);
    }

    [TestMethod]
    public void Letrehoz_UgyesTipus_UgyesElfetAdVissza()
    {
        // Arrange & Act
        Harcos eredmeny = BasicGyar.Letrehoz(BasicNev, "u");

        // Assert
        Assert.IsInstanceOfType<UgyesElf>(eredmeny);
    }

    [TestMethod]
    public void Letrehoz_BolcsTipus_BolcsElfetAdVissza()
    {
        // Arrange & Act
        Harcos eredmeny = BasicGyar.Letrehoz(BasicNev, "b");

        // Assert
        Assert.IsInstanceOfType<BolcsElf>(eredmeny);
    }

    [TestMethod]
    public void Letrehoz_ErvenytelenTipus_ErvenytelenTipusExceptiontDob()
    {
        // Arrange & Act & Assert
        Assert.ThrowsException<ErvenytelenTipusException>(
            () => BasicGyar.Letrehoz(BasicNev, "x"));
    }

    [TestMethod]
    public void Letrehoz_UresTipus_ErvenytelenTipusExceptiontDob()
    {
        // Arrange & Act & Assert
        Assert.ThrowsException<ErvenytelenTipusException>(
            () => BasicGyar.Letrehoz(BasicNev, ""));
    }

    [TestMethod]
    public void Letrehoz_HelyesTipus_NevHelyesenBeallitva()
    {
        // Arrange & Act
        Harcos eredmeny = BasicGyar.Letrehoz("SajatNev", "v");

        // Assert
        Assert.AreEqual("SajatNev", eredmeny.Nev);
    }

    #endregion
}