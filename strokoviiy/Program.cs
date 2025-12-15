//строковый тип  средний уровень вариант 23

Console.WriteLine("Введите строку:");
string input = Console.ReadLine();

int balance = 0;

foreach (char c in input)
{
    if (c == '(')
        balance++;
    else if (c == ')')
        balance--;

    if (balance < 0)
        break;
}

if (balance == 0)
    Console.WriteLine("Количество открывающих и закрывающих круглых скобок совпадает.");
else if (balance > 0)
    Console.WriteLine($"Открывающих скобок больше на {balance}.");
else
    Console.WriteLine($"Закрывающих скобок больше на {-balance}.");