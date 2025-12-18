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

namespace ZZZadanye.Pages
{

    public partial class PartnersPage : Page
    {
        public PartnersPage()
        {
            InitializeComponent();
            LoadPartners();
        }

        private void LoadPartners()
        {
            var Partners = DBEntities.GetContext().Partners.ToList();

            var currentPartners = Partners.Select(x => new
            {
                PartnerType = x.PartnerType.PartnerType1,
                x.ID,
                x.Name,
                x.Director,
                x.Phone,
                x.Rating,
                Discount = CalculateDiscount(x.PartnerProducts.Sum(s => (int?)s.Quantity) ?? 0)
            }).ToList();

            ListViewPartners.ItemsSource = currentPartners;
        }

        private string CalculateDiscount(int totalSales)
        {
            if (totalSales < 10000)
                return "0%";

            if (totalSales < 50000)
                return "5%";

            if (totalSales < 300000)
                return "10%";

            return "15%";
        }

        private void ButtonAdd_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddEditPartnerPage(null));
        }

        private void ListViewPartners_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (ListViewPartners.SelectedItem == null)
                return;

            dynamic selected = ListViewPartners.SelectedItem;
            int id = selected.ID;

            try
            {
                var context = DBEntities.GetContext();
                var item = context.Partners.FirstOrDefault(i => i.ID == id);

                if (item != null)
                {
                    NavigationService.Navigate(new AddEditPartnerPage(item));
                }
                else
                {
                    MessageBox.Show("Товар не найден", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при открытии товара: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
