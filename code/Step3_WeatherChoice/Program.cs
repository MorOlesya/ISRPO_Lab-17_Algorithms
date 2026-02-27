

System.Console.WriteLine("Выбор одежды по погоде");
System.Console.Write("Введите текущую температуру (℃): ");

int temperature = Convert.ToInt32(System.Console.ReadLine());
if (temperature >= 20)
{
    System.Console.WriteLine("Наденьте легкую одежду");
}
else
{
    System.Console.WriteLine("Наденьте теплую одежду");
}
System.Console.WriteLine("Хорошего дня!");