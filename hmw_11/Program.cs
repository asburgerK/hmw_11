#define DEBUG_ACCOUNT



using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Transactions;

public enum Type
{
    Checking,
    Savings
}

public enum MoneyOperation
{
    Add,
    Withdraw,
    Transfer
}



public class BankTransaction
{
    private readonly DateTime time;
    private readonly double amount;
    private readonly MoneyOperation type;

    private readonly int recipientNumber;
    private readonly int senderNumber;



    public DateTime Time => time;
    public double Amount => amount;
    public MoneyOperation Type => type;
    public int RecipientNumber => recipientNumber;
    public int SenderNumber => senderNumber;


    public BankTransaction(double amount, MoneyOperation type)
    {
        this.time = DateTime.Now;
        this.amount = amount;
        this.type = type;
    }
    public BankTransaction(double amount, MoneyOperation type, int recipientNumber, int senderNumber)
    {
        this.time = DateTime.Now;
        this.amount = amount;
        this.type = type;
        this.senderNumber = senderNumber;
        this.recipientNumber = recipientNumber;
    }



}

public class BankAccount : IDisposable
{
    private static int counterId = 0;

    private int number;
    private double balance;
    private Type accountType;

    private Queue<BankTransaction> transactions = new Queue<BankTransaction>();

    private MoneyOperation type;

    private string holder;

    public string Holder
    {
        get { return holder; }
        set { holder = value; }
    }


    private static int GenerateNumber()
    {
        return ++counterId;
    }

    public int Number => number;
    public Type AccountType => accountType;


    public BankAccount() : this(0.0, Type.Checking) { }

    public BankAccount(double balance) : this(balance, Type.Checking) { }


    public BankAccount(Type accountType) : this(0.0, accountType) { }


    public BankAccount(double balance, Type accountType)
    {
        this.number = GenerateNumber();
        this.balance = balance;
        this.accountType = accountType;
    }



    public void AddMoney(double amount)
    {
        type = MoneyOperation.Add;
        this.balance += amount;
        transactions.Enqueue(new BankTransaction(amount, type));
    }

    public void WithdrawMoney(double amount)
    {
        if (amount <= this.balance)
        {
            type = MoneyOperation.Withdraw;
            this.balance -= amount;
            transactions.Enqueue(new BankTransaction(amount, type));
        }
        else
        {
            Console.WriteLine("Вы нищий :(");
        }



    }

    public BankTransaction this[int index]
    {
        get
        {
            if (index < 0 || index >= transactions.Count)
            {
                throw new IndexOutOfRangeException("Invalid transaction index.");
            }
            return transactions.ElementAt(index);
        }
    }
    [Conditional("DEBUG_ACCOUNT")]
    public void DumpToScreen()
    {
        Console.WriteLine("Account Number: " + this.Number);
        Console.WriteLine("Account Balance: " + this.balance);
        Console.WriteLine("Account Type: " + this.AccountType);
        Console.WriteLine("Account Holder: " + this.Holder);
    }






    public bool Transfer(BankAccount recipient, double amount)
    {

        if (recipient == null)
        {
            Console.WriteLine("Счёт получателя не существует.");
            return false;
        }

        if (recipient == this)
        {
            Console.WriteLine("Нельзя перевести деньги на тот же счёт.");
            return false;
        }

        if (amount <= 0)
        {
            Console.WriteLine("Сумма перевода должна быть положительной.");
            return false;
        }

        if (amount > this.balance)
        {
            Console.WriteLine("Недостаточно средств для перевода. Вы нищий :(");
            return false;
        }
        type = MoneyOperation.Transfer;
        transactions.Enqueue(new BankTransaction(amount, type, recipient.Number, this.Number));



        this.balance -= amount;
        recipient.balance += amount;
        recipient.transactions.Enqueue(new BankTransaction(amount, type, recipient.Number, this.Number));
        Console.WriteLine($"Перевод {amount} со счёта #{this.Number} на счёт #{recipient.Number} выполнен успешно.");
        return true;
    }

    public void Dispose()
    {
        using (var writer = new StreamWriter("transactions.txt"))
        {
            foreach (var transaction in transactions)
            {
                writer.WriteLine($"Time: {transaction.Time}, Amount: {transaction.Amount}, Type: {transaction.Type}");
            }
        }
        GC.SuppressFinalize(this);
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        

        BankAccount account1 = new BankAccount(1000.0, Type.Checking);
        
        Console.WriteLine();

        
        
        BankAccount account2 = new BankAccount(5000.0, Type.Savings);

        

        account1.Holder = "Иван Иванов";
        account2.Holder = "Пётр Петров";
        account1.DumpToScreen();
        account2.DumpToScreen();

        account1.AddMoney(500.0);
        account1.DumpToScreen();

        account2.WithdrawMoney(10000.0);


        account1.Dispose();
        account2.Dispose();
    }
}
