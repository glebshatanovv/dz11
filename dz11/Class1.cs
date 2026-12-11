using System;

enum AccountType
{
    Текущий,
    Сберегательный
}

class BankAccount
{
    private static int lastNumber = 1000;

    private int accountNumber;
    private double balance;
    private AccountType type;

    public BankAccount()
    {
        lastNumber++;
        accountNumber = lastNumber;
        balance = 0;
        type = AccountType.Текущий;
    }

    public int AccountNumber
    {
        get { return accountNumber; }
    }

    public double Balance
    {
        get { return balance; }
    }

    public AccountType Type
    {
        get { return type; }
        set { type = value; }
    }

    public void SetData(double sum, AccountType accountType)
    {
        if (sum >= 0)
        {
            balance = sum;
            type = accountType;
        }
    }

    public void Deposit(double sum)
    {
        if (sum > 0)
        {
            balance += sum;
            Console.WriteLine($"Пополнение на {sum} рублей выполнено.");
        }
        else
        {
            Console.WriteLine("Некорректная сумма.");
        }
    }

    public void Withdraw(double sum)
    {
        if (sum > 0 && sum <= balance)
        {
            balance -= sum;
            Console.WriteLine($"Снято {sum} рублей.");
        }
        else
        {
            Console.WriteLine("Недостаточно средств или некорректная сумма.");
        }
    }

    public override bool Equals(object obj)
    {
        if (obj is not BankAccount other)
            return false;

        return AccountNumber == other.AccountNumber
            && Balance.Equals(other.Balance)
            && Type == other.Type;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(AccountNumber, Balance, Type);
    }

    public override string ToString()
    {
        return $"Счёт №{AccountNumber}, баланс: {Balance} руб., тип: {Type}";
    }

    public static bool operator ==(BankAccount left, BankAccount right)
    {
        if (ReferenceEquals(left, right))
            return true;

        if (left is null || right is null)
            return false;

        return left.Equals(right);
    }

    public static bool operator !=(BankAccount left, BankAccount right)
    {
        return !(left == right);
    }
}

class Program
{
    static void Main()
    {
        BankAccount account1 = new BankAccount();
        account1.SetData(5000, AccountType.Сберегательный);

        BankAccount account2 = new BankAccount();
        account2.SetData(5000, AccountType.Сберегательный);

        Console.WriteLine(account1);
        Console.WriteLine(account2);

        Console.WriteLine($"account1 == account1: {account1 == account1}");
        Console.WriteLine($"account1 == account2: {account1 == account2}");
        Console.WriteLine($"account1.Equals(account2): {account1.Equals(account2)}");
        Console.WriteLine($"account1 != account2: {account1 != account2}");
        Console.WriteLine(
            $"Хеши совпадают: {account1.GetHashCode() == account2.GetHashCode()}");
    }
}