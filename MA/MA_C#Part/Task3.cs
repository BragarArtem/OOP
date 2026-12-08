using System;
class Task3
{
    static int[] ids = new int[5];
    static void ForEachStudent(int[] studentIDs, Action<int> callback)
    {
        for(int i = 0; i < studentIDs.Length; i++)
        {
            callback(studentIDs[i]);
        }
    }
    
    static void Main()
    {
        for(int i = 0; i < ids.Length; i++)
        {
            ids[i] = i+1;
        }
        Console.WriteLine("callback with the param");
        ForEachStudent(ids, x => Console.WriteLine($"student with ID {x}"));
        Console.WriteLine("callback with the x2 param");
        ForEachStudent(ids, x => Console.WriteLine($"student with ID {x*2}"));
        Console.WriteLine("callback on reverse SortedArray");
        Array.Sort(ids, (a,b) => b.CompareTo(a));
        ForEachStudent(ids, x => Console.WriteLine($"student with ID {x}"));
    }
}