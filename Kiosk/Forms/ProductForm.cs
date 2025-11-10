using Kiosk.Models;
using Kiosk.Repositories;
using Kiosk.Helpers;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Kiosk
{
    public partial class ProductForm : Form
    {
        private PictureBox pbSticker1, pbSticker2, pbSticker3;
        private ShirtCustomizer customizer;
        private CartManager cartManager;
        private List<Category> categories;
        private List<PictureBox> colorBoxes = new List<PictureBox>();
        private string selectedCategory = "T-Shirt";
        private PictureBox selectedColorBox = null;
        private PictureBox selectedStickerBox = null;
        private Button selectedCategoryButton = null;


        public ProductForm()
        {   
            InitializeComponent();
            InitializeCategories();

            SetupCustomizerUI();
            LoadCategories();

            // Setup Cart Manager
            cartManager = new CartManager(new CartRepository(), cartListBox);
            cartManager.RefreshCart();

            categoryPanel.Resize += CategoryPanel_Resize;
        }

        private void InitializeCategories()
        {
            categories = new List<Category>
    {
        new Category { CategoryName = "T-Shirt" },
        new Category { CategoryName = "Sweater" },
        new Category { CategoryName = "Dress" }
    };
        }

        private void LoadCategories()
        {
            categoryPanel.Controls.Clear();
            List<Button> buttons = new List<Button>();

            foreach (var category in categories)
            {
                Button btn = new Button
                {
                    Text = category.CategoryName,
                    Width = 120,
                    Height = 40
                };

                btn.Click += (s, e) =>
                {
                    SetCategory((Button)s);
                };

                categoryPanel.Controls.Add(btn);
                buttons.Add(btn);
            }

            CenterCategoryButtons(buttons);

            // Default selection: first button (T-Shirt)
            Button defaultBtn = buttons.First();
            SetCategory(defaultBtn, isStartup: true);
        }

        // Helper method to centralize category switching
        private void SetCategory(Button btn, bool isStartup = false)
        {
            // Update highlight for all buttons
            foreach (var control in categoryPanel.Controls.OfType<Button>())
            {
                if (control == btn)
                {
                    control.BackColor = Color.LightGray; // selected
                }
                else
                {
                    // Keep default category highlighted only on startup
                    if (isStartup && control.Text == "T-Shirt")
                        control.BackColor = Color.LightGray;
                    else
                        control.BackColor = SystemColors.Control; // unselected
                }
            }

            // Update selected button reference
            selectedCategoryButton = btn;

            // Update selected category text
            selectedCategory = btn.Text;

            // Update customizer base
            Bitmap newBase;
            switch (btn.Text)
            {
                case "T-Shirt":
                    newBase = Properties.Resources.shirt_base;
                    break;
                case "Sweater":
                    newBase = Properties.Resources.sweater_base;
                    break;
                case "Dress":
                    newBase = Properties.Resources.dress_base;
                    break;
                default:
                    newBase = Properties.Resources.shirt_base;
                    break;
            }

            customizer.StickerVerticalFactor = btn.Text == "Dress" ? 0.1f : 0.35f;
            customizer.StickerScale = btn.Text == "Dress" ? 0.6f : 1.0f;

            // Reset shirt + default color
            Color defaultColor = colorBoxes.First().BackColor;
            customizer.Reset(newBase, defaultColor);

            // Reset color highlight
            if (selectedColorBox != null)
                selectedColorBox.BorderStyle = BorderStyle.FixedSingle;
            selectedColorBox = colorBoxes.First();
            selectedColorBox.BorderStyle = BorderStyle.Fixed3D;

            // Reset sticker highlight
            if (selectedStickerBox != null)
            {
                selectedStickerBox.BorderStyle = BorderStyle.FixedSingle;
                selectedStickerBox = null;
            }
        }


        private void SetupCustomizerUI()
        {
            int shirtWidth = 350;
            int shirtHeight = 350;
            int shirtLeft = (productPanel.Width / 2) - (shirtWidth / 2);
            int shirtTop = 80;

            // Shirt PictureBox
            PictureBox pbShirt = new PictureBox
            {
                SizeMode = PictureBoxSizeMode.Zoom,
                Width = shirtWidth,
                Height = shirtHeight,
                Left = shirtLeft,
                Top = shirtTop
            };
            productPanel.Controls.Add(pbShirt);

            // Initialize ShirtCustomizer with default shirt
            customizer = new ShirtCustomizer(Properties.Resources.shirt_base, pbShirt);
            selectedCategory = "T-Shirt";

            // Color selectors
            Color[] shades = {
                Color.White,
                Color.FromArgb(200,220,255),
                Color.FromArgb(135,175,255),
                Color.FromArgb(80,130,255),
                Color.FromArgb(40,80,200)
            };

            int colorBoxSize = 35;
            int spacing = 10;
            int totalHeight = shades.Length * colorBoxSize + (shades.Length - 1) * spacing;
            int startY = shirtTop + (shirtHeight - totalHeight) / 2;
            int colorLeft = shirtLeft - colorBoxSize - 20;

            for (int i = 0; i < shades.Length; i++)
            {
                var colorBox = new PictureBox
                {
                    Width = colorBoxSize,
                    Height = colorBoxSize,
                    BackColor = shades[i],
                    Left = colorLeft,
                    Top = startY + i * (colorBoxSize + spacing),
                    BorderStyle = BorderStyle.FixedSingle,
                    Cursor = Cursors.Hand
                };
                colorBox.Click += (s, e) =>
                {
                    if (selectedColorBox != null)
                        selectedColorBox.BorderStyle = BorderStyle.FixedSingle;

                    selectedColorBox = (PictureBox)s;
                    selectedColorBox.BorderStyle = BorderStyle.Fixed3D;

                    customizer.SetColor(selectedColorBox.BackColor);
                };

                productPanel.Controls.Add(colorBox);
                colorBoxes.Add(colorBox);

                productPanel.Controls.Add(colorBox);
                selectedColorBox = colorBoxes.First();
                selectedColorBox.BorderStyle = BorderStyle.Fixed3D;
                customizer.SetColor(colorBoxes.First().BackColor);
            }


            // Stickers
            int stickerLeft = shirtLeft + shirtWidth + 20;
            pbSticker1 = CreateSticker(Properties.Resources.sticker1, stickerLeft, shirtTop + 70, "Happy Sticker");
            pbSticker2 = CreateSticker(Properties.Resources.sticker2, stickerLeft, shirtTop + 150, "Red Heart Sticker");
            pbSticker3 = CreateSticker(Properties.Resources.sticker3, stickerLeft, shirtTop + 230, "Blue Triangle Sticker");
    

            Button addToCartBtn = new Button
            {
                Text = "Add to Cart",
                Width = 120,
                Height = 40,
                Left = pbShirt.Left + (pbShirt.Width - 120) / 2,
                Top = pbShirt.Bottom + 20
            };
            addToCartBtn.Click += AddToCartBtn_Click;
            productPanel.Controls.Add(addToCartBtn);

        }

        private PictureBox CreateSticker(Image img, int x, int y, string name)
        {
            var pb = new PictureBox
            {
                Image = img,
                SizeMode = PictureBoxSizeMode.Zoom,
                Width = 60,
                Height = 60,
                Left = x,
                Top = y,
                Cursor = Cursors.Hand,
                Tag = name,
                BorderStyle = BorderStyle.FixedSingle // default border
            };

            pb.Click += (s, e) =>
            {
                // Remove highlight from previous selection
                if (selectedStickerBox != null)
                    selectedStickerBox.BorderStyle = BorderStyle.FixedSingle;

                // Highlight current selection
                selectedStickerBox = pb;
                selectedStickerBox.BorderStyle = BorderStyle.Fixed3D;

                // Set sticker in customizer
                customizer.SetSticker(pb.Image, pb.Tag.ToString());
            };

            productPanel.Controls.Add(pb);
            return pb;
        }

        private void AddToCartBtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedCategory))
            {
                MessageBox.Show("Please select a category first.");
                return;
            }

            string colorName = GetColorName(customizer.CurrentColor);
            string stickerName = customizer.CurrentStickerName ?? "None";

            var item = new CartItem
            {
                UserId = Session.UserId,
                Category = selectedCategory,
                ColorName = colorName,
                StickerName = stickerName
            };

            var repo = new CartRepository();
            repo.AddOrIncrement(item);

            cartManager.RefreshCart();
        }
            
        private void CheckoutBtn_Click(object sender, EventArgs e)
        {
            var repo = new CartRepository();
            var items = repo.GetUserCart(Session.UserId);

            if (!items.Any())
            {
                MessageBox.Show("Your cart is empty!");
                return;
            }

            // Build summary string
            string summary = "You purchased:\n";

            foreach (var group in items
                     .GroupBy(i => i.Category)
                     .OrderBy(g => Array.IndexOf(new[] { "T-Shirt", "Sweater", "Dress" }, g.Key)))
            {
                summary += group.Key + ":\n";

                foreach (var item in group
                         .OrderBy(i => i.ColorName) // optional: use colorOrder dictionary if you want specific order
                         .ThenBy(i => i.StickerName)) // optional: use stickerOrder dictionary
                {
                    summary += $"  -> {item.ColorName} x{item.Quantity}\n";

                    if (!string.IsNullOrEmpty(item.StickerName) && item.StickerName != "None")
                        summary += $"      -> {item.StickerName}\n";
                }
            }

            MessageBox.Show(summary, "Checkout");

            // Clear all items from DB
            foreach (var item in items)
            {
                while (item.Quantity > 0)
                {
                    repo.DecrementOrRemove(item);
                    item.Quantity--; // keep local object in sync
                }
            }

            // Refresh ListBox
            cartManager.RefreshCart();
        }

        private void logoutBtn_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to logout?", "Confirm Logout", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                this.Hide();
                using (LoginPage loginPage = new LoginPage()) loginPage.ShowDialog();
                this.Close();
            }
        }

        private void exitBtn_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to exit?", "Confirm Exit", MessageBoxButtons.YesNo) == DialogResult.Yes)
                Application.Exit();
        }

        private void CenterCategoryButtons(List<Button> buttons)
        {
            if (!buttons.Any()) return;

            int spacing = 10;
            int totalWidth = buttons.Sum(b => b.Width) + spacing * (buttons.Count - 1);
            int startX = (categoryPanel.Width - totalWidth) / 2;
            int y = (categoryPanel.Height - buttons[0].Height) / 2;

            int x = startX;
            foreach (var btn in buttons)
            {
                btn.Location = new Point(x, y);
                x += btn.Width + spacing;
            }
        }

        private string GetColorName(Color color)
        {
            if (color == Color.White) return "White";
            if (color == Color.FromArgb(200, 220, 255)) return "Light Blue";
            if (color == Color.FromArgb(135, 175, 255)) return "Blue";
            if (color == Color.FromArgb(80, 130, 255)) return "Dark Blue";
            if (color == Color.FromArgb(40, 80, 200)) return "Navy";
            return "Custom";
        }

        private void cartListBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void CategoryPanel_Resize(object sender, EventArgs e)
        {
            CenterCategoryButtons(categoryPanel.Controls.OfType<Button>().ToList());
        }

        private void productPanel_Paint(object sender, PaintEventArgs e) { }
    }
}
