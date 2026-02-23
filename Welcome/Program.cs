using Welcome.Model;
using Welcome.others;
using Welcome.View;
using Welcome.ViewModel;
namespace Welcome
{
    internal class Program
    {
        static void Main(string[] args)
        {
            User user = new ()
            {
                Name = "Kiril Kirilov",
                Password = "123",
                Role = UserRolesEnum.INSPECTOR
            };
            UserViewModel viewModel = new UserViewModel(user);
            UserView userView = new UserView(viewModel);
            userView.Display();
        }
    }
}
