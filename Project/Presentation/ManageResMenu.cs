using Project.Presentation;

public class ManageResMenu
{
    public void ManageRes()
    {
        string[] menu = { "Manage Reservations", "Add Reservation", "Go back" };

        while (true)
        {
            int menuChoice = ArrowNavigation.PrintMenu(menu);

            switch (menuChoice)
            {
                case 1:
                    ManageReservaions.ShowReservations(true);
                    break;

                case 2:
                    AdminAddRes adminAddRes = new();
                    adminAddRes.AddReservation();
                    break;

                case 3:
                    AdminMenu.Start();
                    break;
            }
        }
    }
}