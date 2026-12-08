using System;

namespace ConsoleApp4
{
    public class BankAccount
    {
        public string Owner { get; set; }
        protected decimal _balance;
        private string _pin = string.Empty;

        public BankAccount(string owner, decimal balance, string pin)
        {
            Owner = owner;
            Balance = balance;
            Pin = pin;
        }

        public decimal Balance
        {
            get { return _balance; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Ошибка: Баланс не может быть отрицательным!");
                _balance = value;
            }
        }

        public string Pin
        {
            get { return _pin; }
            set
            {
                if (string.IsNullOrEmpty(value) || value.Length != 4 || !int.TryParse(value, out _))
                    throw new ArgumentException("Ошибка: PIN должен состоять ровно из 4 цифр!");
                _pin = value;
            }
        }

        public void Deposit(decimal amount)
        {
            if (amount <= 0) throw new ArgumentException("Сумма пополнения должна быть больше нуля!");
            Balance += amount;
        }

        public void Withdraw(decimal amount)
        {
            if (amount <= 0) throw new ArgumentException("Сумма снятия должна быть больше нуля!");
            if (amount > Balance) throw new ArgumentException("Недостаточно средств на счете!");
            Balance -= amount;
        }

        public decimal CalculateInterest(decimal ratePercent, int years)
        {
            if (ratePercent < 0 || years < 0)
                throw new ArgumentException("Ставка и срок не могут быть отрицательными!");

            double rate = (double)ratePercent / 100;
            return Balance * (decimal)Math.Pow(1 + rate, years);
        }

        // НОВЫЙ МЕТОД ДЛЯ ВЕТКИ feature/upgrade
        public void TransferTo(BankAccount other, decimal amount)
        {
            if (amount <= 0) throw new ArgumentException("Сумма перевода должна быть больше нуля!");
            this.Withdraw(amount);
            other.Deposit(amount);
            Console.WriteLine($"Переведено {amount} со счета {this.Owner} на счет {other.Owner}");
        }
    }
}