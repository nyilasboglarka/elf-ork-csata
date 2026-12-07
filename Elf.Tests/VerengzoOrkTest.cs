using Elf.Exceptions;
using Elf.Harcosok.Elfek;
using Elf.Harcosok.Orkok;

namespace Elf.Tests;

/// <summary>Vérengző ork osztály egységtesztjei.</summary>
[TestClass]
public sealed class VerengzoOrkTest
{
    private const string BasicNev = "TesztVerengzo";

    #region Konstruktor

    [TestMethod]
    public void Konstruktor_AlapErtekek_HelyesenBeallitva()
    {
        // Arrange & Act
        VerengzoOrk ork = new VerengzoOrk(BasicNev);

        // Assert
        Assert.AreEqual(BasicNev, ork.Nev);
        Assert.AreEqual(100, ork.Eletero);
        Assert.AreEqual(5, ork.Pajzs);
        Assert.AreEqual(0, ork.Kincs);
    }

    #endregion

    #region SetKezdoKincs

    [TestMethod]
    public void SetKezdoKincs_ErvenyesErtek_KincsBeallitva()
    {
        // Arrange
        VerengzoOrk ork = new VerengzoOrk(BasicNev);

        // Act
        ork.SetKezdoKincs(42);

        // Assert
        Assert.AreEqual(42, ork.Kincs);
    }

    #endregion

    #region KincsetAd

    [TestMethod]
    public void KincsetAd_VanKincs_VisszaadjaEsNullazza()
    {
        // Arrange
        VerengzoOrk ork = new VerengzoOrk(BasicNev);
        ork.SetKezdoKincs(10);

        // Act
        int kapott = ork.KincsetAd();

        // Assert
        Assert.AreEqual(10, kapott);
        Assert.AreEqual(0, ork.Kincs);
    }

    [TestMethod]
    public void KincsetAd_NincsKincs_NullterAdVissza()
    {
        // Arrange
        VerengzoOrk ork = new VerengzoOrk(BasicNev);

        // Act
        int kapott = ork.KincsetAd();

        // Assert
        Assert.AreEqual(0, kapott);
    }

    #endregion

    #region Harcol

    [TestMethod]
    public void Harcol_EllenfelLegyozese_KincsetMegkapja()
    {
        // Arrange
        VerengzoOrk ork = new VerengzoOrk(BasicNev);
        BolcsElf elf = new BolcsElf("GyengeElf");
        elf.Harcol(ork); 

        for (int i = 0; i < 3; i++) ork.Harcol(elf);

        // Assert 
        Assert.IsTrue(elf.MegHalte());
        Assert.AreEqual(0, ork.Kincs);
    }

    [TestMethod]
    public void Harcol_EllenfelVanKincse_KincsetMegkapja()
    {
        // Arrange
        VerengzoOrk ork = new VerengzoOrk(BasicNev);
        ork.SetKezdoKincs(10);
        BolcsElf elf = new BolcsElf("Elf");
      
        VerengzoOrk masikOrk = new VerengzoOrk("Masik");
        masikOrk.SetKezdoKincs(5);
        while (!masikOrk.MegHalte()) elf.Harcol(masikOrk);
        Assert.AreEqual(5, elf.Kincs);

        
        for (int i = 0; i < 3; i++) ork.Harcol(elf);

        // Assert
        Assert.IsTrue(elf.MegHalte());
        Assert.AreEqual(15, ork.Kincs); 
    }

    [TestMethod]
    public void Harcol_HalottOrkTamad_HarcosMarHalottExceptiontDob()
    {
        // Arrange
        VerengzoOrk ork = new VerengzoOrk(BasicNev);
        VakmeroElf elf = new VakmeroElf("Elf");
        for (int i = 0; i < 4; i++) elf.Harcol(ork);
        Assert.IsTrue(ork.MegHalte());

        // Act & Assert
        Assert.ThrowsException<HarcosMarHalottException>(() => ork.Harcol(elf));
    }

    [TestMethod]
    public void Harcol_SebzesHelyesen_EleteroMegfelelo()
    {
        // Arrange 
        VerengzoOrk ork = new VerengzoOrk(BasicNev);
        BolcsElf elf = new BolcsElf("Elf");

        // Act
        ork.Harcol(elf);

        // Assert
        Assert.AreEqual(40, elf.Eletero); 
    }

    #endregion

    #region Accept

    [TestMethod]
    public void Accept_VisitorMeghivo_HelytipusralHivjaAVisitort()
    {
        // Arrange
        VerengzoOrk ork = new VerengzoOrk(BasicNev);
        TestVisitor visitor = new TestVisitor();

        // Act
        ork.Accept(visitor);

        // Assert
        Assert.AreEqual(nameof(VerengzoOrk), visitor.LatogatottTipus);
    }

    #endregion
}