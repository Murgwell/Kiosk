namespace Kiosk.Models
{
    public class CartItem
    {
        public int UserId { get; set; }
        public string Category { get; set; }      // T-Shirt, Sweater, Dress
        public string ColorName { get; set; }     // Light Blue, White, etc.
        public string StickerName { get; set; }   // Happy, Heart, Triangle
        public int Quantity { get; set; } = 1;
    }

}
