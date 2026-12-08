
public class SeasonalMenu
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Season { get; set; }
    public int Year { get; set; }
    public bool IsActive { get; set; }
    public List<SeasonalMenuItem> Items { get; set; } = new();
}

public class SeasonalMenuItem
{
    public int Id { get; set; }
    public int MenuId { get; set; }
    public int DishId { get; set; }
    public string CourseType { get; set; }
    public string DishName { get; set; }
    public double Price { get; set; }
}
