using MotiMoti.Data;
using MotiMoti.Models;
using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace MotiMoti.Pages
{
    public partial class ProductsPage : Page
    {
        public ProductsPage()
        {
            InitializeComponent();
            LoadProducts();
        }

        private void LoadProducts()
        {
            ProductsPanel.Children.Clear();

            foreach (var product in DatabaseHelper.GetProducts())
            {
                ProductsPanel.Children.Add(CreateProductCard(product));
            }
        }

        private FrameworkElement CreateProductCard(Product product)
        {
            var card = new Border
            {
                Width = 180,
                Height = 250,
                Margin = new Thickness(15),
                Background = Brushes.White,
                CornerRadius = new CornerRadius(10),
                BorderBrush = Brushes.LightGray,
                BorderThickness = new Thickness(1)
            };

            var stack = new StackPanel();
            var imageContainer = new Border
            {
                Height = 100,
                Background = Brushes.LightGray,
                CornerRadius = new CornerRadius(10, 10, 0, 0)
            };

            var imagePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", product.ImagePath);

            if (File.Exists(imagePath))
            {
                var image = new Image
                {
                    Source = new BitmapImage(new Uri(imagePath)),
                    Stretch = Stretch.Uniform
                };
                imageContainer.Child = image;
            }
            else
            {
                imageContainer.Child = new TextBlock
                {
                    Text = "",
                    FontSize = 40,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                };
            }

            stack.Children.Add(imageContainer);

            stack.Children.Add(new TextBlock
            {
                Text = product.Name,
                Margin = new Thickness(10, 5, 10, 0),
                FontWeight = FontWeights.Bold,
                TextAlignment = TextAlignment.Center,
                TextWrapping = TextWrapping.Wrap
            });

            stack.Children.Add(new TextBlock
            {
                Text = $"{product.Price} ₽",
                Foreground = Brushes.Green,
                FontSize = 16,
                FontWeight = FontWeights.Bold,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 5, 0, 0)
            });

            var button = new Button
            {
                Content = "В корзину",
                Margin = new Thickness(10),
                Background = new BrushConverter().ConvertFromString("#FF6B8E23") as Brush,
                Foreground = Brushes.White,
                Padding = new Thickness(5),
                Tag = product
            };

            button.Click += (s, e) =>
            {
                var btn = s as Button;
                Cart.AddProduct((Product)btn.Tag);
                UpdateCartCounter();
                MessageBox.Show($"Добавлено: {((Product)btn.Tag).Name}", "Корзина");
            };

            stack.Children.Add(button);
            card.Child = stack;

            return card;
        }

        private void UpdateCartCounter()
        {
            if (Application.Current.MainWindow is MainWindow mainWindow)
            {
                mainWindow.CartBtn.Content = $"Корзина ({Cart.GetItemsCount()})";
            }
        }
    }
}