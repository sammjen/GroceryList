namespace GroceryList;

public class FoodSystem
{
    public string Name;
    public string Category;
    public int Quantity;
    public string ExpirationDate;

    public FoodSystem(string name, string category, int quantity, string expirationDate)
    {
        Name = name;
        Category = category;
        Quantity = quantity;
        ExpirationDate = expirationDate;
    }
}