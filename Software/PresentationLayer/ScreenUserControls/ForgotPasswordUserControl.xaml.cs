using BusinessLogicLayer.Exceptions;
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
        public ForgotPasswordUserControl()
        {
            InitializeComponent();
        }

        private void ChangeContent(UserControl userControl)
        {
            MainWindow mainWindow = Window.GetWindow(this) as MainWindow;
            mainWindow.contentControl.Content = userControl;
        }

        private void btnChangePassword_Click(object sender, RoutedEventArgs e)
        {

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

                    }
                    catch (EmailException ex)
                    {
                        MessageBox.Show(ex.Info, "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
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
