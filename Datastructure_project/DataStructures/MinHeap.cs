using Datastructure_project.Models;

namespace Datastructure_project.DataStructures;

public class MinHeap
{
    private List<QueueEntry> items;

    public int Count
    {
        get { return items.Count; }
    }

    public MinHeap()
    {
        items = new List<QueueEntry>();
    }

    public void Add(QueueEntry entry)
    {
        items.Add(entry);
        int child = items.Count - 1;

        while (child > 0)
        {
            int parent = (child - 1) / 2;

            if (IsHigherPriority(items[parent], items[child]))
            {
                break;
            }

            QueueEntry temp = items[parent];
            items[parent] = items[child];
            items[child] = temp;
            child = parent;
        }
    }

    public QueueEntry? RemoveMin()
    {
        if (items.Count == 0)
        {
            return null;
        }

        QueueEntry firstEntry = items[0];
        int lastIndex = items.Count - 1;
        items[0] = items[lastIndex];
        items.RemoveAt(lastIndex);

        if (items.Count > 0)
        {
            MoveDown(0);
        }

        return firstEntry;
    }

    private void MoveDown(int parent)
    {
        while (true)
        {
            int leftChild = parent * 2 + 1;
            int rightChild = parent * 2 + 2;
            int smallest = parent;

            if (leftChild < items.Count && !IsHigherPriority(items[smallest], items[leftChild]))
            {
                smallest = leftChild;
            }

            if (rightChild < items.Count && !IsHigherPriority(items[smallest], items[rightChild]))
            {
                smallest = rightChild;
            }

            if (smallest == parent)
            {
                break;
            }

            QueueEntry temp = items[parent];
            items[parent] = items[smallest];
            items[smallest] = temp;
            parent = smallest;
        }
    }

    private bool IsHigherPriority(QueueEntry first, QueueEntry second)
    {
        if (first.Priority != second.Priority)
        {
            return first.Priority < second.Priority;
        }

        return first.ArrivalTime <= second.ArrivalTime;
    }
}
