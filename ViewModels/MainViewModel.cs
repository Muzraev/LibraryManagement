using LibraryManagement.Data;
using LibraryManagement.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using LibraryManagement.Windows; // для BookWindow

namespace LibraryManagement.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private readonly LibraryContext _context;
        private ObservableCollection<Book> _books;
        private ObservableCollection<Author> _authors;
        private ObservableCollection<Genre> _genres;
        private string _searchText;
        private Author _selectedAuthor;
        private Genre _selectedGenre;
        private Book _selectedBook;

        public MainViewModel()
        {
            _context = new LibraryContext();
            LoadData();

            AddBookCommand = new RelayCommand(AddBook);
            EditBookCommand = new RelayCommand(EditBook, CanEditOrDelete);
            DeleteBookCommand = new RelayCommand(DeleteBook, CanEditOrDelete);
            RefreshCommand = new RelayCommand(LoadData);
        }

        public ObservableCollection<Book> Books
        {
            get => _books;
            set { _books = value; OnPropertyChanged(); }
        }

        public ObservableCollection<Author> Authors
        {
            get => _authors;
            set { _authors = value; OnPropertyChanged(); }
        }

        public ObservableCollection<Genre> Genres
        {
            get => _genres;
            set { _genres = value; OnPropertyChanged(); }
        }

        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged();
                FilterBooks();
            }
        }

        public Author SelectedAuthor
        {
            get => _selectedAuthor;
            set
            {
                _selectedAuthor = value;
                OnPropertyChanged();
                FilterBooks();
            }
        }

        public Genre SelectedGenre
        {
            get => _selectedGenre;
            set
            {
                _selectedGenre = value;
                OnPropertyChanged();
                FilterBooks();
            }
        }

        public Book SelectedBook
        {
            get => _selectedBook;
            set
            {
                _selectedBook = value;
                OnPropertyChanged();
                ((RelayCommand)EditBookCommand).RaiseCanExecuteChanged();
                ((RelayCommand)DeleteBookCommand).RaiseCanExecuteChanged();
            }
        }

        public ICommand AddBookCommand { get; }
        public ICommand EditBookCommand { get; }
        public ICommand DeleteBookCommand { get; }
        public ICommand RefreshCommand { get; }

        private void LoadData()
        {
            try
            {
                _context.Authors.Load();
                _context.Genres.Load();
                _context.Books.Include(b => b.Author).Include(b => b.Genre).Load();

                Authors = new ObservableCollection<Author>(_context.Authors.Local);
                Genres = new ObservableCollection<Genre>(_context.Genres.Local);
                Books = new ObservableCollection<Book>(_context.Books.Local);
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Ошибка загрузки: {ex.Message}");
            }
        }

        private void FilterBooks()
        {
            var query = _context.Books
                .Include(b => b.Author)
                .Include(b => b.Genre)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(SearchText))
                query = query.Where(b => b.Title.Contains(SearchText));

            if (SelectedAuthor != null)
                query = query.Where(b => b.AuthorId == SelectedAuthor.Id);

            if (SelectedGenre != null)
                query = query.Where(b => b.GenreId == SelectedGenre.Id);

            Books = new ObservableCollection<Book>(query.ToList());
        }

        private void AddBook()
        {
            var book = new Book();
            var window = new BookWindow(book, Authors.ToList(), Genres.ToList());
            if (window.ShowDialog() == true)
            {
                _context.Books.Add(book);
                _context.SaveChanges();
                LoadData();
            }
        }

        private void EditBook()
        {
            if (SelectedBook == null) return;

            var bookCopy = new Book
            {
                Id = SelectedBook.Id,
                Title = SelectedBook.Title,
                AuthorId = SelectedBook.AuthorId,
                GenreId = SelectedBook.GenreId,
                PublishYear = SelectedBook.PublishYear,
                ISBN = SelectedBook.ISBN,
                QuantityInStock = SelectedBook.QuantityInStock
            };

            var window = new BookWindow(bookCopy, Authors.ToList(), Genres.ToList());
            if (window.ShowDialog() == true)
            {
                _context.Entry(SelectedBook).CurrentValues.SetValues(bookCopy);
                _context.SaveChanges();
                LoadData();
            }
        }

        private bool CanEditOrDelete() => SelectedBook != null;

        private void DeleteBook()
        {
            if (SelectedBook == null) return;

            var result = System.Windows.MessageBox.Show(
                $"Удалить книгу '{SelectedBook.Title}'?",
                "Подтверждение",
                System.Windows.MessageBoxButton.YesNo,
                System.Windows.MessageBoxImage.Question);

            if (result == System.Windows.MessageBoxResult.Yes)
            {
                _context.Books.Remove(SelectedBook);
                _context.SaveChanges();
                LoadData();
            }
        }
    }

    public class RelayCommand : ICommand
    {
        private Action _execute;
        private Func<bool> _canExecute;

        public RelayCommand(Action execute, Func<bool> canExecute = null)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        public bool CanExecute(object parameter) => _canExecute == null || _canExecute();

        public void Execute(object parameter) => _execute();

        public void RaiseCanExecuteChanged() => CommandManager.InvalidateRequerySuggested();
    }
}