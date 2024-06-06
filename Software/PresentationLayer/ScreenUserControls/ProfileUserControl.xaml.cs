using BusinessLogicLayer;
using BusinessLogicLayer.Encrypting;
using BusinessLogicLayer.Services;
using BusinessLogicLayer.Validation;
using DataAccessLayer.EntitiyRepositories;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;

namespace PresentationLayer.ScreenUserControls
{
    /// <summary>
    /// <Author>Nino Lončar</Author>
    /// </summary>
    public partial class ProfileUserControl : System.Windows.Controls.UserControl
    {

        private readonly Sha256PasswordEncrypter encrypter = new Sha256PasswordEncrypter();

        public ProfileUserControl()
        {
            InitializeComponent();
        }
		
		private void UserControl_Loaded(object sender, RoutedEventArgs e)
		{
			ShowUserInformation();
			LoadCurrentProjects();
			LoadFinishedProjects();
		}
		private void LoadCurrentProjects()
		{
            using (var projectRepository = new ProjectRepository()) 
			{
                ProjectService projectService = new ProjectService(projectRepository);
                dgCurrentProjects.ItemsSource = projectService.GetUnfinishedProjectsAsViewsByUserId(Authenticator.LoggedInUser.Id);
            }

            dgCurrentProjects.SetStandardDateFormat("StartDate");

            var headerNames = new Dictionary<string, string>
            {
                {"Name", "Naziv" },
                {"Description", "Opis" },
                {"StartDate", "Datum početka" },
                {"FinishDate", "Datum završetka" }
            };

            dgCurrentProjects.RenameHeaders(headerNames);
		}
		private void LoadFinishedProjects()
		{
            using (var projectRepository = new ProjectRepository()) 
			{
                ProjectService projectService = new ProjectService(projectRepository);
                dgFinishedProjects.ItemsSource = projectService.GetFinishedProjectsAsViewsByUserId(Authenticator.LoggedInUser.Id);
            }

            dgFinishedProjects.SetStandardDateFormat("StartDate");
            dgFinishedProjects.SetStandardDateFormat("FinishDate");

            var headerNames = new Dictionary<string, string>
            {
                {"Name", "Naziv" },
                {"Description", "Opis" },
                {"StartDate", "Datum početka" }

            };
            dgFinishedProjects.RenameHeaders(headerNames);
        }
        private void ShowUserInformation()
        {
            lblEmail.Content = Authenticator.LoggedInUser.Email;
            lblUsername.Content = Authenticator.LoggedInUser.Username;
            cbxOpenProfile.IsChecked = Authenticator.LoggedInUser.OpenProfile;
        }



        private void btnChangeUsername_Click(object sender, RoutedEventArgs e)
        {
            ShowChangeUsernameControls();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            HideChangeUsernameControls();

        }

        private void ShowChangeUsernameControls()
        {
            btnChangeUsername.Visibility = Visibility.Hidden;
            btnCancel.Visibility = Visibility.Visible;
            btnSaveUsername.Visibility = Visibility.Visible;

            txtUsername.Visibility = Visibility.Visible;
            lblUsername.Visibility = Visibility.Hidden;

            txtUsername.Text = Authenticator.LoggedInUser.Username;
        }
        private void HideChangeUsernameControls()
        {
            btnChangeUsername.Visibility = Visibility.Visible;
            btnCancel.Visibility = Visibility.Hidden;
            btnSaveUsername.Visibility = Visibility.Hidden;

            txtUsername.Visibility = Visibility.Hidden;
            lblUsername.Visibility = Visibility.Visible;

            lblSaveUsername.Content = "";
        }


        private void btnSaveUsername_Click(object sender, RoutedEventArgs e)
        {
            bool inputUsernameIsValid = ValidateUsername();

            if (inputUsernameIsValid)
            {
                UpdateUsername();
            }

        }

        private bool ValidateUsername()
        {
            string inputUsername = txtUsername.Text;

            if (inputUsername == "")
            {
                DisplayUsernameError("Popunite polje");
                return false;
            }

            bool containsSpecialCharacters = RegexValidator.ContainsSpecialCharacters(inputUsername);
            if (containsSpecialCharacters)
            {
                DisplayUsernameError("Korisničko ime ne može sadržavati posebne znakove");
                return false;
            }

            if (inputUsername == Authenticator.LoggedInUser.Username)
            {
                HideChangeUsernameControls();
                return false;
            }

            bool inputedUsernameAvailable;

			using (var userRepository = new UserRepository())
            {
                var userService = new UserService(userRepository);
                var userDataValidator = new UserDataValidator(userService);

				inputedUsernameAvailable = userDataValidator.CheckUsernameAvailability(inputUsername);
			}


            if (!inputedUsernameAvailable)
            {
                DisplayUsernameError("Korisničko ime je zauzeto");
                return false;
            }

            return true;
        }

        private void UpdateUsername()
        {
            Authenticator.LoggedInUser.Username = txtUsername.Text;

            using (var userRepository = new UserRepository())
            {
                var userService = new UserService(userRepository);
                bool updateSuccessful = userService.UpdateUser(Authenticator.LoggedInUser);

                if (updateSuccessful)
                {
                    lblUsername.Content = Authenticator.LoggedInUser.Username;
                    HideChangeUsernameControls();
                }
                else
                {
                    DisplayUsernameError("Promijene nisu spremljene");
                }
            }
        }

        private void DisplayUsernameError(string message)
        {
            lblSaveUsername.Foreground = Brushes.DarkRed;
            lblSaveUsername.Content = message;
        }


        private void btnSavePassword_Click(object sender, RoutedEventArgs e)
        {
            bool inputPasswordIsValid = ValidatePassword();

            if (inputPasswordIsValid)
            {
                string newPassword = encrypter.Encrypt(txtNewPassword.Password, Authenticator.LoggedInUser.RegistrationDate.ToString("yyyy-MM-dd HH:mm:ss"));
                Authenticator.LoggedInUser.Password = newPassword;


                using (var userRepository = new UserRepository())
                {
                    var userService = new UserService(userRepository);
                    bool updateSuccessful = userService.UpdateUser(Authenticator.LoggedInUser);
                    if (updateSuccessful)
                    {
                        DisplayPasswordSuccess("Promijene spremljene");
                        EmptyPasswordControls();
                    }
                    else
                    {
                        DisplayPasswordError("Promijene nisu spremljene");
                    }

                }

            }
        }
        private void EmptyPasswordControls()
        {
            txtNewPassword.Password = "";
            txtConfirmNewPassword.Password = "";
        }
        private void DisplayPasswordError(string message)
        {
            lblSavePassword.Foreground = Brushes.DarkRed;
            lblSavePassword.Content = message;
        }
        private void DisplayPasswordSuccess(string message)
        {
            lblSavePassword.Foreground = Brushes.DarkGreen;
            lblSavePassword.Content = message;
        }
        private bool ValidatePassword()
        {
            string newPassword = txtNewPassword.Password;
            string confirmNewPassword = txtConfirmNewPassword.Password;

            if (newPassword == "" || confirmNewPassword == "")
            {
                DisplayPasswordError("Popunite polja");
                return false;
            }

            if (newPassword.Length < 8)
            {
                DisplayPasswordError("Lozinka mora imati barem 8 znakova");
                return false;
            }

            if (newPassword != confirmNewPassword)
            {
                DisplayPasswordError("Unesene lozinke nisu jednake");
                return false;

            }
            bool isEqualToCurrentPassword;
            using (var userRepository = new UserRepository())
            {
                var userService = new UserService(userRepository);
                var userDataValidator = new UserDataValidator(userService);
                isEqualToCurrentPassword = userDataValidator.CheckIsPasswordEqualToCurrent(new Sha256PasswordEncrypter(), newPassword, Authenticator.LoggedInUser);
            }
				if (isEqualToCurrentPassword)
            {
                DisplayPasswordError("Nova lozinka ne može biti jednaka trenutnoj");
                return false;
            }
            return true;
        }

        private void cbxOpenProfile_Click(object sender, RoutedEventArgs e)
        {
            Authenticator.LoggedInUser.OpenProfile = !Authenticator.LoggedInUser.OpenProfile;

            using (var userRepository = new UserRepository())
            {
                var userService = new UserService(userRepository);
                userService.UpdateUser(Authenticator.LoggedInUser);
            }
        }
    }
}
