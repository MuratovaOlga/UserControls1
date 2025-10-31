using System.Windows.Controls;
using UserControls1.Data;

namespace UserControls1.Views
{
    /// <summary>
    /// Логика взаимодействия для NavigationControl.xaml
    /// </summary>
    public partial class NavigationControl : UserControl
    {
        private User user;
        public NavigationControl(User _user)
        {
            InitializeComponent();
            user = _user;

        }
    }
}
