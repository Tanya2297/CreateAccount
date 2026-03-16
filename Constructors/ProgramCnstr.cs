using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

internal class ProgramCnstr
{
    static void Main(string[] args)
    {
        // Объявление переменных для счетов
        //BankAccount acc1, acc2, acc3, acc4;

        //// Создание экземпляров с использованием разных конструкторов
        //acc1 = new BankAccount();                          // Конструктор по умолчанию (Checking, 0)
        //acc2 = new BankAccount(AccountType.Deposit);       // Только тип Deposit, баланс 0
        //acc3 = new BankAccount(100);                       // Только баланс 100, тип Checking
        //acc4 = new BankAccount(AccountType.Deposit, 500);  // Тип Deposit и баланс 500

        //// Вывод информации о каждом счете
        //BankAccount.AccountInfoToWrite(acc1);
        //BankAccount.AccountInfoToWrite(acc2);
        //BankAccount.AccountInfoToWrite(acc3);
        //BankAccount.AccountInfoToWrite(acc4);


        // Создаем несколько счетов с разными типами и балансами
        BankAccount acc1 = new BankAccount(AccountType.Checking, 500);
        BankAccount acc2 = new BankAccount(AccountType.Deposit, 1000);
        BankAccount acc3 = new BankAccount(AccountType.Checking);
        BankAccount acc4 = new BankAccount(AccountType.Deposit, 500);

        // Выполняем различные операции (транзакции) над счетами
        acc1.Deposit(1000);      // Пополнение
        acc1.Withdraw(200);      // Снятие

        acc2.Deposit(5000);      // Пополнение

        acc3.Withdraw(50);        // Снятие (недостаточно средств – транзакция не создастся)

        acc4.Deposit(2000);       // Пополнение
        acc4.Deposit(300);        // Еще пополнение
        acc4.Withdraw(100);       // Снятие

        // Выводим информацию по каждому счету
        BankAccount.AccountInfoToWrite(acc1);
        BankAccount.AccountInfoToWrite(acc2);
        BankAccount.AccountInfoToWrite(acc3);
        BankAccount.AccountInfoToWrite(acc4);

        // Тестируем автоматическое освобождение через using
        BankAccountDispose();

        //создаем два счета с начальным балансом 100 (тип Checking, номера генерируются)
        //BankAccount b1 = new BankAccount();
        //b1.Populate(100); // баланс 100, тип Checking, номер 123
        //BankAccount b2 = new BankAccount();
        //b2.Populate(100); // баланс 100, тип Checking, номер 124

        //Console.WriteLine("Состояние счетов до перевода:");
        //Console.WriteLine("Счет 1: тип {0}, номер {1}, баланс {2}", b1.Type(), b1.Number(), b1.Balance());
        //Console.WriteLine("Счет 2: тип {0}, номер {1}, баланс {2}", b2.Type(), b2.Number(), b2.Balance());

        ////переводим 10 со счета b2 на счет b1
        //Console.WriteLine("\nПеревод 10 рублей со счета 2 на счет 1:");
        //b1.TransferFrom(b2, 10);

        //Console.WriteLine("\nСостояние счетов после перевода:");
        //Console.WriteLine("Счет 1: тип {0}, номер {1}, баланс {2}", b1.Type(), b1.Number(), b1.Balance());
        //Console.WriteLine("Счет 2: тип {0}, номер {1}, баланс {2}", b2.Type(), b2.Number(), b2.Balance());

        ////Пробуем перевести сумму больше доступной
        //Console.WriteLine("\nПопытка перевести 200 рублей со счета 2 на счет 1:");
        //b1.TransferFrom(b2, 200);

        //Console.WriteLine("\nСостояние счетов после неудачного перевода:");
        //Console.WriteLine("Счет 1: тип {0}, номер {1}, баланс {2}", b1.Type(), b1.Number(), b1.Balance());
        //Console.WriteLine("Счет 2: тип {0}, номер {1}, баланс {2}", b2.Type(), b2.Number(), b2.Balance());

        Console.WriteLine("\nНажмите любую клавишу для выхода...");
        Console.ReadKey();
    }

    static void BankAccountDispose()
    {
        Console.WriteLine("\n--- Демонстрация using и Dispose ---");
        using (BankAccount account1 = new BankAccount())
        {
            account1.Deposit(100);
            account1.Withdraw(50);
            account1.Deposit(75);
            account1.Withdraw(50);
            account1.Withdraw(30);
            account1.Deposit(40);
            account1.Deposit(200);
            account1.Withdraw(250);
            account1.Deposit(25);

            BankAccount.AccountInfoToWrite(account1);
        } // здесь автоматически вызовется Dispose() для account1
        Console.WriteLine("Объект account1 уничтожен, данные сохранены в файл Transactions.Dat.");
    }
}
