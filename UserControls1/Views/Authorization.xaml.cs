using System.Windows;
using System.Windows.Controls;
using UserControls1.Data;

namespace UserControls1.Views
{
    /// <summary>
    /// Логика взаимодействия для Authorization.xaml
    /// </summary>
    public partial class Authorization : UserControl
    {
        private MainWindow mainWindow;
        public Authorization(MainWindow _main)
        {
            mainWindow = _main;
            InitializeComponent();
        }

        private void SignIn_Click(object sender, RoutedEventArgs e)
        {
            if(!string.IsNullOrWhiteSpace(LoginBox.Text) 
                && !string.IsNullOrWhiteSpace(PasswordBox.Text))
            {
                var user = UserContext.Users
                    .FirstOrDefault(p=> p.Login == LoginBox.Text && p.Password == PasswordBox.Text);

                if (user != null)
                {
                    mainWindow.AuthControl.Content = new NavigationControl(user);
                }
                else
                {
                    MessageBox.Show("АПользователь не найден");

                }
            }
            else
            {
                MessageBox.Show("Заполните все поля!");
            }
        }
    }
}
