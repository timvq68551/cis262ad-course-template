namespace Lab01;

/// <summary>
/// Lab 01, Part A (guided). Store rules for a small retailer.
/// Each method practices one control structure from the textbook's
/// chapter on controlling flow (Chapter 3).
/// </summary>
public static class StoreRules
{
    /// <summary>
    /// A1. if / else if / else.
    /// Shipping is $5.99 for orders under $25.00, $3.99 for orders from
    /// $25.00 up to (but not including) $75.00, and free from $75.00 up.
    /// A negative order total throws ArgumentOutOfRangeException.
    /// </summary>
    public static decimal ShippingCost(decimal orderTotal)
    {
        // TODO A1: replace this line with your code (see README).
        throw new NotImplementedException();
    }

    /// <summary>
    /// A2. switch statement with stacked case labels.
    /// Monday to Friday: "9 AM - 9 PM". Saturday: "10 AM - 6 PM".
    /// Sunday: "Closed".
    /// </summary>
    public static string StoreHours(DayOfWeek day)
    {
        // TODO A2: replace this line with your code (see README).
        throw new NotImplementedException();
    }

    /// <summary>
    /// A3. switch expression with patterns.
    /// "Gold" = 0.10, "Silver" = 0.05, "Bronze" = 0.02. The match ignores
    /// case and surrounding spaces. null or anything else = 0.
    /// </summary>
    public static decimal MemberDiscountRate(string? tier)
    {
        // TODO A3: use a switch expression (see README).
        throw new NotImplementedException();
    }

    /// <summary>
    /// A4. foreach with an if inside.
    /// Counts how many quantities are below the threshold.
    /// </summary>
    public static int CountLowStock(int[] quantities, int threshold)
    {
        // TODO A4: replace this line with your code (see README).
        throw new NotImplementedException();
    }

    /// <summary>
    /// A5. for loop with an index.
    /// Returns a new array where each element is the total of all sales
    /// up to and including that day. An empty array returns an empty array.
    /// </summary>
    public static int[] RunningTotals(int[] dailySales)
    {
        // TODO A5: replace this line with your code (see README).
        throw new NotImplementedException();
    }

    /// <summary>
    /// A6. while loop.
    /// Number of whole years until a balance at least doubles, compounding
    /// once a year at annualRate (0.05 means 5%). A rate of zero or less
    /// throws ArgumentOutOfRangeException, because the loop would never end.
    /// </summary>
    public static int YearsToDouble(decimal balance, decimal annualRate)
    {
        // TODO A6: replace this line with your code (see README).
        throw new NotImplementedException();
    }

    /// <summary>
    /// A7. do / while loop with int.TryParse.
    /// Writes the prompt "Enter a quantity (min-max): " to output, reads a
    /// line from input, and repeats until the line is a whole number from
    /// min to max. After each bad entry, writes a line that starts with
    /// "Invalid". If input runs out (ReadLine returns null), throws
    /// InvalidOperationException.
    /// </summary>
    public static int ReadQuantity(TextReader input, TextWriter output, int min, int max)
    {
        // TODO A7: replace this line with your code (see README).
        throw new NotImplementedException();
    }
}
