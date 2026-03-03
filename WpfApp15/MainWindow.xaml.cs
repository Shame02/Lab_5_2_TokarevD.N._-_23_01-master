
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace WpfApp15
{
    public partial class MainWindow : Window
    {
        private MainViewModel viewModel;

        public MainViewModel _viewModel { get => viewModel; set => viewModel = value; }

        public MainWindow()
        {
            InitializeComponent();
            _viewModel = new MainViewModel();
            DataContext = _viewModel;

            rbThread.Checked += RadioButton_Checked;
            rbTask.Checked += RadioButton_Checked;
        }

        private void RadioButton_Checked(object sender, RoutedEventArgs e)
        {
            if (rbThread.IsChecked == true)
            {
                spThreadButtons.Visibility = Visibility.Visible;
                spTaskButtons.Visibility = Visibility.Collapsed;
                _viewModel.UseTask = false;
            }
            else
            {
                spThreadButtons.Visibility = Visibility.Collapsed;
                spTaskButtons.Visibility = Visibility.Visible;
                _viewModel.UseTask = true;
            }
        }
    }
}