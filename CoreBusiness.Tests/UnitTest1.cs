namespace CoreBusiness.Tests;

public class UnitTest1
{
    [Fact]
    public void Add_ReturnsSum()
    {
        Assert.Equal(5, Calculator.Add(2, 3));
    }
}