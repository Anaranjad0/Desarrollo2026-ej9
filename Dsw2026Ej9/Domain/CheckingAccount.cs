using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej9.Domain
{
    internal class CheckingAccount : BankAccountBase
    {
        public decimal OverdraftLimit { get; set; }
        private decimal Commission { get; set; }

        public CheckingAccount(string number, decimal balance, string[] holders, decimal commission) : base(number, balance)
        {
            Holders = holders;
            Commission = commission;
        }

        public static CheckingAccount Create(string number, decimal balance, string[] holders, decimal commission, decimal overdraftLimit)
        {
            var account = new CheckingAccount(number, balance, holders, commission)
            {
                OverdraftLimit = overdraftLimit
            };
            return account;
        }

        public void Deposit(decimal ammount)
        {
            if(Status == Status.Active)
            {
                if(ammount > 0)
                {
                    ammount -= ammount * Commission;
                    Balance += ammount;
                    Console.WriteLine($"Deposit successful. Commission applied: {ammount * Commission:C}. New balance: {Balance:C}");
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
                if(Balance - ammount >= -OverdraftLimit)
                {
                    Balance -= ammount;
                    Console.WriteLine($"Withdrawal successful. New balance: {Balance:C}");
                }
                else
                {
                    throw new InsufficientBalance();
                }
                if (Balance < 0)
                {
                    Status = Status.Suspended;
                }
            }
            else
            {
                throw new AccountNoActive(Status);
            }
        }


    }
}
