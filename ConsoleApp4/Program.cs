using System;

namespace ConsoleApp4
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Тестирование BankAccount ===\n");

            try
            {
                BankAccount acc = new BankAccount("Иван Иванов", 1000m, "1234");
                Console.WriteLine($"Владелец: {acc.Owner}, Баланс: {acc.Balance}");

                acc.Deposit(500m);
                Console.WriteLine($"После пополнения на 500: {acc.Balance}");

                acc.Withdraw(200m);
                Console.WriteLine($"После снятия 200: {acc.Balance}");

                decimal final = acc.CalculateInterest(10m, 2);
                Console.WriteLine($"Через 2 года под 10%: {final:F2}");

                // Проверка инварианта (Баланс < 0)
                Console.WriteLine("\nПробуем установить баланс -100...");
                acc.Balance = -100m;
            }
            catch (ArgumentException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(ex.Message);
                Console.ResetColor();
            }

            // НОВАЯ ТЕСТОВАЯ СТРОКА ДЛЯ ПРОВЕРКИ GIT REVERT
            Console.WriteLine("ЭТО ПЛОХОЙ КОММИТ");

            Console.WriteLine("\nНажмите любую клавишу...");
            Console.ReadKey();
        }
    }
}