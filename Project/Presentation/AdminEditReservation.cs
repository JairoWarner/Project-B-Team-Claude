public class AdminEditReservation
{
    private static readonly ReservationLogic _logic = new();

    public static void EditReservation(long id)
    {
        List<ReservationModel> reservations = _logic.GetReservations();

        ReservationModel? reservationToEdit = reservations.FirstOrDefault(r => r.Id == id);

        if (reservationToEdit == null)
        {
            Style.Error("Reservation not found.");
            Console.ReadKey(true);
            return;
        }
        string[] fieldsToEdit = { "Date and time", "Number of people", "Table", $"{Style.ErrorRood}Go Back" };
        int fieldChoice = ArrowNavigation.PrintMenu(fieldsToEdit);
        AddReservation reservationInput = new();

        switch (fieldChoice)
        {
            case 1:
                DateTime? reservationTime = reservationInput.AskDateAndTime();
                if (reservationTime is null)
                    return;

                reservationToEdit.ReservationDate = reservationTime.Value.Date;
                reservationToEdit.ReservationTime = reservationTime.Value;
                break;

            case 2:
                if (!reservationInput.AskPeople())
                    return;

                reservationToEdit.NumberOfPeople = reservationInput.NumberOfPeople;
                break;

            case 3:
                break;

            case 4:
                return;
        }

        List<int>? selectedTableIds = reservationInput.AskTable(
            reservationToEdit.ReservationTime,
            reservationToEdit.NumberOfPeople,
            reservationToEdit.Id);
        if (selectedTableIds is null || selectedTableIds.Count == 0)
            return;

        reservationToEdit.SelectedTableId = selectedTableIds[0];
        SaveReservation(reservationToEdit);
    }

    private static void SaveReservation(ReservationModel reservation)
    {
        try
        {
            _logic.UpdateReservation(reservation);
            Console.WriteLine("Reservation updated successfully.");
        }
        catch (InvalidOperationException exception)
        {
            Console.WriteLine(exception.Message);
        }

        Console.ReadLine();
        ManageReservaions.ShowReservations(true);
    }
}