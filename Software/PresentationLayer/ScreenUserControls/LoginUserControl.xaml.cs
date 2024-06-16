using BusinessLogicLayer;
using BusinessLogicLayer.Authentication;
using BusinessLogicLayer.Services;
using DataAccessLayer.EntitiyRepositories;
using System;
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


        private void UserControl_Loaded(object sender, RoutedEventArgs e) 
        {
            HideTotpUIElements();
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
                        if (Authenticator.LoggedInUser.SecretKey == null) 
                        {
                            MainUserControl mainUserControl = new MainUserControl();
                            ChangeContent(mainUserControl);
                        }
                        else 
                        {
                            LoginWithTotp();
                        }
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

        private void LoginWithTotp() {

            ClearLoginTextBoxes();
            HideLoginUIElements();
            DisplayTotpUIElements();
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

        private void btnCancelTotp_Click(object sender, RoutedEventArgs e) {
            HideTotpUIElements();
            DisplayLoginUIElements();
            ChangeMessage(Visibility.Collapsed, "");
            txtTotp.Text = "";
        }

        private void btnLogin2fa_Click(object sender, RoutedEventArgs e) 
        {
            GoogleAuthenticator googleAuthenticator = new GoogleAuthenticator();

            var enteredTotp = txtTotp.Text;
            var secretKey = Authenticator.LoggedInUser.SecretKey;
            var isCorrectTotp = googleAuthenticator.VerifyTotp(secretKey, enteredTotp);

            if (isCorrectTotp) 
            {
                MainUserControl mainUserControl = new MainUserControl();
                ChangeContent(mainUserControl);
            }
            else 
            {
                ChangeMessage(Visibility.Visible, "Krivi TOTP!");
            }
        }

        private void hlForgotPassword_Click(object sender, RoutedEventArgs e)
        {
            ForgotPasswordUserControl forgotPasswordUserControl = new ForgotPasswordUserControl();
            ChangeContent(forgotPasswordUserControl);
        }

        private void DisplayLoginUIElements() {
            lblUsername.Visibility = Visibility.Visible;
            lblPassword.Visibility = Visibility.Visible;

            txtUsername.Visibility = Visibility.Visible;
            txtPassword.Visibility = Visibility.Visible;

            btnLogin.Visibility = Visibility.Visible;
            btnRegister.Visibility = Visibility.Visible;
        }

        private void HideLoginUIElements() {
            lblUsername.Visibility = Visibility.Collapsed;
            lblPassword.Visibility = Visibility.Collapsed;

            txtUsername.Visibility = Visibility.Collapsed;
            txtPassword.Visibility = Visibility.Collapsed;

            btnLogin.Visibility = Visibility.Collapsed;
            btnRegister.Visibility = Visibility.Collapsed;
        }

        private void DisplayTotpUIElements() {
            lblTotp.Visibility = Visibility.Visible;

            txtTotp.Visibility = Visibility.Visible;

            btnCancelTotp.Visibility = Visibility.Visible;
            btnLogin2fa.Visibility = Visibility.Visible;
        }

        private void HideTotpUIElements() {
            lblTotp.Visibility = Visibility.Collapsed;

            txtTotp.Visibility = Visibility.Collapsed;

            btnCancelTotp.Visibility = Visibility.Collapsed;
            btnLogin2fa.Visibility = Visibility.Collapsed;
        }


        private void ClearLoginTextBoxes() {
            txtUsername.Text = "";
            txtPassword.Password = "";
        }
    }
}
