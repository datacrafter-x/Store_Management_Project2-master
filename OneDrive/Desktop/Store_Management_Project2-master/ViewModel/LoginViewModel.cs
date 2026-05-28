using System.Windows.Input;

namespace Store_Management_Project2.ViewModel
{
    public class LoginViewModel : BaseViewModel
    {
        

        public ICommand LoginCommand { get; set; }

        public LoginViewModel(ICommand loginSuccessCommand)
        {
            LoginCommand = loginSuccessCommand;
        }
    }
}