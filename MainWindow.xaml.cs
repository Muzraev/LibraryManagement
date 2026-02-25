using System.Windows;
using LibraryManagement.ViewModels;

namespace LibraryManagement
{
    public partial class MainWindow : Window
    {
        private MainViewModel _viewModel;

        public MainWindow()
        {
            InitializeComponent();
            _viewModel = new MainViewModel();
            DataContext = _viewModel;
        }

        private void ManageAuthors_Click(object sender, RoutedEventArgs e)
        {
            var win = new Windows.AuthorWindow();
            win.Owner = this;
            win.ShowDialog();
            _viewModel.RefreshCommand.Execute(null);
        }

        private void ManageGenres_Click(object sender, RoutedEventArgs e)
        {
            var win = new Windows.GenreWindow();
            win.Owner = this;
            win.ShowDialog();
            _viewModel.RefreshCommand.Execute(null);
        }
    }
}