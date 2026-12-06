using Project.DataModels;
using Project.Logic;

namespace Project.Presentation;

public class EditReview
{
    private static string FullStar = "\u2605";
    private static string HalfStar = "\u2BE8";
    private static string EmptyStar = "\u2606";
    public static string ReviewText { get; set; }
    public static double Rating { get; set; }
    public static RestaurantReviewsLogic _logic = new RestaurantReviewsLogic();
    public static List<ReviewModel> Reviews = _logic.GetMyReviews();

    public static void ShowMyReviews()
    {
        List<string> list = new();

        foreach (ReviewModel review in Reviews)
        {
            string name = _logic.GetNameById(review.AccountId);
            list.Add($"{name} On: {review.CreatedAt}\n" + $"\nRating: {ShowAllReviews.StarCalc(review.Rating)} {review.Rating}/5\n" + $"\n{review.ReviewText}" + $"\n{Style.LightGrey}──────────────────────────────────────\n");
        }
        
        int choice = ArrowNavigation.PrintMenu(list.ToArray(), () =>
        { });
        
        EditRating();
        EditText();
        
        _logic.EditReview(Reviews[choice - 1].Id, Rating, ReviewText);
    }

    public static void EditRating()
    {
        Console.Clear();
        Style.Normal("How many stars do you want to give?");

        string[] ReviewPage =
        [
            $"{EmptyStar} {EmptyStar} {EmptyStar} {EmptyStar} {EmptyStar}",
            $"{HalfStar} {EmptyStar} {EmptyStar} {EmptyStar} {EmptyStar}",
            $"{FullStar} {EmptyStar} {EmptyStar} {EmptyStar} {EmptyStar}",
            $"{FullStar} {HalfStar} {EmptyStar} {EmptyStar} {EmptyStar}",
            $"{FullStar} {FullStar} {EmptyStar} {EmptyStar} {EmptyStar}",
            $"{FullStar} {FullStar} {HalfStar} {EmptyStar} {EmptyStar}",
            $"{FullStar} {FullStar} {FullStar} {EmptyStar} {EmptyStar}",
            $"{FullStar} {FullStar} {FullStar} {HalfStar} {EmptyStar}",
            $"{FullStar} {FullStar} {FullStar} {FullStar} {EmptyStar}",
            $"{FullStar} {FullStar} {FullStar} {FullStar} {HalfStar}",
            $"{FullStar} {FullStar} {FullStar} {FullStar} {FullStar}",
        ];

        int choice;

        while (true)
        {
            choice = ArrowNavigation.SidewaysArrowNavigation(ReviewPage);
            GetRating(choice);

            break;
        }
    }
    
    public static void GetRating(int rating)
    {
        Rating = _logic.CalculateRating(rating);
    }

    public static void EditText()
    {
        while (true)
        {
            Console.Write("Write your review: ");
            ReviewText = Console.ReadLine();

            if (!_logic.ValidateReviewText(ReviewText))
                Style.Error("Invalid review text!");

            Style.Success("Succesfully added review!");
            Style.WaitingAnimation();

            break;
        }
    }
}