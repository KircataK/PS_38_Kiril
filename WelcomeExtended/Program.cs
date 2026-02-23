using Welcome.others;
using Welcome.Model;
using Welcome.View;
using Welcome.ViewModel;
using WelcomeExtended.Others;
using WelcomeExtended.Data;
using WelcomeExtended.Helpers;
namespace WelcomeExtended
{
    internal class Program
    {
        static void Main(string[] args)
        {
            UserData user = new UserData();
            User studentUser = new()
            {
                Name = "Ivan Andonov",
                Password = "password",
                Role = UserRolesEnum.STUDENT
            };
            User studentUser1 = new()
            {
                Name = "Student2",
                Password = "123",
                Role = UserRolesEnum.STUDENT
            };
            User professorUser = new()
            {
                Name = "Teacher",
                Password = "1234",
                Role = UserRolesEnum.PROFESSOR
            };
            User adminUser = new()
            {
                Name = "Admin",
                Password = "12345",
                Role = UserRolesEnum.ADMIN
            };
            user.AddUser(studentUser);
            user.AddUser(studentUser1);
            user.AddUser(professorUser);
            user.AddUser(adminUser);

            Console.Write("Insert your name: ");
            string name = Console.ReadLine();
            Console.Write("Insert your password: ");
            string password = Console.ReadLine();

            if (user.ValidateCredentials(name, password) == true)
                Console.WriteLine(user.GetUser(name, password).ToUserString());

            else new UserView(new UserViewModel(user.GetUser(name, password))).DisplayError();
            //LAB-2
            /*try
            {
                
                var user = new User
                {
                    Name = "John Smith",
                    Password = "password123",
                    Role = UserRolesEnum.STUDENT
                };

                var viewModel = new UserViewModel(user);
                var view = new UserView(viewModel);

                view.Display();

                
                view.DisplayError();
            }
            catch (Exception e)
            {
                var log = new ActionOnError(Delegates.Log);
                log(e.Message);
            }
            finally
            {
                Console.WriteLine("Executed in any case!");
            }*/

        }
    }
}
