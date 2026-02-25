using System;
using System.Windows;
using LibraryManagement.Models;

namespace LibraryManagement.Windows
{
    public partial class AuthorEditWindow : Window
    {
        private Author _author;

        public AuthorEditWindow(Author author)
        {
            InitializeComponent();
            _author = author;
            txtFirstName.Text = author.FirstName;
            txtLastName.Text = author.LastName;
            dpBirthDate.SelectedDate = author.BirthDate;
            txtCountry.Text = author.Country;
        }

        private void Ok_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text) || string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show("Имя и фамилия обязательны");
                return;
            }

            _author.FirstName = txtFirstName.Text.Trim();
            _author.LastName = txtLastName.Text.Trim();
            _author.BirthDate = dpBirthDate.SelectedDate ?? DateTime.Now;
            _author.Country = txtCountry.Text.Trim();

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