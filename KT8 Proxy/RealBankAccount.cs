using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KT8_Proxy
{
    public class RealBankAccount : IBankAccount
    {
        private decimal _balance;

        public RealBankAccount(decimal initialBalance)
        {
            _balance = initialBalance;
        }

        public void Deposit(decimal amount)
        {
            _balance += amount;
            Console.WriteLine($"[RealBankAccount] Депозит {amount} руб. Новый баланс: {_balance}");
        }

        public bool Withdraw(decimal amount)
        {
            if (_balance >= amount)
            {
                _balance -= amount;
                Console.WriteLine($"[RealBankAccount] Снятие {amount} руб. Новый баланс: {_balance}");
                return true;
            }
            else
            {
                Console.WriteLine($"[RealBankAccount] Недостаточно средств для снятия {amount} руб. Текущий баланс: {_balance}");
                return false;
            }
        }

        public decimal GetBalance()
        {
            return _balance;
        }
    }

}
