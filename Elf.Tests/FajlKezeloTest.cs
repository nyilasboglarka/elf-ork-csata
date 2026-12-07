using Elf.Exceptions;
using Elf.Harcosok;
using Elf.Harcosok.Elfek;
using Elf.Harcosok.Orkok;

namespace Elf.Tests;

/// <summary>FajlKezelo osztály egységtesztjei.</summary>
[TestClass]
[DoNotParallelize]
public sealed class FajlKezeloTest
{
    private const string TesztFajl = "teszt_harcosok.txt";

    [TestCleanup]
    public void Cleanup()
    {
        if (File.Exists(TesztFajl))
        {
            File.Delete(TesztFajl);
        }
    }

    #region HarcosokBetolt

    [TestMethod]
    public void HarcosokBetolt_NemLetezoFajl_FajlBetoltesiExceptiontDob()
    {
        // Arrange
        FajlKezelo kezelo = new FajlKezelo("nemletezo_fajl_xyz.txt");

        // Act & Assert
        Assert.ThrowsException<FajlBetoltesiException>(() => kezelo.HarcosokBetolt());
    }

    [TestMethod]
    public void HarcosokBetolt_HelyesFajl_HelytipusuHarcosokBetoltve()
    {
        // Arrange
        File.WriteAllLines(TesztFajl, new[]
        {
            "TesztOrk o v 5",
            "TesztElf e u"
        });
        FajlKezelo kezelo = new FajlKezelo(TesztFajl);

        // Act
        List<Harcos> eredmeny = kezelo.HarcosokBetolt();

        // Assert
        Assert.AreEqual(2, eredmeny.Count);
        Assert.IsInstanceOfType<VerengzoOrk>(eredmeny[0]);
        Assert.IsInstanceOfType<UgyesElf>(eredmeny[1]);
    }

    [TestMethod]
    public void HarcosokBetolt_HelyesFajl_NevekHelyesenBeolvasva()
    {
        // Arrange
        File.WriteAllLines(TesztFajl, new[]
        {
            "Falánk o v 7",
            "Sudár e u"
        });
        FajlKezelo kezelo = new FajlKezelo(TesztFajl);

        // Act
        List<Harcos> eredmeny = kezelo.HarcosokBetolt();

        // Assert
        Assert.AreEqual("Falánk", eredmeny[0].Nev);
        Assert.AreEqual("Sudár", eredmeny[1].Nev);
    }

    [TestMethod]
    public void HarcosokBetolt_OrkKinccsel_KincsHelyesenBeolvasva()
    {
        // Arrange
        File.WriteAllLines(TesztFajl, new[] { "Gonosz o r 12" });
        FajlKezelo kezelo = new FajlKezelo(TesztFajl);

        // Act
        List<Harcos> eredmeny = kezelo.HarcosokBetolt();

        // Assert
        Assert.AreEqual(1, eredmeny.Count);
        Assert.AreEqual(12, eredmeny[0].Kincs);
    }

    [TestMethod]
    public void HarcosokBetolt_UresSorokkal_UresSorokIgnoralva()
    {
        // Arrange
        File.WriteAllLines(TesztFajl, new[]
        {
            "Harcos e v",
            "",
            "   ",
            "Masik o v 3"
        });
        FajlKezelo kezelo = new FajlKezelo(TesztFajl);

        // Act
        List<Harcos> eredmeny = kezelo.HarcosokBetolt();

        // Assert
        Assert.AreEqual(2, eredmeny.Count);
    }

    [TestMethod]
    public void HarcosokBetolt_MindharomElfTipus_HelyesenLetrehozva()
    {
        // Arrange
        File.WriteAllLines(TesztFajl, new[]
        {
            "Alfa e v",
            "Beta e u",
            "Gamma e b"
        });
        FajlKezelo kezelo = new FajlKezelo(TesztFajl);

        // Act
        List<Harcos> eredmeny = kezelo.HarcosokBetolt();

        // Assert
        Assert.IsInstanceOfType<VakmeroElf>(eredmeny[0]);
        Assert.IsInstanceOfType<UgyesElf>(eredmeny[1]);
        Assert.IsInstanceOfType<BolcsElf>(eredmeny[2]);
    }

    [TestMethod]
    public void HarcosokBetolt_MindharomOrkTipus_HelyesenLetrehozva()
    {
        // Arrange
        File.WriteAllLines(TesztFajl, new[]
        {
            "Alpha o v 1",
            "Beta o r 2",
            "Gamma o o 3"
        });
        FajlKezelo kezelo = new FajlKezelo(TesztFajl);

        // Act
        List<Harcos> eredmeny = kezelo.HarcosokBetolt();

        // Assert
        Assert.IsInstanceOfType<VerengzoOrk>(eredmeny[0]);
        Assert.IsInstanceOfType<RavaszOrk>(eredmeny[1]);
        Assert.IsInstanceOfType<OvatosOrk>(eredmeny[2]);
    }

    #endregion

    #region FajlNev property

    [TestMethod]
    public void FajlNev_Beallitva_HelyesErteket_AdVissza()
    {
        // Arrange & Act
        FajlKezelo kezelo = new FajlKezelo("sajat.txt");

        // Assert
        Assert.AreEqual("sajat.txt", kezelo.FajlNev);
    }

    #endregion
}