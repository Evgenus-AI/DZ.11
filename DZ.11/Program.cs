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

    // Индексатор для получения банковской операции - BankTransaction — тип возвращаемого объекта.
    // - this — ключевое слово, обозначающее здесь индексатор.
    // - int index — параметр, принимающий индекс.
    // - get — блок, выполняющийся при получении элемента.
    public BankTransaction this[int index]
    {
        get
        {
            return (BankTransaction)transactions.ToArray()[index];
        }
    }
    //transactions.ToArray() — преобразует очередь в массив типа object[], поскольку наша очередь необобщённая.
    // 
    // [index] — получает элемент полученного массива по указанному индексу.
    // 
    //(BankTransaction) — явно преобразует полученный object в тип BankTransaction.
    // 
    //return — возвращает полученный объект.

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
        Console.WriteLine("Упражнение 13.2. Индексатор банковских операций");

        BankAccount account = new BankAccount(1000, AccountType.Current);

        account.Deposit(500);
        account.Withdraw(200);

        BankTransaction t1 = account[0];
        BankTransaction t2 = account[1];

        Console.WriteLine($"Первая операция: {t1.Date}, {t1.Amount}");
        Console.WriteLine($"Вторая операция: {t2.Date}, {t2.Amount}");
    }
}