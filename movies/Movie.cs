namespace CinemaLibrary;

public class Movie
{
    private string _title = string.Empty;
    private double? _rating;

    public int Id { get; set; }

    public string Title
    {
        get => _title;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Название не может быть пустым.", nameof(Title));
            _title = value.Trim();
        }
    }

    public string? Director { get; set; }

    public int? Year { get; set; }

    public double? Rating
    {
        get => _rating;
        set
        {
            if (value.HasValue && (value.Value < 1.0 || value.Value > 10.0))
                throw new ArgumentOutOfRangeException(nameof(Rating), "Рейтинг должен быть от 1.0 до 10.0.");
            _rating = value;
        }
    }
}