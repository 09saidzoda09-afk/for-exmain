
public class Product
{
    const double VatRate = 0.12;

    public string Name { get; set; }
    public double Price { get; set; }
    public int Quantity { get; set; }
    public List<string> Reviews { get; set; } = new List<string>();
    public bool IsAvailable { get; set; }

    public Product(string name, double price, int quantity)
    {
        Name = name;
        Price = price;
        Quantity = quantity;
        IsAvailable = quantity > 0;
    }

    public void Sell(int count)
    {
        if (count > Quantity)
        {
            Console.WriteLine("Not enough products.");
            return;
        }
        Quantity -= count;
        if (Quantity == 0)
            IsAvailable = false;
    }

    public void AddStock(int count)
    {
        Quantity += count;
        IsAvailable = true;
    }

    public void AddReview(string text)
    {
        Reviews.Add(text);
    }

    public double GetPriceWithVat()
    {
        return Price+Price*VatRate;
    }
}