using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

internal class BankTransaction
{
    //приватные поля только для чтения
    private readonly decimal amount;   //сумма транзакции (положительная – пополнение, отрицательная – снятие)
    private readonly DateTime when;     //дата и время совершения операции


    //возвращает сумму транзакции
    public decimal Amount()
    {
        return amount;
    }

    //возвращает дату и время транзакции
    public DateTime When()
    {
        return when;
    }

    //конструктор транзакции, автоматически текущее время
    public BankTransaction(decimal tranAmount)
    {
        amount = tranAmount;
        when = DateTime.Now; //свойство Now возвращает текущие дату и время
    }
}
