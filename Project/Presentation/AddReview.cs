using Project.Logic;

namespace Project.Presentation;

public class AddReview
{
    private static string FullStar = "\u2605";
    private static string HalfStar = "\u2BE8";
    private static string EmptyStar = "\u2606";
    public static double Rating { get; set; }
    public static string ReviewText { get; set; }
    public static RestaurantReviewsLogic _logic = new RestaurantReviewsLogic();
    
    public static void CreateReview()
    {
        Console.Clear();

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

        while (true)
        {
            var choice = ArrowNavigation.SidewaysArrowNavigation(ReviewPage);

            PrintRating(choice);
            Console.Clear();
            WriteText();

            break;
        }

        _logic.CreateReview(Rating, ReviewText);
        RestaurantReviews.ReviewStart();
    }
    
    public static void PrintRating(int rating)
    {
        Rating = _logic.CalculateRating(rating);
        Style.Normal($"{Rating}/5");
    }
    
    public static void WriteText()
    {
        string[] cancel = [$"Submit {Style.Wit}-{Style.Reset}", "Cancel"];

        while (true)
        {
            Console.Write("Write your review: ");
            ReviewText = Console.ReadLine();
            int choice = ArrowNavigation.SidewaysArrowNavigation(cancel, null, true);

            switch (choice)
            {
                case 1:
                    if (!_logic.ValidateReviewText(ReviewText))
                        Style.Error("Invalid review text!");
                    
                    Console.Write("Review succesfully added review!");
                    Style.WaitingAnimation();
                    break;
                case 2:
                    ReviewText = "";
                    break;
            }

            break;
        }
    }
}