using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using LibraryManagement.Models;

namespace LibraryManagement.Windows
{
    public partial class BookWindow : Window
    {
        private Book _book;
        private List<Author> _authors;
        private List<Genre> _genres;

        public BookWindow(Book book, List<Author> authors, List<Genre> genres)
        {
            InitializeComponent();
            _book = book;
            _authors = authors;
            _genres = genres;

            cmbAuthor.ItemsSource = authors.Select(a => new { a.Id, FullName = a.FullName });
            cmbGenre.ItemsSource = genres.Select(g => new { g.Id, g.Name });

            txtTitle.Text = book.Title;
            cmbAuthor.SelectedValue = book.AuthorId;
            cmbGenre.SelectedValue = book.GenreId;
            txtYear.Text = book.PublishYear.ToString();
            txtISBN.Text = book.ISBN;
            txtQuantity.Text = book.QuantityInStock.ToString();
        }

        private void Ok_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Введите название");
                return;
            }
            if (cmbAuthor.SelectedValue == null)
            {
                MessageBox.Show("Выберите автора");
                return;
            }
            if (cmbGenre.SelectedValue == null)
            {
                MessageBox.Show("Выберите жанр");
                return;
            }
            if (!int.TryParse(txtYear.Text, out int year) || year < 1000 || year > DateTime.Now.Year)
            {
                MessageBox.Show("Некорректный год");
                return;
            }
            if (!int.TryParse(txtQuantity.Text, out int quantity) || quantity < 0)
            {
                MessageBox.Show("Некорректное количество");
                return;
            }

            _book.Title = txtTitle.Text.Trim();
            _book.AuthorId = (int)cmbAuthor.SelectedValue;
            _book.GenreId = (int)cmbGenre.SelectedValue;
            _book.PublishYear = year;
            _book.ISBN = txtISBN.Text.Trim();
            _book.QuantityInStock = quantity;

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