using System;

class Program
{
    static void Main()
    {

        var inventory = new string[] { "hydraulic pump", "PLC module", "servo motor" };

        Console.WriteLine("Hello and welcome to our spare parts inventory system!");

        while (true)
        {
            Console.Write("Please enter the part you are searching for: ");
            string userInput = Console.ReadLine()?.Trim() ?? "";


            if (string.IsNullOrWhiteSpace(userInput))
            {
                Console.WriteLine("⚠️ Input cannot be empty.");
                continue;
            }


            if (userInput.Equals("Do you actually have any parts?", StringComparison.OrdinalIgnoreCase) ||
                userInput.Equals("Is there anything in stock at all?", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine($"Currently we have {inventory.Length} parts in stock:");
                foreach (string item in inventory)
                {
                    Console.WriteLine("- " + item);
                }
                continue; 
            }


            bool match = Array.Exists(inventory, part => part == userInput);

            if (match)
            {
                Console.WriteLine($"✅ The part \"{userInput}\" is available.");
                Console.WriteLine("Program will now exit.");
                break; // afslut program
            }
            else
            {
                Console.WriteLine($"❌ Sorry, \"{userInput}\" is not in our inventory.");
            }
        }
    }
}