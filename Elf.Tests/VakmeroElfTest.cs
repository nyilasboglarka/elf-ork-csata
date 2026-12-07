using Elf.Exceptions;
using Elf.Harcosok.Elfek;
using Elf.Harcosok.Orkok;

namespace Elf.Tests;

/// <summary>Vakmerő elf osztály egységtesztjei.</summary>
[TestClass]
public sealed class VakmeroElfTest
{
    private const string BasicNev = "TesztVakmero";

    #region Konstruktor

    [TestMethod]
    public void Konstruktor_AlapErtekek_HelyesenBeallitva()
    {
        // Arrange & Act
        VakmeroElf elf = new VakmeroElf(BasicNev);

        // Assert
        Assert.AreEqual(BasicNev, elf.Nev);
        Assert.AreEqual(100, elf.Eletero);
        Assert.AreEqual(10, elf.Pajzs);
        Assert.AreEqual(0, elf.Elixir);
        Assert.AreEqual(0, elf.Kincs);
    }

    #endregion

    #region Gyogyul

    [TestMethod]
    public void Gyogyul_NincsElixir_EleteroNemValtozik()
    {
        // Arrange 
        VakmeroElf elf = new VakmeroElf(BasicNev);
        VerengzoOrk ork = new VerengzoOrk("Ork"); 
        ork.Harcol(elf); 

        // Act
        elf.Gyogyul();

        // Assert
        Assert.AreEqual(80, elf.Eletero);
        Assert.AreEqual(0, elf.Elixir);
    }

    #endregion

    #region Harcol

    [TestMethod]
    public void Harcol_GyengeOrk_EleteroHelyesenCsokken()
    {
        // Arrange
        VakmeroElf elf = new VakmeroElf(BasicNev);
        VerengzoOrk ork = new VerengzoOrk("Ork");

        // Act
        elf.Harcol(ork);

        // Assert
        Assert.AreEqual(75, ork.Eletero);
    }

    [TestMethod]
    public void Harcol_GyengeOrkMeghal_KincsetMegkapja()
    {
        // Arrange 
        VakmeroElf elf = new VakmeroElf(BasicNev);
        VerengzoOrk ork = new VerengzoOrk("Ork");
        ork.SetKezdoKincs(15);

        // Act
        for (int i = 0; i < 4; i++)
        {
            elf.Harcol(ork);
        }

        // Assert
        Assert.IsTrue(ork.MegHalte());
        Assert.AreEqual(15, elf.Kincs);
    }

    [TestMethod]
    public void Harcol_HalottElfTamad_HarcosMarHalottExceptiontDob()
    {
        // Arrange 
        VakmeroElf elf = new VakmeroElf(BasicNev);
        VerengzoOrk ork = new VerengzoOrk("Ork");
        for (int i = 0; i < 5; i++)
        {
            ork.Harcol(elf);
        }

        // Act & Assert
        Assert.ThrowsException<HarcosMarHalottException>(() => elf.Harcol(ork));
    }

    #endregion

    #region Accept

    [TestMethod]
    public void Accept_VisitorMeghivo_HelyesTipusralHivjaAVisitort()
    {
        // Arrange
        VakmeroElf elf = new VakmeroElf(BasicNev);
        TestVisitor visitor = new TestVisitor();

        // Act
        elf.Accept(visitor);

        // Assert
        Assert.AreEqual(nameof(VakmeroElf), visitor.LatogatottTipus);
    }

    #endregion
}