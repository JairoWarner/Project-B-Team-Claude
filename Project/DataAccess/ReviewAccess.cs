using Dapper;
using Microsoft.Data.Sqlite;
using Project.DataModels;

namespace Project.DataAccess;

public class ReviewAccess
{
    private SqliteConnection _connection = new SqliteConnection($"Data Source=DataSources/project.db");
    private string Table = "Reviews";

    public void AddReview(ReviewModel review)
    {
        string sql =
            $"INSERT INTO {Table} (accountID, rating, reviewText, createdAt) VALUES (@AccountId, @Rating, @ReviewText, @CreatedAt)";
        _connection.Execute(sql, review);
    }

    public List<int> GetAllRating()
    {
        string sql = $"SELECT Rating FROM {Table}";
        return _connection.Query<int>(sql).ToList();
    }

    public List<ReviewModel> GetAllReviews()
    {
        string sql = $"SELECT AccountID, Rating, ReviewText, CreatedAt FROM {Table}";
        return _connection.Query<ReviewModel>(sql).ToList();
    }

    public List<ReviewModel> GetMyReviews(long id)
    {
        string sql = $"SELECT Id, AccountID, Rating, ReviewText, CreatedAt FROM {Table} WHERE AccountID = @Id";
        return _connection.Query<ReviewModel>(sql, new { Id = id }).ToList();
    }

    public void EditReviewById(ReviewModel review)
    {
        string sql = $"UPDATE {Table} SET rating = @Rating, reviewText = @ReviewText WHERE Id = @Id";
        _connection.Execute(sql, new { Rating = review.Rating, ReviewText = review.ReviewText, Id = review.Id });
    }

    public void DeleteReview(int id)
    {
        string sql = $"DELETE FROM {Table} WHERE Id = @Id";
        _connection.Execute(sql, new { Id = id });
    }
}