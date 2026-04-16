using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace YakovlevLanguageSchool
{
    public partial class ClientPage : Page
    {
        public ClientPage()
        {
            InitializeComponent();
            var CurrentClients = Yakovlev_School_Of_LanguagesEntities.GetContext().Client.ToList();
            ClientsListView.ItemsSource = CurrentClients;
            UpdateClients();
            Filt.SelectedIndex = 0;
            Sort.SelectedIndex = 0;
        }

        private void UpdateClients()
        {
            var CurrentClients = Yakovlev_School_Of_LanguagesEntities.GetContext().Client.ToList();
            CurrentClients = CurrentClients.Where(a =>
a.PhoneWithDigitsOnly.Contains(TBoxSearch.Text) ||
a.FirstName.ToLower().Contains(TBoxSearch.Text.ToLower()) ||
a.LastName.ToLower().Contains(TBoxSearch.Text.ToLower()) ||
a.Patronymic.ToLower().Contains(TBoxSearch.Text.ToLower()) ||
a.Email.ToLower().Contains(TBoxSearch.Text.ToLower())
).ToList();
            if (Filt.SelectedIndex == 1) // Мужской
                CurrentClients = CurrentClients.Where(c => c.GenderCode == "М" || (c.Gender != null && c.Gender.Name == "Мужской")).ToList();
            else if (Filt.SelectedIndex == 2) // Женский
                CurrentClients = CurrentClients.Where(c => c.GenderCode == "Ж" || (c.Gender != null && c.Gender.Name == "Женский")).ToList();

            // Сортировка по индексу
            if (Sort.SelectedIndex == 1)
                CurrentClients = CurrentClients.OrderBy(c => c.LastName).ToList();
            if (Sort.SelectedIndex == 2)
                CurrentClients = CurrentClients.OrderByDescending(c => c.ClientService.Any() ? c.ClientService.Max(cs => cs.StartTime) : (DateTime?)null).ToList();
            if (Sort.SelectedIndex == 3)
                CurrentClients = CurrentClients.OrderByDescending(c => c.ClientService.Count).ToList();
            if (Sort.SelectedIndex == 0)
                CurrentClients = CurrentClients.OrderBy(c => c.ID).ToList();

            ClientsListView.ItemsSource = CurrentClients;
            TableList = CurrentClients;
            ChangePage(0, 0);
        }

        public void GoButton_Click(object sender, RoutedEventArgs e)
        {
            Manager.MainFrame.Navigate(new HelloPage());
        }

        public void DeleteButtonClick(object sender, RoutedEventArgs e)
        {
            var CurrentService = (sender as Button).DataContext as Client;
            if (MessageBox.Show("Вы точно хотите выполнить удаление?", "Внимание!",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    Yakovlev_School_Of_LanguagesEntities.GetContext().Client.Remove(CurrentService);
                    Yakovlev_School_Of_LanguagesEntities.GetContext().SaveChanges();
                    ClientsListView.ItemsSource = Yakovlev_School_Of_LanguagesEntities.GetContext().Client.ToList();
                    UpdateClients();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message.ToString());
                }
            }
        }

        int CountClients;
        int CountPages;
        int CurrentPage = 0;
        List<Client> CurrentPageList = new List<Client>();
        List<Client> TableList;
        int pageSize = 10;

        public void RightButtonClick(object sender, RoutedEventArgs e)
        {
            ChangePage(2, null);
        }

        private void ChangePage(int direction, int? selectedPage)
        {
            int TenPages = pageSize;
            CountClients = TableList.Count;
            if (pageSize == int.MaxValue)
            {
                CountPages = 1;
            }
            else
            {
                CountPages = (CountClients + TenPages - 1) / TenPages;
            }
            int newPage = CurrentPage;

            if (selectedPage.HasValue)
            {
                if (selectedPage.Value < 0 || selectedPage.Value >= CountPages) return;
                newPage = selectedPage.Value;
            }
            else if (direction == 1 && CurrentPage > 0) newPage--;
            else if (direction == 2 && CurrentPage < CountPages - 1) newPage++;
            else return;

            CurrentPageList.Clear();
            if (pageSize == int.MaxValue)
                CurrentPageList.AddRange(TableList);
            else
                CurrentPageList.AddRange(TableList.Skip(newPage * TenPages).Take(TenPages));
            CurrentPage = newPage;

            PageListBox.Items.Clear();
            for (int i = 1; i <= CountPages; i++) PageListBox.Items.Add(i);
            PageListBox.SelectedIndex = CurrentPage;
            ClientsListView.ItemsSource = CurrentPageList;
            ClientsListView.Items.Refresh();
            int min = CurrentPage * TenPages + TenPages < CountClients ? CurrentPage * TenPages + TenPages : CountClients;
            Count.Text = min.ToString();
            AllClients.Text = " из " + CountClients.ToString();
        }

        public void LeftButtonClick(object sender, RoutedEventArgs e)
        {
            ChangePage(1, null);
        }

        public void PageListBoxMouseUp(object sender, RoutedEventArgs e)
        {
            ChangePage(0, Convert.ToInt32(PageListBox.SelectedItem.ToString()) - 1);
        }
        private void PageSizeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (PageSizeComboBox.SelectedItem == null) return;
            string selected = (PageSizeComboBox.SelectedItem as ComboBoxItem)?.Content.ToString();
            switch (selected)
            {
                case "10": pageSize = 10; break;
                case "50": pageSize = 50; break;
                case "200": pageSize = 200; break;
                case "Всё": pageSize = int.MaxValue; break;
                default: pageSize = 10; break;
            }
            CurrentPage = 0;
            ChangePage(0, 0);
        }
        private void SearchTextChanged(object sender, RoutedEventArgs e)
        {
            UpdateClients();
        }
        private void SortSelectionChanged(object sender, RoutedEventArgs e)
        {
            UpdateClients();
        }
        private void FiltSelectionChanged(object sender, RoutedEventArgs e)
        {
            UpdateClients();
        }
    }
}