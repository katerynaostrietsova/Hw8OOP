//Порушено принцип розділення інтерфейсу
interface IPricedItem
{
    void SetPrice(double price);
}

interface IDiscountable
{
    void ApplyDiscount(string discount);
}

interface IPromocodable
{
    void ApplyPromocode(string promocode);
}

interface IColorable
{
    void SetColor(byte color);
}

interface ISizable
{
    void SetSize(byte size);
}


//Клас книжки (ціна + знижка, без кольору й розміру)

class Book : IPricedItem, IDiscountable
{
    public double Price { get; private set; }
    public double CurrentDiscount { get; private set; }

    public void SetPrice(double price)
    {
        Price = price;
    }

    public void ApplyDiscount(string discount)
    {
        if (discount.EndsWith("%"))
        {
            string number = discount.TrimEnd('%');
            if (double.TryParse(number, out double percent))
            {
                CurrentDiscount = percent / 100.0;
            }
        }
    }

    public override string ToString()
    {
        return $"Book: price={Price}, discount={CurrentDiscount * 100}%";
    }
}


//Клас верхній одяг (колір, розмір, ціна, знижка)

class Outerwear : IPricedItem, IDiscountable, IColorable, ISizable
{
    public double Price { get; private set; }
    public double CurrentDiscount { get; private set; }
    public byte Color { get; private set; }
    public byte Size { get; private set; }

    public void SetPrice(double price)
    {
        Price = price;
    }

    public void ApplyDiscount(string discount)
    {
        if (discount.EndsWith("%"))
        {
            string number = discount.TrimEnd('%');
            if (double.TryParse(number, out double percent))
            {
                CurrentDiscount = percent / 100.0;
            }
        }
    }

    public void SetColor(byte color)
    {
        Color = color;
    }

    public void SetSize(byte size)
    {
        Size = size;
    }

    public override string ToString()
    {
        return $"Outerwear: price={Price}, discount={CurrentDiscount * 100}%, color={Color}, size={Size}";
    }
}


