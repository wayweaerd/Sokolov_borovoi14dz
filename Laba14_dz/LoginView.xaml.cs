using System.Windows;
using System.Windows.Controls;

namespace Laba14_dz
{
    public partial class LoginView : UserControl
    {
        public LoginView()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("Ошибка: Пожалуйста, введите имя пользователя.");
                return;
            }

            if (pwdPassword.Password.Length < 6)
            {
                MessageBox.Show("Ошибка: Пароль должен быть не короче 6 символов.");
                return;
            }
            if (txtUsername.Text == "Ромка" && pwdPassword.Password == "2285242")
            {
                MessageBox.Show($"Добро пожаловать, {txtUsername.Text}!");
                txtUsername.Clear();
                pwdPassword.Clear();
            }
            else
            {
                MessageBox.Show("Ошибка: Неверные данные.");
            }
        }
    }
}