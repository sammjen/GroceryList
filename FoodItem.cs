namespace GroceryList;

public class FoodItem
{
    private List<FoodSystem> inventoryList = new List<FoodSystem>();

    public void AddFoodItem(string name, string category, int quantity, string expirationDate)
    {
        FoodSystem newItem = new FoodSystem(name, category, quantity, expirationDate);
        inventoryList.Add(newItem);
    }

    public void DeleteFoodSystem(string name)
    {
        inventoryList.RemoveAll(item => item.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
    }

    public void PrintList()
    {
        Console.WriteLine("\n--- Current Inventory ---");
        if (inventoryList.Count == 0)
        {
            Console.WriteLine("No items found");
        }
        else
        {
            foreach (FoodSystem item in inventoryList)
            {
                Console.WriteLine($"Name: {item.Name}, Category: {item.Category}, Quantity: {item.Quantity}, Expires: {item.ExpirationDate}");
            }
        }
        Console.WriteLine("-------------------------\n");
    }
    
    
}