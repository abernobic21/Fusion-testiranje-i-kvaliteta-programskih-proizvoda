using BusinessLogicLayer;
using BusinessLogicLayer.Encrypting;
using BusinessLogicLayer.Services;
using EntitiesLayer;
using EntitiesLayer.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace PresentationLayer.ScreenUserControls {
    /// <summary>
    /// <Author>Nino Lončar</Author>
    /// </summary>
    public partial class ProfileUserControl : System.Windows.Controls.UserControl {
        public ProfileUserControl()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            var projectService = new ProjectService();

            dgCurrentProjects.ItemsSource = projectService.GetUnfinishedProjectsAsViewsByUserId(Authenticator.LoggedInUser.Id);
            dgFinishedProjects.ItemsSource = projectService.GetFinishedProjectsAsViewsByUserId(Authenticator.LoggedInUser.Id);
            ChangeDataGridHeaderNames();

            lblEmail.Content = Authenticator.LoggedInUser.Email;
            lblUsername.Content = Authenticator.LoggedInUser.Username;
            cbxOpenProfile.IsChecked = Authenticator.LoggedInUser.OpenProfile;
        }

        private void ChangeDataGridHeaderNames()
        {

            var startDateColumnCurrentProjectsColumn = dgCurrentProjects.Columns.SingleOrDefault(c => c.Header.ToString() == "StartDate") as DataGridTextColumn;
            var binding = startDateColumnCurrentProjectsColumn.Binding as System.Windows.Data.Binding;
            binding.StringFormat = "dd.MM.yyyy";

            var startDateFinishedProjectsColumn = dgFinishedProjects.Columns.SingleOrDefault(c => c.Header.ToString() == "StartDate") as DataGridTextColumn;
            binding = startDateFinishedProjectsColumn.Binding as System.Windows.Data.Binding;
            binding.StringFormat = "dd.MM.yyyy";

            var finishDateColumn = dgFinishedProjects.Columns.SingleOrDefault(c => c.Header.ToString() == "FinishDate") as DataGridTextColumn;
            binding = finishDateColumn.Binding as System.Windows.Data.Binding;
            binding.StringFormat = "dd.MM.yyyy";

            dgFinishedProjects.Columns.FirstOrDefault(c => c.Header.ToString() == "Name").Header = "Naziv";
            dgFinishedProjects.Columns.FirstOrDefault(c => c.Header.ToString() == "Description").Header = "Opis";
            dgFinishedProjects.Columns.FirstOrDefault(c => c.Header.ToString() == "StartDate").Header = "Datum početka";
            dgFinishedProjects.Columns.FirstOrDefault(c => c.Header.ToString() == "FinishDate").Header = "Datum završetka";

            dgCurrentProjects.Columns.FirstOrDefault(c => c.Header.ToString() == "Name").Header = "Naziv";
            dgCurrentProjects.Columns.FirstOrDefault(c => c.Header.ToString() == "Description").Header = "Opis";
            dgCurrentProjects.Columns.FirstOrDefault(c => c.Header.ToString() == "StartDate").Header = "Datum početka";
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
                Authenticator.LoggedInUser.Username = txtUsername.Text;
                UserService userService = new UserService();

                bool updateSuccessful = userService.UpdateUser(Authenticator.LoggedInUser);
                
                if (updateSuccessful)
                {
                    lblUsername.Content = Authenticator.LoggedInUser.Username;
                    HideChangeUsernameControls();
                }
                else
                {
                    lblSaveUsername.Foreground = Brushes.DarkRed;
                    lblSaveUsername.Content = "Promijene nisu spremljene";
                }

            }

        }

        private bool ValidateUsername()
        {
            string inputUsername = txtUsername.Text;

            if(inputUsername == "")
            {
                lblSaveUsername.Foreground = Brushes.DarkRed;
                lblSaveUsername.Content = "Popunite polje";
                return false;
            }
            else if(inputUsername == Authenticator.LoggedInUser.Username)
            {
                HideChangeUsernameControls();
                return false;
            }
            else
            {
                UserDataValidator userDataValidator = new UserDataValidator();
                bool inputedUsernameAvailable = userDataValidator.CheckUsernameAvailability(inputUsername);
                if (inputedUsernameAvailable)
                {
                    return true;
                }
                else
                {
                    lblSaveUsername.Foreground = Brushes.DarkRed;
                    lblSaveUsername.Content = "Korisničko ime je zauzeto";
                    return false;
                }
            }


        }

        private void btnSavePassword_Click(object sender, RoutedEventArgs e)
        {
            bool inputPasswordIsValid =ValidatePassword();

            if (inputPasswordIsValid)
            {
                Sha256PasswordEncrypter sha256PasswordEncrypter = new Sha256PasswordEncrypter();

                string newPassword = sha256PasswordEncrypter.Encrypt(txtNewPassword.Password, Authenticator.LoggedInUser.RegistrationDate.ToString("yyyy-MM-dd HH:mm:ss"));
                Authenticator.LoggedInUser.Password = newPassword;

                UserService userService = new UserService();
                bool updateSuccessful = userService.UpdateUser(Authenticator.LoggedInUser);

                if (updateSuccessful)
                {
                    lblSavePassword.Foreground = Brushes.DarkGreen;
                    lblSavePassword.Content = "Promijene spremljene";
                    txtNewPassword.Password = "";
                    txtConfirmNewPassword.Password = "";

                    LoadData();
                }
                else
                {
                    lblSavePassword.Foreground = Brushes.DarkRed;
                    lblSavePassword.Content = "Promijene nisu spremljene";
                }

            }

        }

        private bool ValidatePassword()
        {
            string newPassword = txtNewPassword.Password;
            string confirmNewPassword = txtConfirmNewPassword.Password;

            if(newPassword == "" || confirmNewPassword == "")
            {
                lblSavePassword.Foreground = Brushes.DarkRed;
                lblSavePassword.Content = "Popunite polja";
                return false;
            }
            else
            {
                Sha256PasswordEncrypter sha256PasswordEncrypter = new Sha256PasswordEncrypter();
                string newPasswordEncrypted = sha256PasswordEncrypter.Encrypt(newPassword, Authenticator.LoggedInUser.RegistrationDate.ToString("yyyy-MM-dd HH:mm:ss"));

                if (newPassword != confirmNewPassword)
                {
                    lblSavePassword.Foreground = Brushes.DarkRed;
                    lblSavePassword.Content = "Unesene lozinke nisu jednake";
                    return false;

                }
                else if (newPasswordEncrypted==Authenticator.LoggedInUser.Password)
                {
                    lblSavePassword.Foreground = Brushes.DarkRed;
                    lblSavePassword.Content = "Nova lozinka ne može biti jednaka trenutnoj";
                    return false;
                }
                else
                {
                    return true;
                }
            }
        }

        private void cbxOpenProfile_Click(object sender, RoutedEventArgs e)
        {
            Authenticator.LoggedInUser.OpenProfile = !Authenticator.LoggedInUser.OpenProfile;
            
            UserService userService = new UserService();
             userService.UpdateUser(Authenticator.LoggedInUser);
        }
    }
}
