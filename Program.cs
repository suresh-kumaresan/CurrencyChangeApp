using CurrencyChangeApp.Helpers;
using CurrencyChangeApp.Services;

class Program
{
    static void Main()
    {
        ////Note: you can uncommand the below lines if you want to test the unit test cases
        //CurrencyChangeApp.Tests.ChangeCalculatorTests tests = new CurrencyChangeApp.Tests.ChangeCalculatorTests();
        //tests.RunAllTests();

        Console.Write(
            "Enter amount paid (£): ");

        if (!CurrencyParser.TryParseAmount(
            Console.ReadLine(),
            out int paid))
        {
            Console.WriteLine(
                "Invalid amount.");

            return;
        }

        Console.Write(
            "Enter product price (£): ");

        if (!CurrencyParser.TryParseAmount(
            Console.ReadLine(),
            out int price))
        {
            Console.WriteLine(
                "Invalid price.");
            return;
        }

        if (price > paid)
        {
            Console.WriteLine(
              "Insufficient amount paid.");

            return;
        }

        ChangeCalculatorService service =
            new ChangeCalculatorService();

        var change =
            service.CalculateChange(
                paid,
                price);

        Console.WriteLine();
        int totalChange =
            change.Sum(x => x.ValueInPence);

        Console.WriteLine(
            "Your change is:");
        Console.WriteLine(
            $"Total Change: £{totalChange / 100}.{totalChange % 100:D2}");
        Console.WriteLine();

        foreach (var item in change)
        {
            Console.WriteLine(
                $"{item.Quantity} x {item.Denomination}");
        }
        if (change.Count == 0)
        {
            Console.WriteLine(
                "No change.");
        }
    }

}