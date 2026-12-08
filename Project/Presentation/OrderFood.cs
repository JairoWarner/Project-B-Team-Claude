
using Project.Presentation;

public class OrderFood
{
    private readonly OrderLogic _orderLogic = new();
    private readonly MenuLogic _menuLogic = new();
    private readonly FoodLogic _foodLogic = new();

    public long? PlaceOrder(AccountModel account)
    {
        if (!AskPreOrder())
            return null;

        int age = OrderLogic.CalculateAge(account.DateOfBirth);

        ChooseItems(age);

        if (_orderLogic.IsEmpty)
            return null;

        while (true)
        {
            int choice = ShowSummary();

            if (choice == 1)
            {
                return _orderLogic.Save();
            }

            if (choice == 2)
            {
                EditOrder();

                if (_orderLogic.IsEmpty)
                {
                    ChooseItems(age);

                    if (_orderLogic.IsEmpty)
                        return null;
                }
            }

            if (choice == 3)
            {
                ChooseItems(age);

                if (_orderLogic.IsEmpty)
                    return null;
            }
        }
    }

    public bool AskPreOrder()
    {
        while (true)
        {
            string[] menu = [$"Yes{Style.Wit} - {Style.Reset}", "No"];

            int choice = ArrowNavigation.SidewaysArrowNavigation(menu, () =>
            {
                Style.Setup();
                Style.Title("Do you want to pre-order food and drinks?");
                Console.WriteLine();
            }, true);

            if (choice == 1)
                return true;

            if (choice == 2)
                return false;
        }
    }

    private void ChooseItems(int age)
    {
        List<MenuModel> menus = _menuLogic.GetMenu();

        while (true)
        {
            Style.Setup();
            Style.Title("Which menu do you want to order from?");

            List<string> menu = new();

            for (int i = 0; i < menus.Count; i++)
            {
                menu.Add($"{i + 1}: {menus[i].Name}");
            }

            menu.Add($"{menus.Count + 1}: Finish order");

            int choice = ArrowNavigation.PrintMenu(menu.ToArray());

            if (choice < 1 || choice > menus.Count + 1)
            {
                Style.Error("That option doesn't exist");
                Pause();
                continue;
            }

            if (choice == menus.Count + 1)
                return;

            OrderFromMenu<FoodModel>(menus[choice - 1], age);
        }
    }

    private void OrderFromMenu<T>(MenuModel menu, int age)
    {
        List<FoodModel> foods = _foodLogic.GetMenu((int)menu.ID);

        string[] menuItems = foods.Select(food =>
        {
            string alcoholic = food.IsAlcoholic == 1
                ? $"{Style.Rood}(Alcoholic){Style.Reset}"
                : "";

            return
                $"{Style.Bold}{food.FoodName}{Style.Reset} " +
                $"{alcoholic} | " +
                $"{Style.LightGrey}{food.Description}{Style.Reset} | " +
                $"{Style.Goud}€{food.Price:0.00}{Style.Reset}";
        }).ToArray();

        while (true)
        {
            int choice = ArrowNavigation.PrintMenu(
                menuItems,
                () =>
                {
                    Style.Setup();
                    Style.Title(menu.Name);
                    Style.Normal("Select a dish:");
                    Console.WriteLine();
                },
                true
            );

            if (choice == foods.Count + 1)
                return;

            if (choice < 1 || choice > foods.Count)
            {
                Style.Error("That item doesn't exist");
                Pause();
                continue;
            }

            FoodModel food = foods[choice - 1];

            ChooseAction(food, age);
        }
    }

    private void ChooseAction(FoodModel food, int age)
    {
        while (true)
        {
            string[] menu = ["1: Order", "2: Information", "3: Back"];

            int choice = ArrowNavigation.PrintMenu(menu, () =>
            {
                Style.Setup();
                Style.Title(food.FoodName);
            });

            if (choice == 1)
            {
                if (food.IsAlcoholic == 1 && age < 18)
                {
                    Style.Error(
                        "Alcoholic drinks can only be ordered by customers of 18 years or older."
                    );

                    Pause();
                    return;
                }

                int quantity = AskQuantity();

                if (quantity == 0)
                    return;

                if (_orderLogic.AddItem(food, age, quantity))
                {
                    Style.Success(
                        $"{quantity} x {food.FoodName} added to your order."
                    );
                }
                else
                {
                    Style.Error("Could not add item to order.");
                }

                Pause();
                return;
            }

            if (choice == 2)
            {
                ShowInformation(food);
                Pause();
                continue;
            }

            if (choice == 3)
                return;
        }
    }

    private int AskQuantity()
    {
        while (true)
        {
            Style.Setup();
            Style.Title("ORDER QUANTITY");

            Console.Write("How many would you like to order? ");

            string input = (Console.ReadLine() ?? "").Trim().ToUpper();

            if (input == "B")
                return 0;

            if (!int.TryParse(input, out int quantity))
            {
                Style.Error("Please enter a valid number.");
                Pause();
                continue;
            }

            if (quantity < 1)
            {
                Style.Error("Order amount must be at least 1.");
                Pause();
                continue;
            }

            return quantity;
        }
    }

    private void ShowMenu(MenuModel menu, List<FoodModel> foods)
    {
        Style.Title(menu.Name);

        string lastCategory = "";

        foreach (FoodModel food in foods)
        {
            if (food.Category != lastCategory)
            {
                Style.Title($"-- {food.Category}");
                lastCategory = food.Category;
            }

            string alcoholic = food.IsAlcoholic == 1
                ? $" {Style.Rood}(Alcoholic){Style.Reset}"
                : "";

            Style.Normal(
                $"{food.ID}    {food.FoodName}{alcoholic} - " +
                $"{Style.Goud}€{food.Price:0.00}{Style.Reset} | " +
                $"{food.Description}"
            );
        }
    }

    private void ShowInformation(FoodModel food)
    {
        Style.Setup();
        Style.Title(food.FoodName);

        Style.Normal($"Category: {food.Category}");
        Style.Normal($"Description: {food.Description}");
        Style.Normal($"Price: €{food.Price:0.00}");
    }

    private int ShowSummary()
    {
        string[] options =
        [
            "Confirm order",
            "Edit order",
            "Back"
        ];

        return ArrowNavigation.PrintMenu(options, () =>
        {
            Style.Setup();
            Style.Title("ORDER SUMMARY");

            Console.WriteLine();

            List<OrderLine> lines = _orderLogic.GetLines();

            if (lines.Count == 0)
            {
                Style.Error("No items found in your order.");
            }
            else
            {
                foreach (OrderLine line in lines)
                {
                    Style.Normal(
                        $"{Style.Bold}{line.Quantity}x {line.Food.FoodName}{Style.Reset}"
                    );

                    Style.Normal(
                        $"   {Style.LightGrey}{line.Food.Description}{Style.Reset}"
                    );

                    Style.Normal(
                        $"   {line.Quantity} x €{line.Food.Price:0.00} = " +
                        $"{Style.Goud}€{line.LineTotal:0.00}{Style.Reset}"
                    );

                    Console.WriteLine();
                }
            }

            Console.WriteLine("----------------------------------------");

            Style.Title(
                $"TOTAL: {Style.Goud}€{_orderLogic.CalculateTotalPrice():0.00}{Style.Reset}"
            );

            Console.WriteLine();
        }, false);
    }

    private void EditOrder()
    {
        while (true)
        {
            List<OrderLine> lines = _orderLogic.GetLines();

            if (lines.Count == 0)
                return;

            string[] menuItems = lines.Select(line =>
                $"{line.Quantity}x {line.Food.FoodName} | " +
                $"{Style.Goud}€{line.LineTotal:0.00}{Style.Reset}"
            ).Append("Back to order summary").ToArray();

            int choice = ArrowNavigation.PrintMenu(
                menuItems,
                () =>
                {
                    Style.Setup();
                    Style.Title("EDIT ORDER");
                    Style.Normal("Select a dish to change its quantity.");
                    Console.WriteLine();
                },
                false
            );

            if (choice == lines.Count + 1)
                return;

            if (choice < 1 || choice > lines.Count)
                continue;

            EditOrderItem(lines[choice - 1]);
        }
    }

    private void EditOrderItem(OrderLine line)
    {
        string[] options =
        [
            "+ Add one",
            "- Remove one",
            "Remove item",
            "Back"
        ];

        while (true)
        {
            int choice = ArrowNavigation.PrintMenu(options, () =>
            {
                Style.Setup();
                Style.Title(line.Food.FoodName);

                Style.Normal($"Current quantity: {line.Quantity}");
                Style.Normal($"Price per item: €{line.Food.Price:0.00}");
                Style.Normal($"Subtotal: €{line.LineTotal:0.00}");

                Console.WriteLine();
            });

            if (choice == 1)
            {
                _orderLogic.AddOne(line.Food);
                return;
            }

            if (choice == 2)
            {
                _orderLogic.RemoveOne(line.Food);
                return;
            }

            if (choice == 3)
            {
                _orderLogic.RemoveItem(line.Food);
                return;
            }

            if (choice == 4)
                return;
        }
    }

    private static void Pause()
    {
        Style.Normal("Press any key to continue..");
        Console.ReadKey(true);
    }
}
