using Elf.Exceptions;
using Elf.Harcosok.Elfek;
using Elf.Harcosok.Orkok;

namespace Elf.Tests;

/// <summary>
/// A Harcos alaposztály közös viselkedésének tesztjei (konkrét altípusokon keresztül).
/// </summary>
[TestClass]
public sealed class HarcosTest
{
    #region Harcol

    [TestMethod]
    public void Harcol_TamadoHalott_HarcosMarHalottExceptiontDob()
    {
        // Arrange
        VakmeroElf elf = new VakmeroElf("Halott");
        VerengzoOrk ork = new VerengzoOrk("Ellenfel");

        for (int i = 0; i < 5; i++) ork.Harcol(elf);

        // Act & Assert
        Assert.ThrowsException<HarcosMarHalottException>(() => elf.Harcol(ork));
    }

    [TestMethod]
    public void Harcol_EllenfelMarHalott_NemDobKivetelt()
    {
        // Arrange
        VakmeroElf elf = new VakmeroElf("Elf");
        VerengzoOrk ork = new VerengzoOrk("Ork");

        for (int i = 0; i < 4; i++) elf.Harcol(ork);
        Assert.IsTrue(ork.MegHalte());

        // Act 
        elf.Harcol(ork);

        // Assert 
        Assert.IsTrue(true);
    }

    [TestMethod]
    public void Harcol_EllenfelMeghal_TamadoMegkapjaAKincset()
    {
        // Arrange
        VakmeroElf elf = new VakmeroElf("Elf");
        VerengzoOrk ork = new VerengzoOrk("Ork");
        ork.SetKezdoKincs(20);

        // Act
        for (int i = 0; i < 4; i++) elf.Harcol(ork);

        // Assert
        Assert.IsTrue(ork.MegHalte());
        Assert.AreEqual(20, elf.Kincs);
    }

    [TestMethod]
    public void MegHalte_TeljesEletero_HamisEredmeny()
    {
        // Arrange
        VakmeroElf elf = new VakmeroElf("Elf");

        // Act & Assert
        Assert.IsFalse(elf.MegHalte());
    }

    [TestMethod]
    public void MegHalte_NullasEletero_IgazEredmeny()
    {
        // Arrange
        VakmeroElf elf = new VakmeroElf("Elf");
        VerengzoOrk ork = new VerengzoOrk("Ork");

        for (int i = 0; i < 5; i++) ork.Harcol(elf);

        // Act & Assert
        Assert.IsTrue(elf.MegHalte());
    }

    #endregion
}