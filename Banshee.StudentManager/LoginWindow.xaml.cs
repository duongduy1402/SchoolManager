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
using System.Windows.Shapes;

namespace Banshee.StudentManager
{
    /// <summary>
    /// Interaction logic for LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
            MainWindow main = new MainWindow();
            main.Show();
            this.Hide();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        { 
        
            // khai báo 2 biến String để lưu email và pass đã gõ
            string email, password;
            email = EmailTextBox.Text; // getText() của ô nhập email, GetText() của ô nhập email, nay xài theo style Property đã hc
            password = PassTextBox.Text;
            
            MessageBox.Show($"Bạn vừa gõ email và pass: {email} | password", "Info", MessageBoxButton.OK, MessageBoxImage.Information);


        }

        


        private void QuitButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult answer = MessageBox.Show("Are u sure?", "Confirm?", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (answer == MessageBoxResult.Yes) { 
            Application.Current.Shutdown();
            }
        }
    }
}
