using Project.DataModels;
using Project.Logic;

namespace Project.Presentation;

public class ManageReviews
{
    private static string FullStar = "\u2605";
    private static string HalfStar = "\u2BE8";
    private static string EmptyStar = "\u2606";
    public static string ReviewText { get; set; }
    public static double Rating { get; set; }
    public static RestaurantReviewsLogic _logic = new RestaurantReviewsLogic();
    public static List<ReviewModel> Reviews = _logic.GetMyReviews();

    public static void Start()
    {
        ShowMyReviews();
    }
    
    public static void ShowMyReviews()
    {
        Reviews = _logic.GetMyReviews();
        
        List<string[]> list = new();

        foreach (ReviewModel review in Reviews)
        {
            string name = _logic.GetNameById(review.AccountId);
            list.Add(new string[] 
            { 
                $"{name} On: {review.CreatedAt}\n" + $"\nRating: {ShowAllReviews.StarCalc(review.Rating)} {review.Rating}/5\n" + $"\n{review.ReviewText}" + $"{Style.LightGrey}\n──────────────────────────────────────\n", 
                "Delete", 
                "Edit", 
                $"{Style.ErrorRood}Go Back\n" 
            });
        }

        list.Add(new string[] { $"{Style.ErrorRood}Go back" });
        
        string[][] menu = list.ToArray();
        (int, int) choice = ArrowNavigation.PrintJaggedMenu(menu, showPressEnter: false);

        if (choice.Item1 == menu.Length)
        {
            RestaurantReviews.ReviewStart();
            return;
        }

        switch (choice.Item2)
        {
            case 1:
                DeleteMyReview(choice.Item1);
                break;

            case 2:
                EditRating();
                EditText();
                _logic.EditReview(Reviews[choice.Item1 - 1].Id, Rating, ReviewText);
                ShowMyReviews();
                break;

            case 3:
                ShowMyReviews();
                break;
        }
    }
    
    public static void DeleteMyReview(int choice)
    {
        string[] yesNoMenu = new[] { $"Yes {Style.Wit}-{Style.Reset} ", "No" };
        
        int choice2 = ArrowNavigation.SidewaysArrowNavigation(yesNoMenu, () =>
        {
            Style.Normal("Are you sure you want to delete this review?");
        }, true);
        
        if (choice2 == 2)
        {
            ShowMyReviews();
            return;
        }
        
        _logic.DeleteReview(Reviews[choice - 1].Id);
        Reviews.RemoveAt(choice - 1);
        
        Console.Clear();
        Console.Write("Deleting review");
        Style.WaitingAnimation();
        
        ShowMyReviews();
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

            Console.Write("Editing review");
            Style.WaitingAnimation();

            break;
        }
    }
}