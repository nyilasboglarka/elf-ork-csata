using System.IO;
using Elf.Visitors;
using Elf.Harcosok.Elfek;
using Elf.Harcosok.Orkok;

namespace Elf.Tests;

/// <summary>Az ÁllapotKiíró látogató egységtesztjei.</summary>
[TestClass]
[DoNotParallelize]
public sealed class AllapotKiroVisitorTest
{
    private StringWriter _kimenet = null!;
    private TextWriter _eredeti = null!;

    [TestInitialize]
    public void Setup()
    {
        _eredeti = Console.Out;
        _kimenet = new StringWriter();
        Console.SetOut(_kimenet);
    }

    [TestCleanup]
    public void Cleanup()
    {
        Console.SetOut(_eredeti);
        _kimenet.Dispose();
    }

    [TestMethod]
    public void Visit_VakmeroElf_KiirjaNevetEsEletero()
    {
        // Arrange
        AllapotKiroVisitor visitor = new AllapotKiroVisitor();
        VakmeroElf harcos = new VakmeroElf("Nyúlánk");

        // Act
        visitor.Visit(harcos);

        // Assert
        string sor = _kimenet.ToString();
        StringAssert.Contains(sor, "Nyúlánk");
        StringAssert.Contains(sor, "100");
    }

    [TestMethod]
    public void Visit_UgyesElf_KiirjaNevetEsEletero()
    {
        // Arrange
        AllapotKiroVisitor visitor = new AllapotKiroVisitor();
        UgyesElf harcos = new UgyesElf("Sudár");

        // Act
        visitor.Visit(harcos);

        // Assert
        string sor = _kimenet.ToString();
        StringAssert.Contains(sor, "Sudár");
        StringAssert.Contains(sor, "80");
    }

    [TestMethod]
    public void Visit_BolcsElf_KiirjaNevetEsEletero()
    {
        // Arrange
        AllapotKiroVisitor visitor = new AllapotKiroVisitor();
        BolcsElf harcos = new BolcsElf("Bölcsike");

        // Act
        visitor.Visit(harcos);

        // Assert
        string sor = _kimenet.ToString();
        StringAssert.Contains(sor, "Bölcsike");
        StringAssert.Contains(sor, "60");
    }

    [TestMethod]
    public void Visit_VerengzoOrk_KiirjaNevetEsEletero()
    {
        // Arrange
        AllapotKiroVisitor visitor = new AllapotKiroVisitor();
        VerengzoOrk harcos = new VerengzoOrk("Falánk");

        // Act
        visitor.Visit(harcos);

        // Assert
        string sor = _kimenet.ToString();
        StringAssert.Contains(sor, "Falánk");
        StringAssert.Contains(sor, "100");
    }

    [TestMethod]
    public void Visit_RavaszOrk_KiirjaNevetEsEletero()
    {
        // Arrange
        AllapotKiroVisitor visitor = new AllapotKiroVisitor();
        RavaszOrk harcos = new RavaszOrk("Gonosz");

        // Act
        visitor.Visit(harcos);

        // Assert
        string sor = _kimenet.ToString();
        StringAssert.Contains(sor, "Gonosz");
        StringAssert.Contains(sor, "90");
    }

    [TestMethod]
    public void Visit_OvatosOrk_KiirjaNevetEsEletero()
    {
        // Arrange
        AllapotKiroVisitor visitor = new AllapotKiroVisitor();
        OvatosOrk harcos = new OvatosOrk("Köpcös");

        // Act
        visitor.Visit(harcos);

        // Assert
        string sor = _kimenet.ToString();
        StringAssert.Contains(sor, "Köpcös");
        StringAssert.Contains(sor, "80");
    }
}