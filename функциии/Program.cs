//функции средний уровень 

Random rnd = new Random();
int[] arr = new int[16];
for (int i = 0; i < 16; i++) arr[i] = rnd.Next(10, 99);

int n = 4;
int[,] lower = new int[n, n];
int pos = 0;


for (int i = 0; i < n; i++)
    for (int j = 0; j <= i; j++)
        lower[i, j] = arr[pos++];


int[,] upper = new int[n, n];
for (int i = 0; i < n; i++)
    for (int j = 0; j < n; j++)
        upper[i, j] = lower[j, i];


Console.WriteLine("Числа: " + string.Join(" ", arr));
Console.WriteLine("\nВерхняя треугольная матрица:");
for (int i = 0; i < n; i++)
{
    for (int j = 0; j < n; j++)
        Console.Write(upper[i, j] + " ");
    Console.WriteLine();
}
