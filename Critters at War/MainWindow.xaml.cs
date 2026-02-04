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
using Critters_at_War.Resources;
using Critters_at_War.ViewModels;
using Critters_at_War.Views;

namespace Critters_at_War
{
    public partial class MainWindow : Window
    {
        public MainWindow(Resources.NavigationService navigationService)
        {
            InitializeComponent();
            navigationService.SetFrame(MainFrame);
        }
        public MainWindow() 
        {
            InitializeComponent();
            var navigationService = new Resources.NavigationService();
            navigationService.SetFrame(MainFrame);
            navigationService.NavigateTo<MenuView>();
        }
    }
}
