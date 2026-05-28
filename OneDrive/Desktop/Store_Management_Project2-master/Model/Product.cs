using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Store_Management_Project2.ViewModel; 

namespace Store_Management_Project2.Model
{
    public class Product : BaseViewModel 
    {
        private int _productId;
        private string _name;
        private string _sku;
        private decimal _price;
        private int _stockQuantity;
        private int _lowStockThreshold;

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ProductId
        {
            get => _productId;
            set { _productId = value; OnPropertyChanged(); }
        }

        public string Name
        {
            get => _name;
            set { _name = value; OnPropertyChanged(); }
        }

        public string SKU
        {
            get => _sku;
            set { _sku = value; OnPropertyChanged(); }
        }

        public decimal Price
        {
            get => _price;
            set { _price = value; OnPropertyChanged(); }
        }

        public int StockQuantity
        {
            get => _stockQuantity;
            set { _stockQuantity = value; OnPropertyChanged(); }
        }

        public int LowStockThreshold
        {
            get => _lowStockThreshold;
            set { _lowStockThreshold = value; OnPropertyChanged(); }
        }
    }
}