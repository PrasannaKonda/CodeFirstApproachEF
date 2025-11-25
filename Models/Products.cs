using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace CodeFirstEF.Models
{
    public class Products
    {
        [Key]
        [DisplayName("Product Id")]
        public int ProductId { get; set; }

        [Required(ErrorMessage ="Product Name is required")]
        [DisplayName("Product Name")]
        public string ProductName { get; set; }

        [Required(ErrorMessage ="Price is required")]
        public decimal Price { get; set; }

        [Required(ErrorMessage ="Quantity is required")]
        public int Quantity { get; set; }
        public string Remarks { get; set; }
    }
}
