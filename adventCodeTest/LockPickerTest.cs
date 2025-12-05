using adventCode2025;

namespace adventCodeTest;

[TestClass]
public class LockPickerTest
{
    [TestMethod]
    public void TrivialSolutionTest()
    {
        LockPicker lawyer = new LockPicker();
        var resultShouldBe0 = lawyer.Calculate0(new ());
        Assert.AreEqual(0, resultShouldBe0);
    }

    [TestMethod]
    public void CalculateSimpleInput()
    {
        var simpleInput = new List<String>() { "L50" };
        LockPicker lockPicker = new LockPicker();
        var resultShouldBe1 = lockPicker.Calculate0(simpleInput);
        Assert.AreEqual(1, resultShouldBe1);
    }

    [TestMethod]
    public void CalculcateGivenExampleTest_Red()
    {
        List<string> givenInput = new(){"L68", "L30", "R48", "L5", "R60", "L55", "L1", "L99", "R14", "L82"};
        LockPicker lawyer = new LockPicker();
        var resultShouldBe3ButIs2 = lawyer.Calculate0(givenInput);
        Assert.AreEqual(2, resultShouldBe3ButIs2);
    }
    
    [TestMethod]
    public void CalculcateGivenExampleTest_Green()
    {
        List<string> givenInput = new(){"L68", "L30", "R48", "L5", "R60", "L55", "L1", "L99", "R14", "L82"};
        LockPicker lawyer = new LockPicker();
        var resultShouldBe3 = lawyer.Calculate1(givenInput);
        Assert.AreEqual(3, resultShouldBe3);
    }

    /**
     * Failure! I don't quite yet see how to just do this with math, but A linkedList would be
     * really easy.
     */
    [TestMethod]
    public void CalculateLargeDataSetTest_Red()
    {
        var largeInput = File.ReadLines("./TestData/LockPickerLargeInputFile.txt")
            .Where(line => !string.IsNullOrWhiteSpace(line))
            .ToList();
        LockPicker lawyer = new LockPicker();
        var unknownResult = lawyer.Calculate1(largeInput);
        Assert.AreEqual(0, unknownResult);
    }

    [TestMethod]
    public void CanTheLinkedListAccomplishAllTheOtherTests()
    {
        LockPicker lawyer = new LockPicker();
        var simpleAnswer = lawyer.CalculateViaLinkedList_0(new List<string>());
        Assert.AreEqual(0, simpleAnswer);

        var shouldBe1 = lawyer.CalculateViaLinkedList_0(new List<string> {"L50"});
        Assert.AreEqual(1, shouldBe1);
        
        var shouldBe3 = lawyer.CalculateViaLinkedList_0(new List<string> {"L68", "L30", "R48", "L5", "R60", "L55", "L1", "L99", "R14", "L82"});
        Assert.AreEqual(3, shouldBe3);
    }

    /**
     * Success! But, I have a double for loop, can this be refactored?
     */
    [TestMethod]
    public void CalculateLargeDataSetTest_Green()
    {
        var largeInput = File.ReadLines("./TestData/LockPickerLargeInputFile.txt")
            .Where(line => !string.IsNullOrWhiteSpace(line))
            .ToList();
        LockPicker lawyer = new LockPicker();
        var BigProblemMeanBigAnswer = lawyer.CalculateViaLinkedList_0(largeInput);
        Assert.AreEqual(1011, BigProblemMeanBigAnswer);
    }
    
    [TestMethod]
    public void CalculateLargeDataSetTest_Refactor()
    {
        var largeInput = File.ReadLines("./TestData/LockPickerLargeInputFile.txt")
            .Where(line => !string.IsNullOrWhiteSpace(line))
            .ToList();
        LockPicker lawyer = new LockPicker();
        var BigProblemMeanBigAnswer = lawyer.CalculateViaLinkedList_1(largeInput);
        Assert.AreEqual(1011, BigProblemMeanBigAnswer);
    }
}