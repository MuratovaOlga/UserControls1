using System.Windows;
using UserControls1.Views;

namespace UserControls1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            AuthControl.Content = new Authorization(this);
        }
    }
}