using adventCode2025;

namespace adventCodeTest;

[TestClass]
public class DayTwoTests
{
    [TestMethod]
    public void TrivialTest()
    {
        DayTwo theHit2006Film = new DayTwo();
        var resultShouldBe0 = theHit2006Film.ClickAlgo_0(new List<string>());
        Assert.AreEqual(0, resultShouldBe0);
    }
    
    [TestMethod]
    public void CalculateSimpleInput()
    {
        var simpleInput = new List<String>() { "L50" };
        DayTwo theHit2006Film = new DayTwo();
        var resultShouldBe1 = theHit2006Film.ClickAlgo_0(simpleInput);
        Assert.AreEqual(1, resultShouldBe1);
    }
    
    [TestMethod]
    public void CalculateExampleFromSource()
    {
        List<string> givenInput = new(){"L68", "L30", "R48", "L5", "R60", "L55", "L1", "L99", "R14", "L82"};
        DayTwo theHit2006Film = new DayTwo();
        var resultShouldBe6 = theHit2006Film.ClickAlgo_0(givenInput);
        Assert.AreEqual(6, resultShouldBe6);
    }

    [TestMethod]
    public void LargeDataSetTest()
    {
        var largeInput = File.ReadLines("./TestData/LockPickerLargeInputFile.txt")
            .Where(line => !string.IsNullOrWhiteSpace(line))
            .ToList();
        DayTwo theHit2006Film = new DayTwo();
        var resultShouldBeBig = theHit2006Film.ClickAlgo_0(largeInput);
        Assert.AreEqual(5937, resultShouldBeBig);
    }
}