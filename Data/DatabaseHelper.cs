using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Windows;
using MotiMoti.Models;

namespace MotiMoti.Data
{
    public static class DatabaseHelper
    {
        private static readonly string ConnectionString =
        @"Server=(localdb)\MSSQLLocalDB;Database=MochiShop;Trusted_Connection=True;TrustServerCertificate=True;";

        public static List<Product> GetProducts()
        {
            var products = new List<Product>();

            try
            {
                using (var connection = new SqlConnection(ConnectionString))
                {
                    connection.Open();

                    using (var command = new SqlCommand("SELECT Id, Name, Price, ImagePath FROM Products", connection))
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            products.Add(new Product
                            {
                                Id = reader.GetInt32(0),
                                Name = reader.GetString(1),
                                Price = reader.GetDecimal(2),
                                ImagePath = reader.GetString(3)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки товаров: {ex.Message}", "Ошибка");
            }

            return products;
        }

        public static bool SaveOrder(string fullName, string email, string address, List<CartItem> items)
        {
            if (!items.Any())
            {
                MessageBox.Show("Нет товаров в заказе", "Ошибка");
                return false;
            }

            try
            {
                using (var connection = new SqlConnection(ConnectionString))
                {
                    connection.Open();

                    var totalPrice = items.Sum(item => item.Total);

                    var orderQuery = @"
                        INSERT INTO Orders (FullName, Email, Address, TotalPrice, CreatedAt) 
                        VALUES (@FullName, @Email, @Address, @TotalPrice, GETDATE());
                        SELECT SCOPE_IDENTITY();";

                    int orderId;
                    using (var cmd = new SqlCommand(orderQuery, connection))
                    {
                        cmd.Parameters.AddWithValue("@FullName", fullName);
                        cmd.Parameters.AddWithValue("@Email", email);
                        cmd.Parameters.AddWithValue("@Address", address);
                        cmd.Parameters.AddWithValue("@TotalPrice", totalPrice);
                        orderId = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    var itemQuery = "INSERT INTO OrderItems (OrderId, ProductId, Qty) VALUES (@OrderId, @ProductId, @Qty)";

                    foreach (var item in items)
                    {
                        using (var cmd = new SqlCommand(itemQuery, connection))
                        {
                            cmd.Parameters.AddWithValue("@OrderId", orderId);
                            cmd.Parameters.AddWithValue("@ProductId", item.Product.Id);
                            cmd.Parameters.AddWithValue("@Qty", item.Quantity);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show($"Заказ №{orderId} сохранен. Сумма: {totalPrice} ₽", "Заказ оформлен");
                    return true;
                }
            }
            catch (SqlException sqlEx)
            {
                string error = sqlEx.Message.Contains("Invalid object name")
                    ? "Таблицы не найдены в базе данных"
                    : sqlEx.Message;

                MessageBox.Show($"Ошибка SQL: {error}", "Ошибка БД");
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения заказа: {ex.Message}", "Ошибка");
                return false;
            }
        }
    }
}