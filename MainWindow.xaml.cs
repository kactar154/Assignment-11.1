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
using Assignment_11._1.Services;
using Assignment_11._1.Models;
using Assignment_11._1.Data;


namespace Assignment_11._1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        ICRUD crud;
        Book newBook = new();
        Book selectedBook = new();
        public MainWindow(ICRUD _crud)
        {
            InitializeComponent();
            this.crud = _crud;// we get singleton instance of ICRUD implementation CRUD class
            BookGrid.ItemsSource = crud.GetAllBooks();
            AddBookGrid.DataContext = newBook;
        }

        private void AddBook(object sender, RoutedEventArgs e)
        {
            crud.AddBook(newBook);
            MessageBox.Show("Product Added Successfully");
            BookGrid.ItemsSource = crud.GetAllBooks();
            newBook = new Book();
            AddBookGrid.DataContext = newBook;
        }
        private void DeleteBook(object sender, RoutedEventArgs e)
        {
            var product = (sender as FrameworkElement).DataContext as Book;
            crud.DeleteBook(product.Isbn);
            MessageBox.Show("Product Deleted Successfully");
            BookGrid.ItemsSource = crud.GetAllBooks();
        }

        private void UpdateBook(object sender, RoutedEventArgs e)
        {
            crud.UpdateBook(newBook);
            MessageBox.Show("Product Updated Successfully");
            BookGrid.ItemsSource = crud.GetAllBooks(); // refresh

        }
    }
}