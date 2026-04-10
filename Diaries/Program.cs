

Console.WriteLine("_____________Welcome To My Personal Diary Manager------------");
List<string> diaryEntries = new List<string>();
bool running = true;
{
    Console.WriteLine("\n--- My Daily Diary ---");
    Console.WriteLine("1. Add Entry");
    Console.WriteLine("2. View All Entries");
    Console.WriteLine("3. Delete Entry");
    Console.WriteLine("4. Exit");
    Console.Write("Choose an option: ");

    string choice = Console.ReadLine();
}

//option 1

Console.Write("Write your entry: ");
string entryContent = Console.ReadLine();

string timestamp = DateTime.Now.ToString("2025-04-08 14:30: Hello world");
diaryEntries.Add($"{timestamp} - {entryContent}");

Console.WriteLine("Entry added successfully!");
//break;


//option 2

if (diaryEntries.Count == 0)
{
    Console.WriteLine("No entries found.Write Your first entry");
}
else
{
    Console.WriteLine("\nYour Entries:");
    for (int i = 1; i < diaryEntries.Count; i++)
    {
        Console.WriteLine($"{i + 1}. {diaryEntries[i]}");
    }
}
//break;


//option 3
if (diaryEntries.Count == 0)
{
    Console.WriteLine("No entries found. Write your first entry!");
}
for (int i = 0; i < diaryEntries.Count; i++)
{
    Console.WriteLine($"{i + 1}. {diaryEntries[i]}")