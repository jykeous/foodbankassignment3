using System;
using System.Collections.Generic;
using System.Linq;

namespace FoodBankInventory
{
    // main program class that handles all the menu stuff and user interaction
    class Program
    {
        // this is where we store all our food items
        static List<FoodItem> inventory = new List<FoodItem>();

        static void Main(string[] args)
        {
            bool running = true;

            while (running)
            {
                Console.WriteLine("\n=== Food Bank Inventory System ===");
                Console.WriteLine("1. Add Food Item");
                Console.WriteLine("2. Delete Food Item");
                Console.WriteLine("3. Print List of Current Food Items");
                Console.WriteLine("4. Exit Program");
                Console.Write("\nenter your choice (1-4): ");

                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddFoodItem();
                        break;
                    case "2":
                        DeleteFoodItem();
                        break;
                    case "3":
                        PrintInventory();
                        break;
                    case "4":
                        running = false;
                        Console.WriteLine("\nthanks for using the food bank system!");
                        break;
                    default:
                        Console.WriteLine("\ninvalid choice. please enter a number between 1 and 4.");
                        break;
                }
            }
        }

        // handles adding a new food item to the inventory
        static void AddFoodItem()
        {
            Console.WriteLine("\n--- Add New Food Item ---");

            // get the name
            Console.Write("enter food name: ");
            string? name = Console.ReadLine();

            // make sure they actually entered somthing
            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("error: food name cannot be empty.");
                return;
            }

            // get the category
            Console.Write("enter category (e.g., Canned Goods, Dairy, Produce): ");
            string? category = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(category))
            {
                Console.WriteLine("error: category cannot be empty.");
                return;
            }

            // get quantity and make sure its a valid number
            Console.Write("enter quantity: ");
            string? quantityInput = Console.ReadLine();
            int quantity;

            if (!int.TryParse(quantityInput, out quantity))
            {
                Console.WriteLine("error: please enter a valid number for quantity.");
                return;
            }

            // cant have negative food items lol
            if (quantity < 0)
            {
                Console.WriteLine("error: quantity cannot be negative.");
                return;
            }

            // get expiration date
            Console.Write("enter expiration date (MM/DD/YYYY): ");
            string? dateInput = Console.ReadLine();
            DateTime expirationDate;

            if (!DateTime.TryParse(dateInput, out expirationDate))
            {
                Console.WriteLine("error: please enter a valid date (MM/DD/YYYY).");
                return;
            }

            // create the new food item and add it to our list
            FoodItem newItem = new FoodItem(name, category, quantity, expirationDate);
            inventory.Add(newItem);

            Console.WriteLine($"\nsuccessfully added {quantity} units of {name}!");
        }

        // removes a food item from inventory
        static void DeleteFoodItem()
        {
            Console.WriteLine("\n--- Delete Food Item ---");

            // cant delete from an empty inventory
            if (inventory.Count == 0)
            {
                Console.WriteLine("inventory is empty. nothing to delete.");
                return;
            }

            // show them what we have so they can pick
            Console.WriteLine("\ncurrent inventory:");
            for (int i = 0; i < inventory.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {inventory[i].Name} - {inventory[i].Quantity} units");
            }

            Console.Write("\nenter the number of the item to delete: ");
            string? input = Console.ReadLine();
            int choice;

            if (!int.TryParse(input, out choice))
            {
                Console.WriteLine("error: please enter a valid number.");
                return;
            }

            // check if the number is in valid range
            if (choice < 1 || choice > inventory.Count)
            {
                Console.WriteLine("error: invalid item number.");
                return;
            }

            // remove the item (subtract 1 because lst is 0 indexed)
            string deletedName = inventory[choice - 1].Name;
            inventory.RemoveAt(choice - 1);
            Console.WriteLine($"\nsuccessfully deleted {deletedName} from inventory.");
        }

        // prints out all the food items we currently have
        static void PrintInventory()
        {
            Console.WriteLine("\n--- Current Inventory ---");

            if (inventory.Count == 0)
            {
                Console.WriteLine("inventory is empty.");
                return;
            }

            // sort by expiration date so we can see whats expiring soon
            var sortedInventory = inventory.OrderBy(item => item.ExpirationDate).ToList();

            Console.WriteLine($"\ntotal items: {sortedInventory.Count}\n");

            foreach (var item in sortedInventory)
            {
                Console.WriteLine($"name: {item.Name}");
                Console.WriteLine($"category: {item.Category}");
                Console.WriteLine($"quantity: {item.Quantity} units");
                Console.WriteLine($"expires: {item.ExpirationDate.ToShortDateString()}");

                // warn if the item is expired or expiring soon
                TimeSpan timeUntilExpiration = item.ExpirationDate - DateTime.Now;

                if (timeUntilExpiration.TotalDays < 0)
                {
                    Console.WriteLine("STATUS: EXPIRED!");
                }
                else if (timeUntilExpiration.TotalDays <= 7)
                {
                    Console.WriteLine($"STATUS: Expiring soon ({(int)timeUntilExpiration.TotalDays} days left)");
                }

                Console.WriteLine("---");
            }
        }
    }
}