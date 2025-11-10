using Kiosk.Models;
using Kiosk.Repositories;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Kiosk.Helpers
{
    public class CartManager
    {
        private readonly CartRepository cartRepo;
        private readonly ListBox cartListBox;
        private int hoverIndex = -1;
        private Rectangle xRect = Rectangle.Empty;

        public CartManager(CartRepository repo, ListBox listBox)
        {
            cartRepo = repo;
            cartListBox = listBox;

            cartListBox.DrawMode = DrawMode.OwnerDrawFixed;
            cartListBox.ItemHeight = 24;

            cartListBox.DrawItem += CartListBox_DrawItem;
            cartListBox.MouseDown += CartListBox_MouseDown;
            cartListBox.MouseMove += CartListBox_MouseMove;
            cartListBox.MouseLeave += CartListBox_MouseLeave;
        }

        public void RefreshCart()
        {
            cartListBox.Items.Clear();
            var items = cartRepo.GetUserCart(Session.UserId);

            string[] categoryOrder = { "T-Shirt", "Sweater", "Dress" };

            Dictionary<string, int> colorOrder = new Dictionary<string, int>
            {
                { "White", 0 }, { "Light Blue", 1 }, { "Blue", 2 },
                { "Dark Blue", 3 }, { "Navy", 4 }, { "Custom", 5 }
            };

            Dictionary<string, int> stickerOrder = new Dictionary<string, int>
            {
                { "None", 0 }, { "Happy Sticker", 1 }, { "Red Heart Sticker", 2 },
                { "Blue Triangle Sticker", 3 }, { "Custom Sticker", 4 }
            };

            foreach (var cat in categoryOrder)
            {
                var catItems = items
                    .Where(i => i.Category == cat)
                    .OrderBy(i => colorOrder.ContainsKey(i.ColorName) ? colorOrder[i.ColorName] : int.MaxValue)
                    .ThenBy(i => stickerOrder.ContainsKey(i.StickerName) ? stickerOrder[i.StickerName] : int.MaxValue);

                if (!catItems.Any()) continue;

                cartListBox.Items.Add(cat); // Category header

                foreach (var item in catItems)
                {
                    // Color row
                    cartListBox.Items.Add(new ListBoxItemWrapper
                    {
                        DisplayText = $" -> {item.ColorName} x{item.Quantity}",
                        CartItem = item,
                        IsColorRow = true
                    });

                    // Sticker row
                    if (!string.IsNullOrEmpty(item.StickerName) && item.StickerName != "None")
                    {
                        cartListBox.Items.Add(new ListBoxItemWrapper
                        {
                            DisplayText = $"    -> {item.StickerName}",
                            CartItem = item,
                            IsColorRow = false
                        });
                    }
                }
            }
        }

        public class ListBoxItemWrapper
        {
            public string DisplayText { get; set; }
            public CartItem CartItem { get; set; }
            public bool IsColorRow { get; set; } // only color rows get X
            public override string ToString() => DisplayText;
        }

        private void CartListBox_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;
            e.DrawBackground();

            var wrapper = cartListBox.Items[e.Index] as ListBoxItemWrapper;
            string text = wrapper?.DisplayText ?? cartListBox.Items[e.Index].ToString();
            bool isCategory = wrapper == null;

            Font font = isCategory ? new Font(e.Font, FontStyle.Bold) : e.Font;
            using (SolidBrush brush = new SolidBrush(e.ForeColor))
            {
                e.Graphics.DrawString(text, font, brush, e.Bounds.Left + 5, e.Bounds.Top + 4);

                if (wrapper != null && wrapper.IsColorRow)
                {
                    // Draw X button
                    int size = 16;
                    xRect = new Rectangle(e.Bounds.Right - size - 5, e.Bounds.Top + (e.Bounds.Height - size) / 2, size, size);
                    Color xColor = (e.Index == hoverIndex) ? Color.DarkRed : Color.Red;
                    using (SolidBrush b = new SolidBrush(xColor))
                    {
                        e.Graphics.FillRectangle(b, xRect);
                        e.Graphics.DrawString("X", new Font("Arial", 8, FontStyle.Bold), Brushes.White, xRect);
                    }
                }
            }

            e.DrawFocusRectangle();
        }

        private void CartListBox_MouseDown(object sender, MouseEventArgs e)
        {
            int index = cartListBox.IndexFromPoint(e.Location);
            if (index < 0) return;

            var wrapper = cartListBox.Items[index] as ListBoxItemWrapper;
            if (wrapper == null || !wrapper.IsColorRow) return;

            // Only delete if X clicked
            if (xRect.Contains(e.Location))
            {
                cartRepo.RemoveCompletely(wrapper.CartItem);
                RefreshCart();
            }
        }

        private void CartListBox_MouseMove(object sender, MouseEventArgs e)
        {
            int index = cartListBox.IndexFromPoint(e.Location);
            if (index != hoverIndex)
            {
                hoverIndex = index;
                cartListBox.Invalidate();
            }
        }

        private void CartListBox_MouseLeave(object sender, EventArgs e)
        {
            hoverIndex = -1;
            cartListBox.Invalidate();
        }
    }
}
