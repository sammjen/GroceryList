// sam jenson, professor hilton, section 2

using GroceryList;

class Program
{
    // our main method
    static void Main()
    {
        // RENAMED: Changed 'FoodItem' to 'FoodSystem' to match the correct class structure
        // RENAMED: Changed variable from 'myItem' to 'mySystem'
        FoodSystem mySystem = new FoodSystem();
        
        // setting up a boolean that allows us to exit the program when done
        bool exit = false;

        Console.WriteLine("Welcome to the Menu!");
        while (!exit)
        {
            // letting user know the options
            Console.WriteLine("\nSelect an option: ");
            Console.WriteLine("1. Add Food Item");
            Console.WriteLine("2. Delete Food Item");
            Console.WriteLine("3. Print a List of Current Items");
            Console.WriteLine("4. Exit the Program");
            
            // putting response into a variable
            string response = Console.ReadLine();
            
            // setting up if statement for our first response
            if (response == "1")
            {
                // asking for the name, category, quantity, and expiration date
                Console.WriteLine("Enter the name of the food: ");
                string name = Console.ReadLine();
                
                Console.WriteLine("Enter the category of the food (i.e. 'Canned Goods', 'Dairy', 'Produce'): ");
                string category = Console.ReadLine();
                
                Console.WriteLine("Enter the quantity of the food: ");
                if (int.TryParse(Console.ReadLine(), out int quantity) && quantity >= 0)
                {
                    Console.WriteLine("Enter the expiration date: ");
                    string expirationDate = Console.ReadLine();
                    
                    mySystem.AddFoodItem(name, category, quantity, expirationDate);
                    
                    // saying that it was successfully added
                    Console.WriteLine("Successfully added!");
                }
                else
                {
                    // Basic error handling for invalid input
                    Console.WriteLine("Invalid input. Quantity must be a positive number.");
                }
            }
            // if number 2
            else if (response == "2")
            {
                // getting to know the name in order to delete
                Console.WriteLine("Enter the name of the food to delete: ");
                
                // putting it into a new variable
                string name = Console.ReadLine();
                
                // RENAMED: calling method on 'mySystem'
                // Note: Make sure your FoodSystem.cs method is named 'DeleteFoodItem' now
                mySystem.DeleteFoodItem(name.Trim());
                
                Console.WriteLine("Attempted to delete item.");
            }
            // if 3, we print the entirety of the list
            else if (response == "3")
            {
                // RENAMED: calling method on 'mySystem'
                mySystem.PrintList();
            }
            // if 4, we exit the program
            else if (response == "4")
            {
                exit = true;
                Console.WriteLine("Goodbye!");
            }
            // making sure we only get the inputs from the keyboard we want
            else
            {
                Console.WriteLine("Invalid response");
            }
        }
    }
}