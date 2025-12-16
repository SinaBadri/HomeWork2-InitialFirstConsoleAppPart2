using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWork2.Task2_Banking_transaction_class
{
    class BankAccount
    {
        private int balance;

        public BankAccount(int initialBalance = 0)
        {
            balance = initialBalance;
        }

        public void Deposit(double amount)
        {
            if (amount > 0)
            {
                balance += (int)amount;
                Console.WriteLine($"{amount} was deposited.");
            }
            else
            {
                Console.WriteLine("The deposit amount must be greater than 0.");
            }
        }

        public void Withdraw(double amount)
        {
            if (amount <= balance)
            {
                balance -= (int)amount;
                Console.WriteLine($"{amount} withdrawn.");
            }
            else
            {
                Console.WriteLine($"Insufficient balance.Withdrawn of {amount} is not possible");
            }
        }

        public void ShowBalance()
        {
            Console.WriteLine($"Current balance: {balance}");
        }
    }
}
