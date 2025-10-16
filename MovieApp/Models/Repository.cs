using SQLite;
namespace MovieApp.Models;

public class Repository
{

    private readonly SQLiteConnection _database;

    public Repository()
    {
        var dbPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "movie.db");

        _database = new SQLiteConnection(dbPath);
        // /Users/student/Library/Developer/CoreSimulator/Devices/80D505DF-5E72-4A2E-87A3-CF9FE630E349/data/Containers/Data/Application/3AE398A5-D5CB-4D51-A1F3-90490FFB306A/Documents/
        _database.CreateTable<Movie>();

    }

    public List<Movie> GetMovies()
    {
        return _database.Query<Movie>("Select * from Movie where Rating = '7'");
        //return _database.Table<Movie>().ToList();
    }

    public void SaveMovie(Movie movie)
    {
        _database.Insert(movie);
    }
    
}