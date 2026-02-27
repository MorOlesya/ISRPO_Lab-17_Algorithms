
System.Console.WriteLine("Калькулятор чаевых");
System.Console.Write("Введите сумму счёта (руб.): ");
double bill = Convert.ToDouble(Console.ReadLine());
System.Console.Write("Введите процент чаевых: ");
double tipPercent = Convert.ToDouble(Console.ReadLine());

double tipAmount = bill * (tipPercent / 100);
double totalAmount = tipAmount + bill;

System.Console.WriteLine("\nРезультат:");
System.Console.WriteLine($"Сумма счёта: {bill} руб.");
System.Console.WriteLine($"Чаевые ({tipPercent}): {tipAmount} руб.");
System.Console.WriteLine($"Итого к оплате: {totalAmount} руб.");

System.Console.WriteLine("Спасибо за использование калькулятора!");