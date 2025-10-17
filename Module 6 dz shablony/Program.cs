using System;
using System.Collections.Generic;

namespace strategy
{
    interface IPaymentStrategy
    {
        void Pay(double amount);
    }
    class CardPayment : IPaymentStrategy
    {
        public void Pay(double amount)
        {
            Console.WriteLine($"Оплата картой Сумма {amount} успешно списана");
        }
    }
    class PayPalPayment : IPaymentStrategy
    {
        public void Pay(double amount)
        {
            Console.WriteLine($"PayPal Оплата {amount} прошла успешно");
        }
    }
    class CryptoPayment : IPaymentStrategy
    {
        public void Pay(double amount)
        {
            Console.WriteLine($"Криптовалюта Оплата {amount} завершена");
        }
    }
    class PaymentContext
    {
        private IPaymentStrategy _strategy;

        public void SetPaymentStrategy(IPaymentStrategy strategy)
        {
            _strategy = strategy;
        }
        public void Pay(double amount)
        {
            if (_strategy == null)
                Console.WriteLine("Ошибка способ оплаты не выбран");
            else
                _strategy.Pay(amount);
        }
    }
    interface IObserver
    {
        void Update(string currency, double rate);
    }
    interface ISubject
    {
        void AddObserver(IObserver observer);
        void RemoveObserver(IObserver observer);
        void NotifyObservers();
    }
    class CurrencyExchange : ISubject
    {
        private List<IObserver> observers = new List<IObserver>();
        private string currency;
        private double rate;
        public void SetRate(string currency, double rate)
        {
            this.currency = currency;
            this.rate = rate;
            Console.WriteLine($"\n Новый курс {currency} {rate} KZT ");
            NotifyObservers();
        }
        public void AddObserver(IObserver observer)
        {
            observers.Add(observer);
        }
        public void RemoveObserver(IObserver observer)
        {
            observers.Remove(observer);
        }
        public void NotifyObservers()
        {
            foreach (var obs in observers)
                obs.Update(currency, rate);
        }
    }
    class Bank : IObserver
    {
        public void Update(string currency, double rate)
        {
            Console.WriteLine($"Банк Курс {currency} обновлён до {rate}.");
        }
    }
    class TradingBot : IObserver
    {
        public void Update(string currency, double rate)
        {
            if (rate > 500)
                Console.WriteLine($"Бот {currency} дорог — стоит продать");
            else
                Console.WriteLine($"Бот {currency} дешёвый — стоит купить");
        }
    }
    class TelegramChannel : IObserver
    {
        public void Update(string currency, double rate)
        {
            Console.WriteLine($"Telegram Новый курс {currency}: {rate} KZT");
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Демонстрация паттерна «Стратегия»\n");
            PaymentContext context = new PaymentContext();
            Console.WriteLine("Выберите способ оплаты:");
            Console.WriteLine("1 Банковская карта");
            Console.WriteLine("2 PayPal");
            Console.WriteLine("3 Криптовалюта");
            Console.Write("> ");
            string choice = Console.ReadLine();
            double amount = 2500.0;
            switch (choice)
            {
                case "1":
                    context.SetPaymentStrategy(new CardPayment());
                    break;
                case "2":
                    context.SetPaymentStrategy(new PayPalPayment());
                    break;
                case "3":
                    context.SetPaymentStrategy(new CryptoPayment());
                    break;
                default:
                    Console.WriteLine("Неверный выбор, используем оплату по умолчанию (карта)");
                    context.SetPaymentStrategy(new CardPayment());
                    break;
            }
            context.Pay(amount);
            Console.WriteLine("\nНажмите Enter, чтобы перейти ко второй части");
            Console.ReadLine();
            Console.WriteLine("Паттерн Наблюдатель\n");
            CurrencyExchange exchange = new CurrencyExchange();
            Bank bank = new Bank();
            TradingBot bot = new TradingBot();
            TelegramChannel channel = new TelegramChannel();
            exchange.AddObserver(bank);
            exchange.AddObserver(bot);
            exchange.AddObserver(channel);
            exchange.SetRate("USD", 540.0);
            Console.WriteLine("\nВсе наблюдатели получили обновления");
            Console.ReadLine();
        }
    }
}