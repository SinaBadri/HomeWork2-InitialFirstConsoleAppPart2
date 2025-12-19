using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWork2.Task2_Banking_transaction_class
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BankAccount account = new BankAccount(1000);
            account.ShowBalance();

            account.Deposit(500);
            account.ShowBalance();

            account.Deposit(0);
            account.ShowBalance();

            account.Withdraw(300);
            account.ShowBalance();

            account.Withdraw(2000);
            account.ShowBalance();
        }
    }
}
