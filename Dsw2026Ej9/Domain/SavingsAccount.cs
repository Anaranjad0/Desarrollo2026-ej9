using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej9.Domain
{
    internal class SavingsAccount : BankAccountBase
    {
        public decimal InterestRate {  get; set; }

        public SavingsAccount(string number, decimal balance, string[] holders) : base(number, balance)
        {
            Holders = holders;
        }

        public static SavingsAccount Create(string number, decimal balance, string[] holders, decimal interestRate)
        {
            var account = new SavingsAccount(number, balance, holders)
            {
                InterestRate = interestRate
            };
            return account;
        }

        public void Deposit(decimal ammount)
        {
            if(Status == Status.Active)
            {
                if(ammount > 0)
                {
                    Balance += ammount;
                    Console.WriteLine($"Deposit successful. New balance: {Balance:C}");
                }
                else 
                {
                    throw new InvalidAmount();
                }
            }
            else
            {
                throw new AccountNoActive(Status);
            }
        }

        public void Withdraw(decimal ammount)
        {
            if (Status == Status.Active)
            {
                if(ammount <= Balance)
                {
                    Balance -= ammount;
                    Console.WriteLine($"Withdrawal successful. New balance: {Balance:C}");
                }
                else
                {
                    throw new InsufficientBalance();
                }
            }
            else
            {
                throw new AccountNoActive(Status);
            }
        }

        public void ApplyInterest()
        {
            if(Status == Status.Active)
            {
                Balance += Balance * InterestRate;
                Console.WriteLine($"Interest applied. New balance: {Balance:C}");
            }
            else
            {
                throw new AccountNoActive(Status);
            }
        }

    }
}
