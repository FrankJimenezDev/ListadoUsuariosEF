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

            AppDbContext? context = new FactoryApp(options).CreateInstance("dbconection") as AppDbContext;
            IUserService? service = new FactoryApp(context).CreateInstance("userservice") as IUserService;
            IUserController? controller = new FactoryApp(service).CreateInstance("usercontroller") as IUserController;
            
            context.Database.EnsureCreated();

            IUserService userService = new UserService(context);
            IUserController userController = new UserController(userService);

            ApplicationConfiguration.Initialize();
            Application.Run(new Form1(userController));
        }
    }
}