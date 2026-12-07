using Elf.Exceptions;
using Elf.Harcosok.Elfek;
using Elf.Harcosok.Orkok;

namespace Elf.Tests;

/// <summary>Bölcs elf osztály egységtesztjei.</summary>
[TestClass]
public sealed class BolcsElfTest
{
    private const string BasicNev = "TesztBolcs";

    #region Konstruktor

    [TestMethod]
    public void Konstruktor_AlapErtekek_HelyesenBeallitva()
    {
        // Arrange & Act
        BolcsElf elf = new BolcsElf(BasicNev);

        // Assert
        Assert.AreEqual(BasicNev, elf.Nev);
        Assert.AreEqual(60, elf.Eletero);
        Assert.AreEqual(10, elf.Pajzs);
        Assert.AreEqual(0, elf.Elixir);
        Assert.AreEqual(0, elf.Kincs);
    }

    #endregion

    #region Gyogyul

    [TestMethod]
    public void Gyogyul_VanKincsEsSebzett_MaximumraFeltolti()
    {
        // Arrange 
        BolcsElf elf = new BolcsElf(BasicNev);
        VerengzoOrk tamado = new VerengzoOrk("Tamado");
        tamado.Harcol(elf); 

        
        VerengzoOrk aldozat = new VerengzoOrk("Aldozat");
        aldozat.SetKezdoKincs(30);
        while (!aldozat.MegHalte()) elf.Harcol(aldozat);
        Assert.AreEqual(30, elf.Kincs);

        // Act
        elf.Gyogyul(); 

        // Assert
        Assert.AreEqual(60, elf.Eletero);
        Assert.AreEqual(0, elf.Kincs);
        Assert.AreEqual(10, elf.Elixir);
    }

    [TestMethod]
    public void Gyogyul_NincsKincsNincsElixir_EleteroNemValtozik()
    {
        // Arrange
        BolcsElf elf = new BolcsElf(BasicNev);
        VerengzoOrk ork = new VerengzoOrk("Ork");
        ork.Harcol(elf); 

        // Act
        elf.Gyogyul(); 

        // Assert
        Assert.AreEqual(40, elf.Eletero);
    }

    #endregion

    #region Harcol

    [TestMethod]
    public void Harcol_OrkMeghal_KincsetMegkapja()
    {
        // Arrange
        BolcsElf elf = new BolcsElf(BasicNev);
        VerengzoOrk ork = new VerengzoOrk("Ork");
        ork.SetKezdoKincs(25);

        // Act
        while (!ork.MegHalte()) elf.Harcol(ork);

        // Assert
        Assert.AreEqual(25, elf.Kincs);
    }

    [TestMethod]
    public void Harcol_HalottElfTamad_HarcosMarHalottExceptiontDob()
    {
        // Arrange 
        BolcsElf elf = new BolcsElf(BasicNev);
        VerengzoOrk ork = new VerengzoOrk("Ork");
        for (int i = 0; i < 3; i++) ork.Harcol(elf);
        Assert.IsTrue(elf.MegHalte());

        // Act & Assert
        Assert.ThrowsException<HarcosMarHalottException>(() => elf.Harcol(ork));
    }

    [TestMethod]
    public void Harcol_PajzsNagyobbMintTamadas_NemSebzodik()
    {
        // Arrange
        BolcsElf elf = new BolcsElf(BasicNev);
        OvatosOrk ork = new OvatosOrk("Ovatos");

        // Act
        elf.Harcol(ork);

        // Assert
        Assert.AreEqual(80, ork.Eletero);
    }

    #endregion

    #region Accept

    [TestMethod]
    public void Accept_VisitorMeghivo_HelytipusralHivjaAVisitort()
    {
        // Arrange
        BolcsElf elf = new BolcsElf(BasicNev);
        TestVisitor visitor = new TestVisitor();

        // Act
        elf.Accept(visitor);

        // Assert
        Assert.AreEqual(nameof(BolcsElf), visitor.LatogatottTipus);
    }

    #endregion
}