using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Controls;
using Critters_at_War.Resources;
using Critters_at_War.Views;

namespace Critters_at_War.ViewModels
{
    public class MenuViewModel
    {
        private readonly Frame _navigationFrame;
        public ICommand NewMatchCommand { get; }
        public ICommand SettingsCommand { get; }
        public ICommand RulesCommand { get; }
        public ICommand ExitCommand { get; }

        public MenuViewModel(Frame navigationFrame)
        {
            _navigationFrame = navigationFrame;
            NewMatchCommand = new RelayCommand(ExecuteNewMatch);
            SettingsCommand = new RelayCommand(ShowSettings);
            RulesCommand = new RelayCommand(ShowRule);
            ExitCommand = new RelayCommand(ExitApp);
        }
        
        private void ExecuteNewMatch(object parameter)
        {
            _navigationFrame.Navigate(new GameView());
        }
        private void ShowSettings(object parameter)
        {
        }
        private void ShowRule(object parameter)
        {
        }
        private void ExitApp(object parameter)
        {
            Application.Current.Shutdown();
        }
    }
}
