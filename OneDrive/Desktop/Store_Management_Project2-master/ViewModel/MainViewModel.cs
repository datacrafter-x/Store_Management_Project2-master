using System.Windows.Input;

namespace Store_Management_Project2.ViewModel
{
    public class MainViewModel : BaseViewModel
    {
        // المتحكم في الشاشة الكبيرة (إما صفحة الـ Login بالكامل أو شاشة الـ Dashboard بالكامل)
        private object _currentViewModel;
        public object CurrentViewModel
        {
            get => _currentViewModel;
            set { _currentViewModel = value; OnPropertyChanged(); }
        }

        // المتحكم في الصفحات الداخلية المتغيرة بجانب الـ Side Bar
        private object _currentSubViewModel;
        public object CurrentSubViewModel
        {
            get => _currentSubViewModel;
            set { _currentSubViewModel = value; OnPropertyChanged(); }
        }

        // تعريف الـ Commands لجميع أزرار التنقل والـ Logout
        public ICommand ShowHomeCommand { get; set; }
        public ICommand NavigateToProductsCommand { get; set; }
        public ICommand ShowSalesCommand { get; set; }
        public ICommand ShowOperationsCommand { get; set; }
        public ICommand ShowEmployeesCommand { get; set; }
        public ICommand ShopCommand { get; set; }
        public ICommand LogoutCommand { get; set; }

        public MainViewModel()
        {
            // ربط كل Command بالـ Method المسؤولة عنها
            ShowHomeCommand = new RelayCommand(ExecuteShowHome);
            NavigateToProductsCommand = new RelayCommand(ExecuteNavigateToProducts);
            ShowSalesCommand = new RelayCommand(ExecuteShowSales);
            ShowOperationsCommand = new RelayCommand(ExecuteShowOperations);
            ShowEmployeesCommand = new RelayCommand(ExecuteShowEmployees);
            ShopCommand = new RelayCommand(ExecuteShop);
            LogoutCommand = new RelayCommand(ExecuteLogout);

            // 1. تشغيل صفحة الـ Login أولاً كشاشة رئيسية تملأ النافذة
            CurrentViewModel = new LoginViewModel(new RelayCommand(ExecuteLoginSuccess));
        }

        private void ExecuteLoginSuccess(object parameter)
        {
            // 2. عند نجاح تسجيل الدخول، تظهر شاشة الـ Dashboard (الـ MainViewModel نفسه اللي شايل الـ Side Bar)
            CurrentViewModel = this;

            // فتح صفحة الـ Home أو المنتجات تلقائياً كأول صفحة بعد الدخول (هنا خليناها تفتح المنتجات)
            CurrentSubViewModel = new ProductsViewModel();
        }

        // وظائف التنقل بين الصفحات الداخلية:
        private void ExecuteShowHome(object parameter)
        {
            CurrentSubViewModel = new HomeViewModel();
        }

        private void ExecuteNavigateToProducts(object parameter)
        {
            CurrentSubViewModel = new ProductsViewModel();
        }

        private void ExecuteShowSales(object parameter)
        {
            CurrentSubViewModel = new SalesTerminalViewModel();
        }

        private void ExecuteShowOperations(object parameter)
        {
            CurrentSubViewModel = new TransactionsViewModel();
        }

        private void ExecuteShowEmployees(object parameter)
        {
            CurrentSubViewModel = new EmployeesViewModel();
        }

        private void ExecuteShop(object parameter)
        {
            CurrentSubViewModel = new ShopViewModel();
        }

        private void ExecuteLogout(object parameter)
        {
            // عند تسجيل الخروج، نعود لشاشة الـ Login بالكامل وتختفي القائمة الجانبية
            CurrentViewModel = new LoginViewModel(new RelayCommand(ExecuteLoginSuccess));
        }
    }
}