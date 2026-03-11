using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


internal class ProgramMMtds
{
    static void Main(string[] args)
    {

        //создаем два счета с помощью метода NewBankAccount (ввод данных)
        Console.WriteLine("Создание первого счета:");
        BankAccount berts = NewBankAccount();
        Console.WriteLine("\nСоздание второго счета:");
        BankAccount freds = NewBankAccount();

        // Тестируем методы Deposit и Withdraw на обоих счетах
        Console.WriteLine("\n=== Тестирование методов Deposit и Withdraw для счета berts ===");
        TestDeposit(berts);
        BankAccount.AccountInfoToWrite(berts);
        TestWithdraw(berts);
        BankAccount.AccountInfoToWriteFild(berts);

        Console.WriteLine("\n=== Тестирование методов Deposit и Withdraw для счета freds ===");
        TestDeposit(freds);
        freds.DisplayAccountInfo();
        TestWithdraw(freds);
        BankAccount.AccountInfoToWrite(freds);

        Console.WriteLine("\nНажмите любую клавишу для выхода...");
        Console.ReadKey();
    }

    //создание счета с помощью ввода данных с консоли (баланс и тип счета, номер генерируется)
    private static BankAccount NewBankAccount()
    {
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

        return new BankAccount(accBalance, accType);
    }

    //метод запрашивает сумму внесения
    public static void TestDeposit(BankAccount acc)
    {
        Console.Write("Введите сумму для внесения на счет: ");
        decimal amount = decimal.Parse(Console.ReadLine());
        decimal newBalance = acc.Deposit(amount);
        Console.WriteLine($"Новый баланс после внесения: {newBalance}");
    }

    //метод запрашивает сумму для снятия
    public static void TestWithdraw(BankAccount acc)
    {
        Console.Write("Введите сумму для снятия со счета: ");
        decimal amount = decimal.Parse(Console.ReadLine());
        if (!acc.Withdraw(amount))
        {
            Console.WriteLine("Недостаточно средств на счете.");
        }
        else
        {
            Console.WriteLine($"Снятие выполнено. Новый баланс: {acc.Balance()}");
        }
    }
}