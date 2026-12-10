namespace Project.Presentation;

public static class ArrowNavigation
{
    public static string CurrentChoice { get; set; }
    
    public static int PrintMenu<T>(T[] menu, Action? header = null, bool goBack = false)
    {
        int choice = 0;
        int count = menu.Length + (goBack ? 1 : 0);

        while (true)
        {
            Console.Write("\u001b[2J\u001b[3J\u001b[H");
            header?.Invoke();
            
            for (int i = 0; i < count; i++)
            {
                if (choice < 0)
                    choice = count - 1;

                if (choice > count - 1)
                    choice = 0;
                
                string text = i == menu.Length ? $"{Style.ErrorRood}Go back" : $"{menu[i]}";
                
                if (choice != i)
                    Style.Normal(text);

                if (choice == i)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Style.Normal($"> {Style.Groen}{text}{Style.Reset}");
                    Console.ResetColor();
                }
            }

            ConsoleKeyInfo InputKey = Console.ReadKey();

            if (InputKey.Key == ConsoleKey.UpArrow)
                choice--;
            if (InputKey.Key == ConsoleKey.DownArrow)
                choice++;
            if (InputKey.Key == ConsoleKey.Enter)
                return choice + 1;
        }
    }

    // public static int ReadArray(Array array)
    // {
    //     if (array is string[] normalArray)
    //     {
    //         return PrintMenu(normalArray);
    //     }
    //
    //     if (array is string[][] jaggedArray)
    //     {
    //         return PrintJaggedMenu(jaggedArray);
    //     }
    //
    //     return 0;
    // }

    public static (int, int) PrintJaggedMenu(string[][] menu, Action? header = null, bool showPressEnter = true)
    {
        int choice = 0;
        int index = 1;
        bool drop = false;

        while (true)
        {
            Console.Write("\u001b[2J\u001b[3J\u001b[H");
            header?.Invoke();
            
            for (int i = 0; i < menu.Length; i++)
            {
                if (choice != i)
                {
                    Style.Normal(menu[i][0]);
                }

                if (choice == i)
                {
                    if (drop == false)
                    {
                        string pressEnter = showPressEnter ? $" {Style.Rood}(Press Enter){Style.Reset}" : "";

                        Style.Normal($"> {Style.Groen}{menu[i][0]}{Style.Reset}{pressEnter}");
                    }
                    else
                    {
                        Style.Normal($"{menu[i][0]}");
                        
                        for (int i2 = 1; i2 < menu[i].Length; i2++)
                        {
                            if (drop == true && index == i2)
                            {
                                Style.Normal($"   > {Style.Groen}{menu[i][i2]}{Style.Reset}");
                            }
                            else
                            {
                                Style.Normal($"     {menu[i][i2]}");
                            }
                        }
                    }
                }
            }

            ConsoleKeyInfo InputKey = Console.ReadKey(true);

            if (!drop)
            {
                if (InputKey.Key == ConsoleKey.UpArrow)
                    choice--;

                if (InputKey.Key == ConsoleKey.DownArrow)
                    choice++;

                if (choice < 0)
                    choice = menu.Length - 1;

                if (choice >= menu.Length)
                    choice = 0;

                if (InputKey.Key == ConsoleKey.Enter)
                {
                    if (menu[choice].Length > 1)
                    {
                        drop = true;
                        index = 1;
                    }
                    else
                        return (choice + 1, index);
                }
            }
            else
            {
                if (InputKey.Key == ConsoleKey.UpArrow)
                    index--;

                if (InputKey.Key == ConsoleKey.DownArrow)
                    index++;

                if (index < 1)
                    index = menu[choice].Length - 1;

                if (index >= menu[choice].Length)
                    index = 1;

                if (InputKey.Key == ConsoleKey.Enter)
                    return (choice + 1, index);
                
                if (InputKey.Key == ConsoleKey.Escape)
                    drop = false;
            }
        }
    }

    public static int SidewaysArrowNavigation(string[] menu, Action? header = null, bool showAll = false)
    {
        int choice = 0;

        while (true)
        {
            Console.Clear();
            header?.Invoke();
            
            for (int i = 0; i < menu.Length; i++)
            {
                if (choice < 0)
                    choice = 0;

                if (choice > menu.Length - 1)
                    choice = menu.Length - 1;

                if (choice == i)
                    Console.Write($"{Style.Goud}{menu[i]}{Style.Reset}");
                
                else if (showAll)
                    Console.Write($"{menu[i]}");
            }

            ConsoleKeyInfo InputKey = Console.ReadKey();

            if (InputKey.Key == ConsoleKey.LeftArrow)
                choice--;
            if (InputKey.Key == ConsoleKey.RightArrow)
                choice++;
            if (InputKey.Key == ConsoleKey.Enter)
                return choice + 1;
        }
    }
    
    public static int MapNavigation(int[][] menu, Action<int> drawMap)
    {
        int row = 0;
        int col = 0;

        while (true)
        {
            Console.Write("\u001b[2J\u001b[3J\u001b[H");
            
            int selectedTable = menu[row][col];

            drawMap(selectedTable);
            
            ConsoleKeyInfo InputKey = Console.ReadKey();

            if (InputKey.Key == ConsoleKey.UpArrow)
                row--;
            
            if (InputKey.Key == ConsoleKey.DownArrow)
                row++;
            
            if (InputKey.Key == ConsoleKey.LeftArrow)
                col--;
            
            if (InputKey.Key == ConsoleKey.RightArrow)
                col++;
            
            if (InputKey.Key == ConsoleKey.Enter)
                return selectedTable;

            if (InputKey.Key == ConsoleKey.Escape)
                return -1;
            
            row = Math.Clamp(row, 0, menu.Length - 1);
            col = Math.Clamp(col, 0, menu[row].Length - 1);
        }
    }
}