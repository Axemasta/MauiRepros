using PrismAndroidBackButtonRepro.Models;

namespace PrismAndroidBackButtonRepro.Abstractions;

public interface IMoviesService
{
    IEnumerable<MovieDisplayItem> GetMovies();  
}