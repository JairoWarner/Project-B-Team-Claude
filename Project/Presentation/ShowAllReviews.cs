public class ShowAllReviews
{
    private static string FullStar = "\u2605";
    private static string HalfStar = "\u2BE8";
    private static string EmptyStar = "\u2606";
    public static RestaurantReviewsLogic _logic = new RestaurantReviewsLogic();
    
    public static void PrintAllReviews()
    {
        int currentPage = 0;
        int pageSize = 5;

        double rating = _logic.CalculateAverageRating();
        List<ReviewModel> reviews = _logic.GetAllReviews();

        int totalPages = Math.Max(1, (int)Math.Ceiling((double)reviews.Count / pageSize));

        while (true)
        {
            List<ReviewModel> page = reviews
                .Skip(currentPage * pageSize)
                .Take(pageSize)
                .ToList();
            
            List<string> menuList = new();

            if (currentPage < totalPages - 1)
                menuList.Add($"Next Page -->");

            if (currentPage > 0)
                menuList.Add($"Previous Page <--");

            menuList.Add($"{Style.ErrorRood}Go back");
            
            string[] menu = menuList.ToArray();

            int choice = ArrowNavigation.PrintMenu(menu, () =>
            {
                Console.WriteLine($"Restaurant rating:\n{StarCalc(rating)} {rating}/5\n");
                Style.Normal($"Page {currentPage + 1} of {totalPages}\n");
                Style.Normal($"{Style.LightGrey}──────────────────────────────────────\n");

                if (reviews.Count == 0)
                    Style.Error("No reviews found.");

                foreach (ReviewModel review in page)
                {
                    string name = _logic.GetNameById(review.AccountId);

                    Style.Normal($"{name} On: {review.CreatedAt}\n\n" + $"Rating: {StarCalc(review.Rating)} {review.Rating}/5\n\n" + $"{review.ReviewText}\n");
                    Style.Normal($"{Style.LightGrey}──────────────────────────────────────\n");
                }
            });
            
            string selectedOption = menu[choice - 1];
            
            if (selectedOption.Contains("Next Page"))
                currentPage++;

            if (selectedOption.Contains("Previous Page"))
                currentPage--;

            if (selectedOption.Contains("Go back"))
            {
                RestaurantReviews.ReviewStart();
                return;
            }
        }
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