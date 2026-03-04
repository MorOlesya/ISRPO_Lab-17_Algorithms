

Random rnd = new Random();
int rndNum = rnd.Next(1, 101);
System.Console.WriteLine("Загадано случайное число от 1 до 100");

while (true)
{
    System.Console.Write("Введите число: ");
    int userNum = Convert.ToInt32(Console.ReadLine());
    if (userNum == rndNum) break;

    if (userNum > rndNum) System.Console.WriteLine("Ваше число больше");
    else System.Console.WriteLine("Ваше число меньше");
    System.Console.WriteLine();
}

System.Console.WriteLine($"Вы угадали! \nЧисло: {rndNum}");