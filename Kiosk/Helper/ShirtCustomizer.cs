using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Kiosk.Helpers
{
    public class ShirtCustomizer
    {
        public Bitmap BaseShirt { get; private set; }
        public Color CurrentColor { get; private set; } = Color.White;
        public List<Image> Stickers { get; private set; } = new List<Image>();
        public string CurrentStickerName { get; private set; } = "None";

        public PictureBox ShirtPictureBox { get; set; }

        public float StickerVerticalFactor { get; set; } = 0.35f;
        public float StickerScale { get; set; } = 1.0f;

        public ShirtCustomizer(Bitmap baseShirt, PictureBox shirtPictureBox)
        {
            BaseShirt = baseShirt;
            ShirtPictureBox = shirtPictureBox;
        }

        public void SetColor(Color color)
        {
            CurrentColor = color;
            RedrawShirt();
        }

        public void SetSticker(Image sticker, string stickerName)
        {
            Stickers.Clear();
            Stickers.Add(sticker);
            CurrentStickerName = stickerName ?? "None";
            RedrawShirt();
        }

        public void ClearStickers()
        {
            Stickers.Clear();
            CurrentStickerName = "None";
            RedrawShirt();
        }

        public void Reset(Bitmap newBaseShirt, Color defaultColor)
        {
            BaseShirt = newBaseShirt;
            CurrentColor = defaultColor;
            ClearStickers();
        }

        private void RedrawShirt()
        {
            if (BaseShirt == null || ShirtPictureBox == null)
                return;

            Bitmap tintedShirt = TintImage(BaseShirt, CurrentColor);

            using (Graphics g = Graphics.FromImage(tintedShirt))
            {
                foreach (var s in Stickers)
                {
                    int baseWidth = 80;
                    int baseHeight = 80;
                    int stickerWidth = (int)(baseWidth * StickerScale);
                    int stickerHeight = (int)(baseHeight * StickerScale);

                    int x = (tintedShirt.Width - stickerWidth) / 2;
                    int y = (int)((tintedShirt.Height - stickerHeight) * StickerVerticalFactor);

                    var cm = new System.Drawing.Imaging.ColorMatrix { Matrix33 = 0.8f };
                    var attr = new System.Drawing.Imaging.ImageAttributes();
                    attr.SetColorMatrix(cm, System.Drawing.Imaging.ColorMatrixFlag.Default, System.Drawing.Imaging.ColorAdjustType.Bitmap);

                    g.DrawImage(s, new Rectangle(x, y, stickerWidth, stickerHeight),
                        0, 0, s.Width, s.Height, GraphicsUnit.Pixel, attr);
                }
            }

            ShirtPictureBox.Image = tintedShirt;
        }

        private Bitmap TintImage(Bitmap original, Color color)
        {
            Bitmap tinted = new Bitmap(original.Width, original.Height);
            using (Graphics g = Graphics.FromImage(tinted))
            {
                float r = color.R / 255f;
                float gC = color.G / 255f;
                float b = color.B / 255f;

                var cm = new System.Drawing.Imaging.ColorMatrix(new float[][]
                {
                new float[] { r, 0, 0, 0, 0 },
                new float[] { 0, gC, 0, 0, 0 },
                new float[] { 0, 0, b, 0, 0 },
                new float[] { 0, 0, 0, 1, 0 },
                new float[] { 0, 0, 0, 0, 1 }
                });

                var attributes = new System.Drawing.Imaging.ImageAttributes();
                attributes.SetColorMatrix(cm);

                g.DrawImage(original, new Rectangle(0, 0, original.Width, original.Height),
                    0, 0, original.Width, original.Height, GraphicsUnit.Pixel, attributes);
            }
            return tinted;
        }
    }

}