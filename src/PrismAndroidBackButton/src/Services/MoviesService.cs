using PrismAndroidBackButtonRepro.Abstractions;
using PrismAndroidBackButtonRepro.Models;

namespace PrismAndroidBackButtonRepro.Services;

public class MoviesService : IMoviesService
{
    public IEnumerable<MovieDisplayItem> GetMovies() =>
    [
        Create("Oppenheimer", new DateTime(2023, 7, 21), "Christopher Nolan", "Biographical Drama", 4.6, "MV5BN2JkMDc5MGQtZjg3YS00NmFiLWIyZmQtZTJmNTM5MjVmYTQ4XkEyXkFqcGc@"),
        Create("Dune: Part Two", new DateTime(2024, 3, 1), "Denis Villeneuve", "Sci-Fi", 4.5, "MV5BNTc0YmQxMjEtODI5MC00NjFiLTlkMWUtOGQ5NjFmYWUyZGJhXkEyXkFqcGc@"),
        Create("Everything Everywhere All at Once", new DateTime(2022, 3, 25), "Daniel Kwan, Daniel Scheinert", "Sci-Fi Comedy", 4.4, "MV5BOWNmMzAzZmQtNDQ1NC00Nzk5LTkyMmUtNGI2N2NkOWM4MzEyXkEyXkFqcGc@"),
        Create("Parasite", new DateTime(2019, 10, 11), "Bong Joon Ho", "Thriller", 4.7, "MV5BYjk1Y2U4MjQtY2ZiNS00OWQyLWI3MmYtZWUwNmRjYWRiNWNhXkEyXkFqcGc@"),
        Create("Top Gun: Maverick", new DateTime(2022, 5, 27), "Joseph Kosinski", "Action", 4.3, "MV5BMDBkZDNjMWEtOTdmMi00NmExLTg5MmMtNTFlYTJlNWY5YTdmXkEyXkFqcGc@"),
        Create("Spider-Man: Across the Spider-Verse", new DateTime(2023, 6, 2), "Joaquim Dos Santos, Kemp Powers, Justin K. Thompson", "Animation", 4.5, "MV5BNThiZjA3MjItZGY5Ni00ZmJhLWEwN2EtOTBlYTA4Y2E0M2ZmXkEyXkFqcGc@"),
        Create("The Batman", new DateTime(2022, 3, 4), "Matt Reeves", "Crime", 4.0, "MV5BMmU5NGJlMzAtMGNmOC00YjJjLTgyMzUtNjAyYmE4Njg5YWMyXkEyXkFqcGc@"),
        Create("Barbie", new DateTime(2023, 7, 21), "Greta Gerwig", "Comedy", 3.8, "MV5BYjI3NDU0ZGYtYjA2YS00Y2RlLTgwZDAtYTE2YTM5ZjE1M2JlXkEyXkFqcGc@"),
        Create("Joker", new DateTime(2019, 10, 4), "Todd Phillips", "Psychological Thriller", 3.9, "MV5BNzY3OWQ5NDktNWQ2OC00ZjdlLThkMmItMDhhNDk3NTFiZGU4XkEyXkFqcGc@"),
        Create("Poor Things", new DateTime(2023, 12, 8), "Yorgos Lanthimos", "Sci-Fi Comedy", 4.1, "MV5BYWU2MjRjZTYtMjVkMS00MTBjLWFiMTAtYmZlYTk1YjkyMWFkXkEyXkFqcGc@"),
        Create("Anora", new DateTime(2024, 10, 18), "Sean Baker", "Comedy Drama", 4.2, "MV5BYThiN2M0NTItODRmNC00NDhlLWFiYTgtMWM2YTEyYzI3ZTY1XkEyXkFqcGc@"),
        Create("Sinners", new DateTime(2025, 4, 18), "Ryan Coogler", "Horror", 4.3, "MV5BNjIwZWY4ZDEtMmIxZS00NDA4LTg4ZGMtMzUwZTYyNzgxMzk5XkEyXkFqcGc@"),
        Create("Get Out", new DateTime(2017, 2, 24), "Jordan Peele", "Horror", 4.4, "MV5BMjUxMDQwNjcyNl5BMl5BanBnXkFtZTgwNzcwMzc0MTI@"),
    ];

    private static MovieDisplayItem Create(string title, DateTime releaseDate, string director, string genre, double rating, string imdbImageId) =>
        new()
        {
            Title = title,
            ReleaseDate = releaseDate,
            Director = director,
            Genre = genre,
            Rating = rating,
            ThumbnailUrl = $"https://m.media-amazon.com/images/M/{imdbImageId}._V1_UX240_.jpg",
        };
}
