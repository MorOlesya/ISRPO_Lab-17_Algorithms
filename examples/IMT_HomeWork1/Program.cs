

System.Console.Write("Введите ваш вес (кг.): ");
double weight = Convert.ToDouble(Console.ReadLine());
System.Console.Write("Введите ваш рост (м.): ");
double hight = Convert.ToDouble(Console.ReadLine());

double imt = weight / (hight * hight);
if (imt < 18.5)
{
    System.Console.WriteLine("Категория: Недостаточный вес");
    System.Console.WriteLine("Рекомендация: следить за количеством принимаемой еды и достатком калорий, белков и углеродов");
}
else if (18.5 <= imt && imt <= 24.9)
{
    System.Console.WriteLine("Категория: Нормальный вес");
    System.Console.WriteLine("Рекомендация: продолжайте в том же духе!");
}
else if (25.0 <= imt && imt <= 29.9)
{
    System.Console.WriteLine("Категория: Избыточный вес");
    System.Console.WriteLine("Рекомендация: следует пересмотреть свое питание");
}
else
{
    System.Console.WriteLine("Категория: Ожирение");
    System.Console.WriteLine("Рекомендация: следует пересмотреть свое питание и заняться физической активностью");
}