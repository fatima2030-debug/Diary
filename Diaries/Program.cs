using Microsoft.CodeAnalysis.Options;
using Microsoft.VisualBasic.FileIO;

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
}
    string choice = Console.ReadLine();

//option 1

Console.Write("Write your entry: ");
string entryContent = choice;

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
if (diaryEntries.Count == 1)
{
    Console.WriteLine("No entries found. Write your first entry!");
}
for (int i = 0; i < diaryEntries.Count; i++)
{
    Console.WriteLine($"{i + 1}.{diaryEntries[i]}");
}

    Console.Write("Enter the index number to delete: ");
    string input = Console.ReadLine();

if (int.TryParse(input, out int index) && index > 0 && index <= diaryEntries.Count)
{
    diaryEntries.RemoveAt(index - 1);
    Console.WriteLine("Entry deleted.");
}
else
{
    Console.WriteLine("Invalid index. No entry deleted.");
}
//break;


 //Option 4               
    Console.WriteLine("Goodbye!");
    running = false;
  // break;








