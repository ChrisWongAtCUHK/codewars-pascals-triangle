namespace Solution.Tests;

public class PascalsTriangleTests
{
    [SetUp]
    public void Setup()
    {
    }

    [Test, Order(1)]
    public void Level1()
    {
        Assert.That(Kata.PascalsTriangle(1), Is.EqualTo(new List<int> { 1 }));
    }

    [Test, Order(2)]
    public void Level2()
    {
        Assert.That(Kata.PascalsTriangle(2), Is.EqualTo(new List<int> { 1, 1, 1 }));
    }

    [Test, Order(3)]
    public void Level4()
    {
        Assert.That(Kata.PascalsTriangle(4), Is.EqualTo(new List<int> { 1, 1, 1, 1, 2, 1, 1, 3, 3, 1 }));
    }
}
