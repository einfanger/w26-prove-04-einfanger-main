using NUnit.Framework;
using prove_04;

public class PriorityTests
{
    [Test]
    public void TestPriority1()
    {
        // TODO Problem 2 - Write and run test cases and fix the code to match requirements
        // Test 1
        // Scenario: Enqueue items with different priorities and dequeue once
        // Expected Result: Highest priority item is returned

        var priorityQueue = new PriorityQueue();
        priorityQueue.Enqueue("A", 1);
        priorityQueue.Enqueue("B", 5);
        priorityQueue.Enqueue("C", 3);

        var result = priorityQueue.Dequeue();
        Assert.That(result, Is.EqualTo("B"));

        // Defect(s) Found: Dequeue did not remove item and skipped last element in scan loop.
    }

    [Test]
    public void TestPriority2()
    {
        // Test 2
        // Scenario: Enqueue items with same highest priority
        // Expected Result: FIFO order among tied priorities

        var priorityQueue = new PriorityQueue();
        priorityQueue.Enqueue("First", 10);
        priorityQueue.Enqueue("Second", 10);

        Assert.That(priorityQueue.Dequeue(), Is.EqualTo("First"));
        Assert.That(priorityQueue.Dequeue(), Is.EqualTo("Second"));

        // Defect(s) Found: >= comparison caused LIFO behavior instead of FIFO on ties.
    }

    // TODO Add more test cases as needed to test all of the requirements and find all the bugs

    [Test]
    public void TestPriority3_EmptyThrows()
    {
        var pq = new PriorityQueue();
        Assert.Throws<InvalidOperationException>(() => pq.Dequeue());

        // Defect(s) Found: Method returned null instead of throwing on empty queue.
    }
}
