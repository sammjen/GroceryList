namespace GroceryList;

public class FoodItem 
{
    // creating the blueprint for our future object that will store everything
    public string Name;
    public string Category;
    public int Quantity;
    public string ExpirationDate;
    
    // creating the constructor
    public FoodItem(string name, string category, int quantity, string expirationDate)
    {
        Name = name;
        Category = category;
        Quantity = quantity;
        ExpirationDate = expirationDate;
    }
}