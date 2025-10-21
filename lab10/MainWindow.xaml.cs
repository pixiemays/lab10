using System.Linq;
using System.Windows;

namespace lab10
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow
    {
        public MainWindow()
        {
            InitializeComponent();
            LoadProducts();
        }
        
        private void LoadProducts()
        {
            LList.ItemsSource = lang2Entities.GetContext().Service.ToList();
        }

        private void EditProductButton(object sender, RoutedEventArgs e)
        {
            var button = sender as System.Windows.Controls.Button;
            if (button?.Tag is Service service)
            {
                AddEditWindow addEditWindow = new AddEditWindow(service);
                addEditWindow.ShowDialog();
                ReloadProducts(null, null);
            }
        }

        private void AddProductButton(object sender, RoutedEventArgs e)
        {
            AddEditWindow addEditWindow = new AddEditWindow();
            addEditWindow.Show();
        }

        private void ReloadProducts(object sender, RoutedEventArgs e)
        {
            lang2Entities.ResetContext();
            LoadProducts();
        }
    }
}