using System;

class Program
{
    static void Main()
    {
        // Create a one-dimensional array double[] prices with the values 25.5, 40.0, 33.75.
        // Print the second price (index 1).
        double[] prices = new double[3];
        prices[0] = 25.5;
        prices[1] = 40.0;
        prices[2] = 33.75;

        Console.WriteLine("All prices:");
        int i = 0;
        while (i < prices.Length)
        {
            Console.WriteLine("  prices[" + i + "] = " + prices[i]);
            i = i + 1;
        }

        Console.WriteLine("The second price (index 1) is: " + prices[1]);
        Console.WriteLine();

        // Create a 2x2 multidimensional array int[,] shelfCopies where shelf 0 has 3, 5
        // copies and shelf 1 has 1, 4 copies. Print the number of copies on shelf 1, slot 0.
        int[,] shelfCopies = new int[2, 2];
        shelfCopies[0, 0] = 3;
        shelfCopies[0, 1] = 5;
        shelfCopies[1, 0] = 1;
        shelfCopies[1, 1] = 4;

        Console.WriteLine("Shelf 0 -> slot 0: " + shelfCopies[0, 0] + ", slot 1: " + shelfCopies[0, 1]);
        Console.WriteLine("Shelf 1 -> slot 0: " + shelfCopies[1, 0] + ", slot 1: " + shelfCopies[1, 1]);
        Console.WriteLine("Copies on shelf 1, slot 0: " + shelfCopies[1, 0]);
        Console.WriteLine();

        // Write a method called PrintWelcomeMessage that takes no parameters and prints
        // "Welcome to the Library!". Call it from Main.
        PrintWelcomeMessage();
        Console.WriteLine();

        // Write a method PrintBookTitle(string title) that prints "Book title: " + title.
        // Call it with "Clean Code".
        PrintBookTitle("Clean Code");
        Console.WriteLine();

        // Write a method AddBonusPages(int pages) that adds 50 to pages. Call it with a
        // variable int pages = 400; and print pages afterward. What do you expect to see,
        // and why?
        int pages = 400;
        Console.WriteLine("pages before the call = " + pages);

        AddBonusPages(pages);

        Console.WriteLine("pages after the call  = " + pages);
        Console.WriteLine();

        // Write a method ApplyDiscount(double[] prices) that subtracts 5 from prices[0].
        // Call it with double[] prices = { 25.5, 40.0 }; and print prices[0] afterward.
        // What do you expect to see, and why?
        double[] bookPrices = new double[2];
        bookPrices[0] = 25.5;
        bookPrices[1] = 40.0;

        Console.WriteLine("prices[0] before the call = " + bookPrices[0]);

        ApplyDiscount(bookPrices);

        Console.WriteLine("prices[0] after the call  = " + bookPrices[0]);
        Console.WriteLine();

        // Rewrite the method from question 5 as AddBonusPagesByRef(ref int pages) using
        // ref. Call it and print pages afterward. How is the result different from
        // question 5?
        int bonusPages = 400;
        Console.WriteLine("pages before the call = " + bonusPages);

        AddBonusPagesByRef(ref bonusPages);

        Console.WriteLine("pages after the call  = " + bonusPages);
        Console.WriteLine();

        // Write a method ReplaceArray(ref double[] prices) that replaces prices entirely
        // with a new array { 10.0, 12.5, 15.0 }. Call it with your prices array and print
        // prices.Length afterward.
        Console.WriteLine("prices.Length before the call = " + bookPrices.Length);

        ReplaceArray(ref bookPrices);

        Console.WriteLine("prices.Length after the call  = " + bookPrices.Length);
        Console.WriteLine("The array now holds: " + bookPrices[0] + ", " + bookPrices[1] + ", " + bookPrices[2]);
        Console.WriteLine();

        // Write a method bool TryGetPrice(string title, out double price) that returns
        // true and sets price to 25.5 if title is "Clean Code", otherwise returns false
        // and sets price to 0. Call it and print the price if found
        double price;

        if (TryGetPrice("Clean Code", out price))
        {
            Console.WriteLine("Clean Code was found, price = " + price);
        }
        else
        {
            Console.WriteLine("Clean Code was not found.");
        }

        if (TryGetPrice("Unknown Book", out price))
        {
            Console.WriteLine("Unknown Book was found, price = " + price);
        }
        else
        {
            Console.WriteLine("Unknown Book was not found, price = " + price);
        }

        Console.WriteLine();

        // Write a method PrintBookInfo(string title, int pages = 300) where pages is
        // optional. Call it once with only a title, and once passing both a title and
        // pages.
        Console.WriteLine("Call with only the title:");
        PrintBookInfo("Clean Code");
        Console.WriteLine("Call with the title and the pages:");
        PrintBookInfo("Refactoring", 448);
        Console.WriteLine();

        // Using the PrintBookInfo method from the question above, call it by naming the
        // parameters, passing pages before title.
        PrintBookInfo(pages: 512, title: "The Pragmatic Programmer");
        Console.WriteLine();

        // Write a method PrintAllTitles(params string[] titles) that prints each title on
        // its own line. Call it with three book titles.
        PrintAllTitles("Clean Code", "Refactoring", "The Pragmatic Programmer");
    }

    static void PrintWelcomeMessage()
    {
        Console.WriteLine("Welcome to the Library!");
    }

    static void PrintBookTitle(string title)
    {
        Console.WriteLine("Book title: " + title);
    }

    static void AddBonusPages(int pages)
    {
        pages = pages + 50;
        Console.WriteLine("  inside the method pages = " + pages);
    }

    static void ApplyDiscount(double[] prices)
    {
        prices[0] = prices[0] - 5;
        Console.WriteLine("  inside the method prices[0] = " + prices[0]);
    }

    static void AddBonusPagesByRef(ref int pages)
    {
        pages = pages + 50;
        Console.WriteLine("  inside the method pages = " + pages);
    }

    static void ReplaceArray(ref double[] prices)
    {
        prices = new double[3];
        prices[0] = 10.0;
        prices[1] = 12.5;
        prices[2] = 15.0;

        Console.WriteLine("  inside the method prices.Length = " + prices.Length);
    }

    static bool TryGetPrice(string title, out double price)
    {
        if (title == "Clean Code")
        {
            price = 25.5;
            return true;
        }

        price = 0;
        return false;
    }

    static void PrintBookInfo(string title, int pages = 300)
    {
        Console.WriteLine("Book: " + title + ", pages: " + pages);
    }

    static void PrintAllTitles(params string[] titles)
    {
        foreach (string title in titles)
        {
            Console.WriteLine(title);
        }
    }
}
