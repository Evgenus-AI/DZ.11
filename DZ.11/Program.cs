#define DEBUG_ACCOUNT

using System;
using System.Collections;
using System.Diagnostics;

enum AccountType
{
    Current,
    Savings
}

class BankTransaction
{
    private DateTime date;
    private decimal amount;

    public BankTransaction(decimal amount)
    {
        date = DateTime.Now;
        this.amount = amount;
    }

    public DateTime Date
    {
        get { return date; }
    }

    public decimal Amount
    {
        get { return amount; }
    }
}

class BankAccount
{
    private static int nextNumber = 1;

    private int accountNumber;
    private decimal balance;
    private AccountType type;
    private string holder = "";

    private Queue transactions = new Queue();

    public BankAccount(decimal balance, AccountType type)
    {
        accountNumber = nextNumber++;
        this.balance = balance;
        this.type = type;
    }

    public int AccountNumber
    {
        get { return accountNumber; }
    }

    public AccountType Type
    {
        get { return type; }
    }

    public string Holder
    {
        get { return holder; }
        set { holder = value; }
    }

    public BankTransaction this[int index]
    {
        get
        {
            return (BankTransaction)transactions.ToArray()[index];
        }
    }

    public decimal GetBalance()
    {
        return balance;
    }

    public bool Deposit(decimal amount)
    {
        if (amount <= 0)
            return false;

        balance += amount;
        transactions.Enqueue(new BankTransaction(amount));
        return true;
    }

    public bool Withdraw(decimal amount)
    {
        if (amount <= 0 || amount > balance)
            return false;

        balance -= amount;
        transactions.Enqueue(new BankTransaction(-amount));
        return true;
    }

    public void PrintTransactions()
    {
        foreach (BankTransaction transaction in transactions)
        {
            Console.WriteLine($"{transaction.Date}: {transaction.Amount}");
        }
    }

    // Метод вызывается только при наличии DEBUG_ACCOUNT
    [Conditional("DEBUG_ACCOUNT")]
    public void DumpToScreen()
    {
        Console.WriteLine($"Номер счета: {AccountNumber}");
        Console.WriteLine($"Тип счета: {Type}");
        Console.WriteLine($"Держатель счета: {Holder}");
        Console.WriteLine($"Баланс: {balance}");
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Упражнение 14.1. Условный атрибут");

        BankAccount account = new BankAccount(1000, AccountType.Current);
        account.Holder = "Евген";

        account.DumpToScreen();
    }
}