using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

enum Category { Food, Transport, Fun, School, Other }

class Income
{
    public DateTime date;
    public string source;
    public decimal amount;

    public Income(DateTime d, string s, decimal a)
    {
        date = d;
        source = s;
        amount = a;
    }
}

class Expense
{
    public DateTime date;
    public Category category;
    public decimal amount;
    public string note;

    public Expense(DateTime d, Category c, decimal a, string n)
    {
        date = d;
        category = c;
        amount = a;
        note = n;
    }
}

class Subscription
{
    public string name;
    public decimal monthlyPrice;
    public DateTime startDate;
    public bool isActive;

    public Subscription(string n, decimal p, DateTime d, bool active)
    {
        name = n;
        monthlyPrice = p;
        startDate = d;
        isActive = active;
    }
}

class Program
{
    static List<Income> incomes = new List<Income>();
    static List<Expense> expenses = new List<Expense>();
    static List<Subscription> subscriptions = new List<Subscription>();

    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\n1) Ienākumi\n2) Izdevumi\n3) Abonementi\n4) Saraksti\n5) Filtri\n6) Mēneša pārskats\n7) Import/Export JSON\n0) Iziet");
            Console.Write("Izvēlies darbību: ");
            string choice = Console.ReadLine();

            if (choice == "0") break;
            else if (choice == "1") ManageIncomes();
            else if (choice == "2") ManageExpenses();
            else if (choice == "3") ManageSubscriptions();
            else if (choice == "4") ShowLists();
            else if (choice == "5") Filters();
            else if (choice == "6") MonthlyReport();
            else if (choice == "7") JsonMenu();
            else Console.WriteLine("Nepareiza izvēle.");
        }
    }

    // Income management
    static void ManageIncomes()
    {
        Console.WriteLine("\n1) Pievienot ienākumu\n2) Rādīt\n3) Dzēst");
        string c = Console.ReadLine();
        if (c == "1")
        {
            DateTime d;
            Console.Write("Datums (yyyy-MM-dd): ");
            if (!DateTime.TryParse(Console.ReadLine(), out d)) return;

            Console.Write("Avots: ");
            string s = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(s)) return;

            Console.Write("Summa: ");
            decimal a;
            if (!decimal.TryParse(Console.ReadLine(), out a) || a <= 0) return;

            incomes.Add(new Income(d, s, a));
        }
        else if (c == "2")
        {
            foreach (var i in incomes)
                Console.WriteLine($"{i.date:yyyy-MM-dd} | {i.source} | {i.amount} €");
        }
        else if (c == "3")
        {
            for (int i = 0; i < incomes.Count; i++)
                Console.WriteLine($"{i + 1}) {incomes[i].source} | {incomes[i].amount} €");
            Console.Write("Ievadi numuru: ");
            int id = int.Parse(Console.ReadLine()) - 1;
            if (id >= 0 && id < incomes.Count) incomes.RemoveAt(id);
        }
    }

    // Expense management
    static void ManageExpenses()
    {
        Console.WriteLine("\n1) Pievienot izdevumu\n2) Rādīt\n3) Dzēst");
        string c = Console.ReadLine();
        if (c == "1")
        {
            DateTime d;
            Console.Write("Datums (yyyy-MM-dd): ");
            if (!DateTime.TryParse(Console.ReadLine(), out d)) return;

            Console.Write("Kategorija (Food, Transport, Fun, School, Other): ");
            Category cat;
            if (!Enum.TryParse(Console.ReadLine(), out cat)) return;

            Console.Write("Summa: ");
            decimal a;
            if (!decimal.TryParse(Console.ReadLine(), out a) || a <= 0) return;

            Console.Write("Piezīme: ");
            string note = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(note)) return;

            expenses.Add(new Expense(d, cat, a, note));
        }
        else if (c == "2")
        {
            foreach (var e in expenses)
                Console.WriteLine($"{e.date:yyyy-MM-dd} | {e.category} | {e.amount} € | {e.note}");
        }
        else if (c == "3")
        {
            for (int i = 0; i < expenses.Count; i++)
                Console.WriteLine($"{i + 1}) {expenses[i].category} | {expenses[i].amount} € | {expenses[i].note}");
            Console.Write("Numurs: ");
            int id = int.Parse(Console.ReadLine()) - 1;
            if (id >= 0 && id < expenses.Count) expenses.RemoveAt(id);
        }
    }

    // Subscription management
    static void ManageSubscriptions()
    {
        Console.WriteLine("\n1) Pievienot abonementu\n2) Aktivizēt/deaktivizēt\n3) Dzēst");
        string c = Console.ReadLine();
        if (c == "1")
        {
            Console.Write("Nosaukums: ");
            string n = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(n)) return;

            Console.Write("Cena mēnesī: ");
            decimal p;
            if (!decimal.TryParse(Console.ReadLine(), out p) || p <= 0) return;

            Console.Write("Sākuma datums (yyyy-MM-dd): ");
            DateTime d;
            if (!DateTime.TryParse(Console.ReadLine(), out d)) return;

            subscriptions.Add(new Subscription(n, p, d, true));
        }
        else if (c == "2")
        {
            for (int i = 0; i < subscriptions.Count; i++)
                Console.WriteLine($"{i + 1}) {subscriptions[i].name} | Aktīvs: {subscriptions[i].isActive}");
            Console.Write("Numurs: ");
            int id = int.Parse(Console.ReadLine()) - 1;
            if (id >= 0 && id < subscriptions.Count)
                subscriptions[id].isActive = !subscriptions[id].isActive;
        }
        else if (c == "3")
        {
            for (int i = 0; i < subscriptions.Count; i++)
                Console.WriteLine($"{i + 1}) {subscriptions[i].name}");
            Console.Write("Numurs: ");
            int id = int.Parse(Console.ReadLine()) - 1;
            if (id >= 0 && id < subscriptions.Count)
                subscriptions.RemoveAt(id);
        }
    }

    // Lists
    static void ShowLists()
    {
        Console.WriteLine("\n--- Ienākumi ---");
        foreach (var i in incomes.OrderByDescending(x => x.date))
            Console.WriteLine($"{i.date:yyyy-MM-dd} | {i.source} | {i.amount} €");

        Console.WriteLine("\n--- Izdevumi ---");
        foreach (var e in expenses.OrderByDescending(x => x.date))
            Console.WriteLine($"{e.date:yyyy-MM-dd} | {e.category} | {e.amount} € | {e.note}");

        Console.WriteLine("\n--- Abonementi ---");
        foreach (var s in subscriptions.OrderByDescending(x => x.startDate))
            Console.WriteLine($"{s.name} | {s.monthlyPrice} € | Aktīvs: {s.isActive}");
    }

    // Filters
    static void Filters()
    {
        Console.WriteLine("\n1) Pēc datuma\n2) Pēc kategorijas");
        string c = Console.ReadLine();
        if (c == "1")
        {
            Console.Write("No (yyyy-MM-dd): ");
            DateTime from;
            if (!DateTime.TryParse(Console.ReadLine(), out from)) return;

            Console.Write("Līdz (yyyy-MM-dd): ");
            DateTime to;
            if (!DateTime.TryParse(Console.ReadLine(), out to)) return;

            var filtered = expenses.Where(e => e.date >= from && e.date <= to).ToList();
            foreach (var e in filtered)
                Console.WriteLine($"{e.date:
