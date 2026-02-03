using KT8_Proxy;

class Program
{
    static void Main(string[] args)
    {
        RealBankAccount realAccount = new RealBankAccount(10000);

        IBankAccount userProxy = new SecureBankAccountProxy(realAccount, "User");
        IBankAccount adminProxy = new SecureBankAccountProxy(realAccount, "Admin");
        IBankAccount viewerProxy = new SecureBankAccountProxy(realAccount, "Viewer");

        Console.WriteLine("=== Сценарий: пользователь с ролью 'User' ===");
        userProxy.Deposit(200);  
        userProxy.Withdraw(100);    
        userProxy.GetBalance();     

        Console.WriteLine("\n=== Сценарий: пользователь с ролью 'Admin' ===");
        adminProxy.Withdraw(300);   
        adminProxy.Deposit(500);    
        adminProxy.GetBalance();    

        Console.WriteLine("\n=== Сценарий: пользователь с ролью 'Viewer' ===");
        viewerProxy.Withdraw(100);  
        viewerProxy.Deposit(400);   
        viewerProxy.GetBalance();   

        Console.WriteLine("\nНажмите любую клавишу для выхода...");
        Console.ReadKey();
    }
}
