using BusinessLogicLayer;
using BusinessLogicLayer.Services;
using DataAccessLayer.EntitiyRepositories;
using System.Windows;
using System.Windows.Controls;

namespace PresentationLayer.ScreenUserControls
{
    /// <summary>
    /// Interaction logic for LoginUserControl.xaml
    /// <Author>Gabriel Vesel</Author>
    /// </summary>

    public partial class LoginUserControl : UserControl
    {
        public LoginUserControl()
        {
            InitializeComponent();
        }


        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {

            bool dataIsValid = ValidateData();

            if (dataIsValid)
            {
                using (var userRepository = new UserRepository())
                {
                    var userService = new UserService(userRepository);

                    AuthenticatorResult authenticatorResult = Authenticator.AuthenticateUser(txtUsername.Text, txtPassword.Password, userService);
                    if (authenticatorResult == AuthenticatorResult.Success)
                    {
                        MainUserControl mainUserControl = new MainUserControl();
                        ChangeContent(mainUserControl);

                    }
                    else if(authenticatorResult == AuthenticatorResult.AccountLocked) {
                        ChangeMessage(Visibility.Visible, "Račun je zaključan.");
                    }
                    else if(authenticatorResult == AuthenticatorResult.WrongData)
                    {
                        ChangeMessage(Visibility.Visible, "Pogrešni podaci");
                    }
                }
            }
            else
            {
                ChangeMessage(Visibility.Visible, "Oba polja moraju biti popunjena.");
            }
        }

        private bool ValidateData()
        {
            return txtUsername.Text.Length > 0 && txtPassword.Password.Length > 0;
        }

        private void btnRegister_Click(object sender, RoutedEventArgs e)
        {
            RegistrationUserControl registrationUserControl = new RegistrationUserControl();
            ChangeContent(registrationUserControl);
        }

        private void ChangeContent(UserControl userControl)
        {
            MainWindow mainWindow = Window.GetWindow(this) as MainWindow;
            mainWindow.contentControl.Content = userControl;
        }

        private void ChangeMessage(Visibility visibility, string content)
        {
            lblMessage.Visibility = visibility;
            lblMessage.Content = content;
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {

        }
    }
}
