using Kiosk.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;

namespace Kiosk.Repositories
{
    public class CartRepository
    {
        private readonly string connStr = ConfigurationManager.ConnectionStrings["Kiosk.Properties.Settings.KioskDBConnectionString"].ConnectionString;

        public void AddOrIncrement(CartItem item)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                SqlCommand check = new SqlCommand(
                    "SELECT Quantity FROM UserCart WHERE UserId=@u AND Category=@c AND ColorName=@color AND StickerName=@s", conn);
                check.Parameters.AddWithValue("@u", item.UserId);
                check.Parameters.AddWithValue("@c", item.Category);
                check.Parameters.AddWithValue("@color", item.ColorName);
                check.Parameters.AddWithValue("@s", item.StickerName);

                object result = check.ExecuteScalar();

                if (result == null)
                {
                    SqlCommand insert = new SqlCommand(
                        "INSERT INTO UserCart (UserId, Category, ColorName, StickerName, Quantity) VALUES (@u,@c,@color,@s,@q)", conn);
                    insert.Parameters.AddWithValue("@u", item.UserId);
                    insert.Parameters.AddWithValue("@c", item.Category);
                    insert.Parameters.AddWithValue("@color", item.ColorName);
                    insert.Parameters.AddWithValue("@s", item.StickerName);
                    insert.Parameters.AddWithValue("@q", item.Quantity);
                    insert.ExecuteNonQuery();
                }
                else
                {
                    int newQty = (int)result + item.Quantity;
                    SqlCommand update = new SqlCommand(
                        "UPDATE UserCart SET Quantity=@q WHERE UserId=@u AND Category=@c AND ColorName=@color AND StickerName=@s", conn);
                    update.Parameters.AddWithValue("@u", item.UserId);
                    update.Parameters.AddWithValue("@c", item.Category);
                    update.Parameters.AddWithValue("@color", item.ColorName);
                    update.Parameters.AddWithValue("@s", item.StickerName);
                    update.Parameters.AddWithValue("@q", newQty);
                    update.ExecuteNonQuery();
                }
            }
        }
        public void DecrementOrRemove(CartItem item)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                // Decrement quantity for the matching combination
                SqlCommand update = new SqlCommand(
                    "UPDATE UserCart SET Quantity = Quantity - 1 " +
                    "WHERE UserId=@u AND Category=@c AND ColorName=@color AND StickerName=@s", conn);
                update.Parameters.AddWithValue("@u", item.UserId);
                update.Parameters.AddWithValue("@c", item.Category);
                update.Parameters.AddWithValue("@color", item.ColorName);
                update.Parameters.AddWithValue("@s", item.StickerName);
                update.ExecuteNonQuery();

                // Remove rows where quantity <= 0
                SqlCommand delete = new SqlCommand(
                    "DELETE FROM UserCart WHERE Quantity <= 0", conn);
                delete.ExecuteNonQuery();
            }
        }

        public List<CartItem> GetUserCart(int userId)
        {
            var items = new List<CartItem>();

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(
                    "SELECT Category, ColorName, StickerName, Quantity FROM UserCart WHERE UserId=@id", conn);
                cmd.Parameters.AddWithValue("@id", userId);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        items.Add(new CartItem
                        {
                            UserId = userId,
                            Category = reader["Category"].ToString(),
                            ColorName = reader["ColorName"].ToString(),
                            StickerName = reader["StickerName"].ToString(),
                            Quantity = Convert.ToInt32(reader["Quantity"])
                        });
                    }
                }
            }

            return items;
        }

        public void RemoveCompletely(CartItem item)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                SqlCommand delete = new SqlCommand(
                    "DELETE FROM UserCart WHERE UserId=@u AND Category=@c AND ColorName=@color AND StickerName=@s", conn);
                delete.Parameters.AddWithValue("@u", item.UserId);
                delete.Parameters.AddWithValue("@c", item.Category);
                delete.Parameters.AddWithValue("@color", item.ColorName);
                delete.Parameters.AddWithValue("@s", item.StickerName);
                delete.ExecuteNonQuery();
            }
        }

    }
}