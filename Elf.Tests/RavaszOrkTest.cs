using Elf.Exceptions;
using Elf.Harcosok.Elfek;
using Elf.Harcosok.Orkok;

namespace Elf.Tests;

/// <summary>Ravasz ork osztály egységtesztjei.</summary>
[TestClass]
public sealed class RavaszOrkTest
{
    private const string BasicNev = "TesztRavasz";

    #region Konstruktor

    [TestMethod]
    public void Konstruktor_AlapErtekek_HelyesenBeallitva()
    {
        // Arrange & Act
        RavaszOrk ork = new RavaszOrk(BasicNev);

        // Assert
        Assert.AreEqual(BasicNev, ork.Nev);
        Assert.AreEqual(90, ork.Eletero);
        Assert.AreEqual(20, ork.Pajzs);
        Assert.AreEqual(0, ork.Kincs);
    }

    #endregion

    #region Harcol – Sebzés

    [TestMethod]
    public void Harcol_VakmeroElfTamadja_SebzesHelyesen()
    {
        // Arrange 
        RavaszOrk ork = new RavaszOrk(BasicNev);
        VakmeroElf elf = new VakmeroElf("Elf");

        // Act
        elf.Harcol(ork);

        // Assert
        Assert.AreEqual(80, ork.Eletero);
    }

    [TestMethod]
    public void Harcol_BolcsElfTamadja_NagyPajzsMiattNemSebzodik()
    {
        // Arrange 
        RavaszOrk ork = new RavaszOrk(BasicNev);
        BolcsElf elf = new BolcsElf("Elf");

        // Act
        elf.Harcol(ork);

        // Assert
        Assert.AreEqual(90, ork.Eletero); 
    }

    [TestMethod]
    public void Harcol_RavaszOrkTamad_EleteroHelyesenCsokken()
    {
        // Arrange
        RavaszOrk ork = new RavaszOrk(BasicNev);
        BolcsElf elf = new BolcsElf("Elf");

        // Act
        ork.Harcol(elf);

        // Assert
        Assert.AreEqual(55, elf.Eletero); 
    }

    [TestMethod]
    public void Harcol_HalottOrkTamad_HarcosMarHalottExceptiontDob()
    {
        // Arrange 
        RavaszOrk ork = new RavaszOrk(BasicNev);
        VakmeroElf elf = new VakmeroElf("Elf");
        for (int i = 0; i < 9; i++) elf.Harcol(ork);
        Assert.IsTrue(ork.MegHalte());

        // Act & Assert
        Assert.ThrowsException<HarcosMarHalottException>(() => ork.Harcol(elf));
    }

    #endregion

    #region Accept

    [TestMethod]
    public void Accept_VisitorMeghivo_HelytipusralHivjaAVisitort()
    {
        // Arrange
        RavaszOrk ork = new RavaszOrk(BasicNev);
        TestVisitor visitor = new TestVisitor();

        // Act
        ork.Accept(visitor);

        // Assert
        Assert.AreEqual(nameof(RavaszOrk), visitor.LatogatottTipus);
    }

    #endregion
}