using System.Windows;
using LibraryManagement.Data;
using LibraryManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Windows
{
    public partial class AuthorWindow : Window
    {
        LibraryContext db = new LibraryContext();

        public AuthorWindow()
        {
            InitializeComponent();
            LoadAuthors();
        }

        void LoadAuthors()
        {
            db.Authors.Load();
            dgAuthors.ItemsSource = db.Authors.Local.ToObservableCollection();
        }

        private void AddAuthor_Click(object sender, RoutedEventArgs e)
        {
            var author = new Author();
            var dialog = new AuthorEditWindow(author);
            if (dialog.ShowDialog() == true)
            {
                db.Authors.Add(author);
                db.SaveChanges();
                LoadAuthors();
            }
        }

        private void EditAuthor_Click(object sender, RoutedEventArgs e)
        {
            var author = dgAuthors.SelectedItem as Author;
            if (author == null)
            {
                MessageBox.Show("Выберите автора");
                return;
            }
            var dialog = new AuthorEditWindow(author);
            if (dialog.ShowDialog() == true)
            {
                db.SaveChanges();
                LoadAuthors();
            }
        }

        private void DeleteAuthor_Click(object sender, RoutedEventArgs e)
        {
            var author = dgAuthors.SelectedItem as Author;
            if (author == null) return;

            if (MessageBox.Show("Удалить автора?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                db.Authors.Remove(author);
                db.SaveChanges();
                LoadAuthors();
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}