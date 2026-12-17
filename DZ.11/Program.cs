using System;
using System.Collections;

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

    // Свойства только для чтения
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

    // Свойство только для чтения
    public int AccountNumber
    {
        get { return accountNumber; }
    }

    // Свойство только для чтения
    public AccountType Type
    {
        get { return type; }
    }

    // Свойство для чтения и записи
    public string Holder
    {
        get { return holder; }
        set { holder = value; }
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
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Упражнение 13.1. Свойства банковского счета");

        BankAccount account = new BankAccount(1000, AccountType.Current);

        account.Holder = "Евген";

        Console.WriteLine($"Номер счета: {account.AccountNumber}");
        Console.WriteLine($"Тип счета: {account.Type}");
        Console.WriteLine($"Держатель счета: {account.Holder}");

        account.Deposit(500);
        account.Withdraw(200);

        Console.WriteLine($"Баланс: {account.GetBalance()}");

        Console.WriteLine("История операций:");
        account.PrintTransactions();
    }
}