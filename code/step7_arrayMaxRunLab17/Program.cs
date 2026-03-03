
int[] array = [5, 4, 5, 3, 4];

int maxEl = 0;
foreach (int num in array)
{
    if (maxEl < num)
    {
        maxEl = num;
    }
}

System.Console.WriteLine($"Макс элемент: {maxEl}");