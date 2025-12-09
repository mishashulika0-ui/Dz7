using System;

public class Deposit
{
    public virtual int Id { get; set; }
    public virtual string FullName { get; set; }

    private decimal amount;
    public virtual decimal Amount     
    {
        get => amount;
        set
        {
            if (value < 10000 || value > 200000)
                throw new Exception("Сумма депозита должна быть от 10 000 до 200 000.");
            amount = value;
        }
    }

    private int months;
    public virtual int Months    
    {
        get => months;
        set
        {
            if (value < 3 || value > 36)
                throw new Exception("Срок депозита от 3 до 36 месяцев.");
            months = value;
        }
    }

    public virtual DateTime OpenDate { get; set; }

    public virtual decimal InterestRate  
    {
        get
        {
            if (Amount < 50000) return 5m;
            if (Amount < 100000) return 6m;
            if (Amount < 150000) return 7m;
            return 8m;
        }
    }

    public Deposit(int id, string fullName, decimal amount, int months, DateTime openDate)
    {
        Id = id;
        FullName = fullName;
        Amount = amount;
        Months = months;
        OpenDate = openDate;
    }

    public virtual string GetInfo()
    {
        return
            $"Депозит №{Id}\n" +
            $"Владелец: {FullName}\n" +
            $"Сумма: {Amount}\n" +
            $"Срок: {Months} мес.\n" +
            $"Ставка: {InterestRate}%\n" +
            $"Дата открытия: {OpenDate:d}\n";
    }

    public virtual decimal CloseDeposit()
    {
        int passedMonths = (int)((DateTime.Now - OpenDate).TotalDays / 30);

        if (passedMonths < 0) passedMonths = 0;
        if (passedMonths > Months) passedMonths = Months;

        decimal monthlyRate = InterestRate / 100 / 12;

        decimal interest = Amount * monthlyRate * passedMonths;

        return Amount + interest;
    }
}

public class Credit : Deposit
{
    public Credit(int id, string fullName, decimal amount, int months, DateTime openDate)
        : base(id, fullName, amount, months, openDate) { }

    public override decimal InterestRate
    {
        get
        {
            if (Amount < 50000) return 12m;
            if (Amount < 100000) return 11m;
            if (Amount < 150000) return 10m;
            return 9m;
        }
    }

    public override string GetInfo()
    {
        return
            $"Кредит №{Id}\n" +
            $"Владелец: {FullName}\n" +
            $"Сумма кредита: {Amount}\n" +
            $"Срок: {Months} мес.\n" +
            $"Процентная ставка: {InterestRate}%\n" +
            $"Дата получения: {OpenDate:d}\n";
    }

    public override decimal CloseDeposit()
    {
        int passedMonths = (int)((DateTime.Now - OpenDate).TotalDays / 30);

        if (passedMonths < 0) passedMonths = 0;
        if (passedMonths > Months) passedMonths = Months;

        decimal monthlyRate = InterestRate / 100 / 12;

        decimal interest = Amount * monthlyRate * passedMonths;

        return Amount + interest;
    }
}

public class Money
{
    public int Grn { get; set; }

    private int kop;
    public int Kop
    {
        get => kop;
        set
        {
            if (value < 0)
            {
                kop = 0;
                return;
            }

            Grn += value / 100;   
            kop = value % 100;
        }
    }

    public Money(int grn, int kop)
    {
        Grn = grn;
        Kop = kop;
    }

    public string Display() => $"{Grn} грн {Kop:00} коп";

    public void Discount(decimal percent)
    {
        if (percent < 0 || percent > 100)
            throw new Exception("Процент должен быть от 0 до 100.");

        decimal total = Grn + Kop / 100m;
        total -= total * (percent / 100m);

        int newGrn = (int)total;
        int newKop = (int)Math.Round((total - newGrn) * 100);

        Grn = newGrn;
        Kop = newKop;
    }
}

public class Good
{
    public string Name { get; set; }
    public int Count { get; set; }
    public Money Price { get; set; }

    public Good(string name, int count, Money price)
    {
        Name = name;
        Count = count;
        Price = price;
    }

    public string GetInfo()
    {
        return $"Товар: {Name}\n" +
               $"Количество: {Count}\n" +
               $"Цена: {Price.Display()}";
    }

    public void Discount(decimal percent)
    {
        Price.Discount(percent);
    }
}
