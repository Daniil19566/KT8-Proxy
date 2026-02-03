using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KT8_Proxy
{
    public class SecureBankAccountProxy : IBankAccount
    {
        private IBankAccount _realAccount;
        private string _currentUserRole;

        public SecureBankAccountProxy(IBankAccount realAccount, string currentUserRole)
        {
            _realAccount = realAccount;
            _currentUserRole = currentUserRole;
        }

        public void Deposit(decimal amount)
        {
            if (HasDepositRights())
            {
                Console.WriteLine("[Proxy] Проверка прав на внесение средств... OK");
                _realAccount.Deposit(amount);
            }
            else
            {
                Console.WriteLine("[Proxy] Доступ запрещён! Нет прав на внесение средств.");
            }
        }

        public bool Withdraw(decimal amount)
        {
            if (HasWithdrawRights())
            {
                Console.WriteLine("[Proxy] Проверка прав на снятие средств... OK");
                return _realAccount.Withdraw(amount);
            }
            else
            {
                Console.WriteLine("[Proxy] Доступ запрещён! Нет прав на снятие средств.");
                return false;
            }
        }

        public decimal GetBalance()
        {
            Console.WriteLine("[Proxy] Проверка прав на запрос баланса... OK");
            return _realAccount.GetBalance();
        }

        public bool HasDepositRights() 
        {
            return _currentUserRole == "Admin" || _currentUserRole == "User";
        }

        private bool HasWithdrawRights()
        {
            return _currentUserRole == "Admin";
        }


    }
}
