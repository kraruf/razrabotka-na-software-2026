namespace RepairShop.Tes;
using RepairShop;

public class Tests
{
    private Garage _testGarage;

    [SetUp]
    public void Setup()
    {
        _testGarage = new Garage("garage1", 2);
    }

    [Test]
    public void Test_Garage_AddCar_Success()
    {
        var car = new Car("test", 0);
        int count = _testGarage.CarsInGarage;
        _testGarage.AddCar(car);
        Assert.That(count+1, Is.EqualTo(_testGarage.CarsInGarage));
    }

    [Test]
    public void Test_Garage_AddCar_InvalidOperationException()
    {
        _testGarage.AddCar(new Car("test", 0));
        _testGarage.AddCar(new Car("test", 0));
        var expected = Assert.Throws<InvalidOperationException>(() => _testGarage.AddCar(new Car("test", 0)));
        Assert.That(expected.Message, Is.EqualTo("No mechanic available."));
    }

    [Test]
    public void Test_Garage_FixCar_Check()
    {
        var car = new Car("test", 1);
        _testGarage.AddCar(car);
        int expected = 0;
        _testGarage.FixCar("test");
        Assert.That(expected, Is.EqualTo(car.NumberOfIssues));
    }

    [Test]
    public void Test_Garage_FixCar_InvalidOperationException()
    {
        string carModel = "test";
        var expected = Assert.Throws<InvalidOperationException>(() => _testGarage.FixCar(carModel));
        Assert.That(expected.Message, Is.EqualTo($"The car {carModel} doesn't exist."));
    }

    [Test]
    public void Test_Garage_RemoveFixedCar_Check()
    {
        _testGarage.AddCar(new Car("test", 0));
        _testGarage.AddCar(new Car("test", 0));
        int expectedReturn = 2;
        int expectedCount = 0;

        Assert.Multiple(() => {
            Assert.That(expectedReturn, Is.EqualTo(_testGarage.RemoveFixedCar()));
            Assert.That(expectedCount, Is.EqualTo(_testGarage.CarsInGarage));
        });
    }

    [Test]
    public void Test_Garage_Report_Check()
    {
        var car = new Car("test", 1);
        _testGarage.AddCar(car);
        _testGarage.AddCar(car);
        var expected = "There are 2 which are not fixed: test, test.";
        Assert.That(expected, Is.EqualTo(_testGarage.Report()));
    }
}
