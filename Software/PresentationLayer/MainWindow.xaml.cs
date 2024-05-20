using PresentationLayer.ScreenUserControls;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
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

namespace PresentationLayer
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
 
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e) {
            contentControl.Content = new LoginUserControl();
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.Key == Key.F1) 
            {
                string directory = AppDomain.CurrentDomain.BaseDirectory;
                string path = System.IO.Path.Combine(directory, "PDFs", "KorisnickaDokumentacija.pdf");
                try
                {
                    Process.Start(path);
                }
                catch
                {
                    MessageBox.Show("Neuspješno otvaranje datoteke");
                }
            }
        }
    }

}
