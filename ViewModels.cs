namespace CenaTribute.Models
{
    public class CartViewModel
    {
        public Product Product { get; set; } = null!;
        public int Quantity { get; set; }
        public decimal Total { get; set; }
    }

    public class CheckoutViewModel
    {
        [System.ComponentModel.DataAnnotations.Required]
        [System.ComponentModel.DataAnnotations.StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [System.ComponentModel.DataAnnotations.Required]
        [System.ComponentModel.DataAnnotations.EmailAddress]
        public string Email { get; set; } = string.Empty;

        [System.ComponentModel.DataAnnotations.Required]
        public string Address { get; set; } = string.Empty;

        [System.ComponentModel.DataAnnotations.Required]
        public string City { get; set; } = string.Empty;

        [System.ComponentModel.DataAnnotations.Required]
        public string ZipCode { get; set; } = string.Empty;
    }
}

