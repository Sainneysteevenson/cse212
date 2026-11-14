using Microsoft.VisualStudio.TestTools.UnitTesting;

[TestClass]
public class TakingTurnsQueueTests
{
    [TestMethod]
    // Scenario: Two people enter the queue.
    // Expected Result: The first person should be served first.
    // Defect(s) Found: Original PersonQueue used incorrect FIFO ordering.
    // Test Result: Verify by running dotnet test.
    public void TestTakingTurnsQueue_1()
    {
        var queue = new TakingTurnsQueue();

        queue.AddPerson("John", 2);
        queue.AddPerson("Mary", 1);

        Assert.AreEqual("John", queue.GetNextPerson().Name);
        Assert.AreEqual("Mary", queue.GetNextPerson().Name);
    }

    [TestMethod]
    // Scenario: A person has two turns.
    // Expected Result: The person should return after the first turn
    // and leave after the second turn.
    // Defect(s) Found: Verify turn-count handling.
    // Test Result: Verify by running dotnet test.
    public void TestTakingTurnsQueue_2()
    {
        var queue = new TakingTurnsQueue();

        queue.AddPerson("John", 2);

        var firstTurn = queue.GetNextPerson();

        Assert.AreEqual("John", firstTurn.Name);
        Assert.AreEqual(1, firstTurn.Turns);
        Assert.AreEqual(1, queue.Length);

        var secondTurn = queue.GetNextPerson();

        Assert.AreEqual("John", secondTurn.Name);
        Assert.AreEqual(0, secondTurn.Turns);
        Assert.AreEqual(0, queue.Length);
    }

    [TestMethod]
    // Scenario: A person has zero turns.
    // Expected Result: The person should remain in the queue forever.
    // Defect(s) Found: Original code incorrectly removed people
    // with zero turns.
    // Test Result: Verify by running dotnet test.
    public void TestTakingTurnsQueue_3()
    {
        var queue = new TakingTurnsQueue();

        queue.AddPerson("Peter", 0);

        queue.GetNextPerson();

        Assert.AreEqual(1, queue.Length);
    }

    [TestMethod]
    // Scenario: GetNextPerson is called on an empty queue.
    // Expected Result: InvalidOperationException should be thrown.
    // Defect(s) Found: No defect expected in original implementation.
    // Test Result: Verify by running dotnet test.
    public void TestTakingTurnsQueue_4()
    {
        var queue = new TakingTurnsQueue();

        Assert.ThrowsException<InvalidOperationException>(
            () => queue.GetNextPerson());
    }
}