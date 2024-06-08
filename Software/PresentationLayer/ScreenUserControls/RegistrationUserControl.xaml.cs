using BusinessLogicLayer;
using BusinessLogicLayer.Authentication;
using BusinessLogicLayer.Encrypting;
using BusinessLogicLayer.Exceptions;
using BusinessLogicLayer.Services;
using BusinessLogicLayer.Validation;
using DataAccessLayer.EntitiyRepositories;
using EntitiesLayer;
using System;
using System.Diagnostics;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace PresentationLayer.ScreenUserControls {
    /// <summary>
    /// Interaction logic for RegistrationUserControl.xaml
    /// <Author> Gabriel Vesel </Author>
    /// </summary>
    public partial class RegistrationUserControl : UserControl
    {
        private RegistrationController registrationUserController;
        private User user;
        public RegistrationUserControl()
        {
            InitializeComponent();
        }

        private void btnRegister_Click(object sender, RoutedEventArgs e) {
            bool isDataValid = ValidateData();

            if (isDataValid) {
                spPrivacyPolicy.Visibility = Visibility.Collapsed;
                user = new User() {
                    Username = txtUsername.Text,
                    Email = txtEmail.Text,
                    Password = txtPassword.Password
                };
                try {
                    bool registrationBegin;
                    using (var userRepository = new UserRepository()) {
                        var userService = new UserService(userRepository);
                        var userDataValidator = new UserDataValidator(userService);
                        var passwordEncrypter = new Sha256PasswordEncrypter();

                        registrationUserController = new RegistrationController(passwordEncrypter, userDataValidator, userService);
                        registrationBegin = registrationUserController.BeginRegistration(user);
                    }

                    if (registrationBegin) {
                        ChangeUIDisplay();
                    } else {
                        ShowWarning("Korisničko ime ili email već postoje");
                    }
                } catch (EmailException ex) {
                    MessageBox.Show(ex.Info, "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
                }

            }
        }

        private bool ValidateData()
        {

            if (txtUsername.Text == "" || txtEmail.Text == "" || txtPassword.Password == "" || txtPassword2.Password == "")
            {
                ShowWarning("Ispunite sva polja");
                return false;
            }

            if(txtPassword.Password.Length < 8) {
                ShowWarning("Lozinka mora imati barem 8 znakova");
                return false;
            }

            if (txtPassword.Password != txtPassword2.Password)
            {
                ShowWarning("Lozinke moraju biti iste");
                return false;
            }

            Regex regexUsername = new Regex(@"^[a-zA-Z0-9]+$");
            if(!regexUsername.IsMatch(txtUsername.Text))
            {
                ShowWarning("Korisničko ime može sadržavati samo slova i brojeve");
                return false;
            }
            
            Regex regexMail = new Regex(@"^[\w-.]+@([\w-]+\.)+[\w-]+$");
            if (!regexMail.IsMatch(txtEmail.Text))
            {
                ShowWarning("Mail mora biti u formatu naziv@server.domena");
                return false;
            }

            return true;
        }

        private void ShowWarning(string message) {
            lblWarning.Content = message;
            lblWarning.Visibility = Visibility.Visible;
        }

        private void ChangeUIDisplay()
        {
            HideRegistrationForm();

            ShowConfirmationCodeForm();
            
        }

        private void HideRegistrationForm() {
            lblUsername.Visibility = Visibility.Hidden;
            lblEmail.Visibility = Visibility.Hidden;
            lblPassword.Visibility = Visibility.Hidden;
            lblPassword2.Visibility = Visibility.Hidden;
            txtUsername.Visibility = Visibility.Hidden;
            txtEmail.Visibility = Visibility.Hidden;
            txtPassword.Visibility = Visibility.Hidden;
            txtPassword2.Visibility = Visibility.Hidden;
            btnRegister.Visibility = Visibility.Hidden;
            lblWarning.Visibility = Visibility.Hidden;
            btnCancel.Visibility = Visibility.Hidden;
        }

        private void ShowConfirmationCodeForm() {
            lblHeading.Content = "Poslali smo verifikacijski kod na Vašu e-mail adresu!";
            lblCode.Visibility = Visibility.Visible;
            txtConfirmationCode.Visibility = Visibility.Visible;
            btnSubmitConfirmationCode.Visibility = Visibility.Visible;
            btnCancelCode.Visibility = Visibility.Visible;
        }

        private void btnSubmitConfirmationCode_Click(object sender, RoutedEventArgs e)
        {
            bool registrationFinished;
            using (var userRepository = new UserRepository()) {
                var userService = new UserService(userRepository);
                var userDataValidator = new UserDataValidator(userService);
                var passwordEncrypter = new Sha256PasswordEncrypter();

                registrationUserController = new RegistrationController(passwordEncrypter, userDataValidator, userService);
                registrationFinished = registrationUserController.FinishRegistration(txtConfirmationCode.Text, user);
            }
            if (registrationFinished)
            {
                LoginUserControl loginUserControl = new LoginUserControl();
                MainWindow mainWindow = Window.GetWindow(this) as MainWindow;
                mainWindow.contentControl.Content = loginUserControl;

            }
            else
            {
                ShowWarning("Kod nije ispravan");
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            LoginUserControl loginUserControl = new LoginUserControl();
            MainWindow mainWindow = Window.GetWindow(this) as MainWindow;
            mainWindow.contentControl.Content = loginUserControl;
        }

        private void lblPolicy_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            string directory = AppDomain.CurrentDomain.BaseDirectory;
            string path = System.IO.Path.Combine(directory, "PDFs", "Politika_privatnosti.pdf");
            try
            {
                Process.Start(path);
            }
            catch
            {
                MessageBox.Show("Neuspješno otvaranje datoteke");
            }
        }

        private void lblPolicy_MouseEnter(object sender, MouseEventArgs e)
        {
            this.Cursor = Cursors.Hand;
        }

        private void lblPolicy_MouseLeave(object sender, MouseEventArgs e)
        {
            this.Cursor = Cursors.Arrow;
        }
    }
}
