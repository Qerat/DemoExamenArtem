using DemoExamUI.ClassesForAll;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Data.Entity;


namespace DemoExamUI
{
    /// <summary>
    /// Логика взаимодействия для PurchasesPage.xaml
    /// </summary>
    public partial class PurchasesPage : Page
    {
        public PurchasesPage()
        {
            InitializeComponent();
            DGridPurchases.ItemsSource = demoexamEntities.GetContext().partner_products_.Include(p => p.products_).Include(p => p.partners_).ToList();
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            var selectedItem = (sender as Button).DataContext as partner_products_;
            var context = demoexamEntities.GetContext();
            var loadedItem = context.partner_products_.Include(p => p.products_).FirstOrDefault(p => p.partner_products_ID == selectedItem.partner_products_ID);
            Manager.MainFrame.Navigate(new AddEditPage(loadedItem));
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            Manager.MainFrame.Navigate(new AddEditPage(null));
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            var purchasesForRemoving = DGridPurchases.SelectedItems.Cast<partner_products_>().ToList();
            if (MessageBox.Show($"Вы точно хотите удалить следущие {purchasesForRemoving.Count()} элементов?", "Внимание!",
                    MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    demoexamEntities.GetContext().partner_products_.RemoveRange(purchasesForRemoving);
                    demoexamEntities.GetContext().SaveChanges();
                    MessageBox.Show("Данные удалены!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message.ToString());
                }
            }
        }

        private void Page_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (Visibility == Visibility.Visible)
            {
                demoexamEntities.GetContext().ChangeTracker.Entries().ToList().ForEach(p => p.Reload());
                DGridPurchases.ItemsSource = demoexamEntities.GetContext().partner_products_.Include(p => p.products_).Include(p => p.partners_).ToList();
            }
        }
    }
}
