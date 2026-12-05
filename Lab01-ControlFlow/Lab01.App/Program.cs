// Lab 01: Control Structures Review
// A small menu that runs your Part A methods and your Part B calculator.
// The menu itself is a while loop around a switch statement.

using Lab01;

bool running = true;

while (running)
{
    Console.WriteLine();
    Console.WriteLine("=== Lab 01 Menu ===");
    Console.WriteLine("1. Part A demo (store rules)");
    Console.WriteLine("2. Part B loyalty rewards calculator");
    Console.WriteLine("0. Exit");
    Console.Write("Choose an option: ");

    string? choice = Console.ReadLine();

    try
    {
        switch (choice?.Trim())
        {
            case "1":
                PartADemo();
                break;
            case "2":
                PartBCalculator();
                break;
            case "0":
            case null: // input ended
                running = false;
                break;
            default:
                Console.WriteLine("Please type 1, 2 or 0.");
                break;
        }
    }
    catch (NotImplementedException)
    {
        Console.WriteLine("That part is not written yet. Keep going!");
    }
}

Console.WriteLine("Goodbye.");

static void PartADemo()
{
    Console.WriteLine($"Shipping on $18.50: {StoreRules.ShippingCost(18.50m):C}");
    Console.WriteLine($"Shipping on $80.00: {StoreRules.ShippingCost(80.00m):C}");
    Console.WriteLine($"Hours today ({DateTime.Today.DayOfWeek}): {StoreRules.StoreHours(DateTime.Today.DayOfWeek)}");
    Console.WriteLine($"Silver member discount: {StoreRules.MemberDiscountRate("Silver"):P0}");
    Console.WriteLine($"Items below 5 in stock: {StoreRules.CountLowStock([12, 3, 0, 7, 4], 5)}");
    Console.WriteLine($"Running totals: {string.Join(", ", StoreRules.RunningTotals([5, 10, 3, 8]))}");
    Console.WriteLine($"Years to double $1,000 at 6%: {StoreRules.YearsToDouble(1000m, 0.06m)}");
    int quantity = StoreRules.ReadQuantity(Console.In, Console.Out, 1, 99);
    Console.WriteLine($"You asked for {quantity}.");
}

static void PartBCalculator()
{
    // TODO Part B, step 4: replace this line with your interactive calculator.
    // See the README for what it must do.
    throw new NotImplementedException();
}
