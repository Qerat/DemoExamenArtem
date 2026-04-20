using DemoExamUI.ClassesForAll;
using System;
using System.Collections.Generic;
using System.Data.Entity;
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


namespace DemoExamUI
{
    /// <summary>
    /// Логика взаимодействия для AddEditPage.xaml
    /// </summary>
     public partial class AddEditPage : Page
     {
        private partner_products_ _currentPurchase = new partner_products_();
        public AddEditPage(partner_products_ selectedPurchase)
        {
            InitializeComponent();
            if (selectedPurchase != null)
                _currentPurchase = selectedPurchase;
            DataContext = selectedPurchase;
            ComboProducts.ItemsSource = demoexamEntities.GetContext().products_.ToList();
            ComboPartners.ItemsSource = demoexamEntities.GetContext().partners_.ToList();
        }


        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder erros = new StringBuilder();
            if (_currentPurchase.products_ == null)
                erros.AppendLine("Выберите продукт");
            if (_currentPurchase.partners_ == null)
                erros.AppendLine("Выберите парнёра");
            if (_currentPurchase.product_count <= 0)
                erros.AppendLine("Цена должна быть < 0");
            if (_currentPurchase.sale_date == null)
                erros.AppendLine("Выберите дату");
            if (erros.Length > 0)
            {
                MessageBox.Show(erros.ToString());
                return;
            }
            if (demoexamEntities.GetContext().Entry(_currentPurchase).State == EntityState.Detached)
            {
                demoexamEntities.GetContext().partner_products_.Add(_currentPurchase);
            }
            try
            {
                demoexamEntities.GetContext().SaveChanges();
                MessageBox.Show("Данные сохранены");
                Manager.MainFrame.GoBack();
            }
            catch (Exception ex)
            {
                string errorMessage = "Ошибка: " + ex.Message;
                while (ex.InnerException != null)
                {
                    ex = ex.InnerException;
                    errorMessage += "\nInnerException: " + ex.Message;
                }
                MessageBox.Show(errorMessage);
            }
        }
     }
}
