using Project.Presentation;

public class MenuManagement
{
    private readonly MenuManagementLogic logic = new();

    public void Start()
    {
        if (!logic.IsAdmin())
        {
            Style.Error("Access denied. Admin privileges required.");
            Console.ReadKey(true);
            return;
        }

        string[] options =
        [
            "Add to menu",
            "Remove from menu",
            "Add food to restaurant",
            $"{Style.ErrorRood}Go back"
        ];

        while (true)
        {
            int choice = ArrowNavigation.PrintMenu(options, () =>
            {
                Style.Setup();
                Style.Title("MENU MANAGEMENT");
            });

            switch (choice)
            {
                case 1:
                    AddFood<FoodModel>();
                    break;

                case 2:
                    RemoveFood<FoodModel>();
                    break;

                case 3:
                    AddFoodToStore();
                    break;

                case 4:
                    AdminMenu.Start();
                    break;
            }
        }
    }

    private long? SelectMenu()
    {
        List<MenuModel> menus = logic.GetAllMenus();

        while (true)
        {
            List<string> menu = new();

            for (int i = 0; i < menus.Count; i++)
            {
                menu.Add($"{i + 1}. {menus[i].Name}");
            }

            menu.Add($"{Style.ErrorRood}0. Go back");

            int choice = ArrowNavigation.PrintMenu(menu.ToArray(), () =>
            {
                Style.Setup();
                Style.Title("SELECT MENU");
            });

            if (choice == 4)
                return null;

            return menus[choice - 1].ID;
        }
    }

    private void AddFood<T>()
    {
        long? selectedMenu = SelectMenu();

        if (!selectedMenu.HasValue)
            return;

        long menuId = selectedMenu.Value;

        while (true)
        {
            List<FoodModel> foods = logic.GetFoodNotInMenu(menuId);
            
            T[] menuItems = foods.OrderBy(f => f.ID).Cast<T>().ToArray();

            if (foods.Count == 0)
            {
                Style.Normal("All products are already in this menu.");
                Console.ReadKey(true);
                return;
            }

            int choice = ArrowNavigation.PrintMenu(menuItems, () =>
            {
                Style.Setup();
                Style.Title("ADD EXISTING FOOD TO MENU");
            }, true);

            if (choice == foods.Count + 1)
                return;

            bool success = logic.AddFoodToMenu(menuId, foods[choice].ID);

            if (success)
                Style.Success("Item successfully added to menu!");
            else
                Style.Error("Could not add item.");

            Console.ReadKey(true);
        }
    }

    private void RemoveFood<T>()
    {
        long? selectedMenu = SelectMenu();

        if (!selectedMenu.HasValue)
            return;

        long menuId = selectedMenu.Value;

        while (true)
        {
            Style.Setup();
            Style.Title("REMOVE FOOD FROM MENU");

            List<FoodModel> foods = logic.GetFoodByMenu(menuId);
            
            T[] menuItems = foods.OrderBy(f => f.ID).Cast<T>().ToArray();

            int choice = ArrowNavigation.PrintMenu(menuItems, () =>
            {
                Style.Setup();
                Style.Title("REMOVE EXISTING FOOD TO MENU");
            }, true);
            
            if (choice == foods.Count + 1)
                return;
            
            string[] YesNoMenu = [$"Yes {Style.Wit}-{Style.Reset}", "No"];

            int choice2 = ArrowNavigation.SidewaysArrowNavigation(YesNoMenu, () =>
            {
                Console.Write("Are you sure?");
            }, true);

            if (choice2 == 2)
            {
                Style.Normal("Removal cancelled.");
                Console.ReadKey(true);
                continue;
            }

            bool success = logic.RemoveFoodFromMenu(menuId, foods[choice].ID);

            if (success) 
                Style.Success("Item removed from menu.");
            else 
                Style.Error("Could not remove item.");

            Console.ReadKey(true);
        }
    }

    private void AddFoodToStore()
    {
        Style.Setup();
        Style.Title("ADD FOOD TO STORE");

        Console.Write("Food name: ");
        string name = Console.ReadLine() ?? "";

        Console.Write("Price (e.g. 3.50): ");

        if (!double.TryParse(
            Console.ReadLine(),
            System.Globalization.NumberStyles.Number,
            System.Globalization.CultureInfo.InvariantCulture,
            out double price))
        {
            Style.Error("Invalid price.");
            Console.ReadKey(true);
            return;
        }

        Console.Write("Description: ");
        string description = Console.ReadLine() ?? "";

        Console.Write("Category: ");
        string category = Console.ReadLine() ?? "";

        Console.Write("Is this item alcoholic? (Y/N): ");

        bool isAlcoholic = (Console.ReadLine() ?? "")
            .Equals("Y", StringComparison.OrdinalIgnoreCase);

        long? menuId = SelectMenuForNewFood(out bool cancelled);

        if (cancelled)
            return;

        bool success = logic.AddFoodToStore(
            name,
            price,
            description,
            category,
            isAlcoholic,
            menuId,
            out string message
        );

        if (success)
            Style.Success(message);
        else
            Style.Error(message);

        Console.ReadKey(true);
    }

    private long? SelectMenuForNewFood(out bool cancelled)
    {
        cancelled = false;

        List<MenuModel> menus = logic.GetAllMenus();

        while (true)
        {
            Style.Setup();
            Style.Title("ADD PRODUCT TO MENU?");

            for (int i = 0; i < menus.Count; i++)
            {
                Style.Normal($"{i + 1}. {menus[i].Name}");
            }

            Style.Normal($"{menus.Count + 1}. Don't add to a menu");
            Style.Normal("0. Cancel");

            Console.Write("\nChoose an option: ");

            if (!int.TryParse(Console.ReadLine(), out int choice))
            {
                Style.Error("Invalid choice.");
                Console.ReadKey(true);
                continue;
            }

            if (choice == 0)
            {
                cancelled = true;
                return null;
            }

            if (choice == menus.Count + 1)
                return null;

            if (choice < 1 || choice > menus.Count)
            {
                Style.Error("Menu does not exist.");
                Console.ReadKey(true);
                continue;
            }

            return menus[choice - 1].ID;
        }
    }
}
