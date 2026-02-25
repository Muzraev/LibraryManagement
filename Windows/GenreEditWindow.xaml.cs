using LibraryManagement.Models;
using System.Windows;
using System.Xml.Linq;

namespace LibraryManagement.Windows
{
    public partial class GenreEditWindow : Window
    {
        private Genre _genre;

        public GenreEditWindow(Genre genre)
        {
            InitializeComponent();
            _genre = genre;
            txtName.Text = genre.Name;
            txtDescription.Text = genre.Description;
        }

        private void Ok_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите название жанра");
                return;
            }

            _genre.Name = txtName.Text.Trim();
            _genre.Description = txtDescription.Text?.Trim();

            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}