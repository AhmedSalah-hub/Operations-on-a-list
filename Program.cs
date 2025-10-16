List<int> numbers = new List<int>();
bool running = true;

while (running)
{
    Console.Clear();
    Console.WriteLine("Main Menu");
    Console.WriteLine("P - Print numbers");
    Console.WriteLine("A - Add a number");
    Console.WriteLine("M - Display mean");
    Console.WriteLine("S - Display smallest number");
    Console.WriteLine("L - Display largest number");
    Console.WriteLine("F - Find a number");
    Console.WriteLine("C - Clear the whole list");
    Console.WriteLine("Q - Quit");
    Console.Write("\n==> ");

    char choice = char.ToUpper(Console.ReadKey().KeyChar);
    Console.WriteLine();

    if (choice == 'A')
    {
        Console.Write("Enter the number to add: ");
        string input = Console.ReadLine();
        int num = Convert.ToInt32(input);

        bool found = false;
        for (int i = 0; i < numbers.Count; i++)
        {
            if (numbers[i] == num)
            {
                found = true;
                break;
            }
        }

        if (found)
        {
            Console.WriteLine($"{num} already exists!");
        }
        else
        {
            numbers.Add(num);
            Console.WriteLine($"{num} added");
        }
    }

    else if (choice == 'P')
    {
        if (numbers.Count == 0)
        {
            Console.WriteLine("Empty list");
        }
        else
        {
            Console.Write("Numbers: ");
            for (int i = 0; i < numbers.Count; i++)
            {
                Console.Write($"{numbers[i]} ");
            }
            Console.WriteLine();
        }
    }

    else if (choice == 'M')
    {
        if (numbers.Count == 0)
        {
            Console.WriteLine("Empty list");
        }
        else
        {
            int sum = 0;
            for (int i = 0; i < numbers.Count; i++)
            {
                sum += numbers[i];
            }
            double mean = (double)sum / numbers.Count;
            Console.WriteLine($"Mean = {mean}");
        }
    }

    else if (choice == 'S')
    {
        if (numbers.Count == 0)
        {
            Console.WriteLine("Empty list");
        }
        else
        {
            int smallest = numbers[0];
            for (int i = 1; i < numbers.Count; i++)
            {
                if (numbers[i] < smallest)
                {
                    smallest = numbers[i];
                }
            }
            Console.WriteLine($"Smallest = {smallest}");
        }
    }

    else if (choice == 'L')
    {
        if (numbers.Count == 0)
        {
            Console.WriteLine("Empty list");
        }
        else
        {
            int largest = numbers[0];
            for (int i = 1; i < numbers.Count; i++)
            {
                if (numbers[i] > largest)
                {
                    largest = numbers[i];
                }
            }
            Console.WriteLine($"Largest = {largest}");
        }
    }

    else if (choice == 'F')
    {
        if (numbers.Count == 0)
        {
            Console.WriteLine("List is empty");
        }
        else
        {
            Console.Write("Enter number to find: ");
            string input = Console.ReadLine();
            int target = Convert.ToInt32(input);
            int index = -1;

            for (int i = 0; i < numbers.Count; i++)
            {
                if (numbers[i] == target)
                {
                    index = i;
                    break;
                }
            }

            if (index != -1)
            {
                Console.WriteLine($"{target} found at index {index}");
            }
            else
            {
                Console.WriteLine($"{target} not found in the list");
            }
        }
    }

    else if (choice == 'C')
    {
        numbers.Clear();
        Console.WriteLine("List cleared");
    }

    else if (choice == 'Q')
    {
        running = false;
    }

    else
    {
        Console.WriteLine("Wrong choice!");
    }

    if (running)
    {
        Console.WriteLine("\nPress any key to continue...");
        Console.ReadKey();
    }
}
