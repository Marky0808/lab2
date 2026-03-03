namespace ConsoleApp2;
using System.Text.Json;

public class task2
{
    // Завдання 2
    // Дано два списки з однаковою кількістю елементів.
    // Створити новий словник. Перетворити перший список у набір ключів словника,
    // а другий список додати до кожного ключа цього словника у вигляді списку
    
    static void Main1()
    {
        List<string> list1 = new List<string> { "KeyA", "KeyB", "KeyC", "KeyD" };
        List<string> list2 = new List<string> { "Val1", "Val2", "Val3", "Val4" };
        
        Dictionary<string, List<string>> myDictionary = new Dictionary<string, List<string>>();

        foreach (string key in list1)
        {
            myDictionary[key] = new List<string>(list2);
        }
        
        string jsonFilePath = "resultDictionary.json";

        try
        {
            string jsonString = JsonSerializer.Serialize(myDictionary, new JsonSerializerOptions 
            { 
                WriteIndented = true
            });
            
            File.WriteAllText(jsonFilePath, jsonString);

            Console.WriteLine($"Словник успішно збережено у файл: {jsonFilePath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Помилка при збереженні у файл: {ex.Message}");
        }

        Console.ReadLine();
    }
}