public class RestaurantTableLogic
{
    private RestaurantTableAccess _access = new();

    public List<RestaurantTableModel> GetAllTables()
    {
        return _access.GetAllTables();
    }

    public List<RestaurantTableModel> GetAvailableTables(DateTime moment, int numberOfPeople, int? excludedReservationId = null)
    {
        return _access.GetTablesAvailableAt(moment, numberOfPeople, excludedReservationId);
    }

    public List<int> GetFreeBarSeats(DateTime moment, int? excludedReservationId = null)
    {
        return _access.GetFreeBarSeats(moment, excludedReservationId);
    }

    public List<int> FindBarSeats(DateTime moment, int numberOfPeople, int? excludedReservationId = null)
    {
        List<int> freeSeats = GetFreeBarSeats(moment, excludedReservationId);

        foreach (var startSeat in freeSeats)
        {
            List<int> group = [];

            for (int i = 0; i < numberOfPeople; i++)
            {
                int seat = startSeat + i;

                if (freeSeats.Contains(seat))
                {
                    group.Add(seat);
                }
            }
            if (group.Count == numberOfPeople)
            {
                return group;
            }

        }
        return [];
    }

    public List<RestaurantTableModel> GetFittingTables(DateTime moment, int numberOfPeople, int? excludedReservationId = null)
    {
        List<RestaurantTableModel> available = GetAvailableTables(moment, numberOfPeople, excludedReservationId);
        List<RestaurantTableModel> fitting = new();

        foreach (RestaurantTableModel table in available)
        {
            if (table.Seats == numberOfPeople || (table.Seats-1) == numberOfPeople)
            {
                fitting.Add(table);
            }
        }

        return fitting;
    }
}