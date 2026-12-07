using Elf.Exceptions;
using Elf.Harcosok.Elfek;
using Elf.Harcosok.Orkok;

namespace Elf.Tests;

/// <summary>Óvatos ork osztály egységtesztjei.</summary>
[TestClass]
public sealed class OvatosOrkTest
{
    private const string BasicNev = "TesztOvatos";

    #region Konstruktor

    [TestMethod]
    public void Konstruktor_AlapErtekek_HelyesenBeallitva()
    {
        // Arrange & Act
        OvatosOrk ork = new OvatosOrk(BasicNev);

        // Assert
        Assert.AreEqual(BasicNev, ork.Nev);
        Assert.AreEqual(80, ork.Eletero);
        Assert.AreEqual(15, ork.Pajzs);
        Assert.AreEqual(0, ork.Kincs);
    }

    #endregion

    #region Harcol – Sebzés

    [TestMethod]
    public void Harcol_BolcsElfTamadja_KisebbSebzesMintPajzs_NemSebzodik()
    {
        // Arrange 
        OvatosOrk ork = new OvatosOrk(BasicNev);
        BolcsElf elf = new BolcsElf("Elf");

        // Act
        elf.Harcol(ork);

        // Assert
        Assert.AreEqual(80, ork.Eletero);
    }

    [TestMethod]
    public void Harcol_VakmeroElfTamadja_SebzesHelyesen()
    {
        // Arrange 
        OvatosOrk ork = new OvatosOrk(BasicNev);
        VakmeroElf elf = new VakmeroElf("Elf");

        // Act
        elf.Harcol(ork);

        // Assert
        Assert.AreEqual(65, ork.Eletero);
    }

    [TestMethod]
    public void Harcol_OvatosOrkTamad_EleteroHelyesenCsokken()
    {
        // Arrange
        OvatosOrk ork = new OvatosOrk(BasicNev);
        BolcsElf elf = new BolcsElf("Elf");

        // Act
        ork.Harcol(elf);

        // Assert
        Assert.AreEqual(60, elf.Eletero);
    }

    [TestMethod]
    public void Harcol_HalottOrkTamad_HarcosMarHalottExceptiontDob()
    {
        // Arrange
        OvatosOrk ork = new OvatosOrk(BasicNev);
        VakmeroElf elf = new VakmeroElf("Elf");
        while (!ork.MegHalte()) elf.Harcol(ork);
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
        OvatosOrk ork = new OvatosOrk(BasicNev);
        TestVisitor visitor = new TestVisitor();

        // Act
        ork.Accept(visitor);

        // Assert
        Assert.AreEqual(nameof(OvatosOrk), visitor.LatogatottTipus);
    }

    #endregion
}