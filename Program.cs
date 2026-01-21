// sam jenson, professor hilton, section 2

using GroceryList;

class Program
{
    static void Main()
    {
        FoodItem myItem = new FoodItem();

        bool exit = false;

        Console.WriteLine("Welcome to the Menu!");
        while (!exit)
        {
            Console.WriteLine("Select an option: ");
            Console.WriteLine("1. Add Food Item");
            Console.WriteLine("2. Delete Food Item");
            Console.WriteLine("3. Print a List of Current Items");
            Console.WriteLine("4. Exit the Program");
            string response = Console.ReadLine();
            if (response == "1")
            {
                Console.WriteLine("Enter the name of the food: ");
                string name = Console.ReadLine();
                Console.WriteLine("Enter the category of the food (i.e. 'Canned Goods', 'Dairy', 'Produce': ");
                string category = Console.ReadLine();
                Console.WriteLine("Enter the quantity of the food: ");
                int quantity = int.Parse(Console.ReadLine());
                Console.WriteLine("Enter the expiration date: ");
                string expirationDate = Console.ReadLine();
                myItem.AddFoodItem(name, category, quantity, expirationDate);
                Console.WriteLine("Successfully added!");
            }
            else if (response == "2")
            {
                Console.WriteLine("Enter the name of the food: ");
                string name = Console.ReadLine();
                myItem.DeleteFoodSystem(name.Trim());
                Console.WriteLine("Successfully deleted!");
            }
            else if (response == "3")
            {
                myItem.PrintList();
            }
            else if (response == "4")
            {
                exit = true;
                Console.WriteLine("Goodbye!");
            }
            else
            {
                Console.WriteLine("Invalid response");
            }
        }
    }
}

