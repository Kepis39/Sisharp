//средний уровень вариант 23
char[] arr1 = new char[5];
char[] arr2 = new char[5];

Console.WriteLine("Введите 5 символов для первого массива:");
for (int i = 0; i < 5; i++)
{
    Console.Write($"Символ {i + 1}: ");
    arr1[i] = Console.ReadKey().KeyChar;
    Console.WriteLine(); 
}

Console.WriteLine("\nВведите 5 символов для второго массива:");
for (int i = 0; i < 5; i++)
{
    Console.Write($"Символ {i + 1}: ");
    arr2[i] = Console.ReadKey().KeyChar;
    Console.WriteLine();
}

Console.Write("\nПервый массив: ");
foreach (char c in arr1) Console.Write(c + " ");

Console.Write("\nВторой массив: ");
foreach (char c in arr2) Console.Write(c + " ");

Console.Write("\n\nОдинаковые символы: ");
int count = 0;

for (int i = 0; i < 5; i++)
{
    for (int j = 0; j < 5; j++)
    {
        if (arr1[i] == arr2[j])
        {
            Console.Write(arr1[i] + " ");
            count++;
            break;
        }
    }
}

Console.WriteLine($"\nКоличество: {count}");


