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
    /// Interaction logic for Open.xaml
    /// </summary>
    public partial class Open : Page
    {
        public Open()
        {
            InitializeComponent();
        }

        private void Continue_Click_1(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Choose());
            NavigationService.Navigate(new Choose());

        }
    }
}
