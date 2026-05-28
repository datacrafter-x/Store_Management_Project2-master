using System.Collections.ObjectModel;
using Store_Management_Project2.Model;

namespace Store_Management_Project2.ViewModel
{
    public class SalesTerminalViewModel : BaseViewModel
    {
        public ObservableCollection<Product> Products { get; set; }

        public SalesTerminalViewModel()
        {
            Products = new ObservableCollection<Product>();
            
        }
    }
}
