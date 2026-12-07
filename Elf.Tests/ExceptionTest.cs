using Elf.Exceptions;

namespace Elf.Tests;

/// <summary>A saját kivételosztályok egységtesztjei.</summary>
[TestClass]
public sealed class ExceptionTest
{
    [TestMethod]
    public void HarcosJatekException_Uzenet_TartalmazzaAzUzenetet()
    {
        // Arrange & Act
        HarcosJatekException kivetel = new HarcosJatekException("teszt üzenet");

        // Assert
        Assert.AreEqual("teszt üzenet", kivetel.Message);
    }

    [TestMethod]
    public void ErvenytelenTipusException_Tipus_TartalmazzaATipust()
    {
        // Arrange & Act
        ErvenytelenTipusException kivetel = new ErvenytelenTipusException("x");

        // Assert
        StringAssert.Contains(kivetel.Message, "x");
    }

    [TestMethod]
    public void ErvenytelenTipusException_HarcosJatekExceptionLeszarmazott()
    {
        // Arrange & Act
        ErvenytelenTipusException kivetel = new ErvenytelenTipusException("x");

        // Assert
        Assert.IsInstanceOfType<HarcosJatekException>(kivetel);
    }

    [TestMethod]
    public void FajlBetoltesiException_Uzenet_TartalmazzaAzUzenetet()
    {
        // Arrange & Act
        FajlBetoltesiException kivetel = new FajlBetoltesiException("nincs fájl");

        // Assert
        StringAssert.Contains(kivetel.Message, "nincs fájl");
    }

    [TestMethod]
    public void HarcosMarHalottException_Nev_TartalmazzaANevet()
    {
        // Arrange & Act
        HarcosMarHalottException kivetel = new HarcosMarHalottException("Sudár");

        // Assert
        StringAssert.Contains(kivetel.Message, "Sudár");
    }
}