using System;
using System.Windows;
using System.Windows.Input; // Cần cho MouseDown

// Đảm bảo namespace là "QuanLyChiTieu.Views"
namespace QuanLyChiTieu.Views
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        // Sự kiện click nút "Đăng Nhập"
        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            // (Bạn sẽ thêm logic kiểm tra UsernameTextBox.Text và PasswordBox.Password với DB ở đây)

            // Ví dụ logic:
            if (UsernameTextBox.Text == "admin" && PasswordBox.Password == "123")
            {
                // Đăng nhập thành công
                ErrorTextBlock.Visibility = Visibility.Collapsed;
                MessageBox.Show("Đăng nhập thành công!");

                // Mở MainWindow và đóng cửa sổ Login
                MainWindow mainWindow = new MainWindow();
                mainWindow.Show();
                this.Close();
            }
            else
            {
                // Đăng nhập thất bại
                ErrorTextBlock.Text = "Tên đăng nhập hoặc mật khẩu không đúng.";
                ErrorTextBlock.Visibility = Visibility.Visible;
            }
        }

        // Sự kiện click link "Tạo tài khoản ngay"
        private void RegisterLink_Click(object sender, RoutedEventArgs e)
        {
            // Mở cửa sổ RegisterWindow
            RegisterWindow registerWindow = new RegisterWindow();
            registerWindow.Show();

            this.Close(); // Đóng cửa sổ Login
        }

        // Sự kiện click nút "X" (Đóng)
        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            // Tắt toàn bộ ứng dụng
            Application.Current.Shutdown();
        }

        // Sự kiện kéo thả cửa sổ
        private void Header_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                this.DragMove();
            }
        }
    }
}
