using GymApp.Database;
using GymApp.Repository;
using GymApp.Services;
using GymApp.Screens;

class Program
{
    static void Main(string[] args)
    {
        var context = new AppDbContext();

        context.Database.EnsureCreated();

        var repo = new MiembroRepository(context);
        var service = new MiembroService(repo);
        var mainScreen = new MainScreen(service);

        mainScreen.Show();
    }
}