using BusinessLogicLayer.Services;
using BusinessLogicLayer;
using DataAccessLayer.EntitiyRepositories;
using System.Windows;
using System.Windows.Controls;
using System.IO;
using System.Windows.Media.Imaging;
using QRCoder;
using BusinessLogicLayer.Authentication;
using System.Drawing;
using System;
using BusinessLogicLayer.Two_factor_authentication;

namespace PresentationLayer.ScreenUserControls {
    /// <summary>
    /// Interaction logic for TwoFactorAuthenticationUserControl.xaml
    /// </summary>
    public partial class TwoFactorAuthenticationUserControl : UserControl {

        private bool userHasActivated2fa;
        private byte[] secretKey;

        public TwoFactorAuthenticationUserControl() {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e) {
            byte[] secretKey;

            using (var userRepository = new UserRepository()) {
                var userService = new UserService(userRepository);
                var userId = Authenticator.LoggedInUser.Id;
                secretKey = userService.GetUserSecretKeyByUserId(userId);
            }

            CheckSecretKeyExistance(secretKey);
        }

        private void btnSave2fa_Click(object sender, RoutedEventArgs e) {
            HideAllButtons();
            imgQRCode.Visibility = Visibility.Collapsed;
            lbl2faIsActivated.Visibility = Visibility.Visible;
            using (var userRepository = new UserRepository()) 
            {
                SetSecretKey(userRepository);
            }
        }

        private void SetSecretKey(UserRepository userRepository) {
            var userService = new UserService(userRepository);
            int userId = Authenticator.LoggedInUser.Id;
            userService.SetUsersSecretKeyByUserId(userId, secretKey);
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e) {
            imgQRCode.Visibility = Visibility.Collapsed;
            ShowActivate2faButton();
        }

        private void btnActivate2fa_Click(object sender, RoutedEventArgs e) {
            GenerateQRCode();
            ShowCancelAndSaveButtons();
            imgQRCode.Visibility = Visibility.Visible;
        }

        private void GenerateQRCode() {
            string totpUri = GenerateUri();
            using (var qrGenerator = new QRCodeGenerator()) {
                var qrCodeData = qrGenerator.CreateQrCode(totpUri, QRCodeGenerator.ECCLevel.Q);
                using (var qrCode = new QRCode(qrCodeData)) {
                    using (var qrBitmap = qrCode.GetGraphic(20)) {
                        using (MemoryStream memory = new MemoryStream()) {
                            CreateQRCode(qrBitmap, memory);
                        }
                    }
                }
            }
        }

        private string GenerateUri() {
            string issuer = "Fusion";
            string account = "fusion.project.management.app@gmail.com";

            SecretKeyGenerator keyGen = new SecretKeyGenerator();
            secretKey = keyGen.GenerateSecretKey(20);

            GoogleAuthenticator googleAuth = new GoogleAuthenticator();
            return googleAuth.GenerateGoogleAuthenticatorUri(issuer, account, secretKey);
        }

        private void CreateQRCode(Bitmap qrBitmap, MemoryStream memory) {
            qrBitmap.Save(memory, System.Drawing.Imaging.ImageFormat.Png);
            memory.Position = 0;
            BitmapImage bitmapImage = new BitmapImage();

            bitmapImage.BeginInit();
            bitmapImage.StreamSource = memory;
            bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
            bitmapImage.EndInit();

            imgQRCode.Source = bitmapImage;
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
