using System.Windows;

namespace z1
{
    public partial class ProductWindow : Window
    {
        public string ProductName { get; set; }
        public int ProductQuantity { get; set; }
        public decimal ProductPrice { get; set; }

        public ProductWindow()
        {
            InitializeComponent();
        }

        public void LoadProduct(string name, int quantity, decimal price)
        {
            tbName.Text = name;
            tbQuantity.Text = quantity.ToString();
            tbPrice.Text = price.ToString();
        }

        private void BtnOk_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(tbName.Text))
            {
                MessageBox.Show("Введите название");
                return;
            }

            if (!int.TryParse(tbQuantity.Text, out int qty) || qty < 0)
            {
                MessageBox.Show("Введите количество");
                return;
            }

            if (!decimal.TryParse(tbPrice.Text, out decimal price) || price < 0)
            {
                MessageBox.Show("Введите цену");
                return;
            }

            ProductName = tbName.Text;
            ProductQuantity = qty;
            ProductPrice = price;

            DialogResult = true;
            Close();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}