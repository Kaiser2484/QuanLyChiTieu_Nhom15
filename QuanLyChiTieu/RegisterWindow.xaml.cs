using System.Windows;
using System.Windows.Input;
using System.Windows.Documents;

namespace QuanLyChiTieu.Views
{
 public partial class RegisterWindow : Window
 {
 public RegisterWindow()
 {
 InitializeComponent();
 }

 private void Header_MouseDown(object sender, MouseButtonEventArgs e)
 {
 if (e.ChangedButton == MouseButton.Left)
 {
 this.DragMove();
 }
 }

 private void CloseButton_Click(object sender, RoutedEventArgs e)
 {
 var loginWindow = new LoginWindow();
 loginWindow.Show();
 this.Close();
 }

 private void RegisterButton_Click(object sender, RoutedEventArgs e)
 {
 string username = UsernameTextBox.Text;
 string email = EmailTextBox.Text;
 string password = PasswordBox.Password;
 string confirmPassword = ConfirmPasswordBox.Password;

 if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(confirmPassword))
 {
 ErrorTextBlock.Text = "Please fill in all required fields.";
 ErrorTextBlock.Visibility = Visibility.Visible;
 return;
 }
 if (password != confirmPassword)
 {
 ErrorTextBlock.Text = "Passwords do not match.";
 ErrorTextBlock.Visibility = Visibility.Visible;
 return;
 }
 // TODO: Add registration logic here
 ErrorTextBlock.Visibility = Visibility.Collapsed;
 MessageBox.Show("Registration successful!");
 this.Close();
 }

 private void LoginLink_Click(object sender, RoutedEventArgs e)
 {
 var loginWindow = new LoginWindow();
 loginWindow.Show();
 this.Close();
 }
 }
}
