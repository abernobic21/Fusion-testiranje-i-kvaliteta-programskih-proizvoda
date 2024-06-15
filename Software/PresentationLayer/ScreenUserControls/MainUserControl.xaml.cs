using System;
using System.Collections.Generic;
using System.Linq;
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

namespace PresentationLayer.ScreenUserControls {
    /// <summary>
    /// <Author>Karlo Miloš & Nino Lončar</Author>
    /// </summary>
    public partial class MainUserControl : UserControl {
        public MainUserControl() {
            InitializeComponent();
            contentControl.Content= new ProjectManagementUserControl();
        }

        private void btnProjets_Click(object sender, RoutedEventArgs e) {
            contentControl.Content = new ProjectManagementUserControl();
        }

        private void btnProfile_Click(object sender, RoutedEventArgs e) {
            contentControl.Content = new ProfileUserControl();
        }

        private void btnCalls_Click(object sender, RoutedEventArgs e) {
            contentControl.Content = new InvitationUserControl();
        }

        private void btnExit_Click(object sender, RoutedEventArgs e) {
            Application.Current.Shutdown();
        }

        private void btnMeetings_Click(object sender, RoutedEventArgs e) {
            contentControl.Content = new IncomingMeetingsUserControl();
        }

        private void btnFinishedProjects_Click(object sender, RoutedEventArgs e) {
            contentControl.Content = new FinishedProjectsUserControl();
        }

        private void btnTwoFactorAuth_Click(object sender, RoutedEventArgs e) {
            contentControl.Content = new TwoFactorAuthenticationUserControl();
        }
    }
}
