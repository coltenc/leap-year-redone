
int d2 = 0;
int d4 = 0;
int d100 = 0;
int d400 = 0;
int noleap = 0;

Console.WriteLine("Hello please select a year to test (must be number)");
int year = Convert.ToInt32(Console.ReadLine());

    if (year % 2 == 0)
    {
        d2 = 1;
        if (year % 4 == 0)
        {
            d4 = 1;
            if (year % 100 == 0)
            {
                d100 = 1;
                if (year % 400 == 0)
                {
                    d400 = 1;
                }
                else
                {
                    noleap = 1;
                }
            }
            else
            {
                d100 = 0;
            }
        }
        else
        {
            noleap = 1;
        }
    }
    else
    {
        noleap = 1;
    }


if (d2 == 1)
{
    Console.WriteLine($"The year {year} is even!");
    if (noleap == 1)
    {
        Console.WriteLine($"Sorry {year} isnt a leap year!");
    }
    else
    {
        if (d4 == 1 && d100 == 1 && d400 == 1)
        {
            Console.WriteLine($"The year {year} is a leap year!");
        }
        else
        {
            if (d4 == 1 && d100 == 1 && d400 != 1)
            {
                Console.WriteLine($"Sorry the year {year} isnt a leap year!");
            }
            else
            {
                Console.WriteLine($"the year {year} is a leap year!");
            }
        }
    }
}
else
{
    Console.WriteLine($"Sorryt he year {year} is a odd number and there for it is not a leap year");
}