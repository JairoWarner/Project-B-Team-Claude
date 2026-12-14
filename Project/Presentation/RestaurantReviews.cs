namespace Project.Presentation;

public static class RestaurantReviews
{
    private static ReviewLogic _logic =  new ReviewLogic();
    
    public static void ReviewStart()
    {
        Console.Clear();
        
        string[] ReviewPage =
        [
            "1: Leave a review",
            "2: Show all reviews",
            "3: Manage reviews",
            $"{Style.ErrorRood}4: Go back"
        ];

        int choice = ArrowNavigation.PrintMenu(ReviewPage);

        switch (choice)
        {
            case 1:
                if (!_logic.GetAllReservationUsers())
                {
                    Style.Normal("You can only leave a review after dining with us.");
                    Console.ReadLine();
                    ReviewStart();
                    break;
                }
                AddReview.CreateReview();
                break;
            case 2:
                ShowAllReviews.PrintAllReviews();
                break;
            case 3:
                if (!_logic.GetAllReservationUsers())
                {
                    Style.Normal("You can only leave a review after dining with us.");
                    Console.ReadLine();
                    ReviewStart();
                    break;
                }
                ManageReviews.Start();
                break;
            case 4:
                CustomerMenu.Start();
                break;
        }
    }
}