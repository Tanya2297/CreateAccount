using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

internal class ProgramUNum
{
    static void Main(string[] args)
    {
        //создание и заполнение объекта с фиксированными данными (тип Checking)
        BankAccount createdAccount = new BankAccount(); 
        createdAccount.Populate(150000.75m); //номер сгенерируется (123)

        //создание аккаунта с помощью ввода данных с консоли 
        BankAccount account = NewBankAccount();

        // Вывод информации о счетах тремя разными способами
        Console.WriteLine("\n=============================");
        Console.WriteLine("Информация о созданном (статические методы):");
        BankAccount.AccountInfoToWrite(createdAccount);
        BankAccount.AccountInfoToWriteFild(createdAccount);
        createdAccount.DisplayAccountInfo();

        Console.WriteLine("\n=============================");
        Console.WriteLine("Информация о счете (статические методы):");
        BankAccount.AccountInfoToWrite(account);
        BankAccount.AccountInfoToWriteFild(account);
        account.DisplayAccountInfo();

        Console.WriteLine("\nНажмите любую клавишу для выхода...");
        Console.ReadKey();
    }

    
    //Создание счета с помощью ввода данных с консоли 
    private static BankAccount NewBankAccount()
    {
        Console.WriteLine("\nСоздание аккаунта с помощью ввода данных пользователем:\n");

        Console.Write("Введите баланс счета: ");
        decimal accBalance = decimal.Parse(Console.ReadLine());

        //вывод всех доступных типов счетов
        int index = 1;
        foreach (AccountType type in Enum.GetValues(typeof(AccountType)))
        {
            Console.WriteLine($"{index}. {type}");
            index++;
        }
        Console.Write($"Выберите тип счета (1-{index - 1}): ");
        int typeIndex = int.Parse(Console.ReadLine());
        AccountType accType = (AccountType)typeIndex;

        //создание нового аккаунта с использованием конструктора, который генерирует номер
        BankAccount myAccount = new BankAccount(accBalance, accType);
        return myAccount;
    }
}