using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

internal class ProgramTransfer
{
    static void Main(string[] args)
    {
        //создаем два счета с начальным балансом 100 (тип Checking, номера генерируются)
        BankAccount b1 = new BankAccount();
        b1.Populate(100); // баланс 100, тип Checking, номер 123
        BankAccount b2 = new BankAccount();
        b2.Populate(100); // баланс 100, тип Checking, номер 124

        Console.WriteLine("Состояние счетов до перевода:");
        Console.WriteLine("Счет 1: тип {0}, номер {1}, баланс {2}", b1.Type(), b1.Number(), b1.Balance());
        Console.WriteLine("Счет 2: тип {0}, номер {1}, баланс {2}", b2.Type(), b2.Number(), b2.Balance());

        //переводим 10 со счета b2 на счет b1
        Console.WriteLine("\nПеревод 10 рублей со счета 2 на счет 1:");
        b1.TransferFrom(b2, 10);

        Console.WriteLine("\nСостояние счетов после перевода:");
        Console.WriteLine("Счет 1: тип {0}, номер {1}, баланс {2}", b1.Type(), b1.Number(), b1.Balance());
        Console.WriteLine("Счет 2: тип {0}, номер {1}, баланс {2}", b2.Type(), b2.Number(), b2.Balance());

        //Пробуем перевести сумму больше доступной
        Console.WriteLine("\nПопытка перевести 200 рублей со счета 2 на счет 1:");
        b1.TransferFrom(b2, 200);

        Console.WriteLine("\nСостояние счетов после неудачного перевода:");
        Console.WriteLine("Счет 1: тип {0}, номер {1}, баланс {2}", b1.Type(), b1.Number(), b1.Balance());
        Console.WriteLine("Счет 2: тип {0}, номер {1}, баланс {2}", b2.Type(), b2.Number(), b2.Balance());

        Console.WriteLine("\nНажмите любую клавишу для выхода...");
        Console.ReadKey();
    }
}
