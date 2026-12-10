public class AdminAddRes
{
    private readonly ReservationLogic _logic = new();
    private const int WalkInAccountId = 1;
    public void AddReservation(bool walkIn = false)
    {
        AccountModel? admin = AccountsLogic.CurrentAccount;
        if (admin is null)
        {
            Console.WriteLine("A logged-in admin account is required to add a reservation.");
            Console.ReadLine();
            return;
        }

        AddReservation reservationInput = new();
        DateTime reservationTime;
        long userId;

        if (walkIn)
        {
            reservationTime = DateTime.Now;
            userId = WalkInAccountId;

            if (!reservationInput.AskPeople())
            {
                return;
            }
        }
        else
        {

            while (true)
            {
                Style.Normal("Does the user have an account? (Y/N)");
                string? accountInput = Console.ReadLine();
                if (accountInput?.ToUpper() != "Y" && accountInput?.ToUpper() != "N")
                {
                    Style.Error("Invalid input");
                    continue;
                }
                if (accountInput.ToUpper() == "N")
                {
                    userId = WalkInAccountId;
                    break;
                }
                else
                {
                    Style.Normal($"Enter the email of the customer. (Press M to {Style.ErrorRood}go back)");
                    string? email = Console.ReadLine();

                    if (email?.ToUpper() == "M")
                    {
                        return;
                    }

                    if (email == null)
                    {
                        email = "";
                    }
                    AccountModel? customer = AccountsLogic.GetAccountByEmail(email);

                    if (customer == null)
                    {
                        Style.Error("No account found with this email.");
                        continue;
                    }

                    userId = customer.Id;
                    break;
                }
            }

            DateTime? chosenTime = reservationInput.AskDateAndTime();
            if (chosenTime is null)
            {
                return;
            }
            reservationTime = chosenTime.Value;

            if (!reservationInput.AskPeople() || !reservationInput.AskChildren())
            {
                return;
            }
        }

        List<int>? selectedTableIds = reservationInput.AskTable(reservationTime);
        if (selectedTableIds is null)
        {
            return;
        }

        try
        {
            string status;
            if (walkIn)
            {
                status = "on-going";
            }
            else
            {
                status = "Pending";
            }
            foreach (int tableId in selectedTableIds)
            {
                ReservationModel reservation = new()
                {
                    UserID = userId,
                    SelectedTableId = tableId,
                    ReservationDate = reservationTime.Date,
                    ReservationTime = reservationTime,
                    NumberOfPeople = reservationInput.NumberOfPeople,
                    NumberOfChildren = reservationInput.NumberOfChildren,
                    Status = status
                };

                _logic.AddReservation(reservation);
            }

            Console.WriteLine("Reservation added successfully.");
            Console.ReadLine();
        }
        catch (InvalidOperationException exception)
        {
            Console.WriteLine(exception.Message);
            Console.ReadLine();
        }
    }
}