namespace Project.Logic;

public class ReviewLogic
{
    public bool GetAllReservationUsers()
    {
        AccountModel currentAccount = AccountsLogic.CurrentAccount;
        ReservationLogic resLogic = new();
            
        List<string> list = resLogic.HasVisited();

        foreach (string item in list)
        {
            if (item == currentAccount.FullName)
            {
                return true;
            }
        }

        return false;
    }
}