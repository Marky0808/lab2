namespace ConsoleApp2;

public class task3
{
    // Завдання 3
    // Дана послідовність цілих чисел. Вивести її мінімальний додатній елемент або число 0,
    // якщо послідовність не містить додатних елементів. (1)

    static void Main2()
    {
        int[] numbers = { -5, 3, 0, -8, -2, 1 };

        int result = numbers
            .Where(x => x > 0)
            .DefaultIfEmpty(0)
            .Min();

        Console.WriteLine(result);
    }
}