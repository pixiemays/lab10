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
            LList.ItemsSource = lang2Entities.GetContext().Service.ToList();
        }

        private void EditProductButton(object sender, RoutedEventArgs e)
        {
            throw new System.NotImplementedException();
        }

        private void AddProductButton(object sender, RoutedEventArgs e)
        {
            throw new System.NotImplementedException();
        }

        private void ReloadProducts(object sender, RoutedEventArgs e)
        {
            throw new System.NotImplementedException();
        }
    }
}