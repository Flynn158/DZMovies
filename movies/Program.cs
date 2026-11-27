using System;
using System.Collections.Generic;
using System.Globalization;
using Dapper;
using Kinoteka;
using Microsoft.Data.Sqlite;

namespace CinemaLibrary;

class Program
{
    static void Main()
    {
        DefaultTypeMap.MatchNamesWithUnderscores = true;

        using var db = new DbContext("Data Source=cinema.db");
        db.InitDatabase();

        while (true)
        {
            Console.WriteLine("\nКинотека");
            Console.WriteLine("1 Показать все фильмы");
            Console.WriteLine("2 Добавить фильм");
            Console.WriteLine("3 Найти по режиссёру");
            Console.WriteLine("4 Найти по году выпуска");
            Console.WriteLine("5 Удалить фильм по id");
            Console.WriteLine("6 Обновить рейтинг фильма");
            Console.WriteLine("0 Выход");
            Console.Write("Выбор: ");

            switch (Console.ReadLine()?.Trim())
            {
                case "1": ShowAll(db); break;
                case "2": AddMovie(db); break;
                case "3": FindByDirector(db); break;
                case "4": FindByYear(db); break;
                case "5": DeleteMovie(db); break;
                case "6": UpdateRating(db); break;
                case "0": return;
                default: Console.WriteLine("Нет такого пункта."); break;
            }
        }
    }

    static void ShowAll(DbContext db)
    {
        var movies = db.GetAllMovies();
        if (movies.Count == 0)
        {
            Console.WriteLine("Коллекция пуста.");
            return;
        }
        PrintMovies(movies);
    }

    static void AddMovie(DbContext db)
    {
        Console.Write("Название (обязательно): ");
        string title = Console.ReadLine()?.Trim() ?? "";
        if (string.IsNullOrWhiteSpace(title))
        {
            Console.WriteLine("Название не может быть пустым.");
            return;
        }

        Console.Write("Режиссёр (Enter — пропустить): ");
        string? director = Console.ReadLine()?.Trim();
        if (string.IsNullOrWhiteSpace(director)) director = null;

        int? year = null;
        Console.Write("Год выпуска (Enter — пропустить): ");
        string? yearInput = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(yearInput))
        {
            if (int.TryParse(yearInput.Trim(), out int y)) year = y;
            else Console.WriteLine("Некорректный год — сохранено как null.");
        }

        double? rating = null;
        Console.Write("Рейтинг 1.0–10.0 (Enter — пропустить): ");
        string? ratingInput = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(ratingInput))
        {
            string normalized = ratingInput.Trim().Replace(',', '.');
            if (double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out double r)
                && r >= 1.0 && r <= 10.0)
                rating = r;
            else
                Console.WriteLine("Некорректный рейтинг — сохранено как null.");
        }

        if (db.Exists(title, year))
        {
            Console.WriteLine("Фильм с таким названием и годом уже есть в коллекции.");
            return;
        }

        db.AddMovie(title, director, year, rating);
        Console.WriteLine("Фильм добавлен.");
    }

    static void FindByDirector(DbContext db)
    {
        Console.Write("Режиссёр: ");
        string d = Console.ReadLine() ?? "";
        var list = db.FindByDirector(d);
        if (list.Count == 0) Console.WriteLine("Ничего не найдено.");
        else PrintMovies(list);
    }

    static void FindByYear(DbContext db)
    {
        Console.Write("Год: ");
        if (!int.TryParse(Console.ReadLine()?.Trim(), out int year))
        {
            Console.WriteLine("Некорректный год.");
            return;
        }
        var list = db.FindByYear(year);
        if (list.Count == 0) Console.WriteLine("Ничего не найдено.");
        else PrintMovies(list);
    }

    static void DeleteMovie(DbContext db)
    {
        Console.Write("id для удаления: ");
        if (!int.TryParse(Console.ReadLine()?.Trim(), out int id))
        {
            Console.WriteLine("Некорректный id.");
            return;
        }
        Console.WriteLine(db.DeleteMovie(id) ? "Удалено." : "Фильм с таким id не найден.");
    }

    static void UpdateRating(DbContext db)
    {
        Console.Write("id фильма: ");
        if (!int.TryParse(Console.ReadLine()?.Trim(), out int id))
        {
            Console.WriteLine("Некорректный id.");
            return;
        }

        Console.Write("Новый рейтинг (1.0–10.0): ");
        string normalized = (Console.ReadLine() ?? "").Trim().Replace(',', '.');
        if (!double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out double r)
            || r < 1.0 || r > 10.0)
        {
            Console.WriteLine("Некорректный рейтинг.");
            return;
        }

        Console.WriteLine(db.UpdateRating(id, r) ? "Рейтинг обновлён." : "Фильм с таким id не найден.");
    }

    static void PrintMovies(IEnumerable<Movie> movies)
    {
        Console.WriteLine($"{"Id",-4} {"Название",-30} {"Режиссёр",-20} {"Год",-6} {"Рейтинг",-8}");
        foreach (var m in movies)
        {
            Console.WriteLine($"{m.Id,-4} {m.Title,-30} {m.Director ?? "-",-20} " +
                              $"{(m.Year?.ToString() ?? "-"),-6} {(m.Rating?.ToString("0.0") ?? "-"),-8}");
        }
    }
}