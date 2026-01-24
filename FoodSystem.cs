namespace GroceryList;

public class FoodSystem 
{
    // creating a new list
    private List<FoodItem> inventoryList = new List<FoodItem>(); 
// creating a constructor for our future object
    public void AddFoodItem(string name, string category, int quantity, string expirationDate)
    {
        // creating a new fooditem object and appending it to our list
        FoodItem newItem = new FoodItem(name, category, quantity, expirationDate);
        inventoryList.Add(newItem);
    }

    public void DeleteFoodItem(string name)
    // delete food method that will delete our item when called by the name
    {
        inventoryList.RemoveAll(item => item.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
    } 

    public void PrintList()
    // method that will print the current list of everything in there
    {
        // if 0, it will print that there is nothing in the list
        Console.WriteLine("\n--- Current Inventory ---");
        if (inventoryList.Count == 0)
        {
            Console.WriteLine("No items found");
        }
        else
        {
            // if not, we run a foreach loop to print every part of our object with a new line underneath
            foreach (FoodItem item in inventoryList)
            {
                Console.WriteLine($"Name: {item.Name}, Category: {item.Category}, Quantity: {item.Quantity}, Expires: {item.ExpirationDate}");
            }
        }
        Console.WriteLine("-------------------------\n");
    }
}