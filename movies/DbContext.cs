using System;
using System.Collections.Generic;
using System.Linq;
using Dapper;
using Microsoft.Data.Sqlite;

namespace CinemaLibrary;

public class DbContext : IDisposable
{
    private readonly SqliteConnection _connection;

    public DbContext(string connectionString)
    {
        _connection = new SqliteConnection(connectionString);
        _connection.Open();
    }

    public void InitDatabase()
    {
        const string sql = """
            CREATE TABLE IF NOT EXISTS movies (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                title TEXT NOT NULL,
                director TEXT NULL,
                year INTEGER NULL,
                rating REAL NULL CHECK (rating IS NULL OR (rating >= 1.0 AND rating <= 10.0))
            );
            """;

        _connection.Execute(sql);
    }

    public List<Movie> GetAllMovies()
    {
        const string sql = """
            SELECT id, title, director, year, rating
            FROM movies
            ORDER BY
                CASE WHEN year IS NULL THEN 1 ELSE 0 END,
                year DESC,
                title ASC;
            """;

        return _connection.Query<Movie>(sql).ToList();
    }

    public bool Exists(string title, int? year)
    {
        const string sql = """
            SELECT COUNT(1)
            FROM movies
            WHERE LOWER(TRIM(title)) = LOWER(@Title)
              AND (
                    (year IS NULL AND @Year IS NULL)
                    OR year = @Year
                  );
            """;

        return _connection.ExecuteScalar<int>(sql, new { Title = title.Trim(), Year = year }) > 0;
    }

    public void AddMovie(string title, string? director, int? year, double? rating)
    {
        var movie = new Movie
        {
            Title = title,
            Director = director,
            Year = year,
            Rating = rating
        };

        const string sql = """
            INSERT INTO movies (title, director, year, rating)
            VALUES (@Title, @Director, @Year, @Rating);
            """;

        _connection.Execute(sql, new
        {
            movie.Title,
            movie.Director,
            movie.Year,
            movie.Rating
        });
    }

    public List<Movie> FindByDirector(string director)
    {
        const string sql = """
            SELECT id, title, director, year, rating
            FROM movies
            WHERE director IS NOT NULL
              AND LOWER(director) LIKE LOWER(@Pattern)
            ORDER BY
                CASE WHEN year IS NULL THEN 1 ELSE 0 END,
                year DESC,
                title ASC;
            """;

        return _connection.Query<Movie>(sql, new { Pattern = $"%{director.Trim()}%" }).ToList();
    }

    public List<Movie> FindByYear(int year)
    {
        const string sql = """
            SELECT id, title, director, year, rating
            FROM movies
            WHERE year = @Year
            ORDER BY title ASC;
            """;

        return _connection.Query<Movie>(sql, new { Year = year }).ToList();
    }

    public bool DeleteMovie(int id)
    {
        const string sql = "DELETE FROM movies WHERE id = @Id;";
        return _connection.Execute(sql, new { Id = id }) > 0;
    }

    public bool UpdateRating(int id, double rating)
    {
        var movie = new Movie { Title = "temp", Rating = rating };
        const string sql = "UPDATE movies SET rating = @Rating WHERE id = @Id;";
        return _connection.Execute(sql, new { Id = id, Rating = movie.Rating }) > 0;
    }

    public void Dispose()
    {
        _connection.Dispose();
    }
}