using Common.Interfaces;
using Controller;
using DBContext;
using ListadoClientes;
using Microsoft.EntityFrameworkCore;
using Models;

namespace Main
{
    internal static class Program
    {

        [STAThread]
        static void Main()
        {
            var connectionString = "server=localhost;port=3306;database=ClientesDB;user=root;password=123456;";
            var options = new DbContextOptionsBuilder<AppDbContext>()
                                    .UseMySql(connectionString, ServerVersion.AutoDetect(connectionString))
                                    .Options;
            var context = new AppDbContext(options);
            context.Database.EnsureCreated();

            IUserService userService = new UserService(context);
            IUserController userController = new UserController(userService);

            ApplicationConfiguration.Initialize();
            Application.Run(new Form1(userController));
        }
    }
}