using Elf.Exceptions;
using Elf.Harcosok.Elfek;
using Elf.Harcosok.Orkok;

namespace Elf.Tests;

/// <summary>Ügyes elf osztály egységtesztjei.</summary>
[TestClass]
public sealed class UgyesElfTest
{
    private const string BasicNev = "TesztUgyes";

    #region Konstruktor

    [TestMethod]
    public void Konstruktor_AlapErtekek_HelyesenBeallitva()
    {
        // Arrange & Act
        UgyesElf elf = new UgyesElf(BasicNev);

        // Assert
        Assert.AreEqual(BasicNev, elf.Nev);
        Assert.AreEqual(80, elf.Eletero);
        Assert.AreEqual(20, elf.Pajzs);
        Assert.AreEqual(0, elf.Elixir);
        Assert.AreEqual(0, elf.Kincs);
    }

    #endregion

    #region Gyogyul

    [TestMethod]
    public void Gyogyul_TeleEleteroNincsKincs_AllapotNemValtozik()
    {
        // Arrange
        UgyesElf elf = new UgyesElf(BasicNev);

        // Act
        elf.Gyogyul();

        // Assert
        Assert.AreEqual(80, elf.Eletero);
        Assert.AreEqual(0, elf.Elixir);
        Assert.AreEqual(0, elf.Kincs);
    }

    [TestMethod]
    public void Gyogyul_VanKincsEleteroAlatta50_ElixirreValtJaGyogyit()
    {
        // Arrange
        
        UgyesElf elf = new UgyesElf(BasicNev);
        VerengzoOrk tamadoOrk = new VerengzoOrk("Tamado");
        for (int i = 0; i < 4; i++) tamadoOrk.Harcol(elf);
        Assert.AreEqual(40, elf.Eletero);

       
        VerengzoOrk aldozat = new VerengzoOrk("Aldozat");
        aldozat.SetKezdoKincs(20);                      
        while (!aldozat.MegHalte()) elf.Harcol(aldozat);  
        Assert.AreEqual(20, elf.Kincs);                   
            
        // Act
        elf.Gyogyul(); 

        // Assert
        Assert.AreEqual(50, elf.Eletero); 
        Assert.AreEqual(10, elf.Kincs);  
        Assert.AreEqual(0, elf.Elixir);  
    }

        #endregion

        #region Harcol

        [TestMethod]
    public void Harcol_OrkMeghal_KincsetMegkapja()
    {
        // Arrange 
        UgyesElf elf = new UgyesElf(BasicNev);
        VerengzoOrk ork = new VerengzoOrk("Ork");
        ork.SetKezdoKincs(10);

        // Act
        while (!ork.MegHalte()) elf.Harcol(ork);

        // Assert
        Assert.AreEqual(10, elf.Kincs);
    }

    [TestMethod]
    public void Harcol_HalottElfTamad_HarcosMarHalottExceptiontDob()
    {
        // Arrange 
        UgyesElf elf = new UgyesElf(BasicNev);
        VerengzoOrk ork = new VerengzoOrk("Ork");
        for (int i = 0; i < 8; i++) ork.Harcol(elf);
        Assert.IsTrue(elf.MegHalte());

        // Act & Assert
        Assert.ThrowsException<HarcosMarHalottException>(() => elf.Harcol(ork));
    }

    #endregion

    #region Accept

    [TestMethod]
    public void Accept_VisitorMeghivo_HelytipusralHivjaAVisitort()
    {
        // Arrange
        UgyesElf elf = new UgyesElf(BasicNev);
        TestVisitor visitor = new TestVisitor();

        // Act
        elf.Accept(visitor);

        // Assert
        Assert.AreEqual(nameof(UgyesElf), visitor.LatogatottTipus);
    }

    #endregion
}