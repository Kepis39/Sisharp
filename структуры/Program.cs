
// структуры 22 вариант базовый уровень
 try
{
    Console.Write("Введите количество компьютеров: ");
    int n = int.Parse(Console.ReadLine());
    Computer[] computers = new Computer[n];

    for (int i = 0; i < computers.Length; i++)
    {
        Console.WriteLine($"Введите данные о {i + 1} компьютере:");

        Console.Write("Введите название компьютера: ");
        computers[i].Name = Console.ReadLine();

        Console.Write("Введите частоту процессора: ");
        computers[i].Frequency = Console.ReadLine();

        Console.Write("Введите объем оперативной памяти (ГБ): ");
        computers[i].RAM = int.Parse(Console.ReadLine());

        Console.Write("Наличие DVD ROM (да/нет): ");
        computers[i].HasDVDROM = Console.ReadLine().ToLower() == "да";

        Console.Write("Введите стоимость компьютера: ");
        computers[i].Price = decimal.Parse(Console.ReadLine());
    }

    Console.WriteLine("\nКомпьютеры с объемом оперативной памяти больше 10 ГБ:");
    int count = 0;

    foreach (Computer comp in computers)
    {
        if (comp.RAM > 10)
        {
            comp.Print();
            count++;
        }
    }

    Console.WriteLine($"\nВсего найдено: {count} компьютеров");
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
}

struct Computer
{
    public string Name;
    public string Frequency;
    public int RAM;
    public bool HasDVDROM;
    public decimal Price;

    public void Print()
    {
        Console.WriteLine($"{Name}, {Frequency}, {RAM} ГБ, DVD: {(HasDVDROM ? "Да" : "Нет")}, {Price} руб.");
    }
}
