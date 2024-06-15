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

        }
    }
}
