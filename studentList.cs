// Name:Zainab ali abdelhamed ali
// Student ID: 225115234

namespace Cse111Task1;

public class StudentList
{
    public Student? First { get; private set; }
    public Student? Last { get; private set; }
    public int Count { get; private set; }

    // O(1): put a student at the front.
    public void AddFront(int id)
    {
        var node = new Student(id);

        if (First == null)
        {
            First = node;
            Last = node;
        }
        else
        {
            node.Next = First;
            First = node;
        }

        Count++;
    }

    // O(1): put a student at the end (uses Last, no walking).
    public void AddEnd(int id)
    {
        var node = new Student(id);

        if (Last == null)
        {
            First = node;
            Last = node;
        }
        else
        {
            Last.Next = node;
            Last = node;
        }

        Count++;
    }

    // O(n): drop the first match. Returns true if someone left.
    public bool Remove(int id)
    {
        if (First == null)
            return false;

        // The first student is the one to remove.
        if (First.Id == id)
        {
            First = First.Next;
            if (First == null)
                Last = null; // the line became empty
            Count--;
            return true;
        }

        // Middle or last.
        Student previous = First;
        Student? current = First.Next;

        while (current != null)
        {
            if (current.Id == id)
            {
                previous.Next = current.Next;
                if (current == Last)
                    Last = previous;
                Count--;
                return true;
            }

            previous = current;
            current = current.Next;
        }

        return false; // not found
    }

    // O(n): turn the line around, no extra array.
    public void Reverse()
    {
        Student? previous = null;
        Student? current = First;

        while (current != null)
        {
            Student? next = current.Next; // save Next before overwriting it
            current.Next = previous;
            previous = current;
            current = next;
        }

        Last = First;     // the old first is the new last
        First = previous; // the old last is the new first
    }

    // O(n): write ids from first to last, separated by spaces.
    public void Print()
    {
        Student? current = First;

        while (current != null)
        {
            Console.Write(current.Id);
            if (current.Next != null)
                Console.Write(" ");
            current = current.Next;
        }

        Console.WriteLine();
    }
}