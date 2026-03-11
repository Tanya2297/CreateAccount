using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

internal class Program
{
    static void Main(string[] args)
    {
        //создание и заполнение объекта с фиксированными данными через метод Populate
        Console.WriteLine("=== Демонстрация работы с классом BankAccount ===\n");

        BankAccount createdAccount = new BankAccount(); //создание 
        createdAccount.Populate(4081781500012345678L, 150000.75m);

        Console.WriteLine("Счет, созданный через метод Populate:");
        createdAccount.DisplayAccountInfo();   //выводим информацию
        Console.WriteLine();

        //создание счета с помощью ввода данных с консоли
        Console.WriteLine("--- Создание счета с вводом данных с клавиатуры ---\n");

        Console.Write("Введите номер счета (целое число): ");
        long number = long.Parse(Console.ReadLine());

        Console.Write("Введите начальный баланс: ");
        decimal balance = decimal.Parse(Console.ReadLine());

        //выводим все доступные типы счетов из перечисления AccountType
        Console.WriteLine("\nДоступные типы счетов:");
        int index = 0;
        foreach (AccountType type in Enum.GetValues(typeof(AccountType)))
        {
            Console.WriteLine($"{index}. {type}");
            index++;
        }

        Console.Write($"Выберите тип счета (введите число от 0 до {index - 1}): ");
        int typeIndex = int.Parse(Console.ReadLine());

        //преобразуем введенное число в элемент перечисления (с проверкой)
        AccountType accType;
        if (typeIndex >= 0 && typeIndex < index)
        {
            accType = (AccountType)typeIndex;
        }
        else
        {
            Console.WriteLine("Неверный выбор. Установлен тип Checking (текущий счет).");
            accType = AccountType.Checking;
        }

        //создаем объект, используя конструктор с параметрами
        BankAccount myAccount = new BankAccount(number, balance, accType);

        Console.WriteLine("\nИнформация о созданном счете (через метод DisplayAccountInfo):");
        myAccount.DisplayAccountInfo();
        Console.WriteLine();

        //демонстрация работы статических методов вывода информации
        Console.WriteLine("==============================================");
        Console.WriteLine("Вывод информации через статические методы:\n");

        //для счета createdAccount
        Console.WriteLine("Счет, созданный через Populate:");
        BankAccount.AccountInfoToWrite(createdAccount);
        BankAccount.AccountInfoToWriteFild(createdAccount);

        //для счета myAccount
        Console.WriteLine("\nСчет, созданный через ввод с клавиатуры:");
        BankAccount.AccountInfoToWrite(myAccount);
        BankAccount.AccountInfoToWriteFild(myAccount);

        Console.WriteLine("\nНажмите любую клавишу для выхода...");
        Console.ReadKey();
    }
}
