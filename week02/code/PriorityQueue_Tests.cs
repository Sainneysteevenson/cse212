using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

[TestClass]
public class PriorityQueueTests
{
    [TestMethod]
    // Scenario: The last item added has the highest priority.
    // Expected Result: Peter should be returned first.
    // Defect(s) Found: Original loop skipped the last item.
    // Test Result: Verify by running dotnet test.
    public void TestPriorityQueue_1()
    {
        var priorityQueue = new PriorityQueue();

        priorityQueue.Enqueue("John", 1);
        priorityQueue.Enqueue("Mary", 2);
        priorityQueue.Enqueue("Peter", 5);

        Assert.AreEqual("Peter", priorityQueue.Dequeue());
    }

    [TestMethod]
    // Scenario: Remove the highest-priority item and then dequeue again.
    // Expected Result: Each item should be removed exactly once.
    // Defect(s) Found: Original Dequeue did not remove the selected item.
    // Test Result: Verify by running dotnet test.
    public void TestPriorityQueue_2()
    {
        var priorityQueue = new PriorityQueue();

        priorityQueue.Enqueue("John", 5);
        priorityQueue.Enqueue("Mary", 2);

        Assert.AreEqual("John", priorityQueue.Dequeue());
        Assert.AreEqual("Mary", priorityQueue.Dequeue());
        Assert.ThrowsException<InvalidOperationException>(
            () => priorityQueue.Dequeue());
    }

    [TestMethod]
    // Scenario: Two items have the same priority.
    // Expected Result: The first item added should leave first.
    // Defect(s) Found: Original comparison did not preserve arrival order.
    // Test Result: Verify by running dotnet test.
    public void TestPriorityQueue_3()
    {
        var priorityQueue = new PriorityQueue();

        priorityQueue.Enqueue("John", 3);
        priorityQueue.Enqueue("Mary", 3);

        Assert.AreEqual("John", priorityQueue.Dequeue());
        Assert.AreEqual("Mary", priorityQueue.Dequeue());
    }

    [TestMethod]
    // Scenario: Dequeue from an empty queue.
    // Expected Result: InvalidOperationException should be thrown.
    // Defect(s) Found: No defect; original code already handled this.
    // Test Result: Verify by running dotnet test.
    public void TestPriorityQueue_4()
    {
        var priorityQueue = new PriorityQueue();

        Assert.ThrowsException<InvalidOperationException>(
            () => priorityQueue.Dequeue());
    }
}