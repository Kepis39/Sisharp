//средний уровень вариант 23
Console.Write("Введите первый массив: ");
string a = Console.ReadLine();

Console.Write("Введите второй массив: ");
string b = Console.ReadLine();

int count = 0;
string common = "";

for (int i = 0; i < a.Length; i++)
{
    char c = a[i];

    if (b.Contains(c.ToString()) && !common.Contains(c.ToString()))
    {
        common += c;
        count++;
    }
}

if (common.Length > 0)
{
    Console.WriteLine($"Общие символы: {common}");
    Console.WriteLine($"Количество: {count}");
}
else
{
    Console.WriteLine("Нет общих символов");
}
