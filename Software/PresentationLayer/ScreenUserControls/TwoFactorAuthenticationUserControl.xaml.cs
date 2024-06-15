using BusinessLogicLayer.Authorization;
using BusinessLogicLayer.Services;
using BusinessLogicLayer;
using DataAccessLayer.EntitiyRepositories;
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
using System.Net.Sockets;
using BusinessLogicLayer.Two_factor_authentication;

namespace PresentationLayer.ScreenUserControls {
    /// <summary>
    /// Interaction logic for TwoFactorAuthenticationUserControl.xaml
    /// </summary>
    public partial class TwoFactorAuthenticationUserControl : UserControl {

        private bool userHasActivated2fa;

        public TwoFactorAuthenticationUserControl() {
            InitializeComponent();
        }

        private void btnSave2fa_Click(object sender, RoutedEventArgs e) {
            HideAllButtons();
            lbl2faIsActivated.Visibility = Visibility.Visible;
            
            using (var userRepository = new UserRepository()) 
            {
                SetSecretKey(userRepository);
            }

        }

        private static void SetSecretKey(UserRepository userRepository) {
            SecretKeyGenerator secretKeyGenerator = new SecretKeyGenerator();
            var secretKey = secretKeyGenerator.GenerateSecretKey(20);
            var userService = new UserService(userRepository);
            int userId = Authenticator.LoggedInUser.Id;
            userService.SetUsersSecretKeyByUserId(userId, secretKey);
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e) {
            ShowActivate2faButton();
        }

        private void btnActivate2fa_Click(object sender, RoutedEventArgs e) {
            ShowCancelAndSaveButtons();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e) {
            byte[] secretKey;
            
            using (var userRepository = new UserRepository()) 
            {
                var userService = new UserService(userRepository);
                var userId = Authenticator.LoggedInUser.Id;
                secretKey = userService.GetUserSecretKeyByUserId(userId);
            }

            CheckSecretKeyExistance(secretKey);
        }

        private void CheckSecretKeyExistance(byte[] secretKey) {
            if (secretKey == null) {
                ShowActivate2faButton();
                lbl2faIsActivated.Visibility = Visibility.Collapsed;
            }
            else {
                HideAllButtons();
                lbl2faIsActivated.Visibility = Visibility.Visible;
            }
        }

        private void ShowActivate2faButton() {
            btnActivate2fa.Visibility = Visibility.Visible;
            btnCancel.Visibility = Visibility.Collapsed;
            btnSave2fa.Visibility = Visibility.Collapsed;
        }

        private void ShowCancelAndSaveButtons() {
            btnActivate2fa.Visibility = Visibility.Collapsed;
            btnCancel.Visibility = Visibility.Visible;
            btnSave2fa.Visibility = Visibility.Visible;
        }

        private void HideAllButtons() {
            btnActivate2fa.Visibility = Visibility.Collapsed;
            btnCancel.Visibility = Visibility.Collapsed;
            btnSave2fa.Visibility = Visibility.Collapsed;
        }
    }
}
