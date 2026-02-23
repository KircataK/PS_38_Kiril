using DataLayer.DataBase;
using DataLayer.Model;
using Welcome.others;

namespace DataLayer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using (var context = new DatabaseContext())
            {
                context.Database.EnsureCreated();
                if(!context.Users.Any())
                {
                    context.Add<DatabaseUser>(new DatabaseUser()
                    {
                        Name = "user",
                        Password = "password",
                        Expires = DateTime.Now,
                        Role = UserRolesEnum.STUDENT
                    });

                    context.SaveChanges();
                }
                    

                var users = context.Users.ToList();
                //Console.ReadKey();

                Console.Write("Write your name: ");
                var name = Console.ReadLine();

                Console.Write("\nWrite your password: ");
                var password = Console.ReadLine();

                var user = (from us in users
                           where us.Name == name && us.Password == password
                           select us).FirstOrDefault();

                if (user == null)
                    Console.WriteLine("Невалидни данни");

                else Console.WriteLine("Валиден потребител");
            }
            


        }
    }
}
