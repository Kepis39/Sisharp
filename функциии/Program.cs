//функции средний уровень вариант 23

int[,] m = new int[4, 8];
Random r = new Random();


for (int i = 0; i < 4; i++)
    for (int j = 0; j < 8; j++)
        m[i, j] = r.Next(-10, 10);


Console.WriteLine("Матрица:");
for (int i = 0; i < 4; i++)
{
    for (int j = 0; j < 8; j++)
        Console.Write(m[i, j].ToString().PadLeft(3) + " ");
    Console.WriteLine();
}


double product = 1;
int positiveCount = 0;

foreach (int num in m)
{
    if (num > 0)
    {
        product *= num;
        positiveCount++;
    }
}


if (positiveCount > 0)
{
    double geometricMean = Math.Pow(product, 1.0 / positiveCount);
    Console.WriteLine($"\nСреднее геометрическое {positiveCount} положительных элементов: {geometricMean:F4}");
}
else
{
    Console.WriteLine("\nВ матрице нет положительных элементов!");
}