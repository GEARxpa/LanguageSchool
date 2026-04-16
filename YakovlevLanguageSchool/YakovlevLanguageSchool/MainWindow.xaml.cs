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

namespace YakovlevLanguageSchool
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new ClientPage());
            Manager.MainFrame = MainFrame;
            
        }
        public void GoBackButton_Click(object sender, RoutedEventArgs e)
        {
            Manager.MainFrame.GoBack();
        }
        private void MainFrameContentRendered(object sender, EventArgs e)
        {
            if(MainFrame.CanGoBack)
            GoBackButton.Visibility = Visibility.Visible;
        else
                    GoBackButton.Visibility = Visibility.Hidden;
        }
         
    }
}
