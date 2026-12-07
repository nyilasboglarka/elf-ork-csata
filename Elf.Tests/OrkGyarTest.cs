using Elf.Exceptions;
using Elf.Gyar;
using Elf.Harcosok;
using Elf.Harcosok.Orkok;

namespace Elf.Tests;

/// <summary>OrkGyar osztály egységtesztjei.</summary>
[TestClass]
public sealed class OrkGyarTest
{
    private static readonly OrkGyar BasicGyar = new OrkGyar();
    private const string BasicNev = "TesztOrk";

    #region Letrehoz

    [TestMethod]
    public void Letrehoz_VerengzoTipus_VerengzoOrkotAdVissza()
    {
        // Arrange & Act
        Harcos eredmeny = BasicGyar.Letrehoz(BasicNev, "v");

        // Assert
        Assert.IsInstanceOfType<VerengzoOrk>(eredmeny);
    }

    [TestMethod]
    public void Letrehoz_RavaszTipus_RavaszOrkotAdVissza()
    {
        // Arrange & Act
        Harcos eredmeny = BasicGyar.Letrehoz(BasicNev, "r");

        // Assert
        Assert.IsInstanceOfType<RavaszOrk>(eredmeny);
    }

    [TestMethod]
    public void Letrehoz_OvatosTipus_OvatosOrkotAdVissza()
    {
        // Arrange & Act
        Harcos eredmeny = BasicGyar.Letrehoz(BasicNev, "o");

        // Assert
        Assert.IsInstanceOfType<OvatosOrk>(eredmeny);
    }

    [TestMethod]
    public void Letrehoz_ErvenytelenTipus_ErvenytelenTipusExceptiontDob()
    {
        // Arrange & Act & Assert
        Assert.ThrowsException<ErvenytelenTipusException>(
            () => BasicGyar.Letrehoz(BasicNev, "z"));
    }

    [TestMethod]
    public void Letrehoz_HelyesTipus_NevHelyesenBeallitva()
    {
        // Arrange & Act
        Harcos eredmeny = BasicGyar.Letrehoz("EgyOrkNeve", "v");

        // Assert
        Assert.AreEqual("EgyOrkNeve", eredmeny.Nev);
    }

    #endregion
}