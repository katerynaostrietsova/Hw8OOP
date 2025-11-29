//Порушено принцип єдиної відповідальності
class Item
{
  
}

class Order
{
    private readonly List<Item> itemList = new List<Item>();

    public IReadOnlyList<Item> Items => itemList.AsReadOnly();

    public void AddItem(Item item)
    {
        itemList.Add(item);
    }

    public void DeleteItem(Item item)
    {
        itemList.Remove(item);
    }

    public int GetItemCount()
    {
        return itemList.Count;
    }

    public decimal CalculateTotalSum()
    {
        return 0m;
    }
}

class OrderRepository
{
    public void Save(Order order)
    {
    }

    public Order Load(int orderId)
    {
        return new Order();
    }

    public void Update(Order order)
    {
    }

    public void Delete(int orderId)
    {
    }
}

class OrderPrinter
{
    public void PrintOrder(Order order)
    {
    }

    public void ShowOrder(Order order)
    {
    }
}
