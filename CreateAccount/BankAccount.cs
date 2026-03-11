using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

internal class BankAccount
{
    //Закрытые поля класса 
    private long accNo; //номер счета
    private decimal accBalance;  //баланс счета
    private AccountType accType; //тип счета

    //Конструктор по умолчанию
    public BankAccount() { }

    //Конструктор с параметрами
    public BankAccount(long number, decimal balance, AccountType type)
    {
        accNo = number; //номер счета
        accBalance = balance; //начальный баланс
        accType = type; //тип счета
    }

    //метод для заполнения счета данными 
    public void Populate(long number, decimal balance)
    {
        accNo = number; //номер счета
        accBalance = balance; //баланс
        accType = AccountType.Checking; //по умолчанию текущий счет
    }

    //методы доступа к закрытым полям
    public long Number() { return accNo; }  //возвращает номер счета
    public decimal Balance() { return accBalance; }  //возвращает баланс счета
    public AccountType Type() { return accType; } //возвращает тип счета


    //Выводит информацию о счете на экран, используя методы доступа.
    public void DisplayAccountInfo()
    {
        Console.WriteLine("Информация о счете:");
        Console.WriteLine($"Номер счета: {Number()}");
        Console.WriteLine($"Баланс: {Balance()}");
        Console.WriteLine($"Тип счета: {Type()}");
    }

    //статический метод для вывода информации, использующий методы доступа доступа к закрытым полям
    public static void AccountInfoToWrite(BankAccount toWrite)
    {
        Console.WriteLine("--- Чтение методов доступа к закрытым полям класса ---");
        Console.WriteLine("Номер счета: {0}", toWrite.Number());
        Console.WriteLine("Баланс счета: {0}", toWrite.Balance());
        Console.WriteLine("Тип счета: {0}", toWrite.Type());
        Console.WriteLine("--------------------------------------------------");
    }

    //статический метод для вывода информации, использующий прямое обращение к закрытым полям
    public static void AccountInfoToWriteFild(BankAccount toWrite)
    {
        Console.WriteLine("------ Чтение закрытых полей класса -------");
        Console.WriteLine("Номер счета: {0}", toWrite.accNo);
        Console.WriteLine("Баланс счета: {0}", toWrite.accBalance);
        Console.WriteLine("Тип счета: {0}", toWrite.accType);
        Console.WriteLine("------------------------------------------");
    }
}
