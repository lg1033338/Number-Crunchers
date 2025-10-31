        // Create an array of 10 integers
        int[] numbers = new int[10];
        Random random = new Random();

        // Fill the array with random numbers between 1 and 100 using a for loop
        for (int i = 0; i < numbers.Length; i++)
        {
            numbers[i] = random.Next(1, 101);
        }

        // Print out the array values
        Console.WriteLine("Array values:");
        for (int i = 0; i < numbers.Length; i++)
        {
            Console.Write(numbers[i] + " ");
        }
        Console.WriteLine("\n");

        // Calculate the sum using a foreach loop
        int sum = 0;
        foreach (int num in numbers)
        {
            sum += num;
        }

        // Calculate the mean (average)
        double mean = (double)sum / numbers.Length;

        // Sort the array to find the median
        Array.Sort(numbers);

        // Since there are 10 elements, median = average of 5th and 6th numbers (index 4 and 5)
        double median = (numbers[4] + numbers[5]) / 2.0;

        // Find the mode (number that appears most often)
        int maxCount = 0;
        int mode = numbers[0]; // start assuming the first number is the mode

        for (int i = 0; i < numbers.Length; i++)
        {
            int count = 0;

            for (int j = 0; j < numbers.Length; j++)
            {
                if (numbers[j] == numbers[i])
                {
                    count++;
                }
            }

            // If this number appears more than the previous max, update the mode
            if (count > maxCount)
            {
                maxCount = count;
                mode = numbers[i];
            }
        }

        // Display all results
        Console.WriteLine("----- Results -----");
        Console.WriteLine("Sum: " + sum);
        Console.WriteLine("Mean (Average): " + mean);
        Console.WriteLine("Median: " + median);

        if (maxCount == 1)
{
    Console.WriteLine("Mode: All numbers are their own mode");
    Console.Write("Modes: ");

    // Loop through and print all numbers
    foreach (var num in numbers)
    {
        Console.Write(num + " ");
    }
    Console.WriteLine(); // New line after listing all numbers
}
else
{
    Console.WriteLine("Mode: " + mode);
}

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();