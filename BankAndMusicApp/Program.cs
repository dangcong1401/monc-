﻿using System;
using System.Collections.Generic;

namespace ExamApp
{
    // ====================== BÀI 1: ACCOUNT SYSTEM ======================
    public interface IAccount
    {
        void CheckBalance();
        void Transfer(decimal amount);
    }

    public abstract class Account : IAccount
    {
        protected decimal balance;

        public Account(decimal balance)
        {
            this.balance = balance;
        }

        public abstract void CheckBalance();
        public abstract void Transfer(decimal amount);
    }

    public class NormalAccount : Account
    {
        public NormalAccount(decimal balance) : base(balance) { }

        public override void CheckBalance()
        {
            Console.WriteLine($"Your balancer: {balance:N0} đ");
        }

        public override void Transfer(decimal amount)
        {
            if (amount > balance)
            {
                Console.WriteLine("Not enough balance!");
                return;
            }
            balance -= amount;
            Console.WriteLine($"Your transferred {amount:N0} đ, Your balancer: {balance:N0} đ");
        }
    }

    public class ExchangeAccount : Account
    {
        private decimal exchangeRate;
        private decimal amount;

        public ExchangeAccount(decimal exchangeRate, decimal amount) : base(exchangeRate * amount)
        {
            this.exchangeRate = exchangeRate;
            this.amount = amount;
        }

        public override void CheckBalance()
        {
            Console.WriteLine($"Your balancer: {balance:N0} đ");
        }

        public override void Transfer(decimal amountTransfer)
        {
            if (amountTransfer > balance)
            {
                Console.WriteLine("Not enough balance!");
                return;
            }
            balance -= amountTransfer;
            Console.WriteLine($"Your transferred {amountTransfer:N0} đ, Your balancer: {balance:N0} đ");
        }
    }

    // ====================== BÀI 2: INSTRUMENT STORE ======================
    public abstract class Instrument
    {
        public string Name { get; set; }
        public int Year { get; set; }

        public Instrument(string name, int year)
        {
            Name = name;
            Year = year;
        }

        public abstract void Play();
        public abstract void ShowInfo();
    }

    public class Guitar : Instrument
    {
        public int Strings { get; set; }

        public Guitar(string name, int year, int strings) : base(name, year)
        {
            Strings = strings;
        }

        public override void Play()
        {
            Console.WriteLine($"{Name} is playing with {Strings} strings!");
        }

        public override void ShowInfo()
        {
            Console.WriteLine($"Instrument: {Name}, Year: {Year}, Strings: {Strings}");
        }
    }

    public class Piano : Instrument
    {
        public int Keys { get; set; }

        public Piano(string name, int year, int keys) : base(name, year)
        {
            Keys = keys;
        }

        public override void Play()
        {
            Console.WriteLine($"{Name} is playing with {Keys} keys!");
        }

        public override void ShowInfo()
        {
            Console.WriteLine($"Instrument: {Name}, Year: {Year}, Keys: {Keys}");
        }
    }

    // ====================== MAIN PROGRAM ======================
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Choose option: ");
            Console.WriteLine("1. Bank Account System");
            Console.WriteLine("2. Instrument Store");
            int option = int.Parse(Console.ReadLine());

            if (option == 1)
            {
                RunBankSystem();
            }
            else if (option == 2)
            {
                RunInstrumentStore();
            }
            else
            {
                Console.WriteLine("Invalid option!");
            }
        }

        static void RunBankSystem()
        {
            Console.WriteLine("Choose account type: 1. Normal  2. Exchange");
            int choice = int.Parse(Console.ReadLine());

            Account account;

            if (choice == 1)
            {
                Console.Write("Enter your balance (VND): ");
                decimal bal = decimal.Parse(Console.ReadLine());
                account = new NormalAccount(bal);
            }
            else
            {
                Console.Write("Enter exchange rate (e.g. 25000): ");
                decimal rate = decimal.Parse(Console.ReadLine());

                Console.Write("Enter amount in foreign currency (e.g. USD): ");
                decimal amt = decimal.Parse(Console.ReadLine());

                account = new ExchangeAccount(rate, amt);
            }

            account.CheckBalance();

            Console.Write("Enter amount to transfer: ");
            decimal transfer = decimal.Parse(Console.ReadLine());

            account.Transfer(transfer);
        }

        static void RunInstrumentStore()
        {
            List<Instrument> instruments = new List<Instrument>
            {
                new Guitar("Guitar Classic", 2020, 6),
                new Guitar("Bass Guitar", 2019, 5),
                new Piano("Grand Piano", 2021, 88),
                new Piano("Digital Piano", 2022, 76),
                new Guitar("Electric Guitar", 2023, 7)
            };

            Console.WriteLine("\nInstrument List:");
            foreach (var ins in instruments)
            {
                ins.ShowInfo();
                ins.Play();
            }
        }
    }
}