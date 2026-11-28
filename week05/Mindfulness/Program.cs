using System;
// STRETCH CHALLENGE: Menu input validation, if the user selects an option that is not allowed, display a message for 2 seconds.
class Program
{
    static void Main(string[] args)
    {

        int menuSelection = 0;

        while (menuSelection != 4)
        {
            Console.Clear();
            Console.WriteLine("Please select one of the following choices:");
            Console.WriteLine("1. Start breathing activity");
            Console.WriteLine("2. Start reflecting activity");
            Console.WriteLine("3. Start listing activity");
            Console.WriteLine("4. Quit");

            Console.Write("Select a choice from the menu: ");
            string selection = Console.ReadLine();
            int.TryParse(selection, out menuSelection);

            if (menuSelection == 1)
            {
                BreathingActivity breathingActivity = new BreathingActivity();
                breathingActivity.Run();
            }
            else if (menuSelection == 2)
            {
                ReflectionActivity reflectionActivity = new ReflectionActivity();
                reflectionActivity.Run();
            }
            else if (menuSelection == 3)
            {
                ListingActivity listingActivity = new ListingActivity();
                listingActivity.Run();
            }
            else if (menuSelection == 4)
            {
                //do nothing and exit loop
            }
            else
            {
                Console.WriteLine("Please make a selection from the menu items");
                Thread.Sleep(2000);
            }
        }
    }
}