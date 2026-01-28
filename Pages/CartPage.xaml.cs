using MotiMoti.Data;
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

namespace MotiMoti.Pages
{
    public partial class CartPage : Page
    {
        public CartPage()
        {
            InitializeComponent();
            LoadCartItems();
        }

        private void LoadCartItems()
        {
            CartItemsPanel.Children.Clear();

            if (Cart.Items.Count == 0)
            {
                CartItemsPanel.Children.Add(new TextBlock
                {
                    Text = "Корзина пуста",
                    FontSize = 18,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    Margin = new Thickness(0, 20, 0, 0) 
                });
                TotalText.Text = "Итого: 0 ₽";
                return;
            }

            foreach (var item in Cart.Items)
            {
                AddCartItem(item);
            }

            TotalText.Text = $"Итого: {Cart.GetTotalPrice()} ₽";
        }

        private void AddCartItem(Models.CartItem cartItem)
        {
            var border = new Border
            {
                Background = Brushes.White,
                CornerRadius = new CornerRadius(10),
                BorderBrush = Brushes.LightGray,
                BorderThickness = new Thickness(1),
                Margin = new Thickness(0, 0, 0, 10),
                Padding = new Thickness(15)
            };

            var grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            var textBlock = new TextBlock
            {
                Text = $"{cartItem.Product.Name} × {cartItem.Quantity}",
                FontSize = 16,
                VerticalAlignment = VerticalAlignment.Center
            };
            Grid.SetColumn(textBlock, 0);

            var priceText = new TextBlock
            {
                Text = $"{cartItem.Product.Price} ₽/шт",
                FontSize = 14,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(20, 0, 20, 0), 
                Foreground = Brushes.Gray
            };
            Grid.SetColumn(priceText, 1);

            var totalText = new TextBlock
            {
                Text = $"{cartItem.Total} ₽",
                FontSize = 18,
                FontWeight = FontWeights.Bold,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(20, 0, 20, 0), 
                Foreground = Brushes.Green
            };
            Grid.SetColumn(totalText, 2);

            var deleteButton = new Button
            {
                Content = "удалить",
                Background = Brushes.Transparent,
                BorderThickness = new Thickness(0),
                FontSize = 14,
                Padding = new Thickness(5),
                Margin = new Thickness(10, 0, 0, 0),
                Tag = cartItem.Product.Id
            };
            deleteButton.Click += (s, e) =>
            {
                var btn = s as Button;
                int productId = (int)btn.Tag;
                Cart.RemoveProduct(productId);
                LoadCartItems();
                UpdateCartCounter();
            };
            Grid.SetColumn(deleteButton, 3);

            grid.Children.Add(textBlock);
            grid.Children.Add(priceText);
            grid.Children.Add(totalText);
            grid.Children.Add(deleteButton);

            border.Child = grid;
            CartItemsPanel.Children.Add(border);
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = Application.Current.MainWindow as MainWindow;
            mainWindow?.ProductsBtn_Click(sender, e);
        }

        private void CheckoutButton_Click(object sender, RoutedEventArgs e)
        {
            if (Cart.Items.Count == 0)
            {
                MessageBox.Show("Корзина пуста!", "Ошибка");
                return;
            }

            var mainWindow = Application.Current.MainWindow as MainWindow;
            mainWindow?.CheckoutBtn_Click(sender, e);
        }

        private void UpdateCartCounter()
        {
            var mainWindow = Application.Current.MainWindow as MainWindow;
            if (mainWindow != null)
            {
                mainWindow.CartBtn.Content = $"Корзина ({Cart.GetItemsCount()})";
            }
        }
    }
}