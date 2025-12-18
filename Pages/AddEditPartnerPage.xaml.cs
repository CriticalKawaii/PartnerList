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
    public partial class AddEditPartnerPage : Page
    {
        private Partner _currentPartner = new Partner();
        public AddEditPartnerPage(Partner selectedPartner)
        {
            InitializeComponent();
            if (selectedPartner != null)
                _currentPartner = selectedPartner;

            DataContext = _currentPartner;

            TypeComboBox.ItemsSource = DBEntities.GetContext().PartnerTypes.ToList(); 
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder errors = new StringBuilder();

            if (string.IsNullOrWhiteSpace(_currentPartner.Name.ToString()))
                errors.AppendLine("Укажите наименование!");
            if (string.IsNullOrWhiteSpace(_currentPartner.PartnerTypeID.ToString()))
                errors.AppendLine("Укажите тип партнера!");
            if (string.IsNullOrWhiteSpace(_currentPartner.Director.ToString()))
                errors.AppendLine("Укажите директора");
            if (string.IsNullOrWhiteSpace(_currentPartner.Email.ToString()))
                errors.AppendLine("Укажите E-mail!");
            if (string.IsNullOrWhiteSpace(_currentPartner.Phone.ToString()))
                errors.AppendLine("Укажите телефон!");
            if (string.IsNullOrWhiteSpace(_currentPartner.Address.ToString()))
                errors.AppendLine("Укажите адрес!");
            if (string.IsNullOrWhiteSpace(_currentPartner.INN.ToString()))
                errors.AppendLine("Укажите ИНН!");
            if (string.IsNullOrWhiteSpace(_currentPartner.Rating.ToString()))
                errors.AppendLine("Укажите рейтинг!");
            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString());
                return;
            }

            if (_currentPartner.ID == 0)
                DBEntities.GetContext().Partners.Add(_currentPartner);

            try
            {
                DBEntities.GetContext().SaveChanges();
                MessageBox.Show("Данные успешно сохранены!");
                NavigationService.Navigate(new PartnersPage());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString());
            }
        }
    }
}
