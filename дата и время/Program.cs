// дата время базовый уровень вариант 20

string choice = Console.ReadLine();

if (choice == "1")
{
    Console.Write("Введите дату: ");
    string dateInput = Console.ReadLine();

    if (DateTime.TryParse(dateInput, out DateTime date))
    {
        string dayWeek = date.DayOfWeek switch
        {
            DayOfWeek.Monday => "Понедельник",
            DayOfWeek.Tuesday => "Вторник",
            DayOfWeek.Wednesday => "Среда",
            DayOfWeek.Thursday => "Четверг",
            DayOfWeek.Friday => "Пятница",
            DayOfWeek.Saturday => "Суббота",
            DayOfWeek.Sunday => "Воскресенье",
            _ => ""
        };

        string monthName = date.Month switch
        {
            1 => "Январь",
            2 => "Февраль",
            3 => "Март",
            4 => "Апрель",
            5 => "Май",
            6 => "Июнь",
            7 => "Июль",
            8 => "Август",
            9 => "Сентябрь",
            10 => "Октябрь",
            11 => "Ноябрь",
            12 => "Декабрь",
            _ => ""
        };

        Console.WriteLine($"Результат: {date.Day} {dayWeek} {monthName} {date.Year:0000}");
    }
    else
    {
        Console.WriteLine("Неверная дата!");
    }
}
else if (choice == "2")
{
    // Часть2 расчет времени легкоатлета
    Console.Write("Время старта (чч:мм:сс): ");
    string start = Console.ReadLine();

    Console.Write("Время финиша (чч:мм:сс): ");
    string finish = Console.ReadLine();

    string[] s = start.Split(':');
    string[] f = finish.Split(':');

    if (s.Length == 3 && f.Length == 3)
    {
        int startSec = int.Parse(s[0]) * 3600 + int.Parse(s[1]) * 60 + int.Parse(s[2]);
        int finishSec = int.Parse(f[0]) * 3600 + int.Parse(f[1]) * 60 + int.Parse(f[2]);

        int timeSec = finishSec - startSec;
        double speed = 3000.0 / timeSec;

        Console.WriteLine($"Время: {timeSec} секунд");
        Console.WriteLine($"Скорость: {speed:F2} м/с");
    }
    else
    {
        Console.WriteLine("Неверный формат времени!");
    }
}
else
{
    Console.WriteLine("Неверный выбор!");
}

