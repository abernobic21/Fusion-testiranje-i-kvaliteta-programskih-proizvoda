using BusinessLogicLayer.Authentication;
using BusinessLogicLayer.Email_classes;
using BusinessLogicLayer.Encrypting;
using BusinessLogicLayer.Exceptions;
using BusinessLogicLayer.Services;
using BusinessLogicLayer.Validation;
using DataAccessLayer.EntitiyRepositories;
using EmailTest;
using EntitiesLayer;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;

namespace PresentationLayer.ScreenUserControls
{
    /// <summary>
    /// Interaction logic for ForgotPasswordUserControl.xaml
    /// </summary>
    public partial class ForgotPasswordUserControl : UserControl
    {
        private PasswordResetController _passwordResetController;
        private EmailSender _emailSender;
        private string _generatedResetCode;
        private User currentUser;
        private readonly Sha256PasswordEncrypter encrypter = new Sha256PasswordEncrypter();

        public ForgotPasswordUserControl()
        {
            InitializeComponent();
            _generatedResetCode = ConfirmationCodeGenerator.GenerateCode();
            ResetPasswordEmailContentGenerator resetPasswordEmailContentGenerator = new ResetPasswordEmailContentGenerator(_generatedResetCode);
            _emailSender = new EmailSender(resetPasswordEmailContentGenerator);
        }

        private void ChangeContent(UserControl userControl)
        {
            MainWindow mainWindow = Window.GetWindow(this) as MainWindow;
            mainWindow.contentControl.Content = userControl;
        }

        private void btnChangePassword_Click(object sender, RoutedEventArgs e)
        {
            bool resetCodeIsValid = ValidateResetCode();
            if (resetCodeIsValid)
            {
                bool inputPasswordIsValid = ValidatePassword();
                if (inputPasswordIsValid)
                {
                    using (var userRepository = new UserRepository())
                    {
                        var userService = new UserService(userRepository);
                        string newPassword = encrypter.Encrypt(txtPassword.Password, currentUser.RegistrationDate.ToString("yyyy-MM-dd HH:mm:ss"));
                        currentUser.Password = newPassword;

                        bool updateSuccessful = userService.UpdateUser(currentUser);
                        if (updateSuccessful)
                        {
                            MessageBox.Show("Uspješna promjena!", "Obavijest", MessageBoxButton.OK, MessageBoxImage.Information);
                            ChangeContent(new LoginUserControl());
                        }
                        else
                        {
                            ChangeMessage(Visibility.Visible, "Greške kod promjene lozinke!");
                        }
                    }
                }
            }
        }

        private bool ValidateResetCode()
        {
            if (txtCode.Text == "")
            {
                ChangeMessage(Visibility.Visible, "Unesite dobiveni kod.");
                return false;
            }

            if (txtCode.Text != _generatedResetCode)
            {
                ChangeMessage(Visibility.Visible, "Uneseni kod nije ispravan.");
                return false;
            }
            return true;
        }

        private bool ValidatePassword()
        {
            string newPassword = txtPassword.Password;
            string confirmNewPassword = txtPasswordConfirm.Password;

            if (newPassword == "" || confirmNewPassword == "")
            {
                ChangeMessage(Visibility.Visible, "Popunite polja lozinke");
                return false;
            }

            if (newPassword.Length < 8)
            {
                ChangeMessage(Visibility.Visible, "Lozinka mora imati barem 8 znakova");
                return false;
            }

            if (newPassword != confirmNewPassword)
            {
                ChangeMessage(Visibility.Visible, "Unesene lozinke nisu jednake");
                return false;

            }
            bool isEqualToCurrentPassword;
            using (var userRepository = new UserRepository())
            {
                var userService = new UserService(userRepository);
                var userDataValidator = new UserDataValidator(userService);
                isEqualToCurrentPassword = userDataValidator.CheckIsPasswordEqualToCurrent(new Sha256PasswordEncrypter(), newPassword, currentUser);
            }
            if (isEqualToCurrentPassword)
            {
                ChangeMessage(Visibility.Visible, "Nova lozinka ne može biti jednaka trenutnoj");
                return false;
            }
            return true;
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            LoginUserControl loginUserControl = new LoginUserControl();
            ChangeContent(loginUserControl);
        }

        private void btnSendCodeToEmail_Click(object sender, RoutedEventArgs e)
        {
            if (txtEmail.Text != "")
            {
                if (ValidateEmailAddress(txtEmail.Text))
                {
                    try
                    {
                        using (var repository = new UserRepository())
                        {
                            var userService = new UserService(repository);
                            var passwordResetController = new PasswordResetController(userService, _emailSender);

                            currentUser = userService.GetUserByEmail(txtEmail.Text);
                            passwordResetController.SendResetCodeByEmail(txtEmail.Text);
                            SetPasswordChangeDisplay();
                        }
                    }
                    catch (EmailException ex)
                    {
                        ChangeMessage(Visibility.Visible, ex.Info);
                    }
                }
            }
            else
            {
                ChangeMessage(Visibility.Visible, "Unesite email adresu!");
            }
        }

        private void ChangeMessage(Visibility visibility, string content)
        {
            lblMessage.Visibility = visibility;
            lblMessage.Content = content;
        }

        private void SetPasswordChangeDisplay()
        {
            gridEnterEmail.Visibility = Visibility.Collapsed;
            gridResetPassword.Visibility = Visibility.Visible;
            tbInfo.Visibility = Visibility.Collapsed;
            lblMessage.Visibility = Visibility.Collapsed;
        }

        private bool ValidateEmailAddress(string email)
        {
            Regex regexMail = new Regex(@"^[\w-.]+@([\w-]+\.)+[\w-]+$");
            if (!regexMail.IsMatch(txtEmail.Text))
            {
                ChangeMessage(Visibility.Visible, "Mail mora biti u formatu naziv@server.domena");
                return false;
            }
            return true;
        }
    }
}
