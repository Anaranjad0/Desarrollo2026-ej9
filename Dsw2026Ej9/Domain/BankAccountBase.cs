using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej9.Domain
{
    internal class BankAccountBase
    {
        public string Number { get; protected set; }
        public decimal Balance { get; protected set; }
        public string[] Holders { get; set; } = new string[0];
        public Status Status { get; protected set; }

        public BankAccountBase(string number, decimal balance)
        {
            Number = number;
            Balance = balance;
            Status = Status.Active;
        }

        public void CheckBalance()
        {
            Console.WriteLine($"El saldo de su cuenta es : {Balance}");
            Console.WriteLine($"\nEl estado de su cuenta es : {Status}");
        }
    }
}
