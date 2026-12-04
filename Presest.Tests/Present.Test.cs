namespace Presest.Tests;

using Presents;

public class Tests
{
    private Bag _testBag;
    [SetUp]
    public void Setup()
    {
        _testBag = new Bag();
    }

    [Test]
    public void Test_Presents_Bag_Create_AddNull()
    {
        var expected = Assert.Throws<ArgumentNullException>(() => _testBag.Create(null));
        Assert.That(expected.Message, Is.EqualTo("Value cannot be null. (Parameter 'Present is null')"));
    }

    [Test]
    public void Test_Presents_Bag_Create_AddExsisting()
    {
        var present = new Present("test", 1.0);
        _testBag.Create(present);
        var expected = Assert.Throws<InvalidOperationException>(() => _testBag.Create(present));
        Assert.That(expected.Message, Is.EqualTo("This present already exists!"));
    }

    [Test]
    public void Test_Presents_Bag_Create_Success()
    {
        var present = new Present("test", 1.0);
        string expected = $"Successfully added present {present.Name}.";
        Assert.That(expected, Is.EqualTo(_testBag.Create(present)));
    }

    [Test]
    public void Test_Presents_Bag_Remove_Success()
    {
        var present = new Present("test", 1.0);
        _testBag.Create(present);
        int count = _testBag.GetPresents().Count;
        Assert.Multiple(() =>
        {
            Assert.That(true, Is.EqualTo(_testBag.Remove(present)));
            Assert.That(count-1, Is.EqualTo(_testBag.GetPresents().Count));
        });
    }

    [Test]
    public void Test_Presents_Bag_Remove_Nonexistent()
    {
        Assert.That(false, Is.EqualTo(_testBag.Remove(new Present("test", 1.0))));
    }

    [Test]
    public void Test_Presents_Bag_GetPresentWithLeastMagic()
    {
        var present = new Present("test", 1.0);
        var presentMagic = new Present("test1", 10.0);
        _testBag.Create(present);
        _testBag.Create(presentMagic);
        Assert.That(present, Is.EqualTo(_testBag.GetPresentWithLeastMagic()));
    }

    [Test]
    public void Test_Presents_Bag_GetPresent()
    {
        var present = new Present("test", 1.0);
        _testBag.Create(present);
        Assert.That(present, Is.EqualTo(_testBag.GetPresent(present.Name)));
    }
}
