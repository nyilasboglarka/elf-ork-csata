using System.IO;
using Elf.Harcosok.Elfek;
using Elf.Harcosok.Orkok;

namespace Elf.Tests;

/// <summary>A Csata osztály egységtesztjei.</summary>
[TestClass]
[DoNotParallelize] 
public sealed class CsataTest
{
    private StringWriter _kimenet = null!;
    private TextWriter _eredetiKimenet = null!;

    [TestInitialize]
    public void Setup()
    {
        _eredetiKimenet = Console.Out;
        _kimenet = new StringWriter();
        Console.SetOut(_kimenet);
    }

    [TestCleanup]
    public void Cleanup()
    {
        Console.SetOut(_eredetiKimenet);
        _kimenet.Dispose();
    }

    #region Csapat felépítése

    [TestMethod]
    public void VanEloElf_UresCsapat_HamisEredmeny()
    {
        Elf.Csata.Csata csata = new Elf.Csata.Csata();

      
        Assert.IsFalse(csata.VanEloElf());
    }

    [TestMethod]
    public void VanEloOrk_UresCsapat_HamisEredmeny()
    {
     
        Elf.Csata.Csata csata = new Elf.Csata.Csata();

        Assert.IsFalse(csata.VanEloOrk());
    }

    [TestMethod]
    public void ElfetHozzaad_EloElf_VanEloElfIgaz()
    {
        Elf.Csata.Csata csata = new Elf.Csata.Csata();

        csata.ElfetHozzaad(new VakmeroElf("Sudár"));

        Assert.IsTrue(csata.VanEloElf());
    }

    [TestMethod]
    public void OrkotHozzaad_EloOrk_VanEloOrkIgaz()
    {
        Elf.Csata.Csata csata = new Elf.Csata.Csata();

        csata.OrkotHozzaad(new VerengzoOrk("Falánk"));

        Assert.IsTrue(csata.VanEloOrk());
    }

    #endregion

    #region Elindit

    [TestMethod]
    public void Elindit_ErosElfGyengeOrk_ElfekGyoznek()
    {
        Elf.Csata.Csata csata = new Elf.Csata.Csata();
        csata.ElfetHozzaad(new VakmeroElf("Hős"));
        csata.OrkotHozzaad(new OvatosOrk("Gyenge"));

        csata.Elindit();

        Assert.IsTrue(csata.VanEloElf());
        Assert.IsFalse(csata.VanEloOrk());
    }

    [TestMethod]
    public void Elindit_GyengeElfErosOrk_OrkokGyoznek()
    {
        Elf.Csata.Csata csata = new Elf.Csata.Csata();
        csata.ElfetHozzaad(new BolcsElf("Gyenge"));
        csata.OrkotHozzaad(new VerengzoOrk("Brutál"));

        csata.Elindit();

        Assert.IsFalse(csata.VanEloElf());
        Assert.IsTrue(csata.VanEloOrk());
    }

    [TestMethod]
    public void Elindit_ElfGyozelem_KiirjaAGyoztest()
    {
        Elf.Csata.Csata csata = new Elf.Csata.Csata();
        csata.ElfetHozzaad(new VakmeroElf("Hős"));
        csata.OrkotHozzaad(new OvatosOrk("Gyenge"));

        csata.Elindit();

        StringAssert.Contains(_kimenet.ToString(), "Az elfek győztek!");
    }

    [TestMethod]
    public void Elindit_UresCsapatok_NemDobKivetelt()
    {
        Elf.Csata.Csata csata = new Elf.Csata.Csata();

        csata.Elindit();

        Assert.IsFalse(csata.VanEloElf());
        Assert.IsFalse(csata.VanEloOrk());
    }

    #endregion
}