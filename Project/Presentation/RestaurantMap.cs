public static class RestaurantMap
{
    private static RestaurantTableLogic _tableLogic = new();
    private static ReservationLogic _reservationLogic = new();

    public static int[][] Tables =
    [
        [16, 17, 18, 19, 20, 21, 22, 23],
        [1, 2, 3, 4, 5, 6, 7, 8],
        [9, 10, 11, 12, 13],
        [14, 15]
    ];
    public static void Start(bool admin = false)
    {
        Style.Setup();
        Style.Title("Restaurant Map");

        DrawMap(DateTime.Now, null, admin);
        if (admin)
        {
            Style.Normal("Do you want to add a reservation for a walk-in? (Y/N)");
            string? adminInput = Console.ReadLine();
            if (adminInput?.ToUpper() == "Y")
            {
                AdminAddRes adminAddRes = new();
                adminAddRes.AddReservation(true);
            }
        }

        Console.WriteLine($"\nPress any key to {Style.ErrorRood}go back...");
        Console.ReadKey();
    }

    private static string GetColor(int tableId, List<int> reservedIds, List<int> userIds, int? navId = null)
    {
        string color;

        if (tableId == navId)
        {
            color = Style.Wit;
        }
        else if (userIds.Contains(tableId))
        {
            color = Style.Goud;
        }
        else if (reservedIds.Contains(tableId))
        {
            color = Style.ErrorRood;
        }
        else
        {
            color = Style.Groen;
        }

        return color;
    }

    public static void DrawMap(DateTime moment, List<int>? selectedIds = null, bool admin = false, int? navId = null, List<int>? availableIds = null)
    {
        List<int> reservedIds = _reservationLogic.GetReservedTableIds(moment);
        List<int> userIds = _reservationLogic.GetUserTable(moment, (int)AccountsLogic.CurrentAccount!.Id);

        if (selectedIds != null)
        {
            foreach (var id in selectedIds)
            {
                userIds.Add(id);
            }
        }

        if (availableIds != null)
        {
            for (int id = 1; id <= 15; id++)
            {
                if (!availableIds.Contains(id))
                {
                    reservedIds.Add(id);
                }
            }
        }


        Console.WriteLine("+--------------------------------------------------+");
        Console.WriteLine("|                      KITCHEN                     |");
        Console.WriteLine("|--------------------------------------------------|");
        Console.WriteLine("|                                                  |");

        // Live cooking bar
        Console.WriteLine("|        ~~~~~~~~ LIVE COOKING BAR ~~~~~~~~        |");
        Console.WriteLine("|     =======================================      |");

        Console.Write("|     ");
        DrawBarSeat(16, reservedIds, userIds, navId);
        Console.Write(" ");
        DrawBarSeat(17, reservedIds, userIds, navId);
        Console.Write(" ");
        DrawBarSeat(18, reservedIds, userIds, navId);
        Console.Write(" ");
        DrawBarSeat(19, reservedIds, userIds, navId);
        Console.Write(" ");
        DrawBarSeat(20, reservedIds, userIds, navId);
        Console.Write(" ");
        DrawBarSeat(21, reservedIds, userIds, navId);
        Console.Write(" ");
        DrawBarSeat(22, reservedIds, userIds, navId);
        Console.Write(" ");
        DrawBarSeat(23, reservedIds, userIds, navId);
        Console.WriteLine("      |");

        Console.WriteLine("|                                                  |");

        // 2 persoons tafels
        Console.Write("|  ");
        DrawTable(1, reservedIds, userIds, navId);
        Console.Write("  ");
        DrawTable(2, reservedIds, userIds, navId);
        Console.Write("  ");
        DrawTable(3, reservedIds, userIds, navId);
        Console.Write("  ");
        DrawTable(4, reservedIds, userIds, navId);
        Console.Write("  ");
        DrawTable(5, reservedIds, userIds, navId);
        Console.Write("  ");
        DrawTable(6, reservedIds, userIds, navId);
        Console.Write("  ");
        DrawTable(7, reservedIds, userIds, navId);
        Console.Write("  ");
        DrawTable(8, reservedIds, userIds, navId);
        Console.WriteLine("  |");

        Console.WriteLine("|                                                  |");

        // 4 persoons tafels
        Console.Write("|     ");
        DrawTable(9, reservedIds, userIds, navId);
        Console.Write("     ");
        DrawTable(10, reservedIds, userIds, navId);
        Console.Write("     ");
        DrawTable(11, reservedIds, userIds, navId);
        Console.Write("     ");
        DrawTable(12, reservedIds, userIds, navId);
        Console.Write("     ");
        DrawTable(13, reservedIds, userIds, navId);
        Console.WriteLine("     |");

        Console.WriteLine("|                                                  |");

        // 6 persoons tafels
        Console.Write("|              ");
        DrawTable(14, reservedIds, userIds, navId);
        Console.Write("              ");
        DrawTable(15, reservedIds, userIds, navId);
        Console.WriteLine("              |");

        Console.WriteLine("|                                                  |");

        // Play area, ingang en toilet
        Console.WriteLine("|---------------+                        +---------|");
        Console.WriteLine("|   PLAY AREA   |                        | TOILET  |");
        Console.WriteLine("|    (kids)     |                        |         |");
        Console.WriteLine("+---------------+-------[ENTRANCE]-------+---------+");

        Console.WriteLine();
        Console.WriteLine("Legend:");
        Console.WriteLine($"{Style.Groen}[  ]{Style.Reset} Free          Tables 1-8:   2 seats");
        Console.WriteLine($"{Style.ErrorRood}[  ]{Style.Reset} Unavailable   Tables 9-13:  4 seats");
        if (admin)
        {
            Console.WriteLine("                   Tables 14-15: 6 seats");
        }
        else
        {
            Console.WriteLine($"{Style.Goud}[  ]{Style.Reset} Your table    Tables 14-15: 6 seats");
            Console.WriteLine("                   Bar:          8 seats");
        }
    }

    private static void DrawTable(int tableId, List<int> reservedIds, List<int> userIds, int? navId = null)
    {
        string color = GetColor(tableId, reservedIds, userIds, navId);
        Console.Write($"{color}[{tableId,2}]{Style.Reset}");
    }

    private static void DrawBarSeat(int tableId, List<int> reservedIds, List<int> userIds, int? navId = null)
    {
        string color = GetColor(tableId, reservedIds, userIds, navId);
        Console.Write($"{color}[  ]{Style.Reset}");
    }
}