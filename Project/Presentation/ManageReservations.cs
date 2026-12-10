using Project.Presentation;

public class ManageReservaions
{
    public static void ShowReservations(bool admin = false)
    {
        AccountModel? currentAccount = AccountsLogic.CurrentAccount;
        if (currentAccount is null)
        {
            Console.WriteLine("A logged-in account is required to show reservations.");
            Console.ReadLine();
            return;
        }

        ReservationLogic reservationLogic = new();
        List<ReservationModel> reservations = reservationLogic.GetReservations();
        List<ReservationModel> displayedReservations = reservations
            .Where(r => admin || r.UserID == currentAccount.Id)
            .ToList();

        int currentPage = 0;
        int pageSize = 5;

        int totalPages = Math.Max(1, (int)Math.Ceiling((double)displayedReservations.Count / pageSize));

        if (displayedReservations.Count == 0)
            Console.WriteLine("No reservations found.");
        
        (int, int) resChoice = (0, 0);

        while (true)
        {
            List<ReservationModel> page = displayedReservations
                .Skip(currentPage * pageSize)
                .Take(pageSize)
                .ToList();
            
            List<string[]> menuList = new();
            
            foreach (ReservationModel reservation in page)
            {
                menuList.Add(new string[]
                {
                    $"User: {reservation.UserID}| " +
                    $"Reservation {reservation.Id}: {reservation.ReservationDate:dd-MM-yyyy} at {reservation.ReservationTime:HH:mm}, " +
                    $"Table {reservation.SelectedTableId}, {reservation.NumberOfPeople} people, Status: {reservation.Status}",
                    "Cancel reservation",
                    "Edit Reservation",
                    $"{Style.ErrorRood}Go Back"
                });
            }

            menuList.Add(new string[] { $"\n{Style.LightGrey}Next Page -->" });
            menuList.Add(new string[] { $"{Style.LightGrey}Previous Page <--" });
            menuList.Add(new string[] { $"\n{Style.ErrorRood}Go back" });
            
            string[][] menu = menuList.ToArray();
            
            resChoice = ArrowNavigation.PrintJaggedMenu(menu, () =>
            {
                Style.Normal("Reservations");
                Style.Normal($"Page {currentPage + 1} of {totalPages}\n");
            });

            if (resChoice.Item1 == menu.Length)
            {
                return;
            }

            if (resChoice.Item1 == menu.Length - 1)
            {
                if (currentPage > 0)
                    currentPage--;
                
                continue;
            }

            if (resChoice.Item1 == menu.Length - 2)
            {
                if (currentPage < totalPages - 1)
                    currentPage++;
                
                continue;
            }

            switch (resChoice.Item2)
            {
                case 1:
                    ReservationModel selectedReservation = page[resChoice.Item1 - 1];

                    if (!selectedReservation.Status.Equals("Pending", StringComparison.OrdinalIgnoreCase))
                    {
                        Console.WriteLine("Only pending reservations can be canceled.");
                        Console.ReadLine();
                        return;
                    }

                    DateTime reservationDateTime = selectedReservation.ReservationDate.Date.Add(selectedReservation.ReservationTime.TimeOfDay);

                    if (!admin
                        && ReservationLogic.NeedsShortNoticeConfirmation(reservationDateTime, DateTime.Now)
                        && !ConfirmCancellationFee())
                    {
                        Console.WriteLine("Cancellation stopped.");
                        Console.ReadLine();
                        return;
                    }

                    reservationLogic.CancelReservation(selectedReservation.Id);
                    Console.WriteLine("Reservation canceled.");
                    Console.ReadLine();
                    return;
                case 2:
                    AdminEditReservation.EditReservation(resChoice.Item1);
                    break;
                case 3:
                    Style.Error("Not implemented yet");
                    break;
            }
        }
    }

    private static bool ConfirmCancellationFee()
    {
        Console.WriteLine("This reservation is due within 48 hours.");
        Console.WriteLine("You will have to pay a cancellation fee of 30 dollars.");

        while (true)
        {
            Console.Write("Confirm cancellation Y/N: ");
            string response = Console.ReadLine() ?? "";

            if (response.Equals("Y", StringComparison.OrdinalIgnoreCase))
                return true;

            if (response.Equals("N", StringComparison.OrdinalIgnoreCase))
                return false;
        }
    }
}