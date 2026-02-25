using System.Windows;
using LibraryManagement.Data;
using LibraryManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Windows
{
    public partial class GenreWindow : Window
    {
        LibraryContext db = new LibraryContext();

        public GenreWindow()
        {
            InitializeComponent();
            LoadGenres();
        }

        void LoadGenres()
        {
            db.Genres.Load();
            dgGenres.ItemsSource = db.Genres.Local.ToObservableCollection();
        }

        private void AddGenre_Click(object sender, RoutedEventArgs e)
        {
            var genre = new Genre();
            var dialog = new GenreEditWindow(genre);
            if (dialog.ShowDialog() == true)
            {
                db.Genres.Add(genre);
                db.SaveChanges();
                LoadGenres();
            }
        }

        private void EditGenre_Click(object sender, RoutedEventArgs e)
        {
            var genre = dgGenres.SelectedItem as Genre;
            if (genre == null)
            {
                MessageBox.Show("Выберите жанр");
                return;
            }
            var dialog = new GenreEditWindow(genre);
            if (dialog.ShowDialog() == true)
            {
                db.SaveChanges();
                LoadGenres();
            }
        }

        private void DeleteGenre_Click(object sender, RoutedEventArgs e)
        {
            var genre = dgGenres.SelectedItem as Genre;
            if (genre == null) return;

            if (MessageBox.Show("Удалить жанр?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                db.Genres.Remove(genre);
                db.SaveChanges();
                LoadGenres();
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}