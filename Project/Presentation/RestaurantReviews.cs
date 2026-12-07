using Project.DataModels;
using Project.Logic;

namespace Project.Presentation;

public static class RestaurantReviews
{
    public static void ReviewStart()
    {
        Console.Clear();
        
        string[] ReviewPage =
        [
            "1: Leave a review",
            "2: Show all reviews",
            "3: Edit a review",
            "4: Delete a review",
            "5: Go back"
        ];

        int choice = ArrowNavigation.PrintMenu(ReviewPage);

        switch (choice)
        {
            case 1:
                AddReview.CreateReview();
                break;
            case 2:
                ShowAllReviews.PrintAllReviews();
                break;
            case 3:
                EditReview.ShowMyReviews();
                break;
            case 4:
                DeleteReview.DeleteMyReview();
                break;
            case 5:
                CustomerMenu.Start();
                break;
        }
    }
}