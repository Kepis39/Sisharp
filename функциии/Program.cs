//функции средний уровень вариант 17

double[,] BuildUpperTriangularMatrix(double[] elements, int elementCount)
{
    int n = 0;
    while (n * (n + 1) / 2 < elementCount)
    {
        n++;
    }

    double[,] matrix = new double[n, n];

    int index = 0;
    for (int i = 0; i < n; i++)
    {
        for (int j = i; j < n; j++)
        {
            if (index < elementCount)
            {
                matrix[i, j] = elements[index];
                index++;
            }
            else
            {
                matrix[i, j] = 0; 
            }
        }
    }

    return matrix;
}
double[] rowMatrix = new double[16];
for (int i = 0; i < 16; i++)
{
    rowMatrix[i] = i + 1; 
}

Console.WriteLine("Исходная строка:");
Console.WriteLine(string.Join(" ", rowMatrix));
Console.WriteLine();

double[,] upperTriangular = BuildUpperTriangularMatrix(rowMatrix, rowMatrix.Length);

int n = upperTriangular.GetLength(0);
Console.WriteLine($"Верхняя треугольная матрица {n}x{n}:");
for (int i = 0; i < n; i++)
{
    for (int j = 0; j < n; j++)
    {
        Console.Write(upperTriangular[i, j].ToString().PadLeft(3) + " ");
    }
    Console.WriteLine();
}
