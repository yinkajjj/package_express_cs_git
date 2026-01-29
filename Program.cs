using System;

namespace PackageExpress
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1. The first line of the program must be: "Welcome to Package Express. Please follow the instructions below."
            Console.WriteLine("Welcome to Package Express. Please follow the instructions below.");

            // 2. The user must then be prompted for the package weight.
            Console.WriteLine("Please enter the package weight:");
            string weightInput = Console.ReadLine();
            float weight = float.Parse(weightInput);

            // 3. If the weight is greater than 50, display the error message, 
            // "Package too heavy to be shipped via Package Express. Have a good day." 
            // At this point the program would end.
            if (weight > 50)
            {
                Console.WriteLine("Package too heavy to be shipped via Package Express. Have a good day.");
                return;
            }

            // 4. The user must then be prompted for the package width.
            Console.WriteLine("Please enter the package width:");
            string widthInput = Console.ReadLine();
            float width = float.Parse(widthInput);

            // 5. Then the package height.
            Console.WriteLine("Please enter the package height:");
            string heightInput = Console.ReadLine();
            float height = float.Parse(heightInput);

            // 6. Then the package length.
            Console.WriteLine("Please enter the package length:");
            string lengthInput = Console.ReadLine();
            float length = float.Parse(lengthInput);

            // 7. If the dimensions total greater than 50, display the error message, 
            // "Package too big to be shipped via Package Express." 
            // At this point the program would end.
            if ((width + height + length) > 50)
            {
                Console.WriteLine("Package too big to be shipped via Package Express.");
                return;
            }

            // 8. Next, multiply the three dimensions (height, width, & length) together, 
            // and multiply the product by the weight. Finally, divide the outcome by 100.
            // 9. The result of that calculation is the quote.
            float quote = (width * height * length * weight) / 100;

            // 10. Display the quote to the user as a dollar amount.
            // Using "C" format specifier for currency (dollars).
            Console.WriteLine("Your estimated total for shipping this package is: " + quote.ToString("C"));
            Console.WriteLine("Thank you!");
            
            // 11. Add comments to each line or block of your code to explain what it does exactly.
        }
    }
}
