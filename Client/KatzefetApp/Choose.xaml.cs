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

namespace KatzefetApp
{
    /// <summary>
    /// Interaction logic for Choose.xaml
    /// </summary>
    public partial class Choose : Page
    {
        public Choose()
        {
            InitializeComponent();
        }

       

        private void sign_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new SignIn());
        }

        private void log_Click_1(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new LogIn());
        }

       
        private void manager_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Manager());
        }
    }
}
