using System.ComponentModel.Design.Serialization;

namespace ConsoleApp2;

public class task1
{
    static void Main()
    {
        // Завдання 1
        // У файлі збережено адреси. Побудувати список C1,
        // елементи якого містять назву вулиці та індекси даних адрес,
        // причому елементи списку повинні бути впорядковані за зростанням індексів.
        // Потім "стиснути" список C1, видаляючи дублюючі назви об'єктів
        
            string[] addresses = {
                "Вулиця Хрещатик",
                "Вулиця Шевченка",
                "Вулиця Франка",
                "Вулиця Хрещатик",
                "Вулиця Лесі Українки",
                "Вулиця Шевченка",
                "Вулиця Хрещатик",
                "Вулиця Франка"
            };
            
            
            Dictionary<string, List<int>> c1 = new Dictionary<string, List<int>>();

            for (int i = 0; i < addresses.Length; i++)
            {
                string street = addresses[i];

                if (!c1.ContainsKey(street))
                {
                    c1[street] = new List<int>();
                }
                
                c1[street].Add(i);
            }
            

            Console.WriteLine("--- Початковий список C1 (Згрупований за вулицями) ---");
            PrintC1(c1);
            
            List<string> uniqueStreets = c1.Keys.ToList();
            
            Dictionary<string, int> compressedC1_FirstIndexOnly = c1.ToDictionary(kvp => kvp.Key, kvp => kvp.Value.First());

            Console.WriteLine("\n--- 'Стиснутий' список C1 (Унікальні вулиці) ---");
            foreach (var street in uniqueStreets)
            {
                Console.WriteLine($"- {street}");
            }

            
            Console.WriteLine("\n--- 'Стиснутий' список C1 (Унікальні вулиці з першим індексом) ---");
            foreach (var kvp in compressedC1_FirstIndexOnly)
            {
                Console.WriteLine($"- Вулиця: {kvp.Key}, Перший індекс: {kvp.Value}");
            }

            Console.ReadLine();
        }
    
        static void PrintC1(Dictionary<string, List<int>> c1)
        {
            foreach (var kvp in c1)
            {
                string indices = string.Join(", ", kvp.Value);
                Console.WriteLine($"- Вулиця: {kvp.Key}, Індекси: [{indices}]");
            }
    }
}