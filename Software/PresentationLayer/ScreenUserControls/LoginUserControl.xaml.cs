using BusinessLogicLayer;
using BusinessLogicLayer.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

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
                bool succcessfulLogin = Authenticator.AuthenticateUser(txtUsername.Text, txtPassword.Password);
                if (succcessfulLogin)
                {
                    MainUserControl mainUserControl = new MainUserControl();
                    MainWindow mainWindow = Window.GetWindow(this) as MainWindow;
                    mainWindow.contentControl.Content = mainUserControl;
                }
                else
                {
                    lblMessage.Visibility = Visibility.Visible;
                    lblMessage.Content = "Pogrešni podaci";
                }
                

            }
            else
            {
                lblMessage.Visibility = Visibility.Visible;
                lblMessage.Content = "Oba polja moraju biti popunjena.";
            }
        }

        private bool ValidateData()
        {
            return txtUsername.Text.Length > 0 && txtPassword.Password.Length > 0;
        }

        private void btnRegister_Click(object sender, RoutedEventArgs e)
        {
            RegistrationUserControl registrationUserControl = new RegistrationUserControl();
            MainWindow mainWindow = Window.GetWindow(this) as MainWindow;
            mainWindow.contentControl.Content = registrationUserControl;
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            
        }
    }
}
