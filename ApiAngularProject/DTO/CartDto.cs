namespace ApiAngularProject.DTO
{
    public class AddCartItemDto
    {
        public int GiftId { get; set; }
        public int Quantity { get; set; }
    }

    public class UpdateCartItemQuantityDto
    {
        public int Quantity { get; set; }
    }
    public class CartItemResponseDto
    {
        public int CartItemId { get; set; }

        public int GiftId { get; set; }
        public string GiftName { get; set; }

        public decimal GiftPrice { get; set; }

        public int Quantity { get; set; }

        public decimal TotalPrice => GiftPrice * Quantity;
    }


    public class CartResponseDto
    {
        public int CartId { get; set; }

        public List<CartItemResponseDto> Items { get; set; }

        public decimal TotalCartPrice =>
            Items.Sum(i => i.TotalPrice);
    }

}
