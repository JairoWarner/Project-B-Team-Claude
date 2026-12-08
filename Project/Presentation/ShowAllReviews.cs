using Project.DataModels;
using Project.Logic;

namespace Project.Presentation;

public class ShowAllReviews
{
    private static string FullStar = "\u2605";
    private static string HalfStar = "\u2BE8";
    private static string EmptyStar = "\u2606";
    public static RestaurantReviewsLogic _logic = new RestaurantReviewsLogic();
    
    public static void PrintAllReviews()
    {
        Console.Clear();
        double rating = _logic.CalculateAverageRating();
        
        Console.WriteLine($"Restaurant rating:\n{StarCalc(rating)} {rating}/5\n");
        Style.Normal($"{Style.LightGrey}──────────────────────────────────────\n");
        
        List<ReviewModel> reviews = _logic.GetAllReviews();

        foreach (ReviewModel review in reviews)
        {
            string name = _logic.GetNameById(review.AccountId);
            Style.Normal($"{name} On: {review.CreatedAt}\n\nRating: {StarCalc(review.Rating)} {review.Rating}/5\n\n{review.ReviewText}\n");
            Style.Normal($"{Style.LightGrey}──────────────────────────────────────\n");
        }
        
        Style.Normal($"Press {Style.Groen}Enter{Style.Reset} when done");
        Console.ReadLine();

        RestaurantReviews.ReviewStart();
    }
    
    public static string StarCalc(double rating)
    {
        string star = "";

        for (int i = 0; i < Math.Floor(rating); i++)
        {
            star += FullStar;
        }

        if (rating % 1 != 0)
        {
            star += HalfStar;
        }

        for (int i = star.Length; i < 5; i++)
        {
            star += EmptyStar;
        }

        return star;
    }
}