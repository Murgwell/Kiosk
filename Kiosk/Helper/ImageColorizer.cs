using System.Drawing;
using System.Drawing.Imaging;

namespace Kiosk.Helpers
{
    public static class ImageColorizer
    {
        public static Bitmap RecolorImage(Bitmap original, Color newColor)
        {
            float r = newColor.R / 255f;
            float g = newColor.G / 255f;
            float b = newColor.B / 255f;

            ColorMatrix colorMatrix = new ColorMatrix(new float[][]
            {
                new float[] { r, 0, 0, 0, 0 },
                new float[] { 0, g, 0, 0, 0 },
                new float[] { 0, 0, b, 0, 0 },
                new float[] { 0, 0, 0, 1, 0 },
                new float[] { 0, 0, 0, 0, 1 }
            });

            ImageAttributes attributes = new ImageAttributes();
            attributes.SetColorMatrix(colorMatrix);

            Bitmap result = new Bitmap(original.Width, original.Height);
            using (Graphics gp = Graphics.FromImage(result))
            {
                gp.DrawImage(original, new Rectangle(0, 0, original.Width, original.Height),
                    0, 0, original.Width, original.Height, GraphicsUnit.Pixel, attributes);
            }

            return result;
        }
    }
}
