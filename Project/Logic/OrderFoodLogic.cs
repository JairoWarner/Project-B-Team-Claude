
public class OrderLogic
{
    private readonly OrderModel _order = new();
    private readonly OrderAccess _access = new();

    public bool AddItem(FoodModel food, int age, int quantity)
    {
        if (quantity < 1)
            return false;

        if (food.IsAlcoholic == 1 && age < 18)
            return false;

        for (int i = 0; i < quantity; i++)
        {
            _order.Items.Add(food);
        }

        return true;
    }

    public void AddOne(FoodModel food)
    {
        _order.Items.Add(food);
    }

    public void RemoveOne(FoodModel food)
    {
        FoodModel? item = _order.Items.FirstOrDefault(
            item => item.ID == food.ID
        );

        if (item != null)
        {
            _order.Items.Remove(item);
        }
    }

    public void RemoveItem(FoodModel food)
    {
        _order.Items.RemoveAll(
            item => item.ID == food.ID
        );
    }

    public static int CalculateAge(string dateOfBirth)
    {
        DateTime birthdate = DateTime.ParseExact(
            dateOfBirth,
            "dd/MM/yyyy",
            System.Globalization.CultureInfo.InvariantCulture
        );

        int age = DateTime.Today.Year - birthdate.Year;

        if (birthdate > DateTime.Today.AddYears(-age))
            age--;

        return age;
    }

    public bool IsEmpty => _order.Items.Count == 0;

    public List<OrderLine> GetLines()
    {
        return _order.Items
            .GroupBy(item => item.ID)
            .Select(group => new OrderLine(
                group.First(),
                group.Count()
            ))
            .ToList();
    }

    public long Save()
    {
        if (IsEmpty)
        {
            throw new InvalidOperationException(
                "An empty order cannot be saved."
            );
        }

        return _access.Write(
            GetLines(),
            CalculateTotalPrice()
        );
    }

    public double CalculateTotalPrice()
    {
        double total = 0;

        foreach (FoodModel item in _order.Items)
        {
            total += item.Price;
        }

        return total;
    }
}
