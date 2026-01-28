using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using MotiMoti.Data;

namespace MotiMoti.Pages
{
    public partial class CheckoutPage : Page
    {
        public CheckoutPage()
        {
            InitializeComponent();
            LoadOrderItems();
        }
        private void LoadOrderItems()
        {
            OrderItemsPanel.Children.Clear();

            if (Cart.Items.Count == 0)
            {
                OrderItemsPanel.Children.Add(new TextBlock
                {
                    Text = "Нет товаров в заказе",
                    FontSize = 16,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    Margin = new Thickness(0, 10, 0, 0)
                });

                OrderTotalText.Text = "Итого: 0 ₽";
                PlaceOrderButton.IsEnabled = false;
                return;
            }

            foreach (var item in Cart.Items)
            {
                AddOrderItem(item);
            }

            OrderTotalText.Text = $"Итого: {Cart.GetTotalPrice()} ₽";
            PlaceOrderButton.IsEnabled = true;
        }

        private void AddOrderItem(Models.CartItem item)
        {
            var grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            var textBlock = new TextBlock
            {
                Text = $"{item.Product.Name} × {item.Quantity}",
                FontSize = 16,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 5, 0, 5)
            };
            Grid.SetColumn(textBlock, 0);

            var priceText = new TextBlock
            {
                Text = $"{item.Product.Price} ₽/шт",
                FontSize = 14,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(20, 5, 5, 5),
                Foreground = Brushes.Gray
            };
            Grid.SetColumn(priceText, 1);

            var totalText = new TextBlock
            {
                Text = $"{item.Total} ₽",
                FontSize = 16,
                FontWeight = FontWeights.Bold,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(20, 5, 0, 5)
            };
            Grid.SetColumn(totalText, 2);

            grid.Children.Add(textBlock);
            grid.Children.Add(priceText);
            grid.Children.Add(totalText);

            OrderItemsPanel.Children.Add(grid);
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = Application.Current.MainWindow as MainWindow;
            if (mainWindow != null)
            {
                mainWindow.CartBtn_Click(sender, e);
            }
        }

        private void PlaceOrderButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(FullNameTextBox.Text))
            {
                MessageBox.Show("Введите ФИО", "Ошибка");
                FullNameTextBox.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(EmailTextBox.Text))
            {
                MessageBox.Show("Введите Email", "Ошибка");
                EmailTextBox.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(AddressTextBox.Text))
            {
                MessageBox.Show("Введите адрес доставки", "Ошибка");
                AddressTextBox.Focus();
                return;
            }

            DatabaseHelper.SaveOrder(
                FullNameTextBox.Text,
                EmailTextBox.Text,
                AddressTextBox.Text,
                Cart.Items
            );

            Cart.Clear();

            UpdateCartCounter();

            MessageBox.Show("Заказ успешно оформлен!\nСпасибо за покупку!", "Успех");

            // Возвращаемся к товарам
            var mainWindow = Application.Current.MainWindow as MainWindow;
            if (mainWindow != null)
            {
                mainWindow.ProductsBtn_Click(sender, e);
            }
        }

        private void UpdateCartCounter()
        {
            var mainWindow = Application.Current.MainWindow as MainWindow;
            if (mainWindow != null)
            {
                mainWindow.CartBtn.Content = $" Корзина ({Cart.GetItemsCount()})";
            }
        }
    }
}