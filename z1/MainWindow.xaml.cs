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
using System.Collections.ObjectModel;

namespace z1
{
    public partial class MainWindow : Window
    {
        private ObservableCollection<Product> products = new ObservableCollection<Product>();
        private int nextId = 1;
        public ICommand AddProductCommand { get; }
        public ICommand EditProductCommand { get; }
        public ICommand DeleteProductCommand { get; }

        public MainWindow()
        {
            InitializeComponent();
            products.Add(new Product { Id = nextId++, Name = "Ноутбук", Quantity = 10, Price = 45000 });
            products.Add(new Product { Id = nextId++, Name = "Мышь", Quantity = 50, Price = 1200 });
            products.Add(new Product { Id = nextId++, Name = "Клавиатура", Quantity = 30, Price = 2500 });
            dgProducts.ItemsSource = products;
            AddProductCommand = new RelayCommand(_ => AddProduct());
            EditProductCommand = new RelayCommand(_ => EditProduct(), _ => dgProducts.SelectedItem != null);
            DeleteProductCommand = new RelayCommand(_ => DeleteProduct(), _ => dgProducts.SelectedItem != null);
            DataContext = this;
        }
        private void AddProduct()
        {
            var win = new ProductWindow();
            win.Owner = this;

            if (win.ShowDialog() == true)
            {
                products.Add(new Product
                {
                    Id = nextId++,
                    Name = win.ProductName,
                    Quantity = win.ProductQuantity,
                    Price = win.ProductPrice
                });
            }
        }
        private void EditProduct()
        {
            if (dgProducts.SelectedItem == null) return;

            var selected = (Product)dgProducts.SelectedItem;
            var win = new ProductWindow();
            win.LoadProduct(selected.Name, selected.Quantity, selected.Price);

            if (win.ShowDialog() == true)
            {
                selected.Name = win.ProductName;
                selected.Quantity = win.ProductQuantity;
                selected.Price = win.ProductPrice;
                dgProducts.Items.Refresh();
            }
        }
        private void DeleteProduct()
        {
            if (dgProducts.SelectedItem == null) return;

            var selected = (Product)dgProducts.SelectedItem;

            if (MessageBox.Show($"Удалить {selected.Name}?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                products.Remove(selected);
            }
        }
        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
        private void About_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("АРМ склада v1.0\n\nГорячие клавиши:\nCtrl+N - Добавить\nCtrl+E - Редактировать\nCtrl+D или Del - Удалить", "О программе");
        }
    }
}