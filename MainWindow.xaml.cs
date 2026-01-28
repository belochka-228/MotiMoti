using System.Windows;
using MotiMoti.Pages;

namespace MotiMoti
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            ProductsBtn_Click(null, null);
        }

        public void ProductsBtn_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new ProductsPage());
            UpdateButtonStyle(ProductsBtn, CartBtn, CheckoutBtn);
        }

        public void CartBtn_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new CartPage());
            UpdateButtonStyle(CartBtn, ProductsBtn, CheckoutBtn);
        }

        public void CheckoutBtn_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new CheckoutPage());
            UpdateButtonStyle(CheckoutBtn, ProductsBtn, CartBtn);
        }

        private void UpdateButtonStyle(System.Windows.Controls.Button activeBtn, params System.Windows.Controls.Button[] otherBtns)
        {
            activeBtn.Background = System.Windows.Media.Brushes.White;
            activeBtn.Foreground = System.Windows.Media.Brushes.DarkGreen;

            foreach (var btn in otherBtns)
            {
                btn.Background = System.Windows.Media.Brushes.LightGray;
                btn.Foreground = System.Windows.Media.Brushes.Black;
            }
        }
    }
}