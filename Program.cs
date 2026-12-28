

using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        StudentGradeManager();
        Leaderboard();
        PhoneBook();
        UniqueEmailValidator();
        PrintQueueSimulator();
        BrowserHistory();
    }

    static void StudentGradeManager()
    {
        Console.WriteLine("\n=== Exercise 1: Student Grade Manager ===");


        List<int> grades = new List<int> { 85, 92, 78, 95, 88, 70, 100, 65 };

        Console.WriteLine("Grades: " + string.Join(", ", grades));
        Console.WriteLine("Count: " + grades.Count);
        Console.WriteLine("First grade: " + grades[0]);
        Console.WriteLine("Last grade: " + grades[grades.Count - 1]);

        grades.Sort();
        Console.WriteLine("Sorted grades: " + string.Join(", ", grades));


        int? firstAbove90 = grades.Where(grade => grade > 90)
                                 .Select(grade => (int?)grade)
                                 .FirstOrDefault();
        Console.WriteLine("First grade above 90: " + (firstAbove90?.ToString() ?? "Not Found"));

        List<int> failingGrades = grades.Where(grade => grade < 75).ToList();
        Console.WriteLine("Failing grades: " + string.Join(", ", failingGrades));

        int removed = grades.RemoveAll(grade => grade < 75);
        Console.WriteLine("Removed failing grades: " + removed);
        Console.WriteLine("Remaining grades: " + string.Join(", ", grades));

        Console.WriteLine("Any grade equals 100: " + grades.Any(grade => grade == 100));

        List<string> gradeLabels = grades.Select(grade => $"Grade: {grade}").ToList();
        Console.WriteLine("Labels: " + string.Join(" | ", gradeLabels));
    }

    static void Leaderboard()
    {
        Console.WriteLine("\n=== Exercise 2: Leaderboard ===");


        SortedList<int, string> players = new SortedList<int, string>
        {
            { 500, "Ahmed" },
            { 200, "Sara" },
            { 800, "Ali" },
            { 350, "Mona" }
        };

        foreach (KeyValuePair<int, string> player in players)
            Console.WriteLine($"{player.Key} = {player.Value}");

        Console.WriteLine($"First key: {players.Keys[0]}, first value: {players.Values[0]}");
        Console.WriteLine("Score 500 exists: " + players.ContainsKey(500));


        if (players.TryGetValue(999, out string player999))
            Console.WriteLine("Player with score 999: " + player999);
        else
            Console.WriteLine("Player with score 999: Not Found");

        players.Remove(200);
        Console.WriteLine("After removing score 200:");
        foreach (KeyValuePair<int, string> player in players)
            Console.WriteLine($"{player.Key} = {player.Value}");
    }

    static void PhoneBook()
    {
        Console.WriteLine("\n=== Exercise 3: Phone Book ===");


        Dictionary<string, string> contacts = new Dictionary<string, string>
        {
            { "Ahmed", "01000000001" },
            { "Sara",  "01000000002" },
            { "Ali",   "01000000003" },
            { "Mona",  "01000000004" }
        };


        contacts["Omar"] = "01000000005";
        Console.WriteLine("Omar added: " + contacts["Omar"]);


        try
        {
            contacts.Add("Ahmed", "01000000006");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine("Duplicate Add error: " + ex.Message);
        }


        bool added = contacts.TryAdd("Sara", "01000000007");
        Console.WriteLine("TryAdd duplicate Sara succeeded: " + added);

        if (contacts.TryGetValue("Unknown", out string unknownNumber))
            Console.WriteLine("Search result: " + unknownNumber);
        else
            Console.WriteLine("Search result: Not Found");

        string aliNumber = contacts.TryGetValue("Ali", out string number) ? number : "Not Found";
        Console.WriteLine("Ali: " + aliNumber);
        Console.WriteLine("Keys: " + string.Join(", ", contacts.Keys));
        Console.WriteLine("Values: " + string.Join(", ", contacts.Values));
    }

    static void UniqueEmailValidator()
    {
        Console.WriteLine("\n=== Exercise 4: Unique Email Validator ===");

        HashSet<string> emails = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        emails.Add("ahmed@test.com");
        emails.Add("AHMED@test.com");
        emails.Add("sara@test.com");
        emails.Add("Sara@Test.Com");

        Console.WriteLine("Unique email count: " + emails.Count);
        Console.WriteLine("Only two are stored because the other two differ only in letter case.");

        HashSet<int> setA = new HashSet<int> { 1, 2, 3, 4, 5 };
        HashSet<int> setB = new HashSet<int> { 4, 5, 6, 7, 8 };


        HashSet<int> union = new HashSet<int>(setA);
        union.UnionWith(setB);
        Console.WriteLine("Union: " + string.Join(", ", union.OrderBy(x => x)));

        HashSet<int> intersection = new HashSet<int>(setA);
        intersection.IntersectWith(setB);
        Console.WriteLine("Intersection: " + string.Join(", ", intersection.OrderBy(x => x)));

        HashSet<int> difference = new HashSet<int>(setA);
        difference.ExceptWith(setB);
        Console.WriteLine("A except B: " + string.Join(", ", difference.OrderBy(x => x)));

        HashSet<int> smallSet = new HashSet<int> { 1, 2 };
        Console.WriteLine("{1, 2} is a subset of A: " + smallSet.IsSubsetOf(setA));
    }

    static void PrintQueueSimulator()
    {
        Console.WriteLine("\n=== Exercise 5: Print Queue Simulator ===");


        Queue<string> documents = new Queue<string>();
        documents.Enqueue("Report.pdf");
        documents.Enqueue("Invoice.pdf");
        documents.Enqueue("Letter.docx");
        documents.Enqueue("Resume.pdf");
        documents.Enqueue("Photo.jpg");

        Console.WriteLine("Queue: " + string.Join(", ", documents));
        Console.WriteLine("Count: " + documents.Count);
        Console.WriteLine("Next document (Peek): " + documents.Peek());
        Console.WriteLine("Count after Peek: " + documents.Count);

        while (documents.Count > 0)
        {
            string document = documents.Dequeue();
            Console.WriteLine("Printing: " + document);
        }


        bool dequeued = documents.TryDequeue(out string nextDocument);
        Console.WriteLine("TryDequeue on empty queue: " + dequeued);
    }

    static void BrowserHistory()
    {
        Console.WriteLine("\n=== Exercise 6: Browser History ===");


        Stack<string> history = new Stack<string>();
        history.Push("google.com");
        history.Push("github.com");
        history.Push("stackoverflow.com");
        history.Push("youtube.com");
        history.Push("claude.ai");

        Console.WriteLine("Current page (Peek): " + history.Peek());

        for (int i = 0; i < 3; i++)
            Console.WriteLine("Leaving page: " + history.Pop());

        Console.WriteLine("Current page after going back: " + history.Peek());


        history.Clear();
        bool popped = history.TryPop(out string page);
        Console.WriteLine("TryPop on empty stack: " + popped);
    }
}
