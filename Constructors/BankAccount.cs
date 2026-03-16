using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

internal sealed class BankAccount : IDisposable
{
    
    //Закрытые поля класса 
    private long accNo; //номер счета
    private decimal accBalance;  //баланс счета
    private AccountType accType; //тип счета
    private static long nextAccNo = 123; // начальное значение для генерации номеров

    private Queue tranQueue = new Queue();  //очередь транзакций по данному счету

    //Флаг для паттерна Dispose
    private bool disposed = false;

    //Конструктор по умолчанию
    public BankAccount() { }

    //Конструктор для создания счета с заданными балансом и типом (номер генерируется)
    public BankAccount(decimal balance, AccountType type)
    {
        accNo = NextNumber();
        accBalance = balance;
        accType = type;
        tranQueue = new Queue(); //инициализация пустой очереди
    }

    //Конструктор с тремя параметрами 
    public BankAccount(long number, decimal balance, AccountType type)
    {
        accNo = number;
        accBalance = balance;
        accType = type;
    }

    //метод для заполнения счета данными 
    public void Populate(decimal balance)
    {
        accNo = NextNumber(); //номер счета
        accBalance = balance; //баланс
        accType = AccountType.Checking; //по умолчанию текущий счет
    }

    //конструктор, принимающий только тип счета.
    public BankAccount(AccountType aType)
    {
        accNo = NextNumber();
        accType = aType;
        accBalance = 0;
    }


    //конструктор, принимающий только начальный баланс.
    public BankAccount(decimal aBal)
    {
        accNo = NextNumber();
        accType = AccountType.Checking;
        accBalance = aBal;
    }

    //конструктор, принимающий и тип счета, и начальный баланс.
    public BankAccount(AccountType aType, decimal aBal)
    {
        accNo = NextNumber();
        accType = aType;
        accBalance = aBal;
    }

    //методы доступа к закрытым полям
    public long Number() { return accNo; }  //возвращает номер счета
    public decimal Balance() { return accBalance; }  //возвращает баланс счета
    public AccountType Type() { return accType; } //возвращает тип счета

    //статический закрытый метод для генерации уникального номера счета 
    private static long NextNumber()
    {
        return nextAccNo++;
    }

    //Выводит информацию о счете на экран, используя методы доступа (нестатический метод)
    public void DisplayAccountInfo()
    {
        Console.WriteLine("Информация о счете (нестатический метод):");
        Console.WriteLine($"Номер счета: {Number()}");
        Console.WriteLine($"Баланс: {Balance()}");
        Console.WriteLine($"Тип счета: {Type()}");
        Console.WriteLine("--------------------------------------------------");
    }

    //статический метод для вывода информации, использующий методы доступа доступа к закрытым полям
    public static void AccountInfoToWrite(BankAccount toWrite)
    {
        Console.WriteLine("--- Чтение методов доступа к закрытым полям класса ---");
        Console.WriteLine("Номер счета: {0}", toWrite.Number());
        Console.WriteLine("Баланс счета: {0}", toWrite.Balance());
        Console.WriteLine("Тип счета: {0}", toWrite.Type());

        Console.WriteLine("Транзакции:");

        //получаем очередь транзакций
        Queue transactions = toWrite.Transactions();

        //ароверяем, есть ли транзакции
        if (transactions.Count == 0)
        {
            Console.WriteLine(" Транзакций пока нет.");
        }
        else
        {
            //перебираем все элементы очереди
            foreach (BankTransaction tran in transactions)
            {
                //выводим дату/время и сумму
                Console.WriteLine("Дата/время: {0}\tСумма: {1}", tran.When(), tran.Amount());
            }
        }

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


    //Внесение средств на счет
    public decimal Deposit(decimal amount)
    {
        if (amount < 0)
        {
            Console.WriteLine("Сумма вклада не может быть отрицательной.");
            return accBalance;
        }
        accBalance += amount;

        //создаем транзакцию и помещаем её в очередь
        BankTransaction tran = new BankTransaction(amount);
        tranQueue.Enqueue(tran);

        return accBalance;
    }


    //Снятие средств со счета
    public bool Withdraw(decimal amount)
    {
        if (amount < 0)
        {
            Console.WriteLine("Сумма снятия не может быть отрицательной.");
            return false;
        }
        bool sufficientFunds = accBalance >= amount;
        if (sufficientFunds)
        {
            accBalance -= amount;

            //создаем транзакцию с отрицательной суммой (снятие) и добавляем в очередь
            BankTransaction tran = new BankTransaction(-amount);
            tranQueue.Enqueue(tran);
        }
        return sufficientFunds;
    }


    //перевод денег с указанного счета на текущий
    public void TransferFrom(BankAccount accFrom, decimal amount)
    {
        if (accFrom.Withdraw(amount))
        {
            this.Deposit(amount);
            Console.WriteLine($"Перевод {amount} выполнен успешно.");
        }
        else
        {
            Console.WriteLine("Перевод не удался: недостаточно средств на счете-источнике.");
        }
    }

    //возвращает очередь транзакций, связанных со счетом
    public Queue Transactions()
    {
        return tranQueue;
    }

    // --- Реализация IDisposable ---
    public void Dispose()
    {
        if (!disposed)
        {
            //запись информации о счете и транзакциях в файл
            StreamWriter swFile = File.AppendText("Transactions.Dat");

            swFile.WriteLine("Номер счета: {0}", accNo);
            swFile.WriteLine("Баланс счета: {0}", accBalance);
            swFile.WriteLine("Тип счета: {0}", accType);
            swFile.WriteLine("Транзакции:");

            foreach (BankTransaction tran in tranQueue)
            {
                swFile.WriteLine("Дата/время: {0}\tСумма: {1}", tran.When(), tran.Amount());
            }

            swFile.Close();

            disposed = true;

            // Сообщаем сборщику мусора, что финализатор вызывать не нужно
            GC.SuppressFinalize(this);
        }
    }

    //Деструктор (финализатор) - вызывается сборщиком мусора
    ~BankAccount()
    {
        Dispose();
    }

}