using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace Critters_at_War.Resources
{
    public class NavigationService
    {
        private Frame _mainFrame;
        
        public void SetFrame(Frame frame)
        {
            _mainFrame = frame ?? throw new ArgumentNullException(nameof(frame));
        }

        public void NavigateTo<T>() where T : Page
        {
            if (_mainFrame == null)
                throw new InvalidOperationException("Frame не встановлений. Викличте SetFrame() перед навігацією.");

            var page = Activator.CreateInstance<T>();
            _mainFrame.Navigate(page);
        }

        // Навігація на сторінку типу T з параметром
        public void NavigateTo<T>(object parameter) where T : Page
        {
            if (_mainFrame == null)
                throw new InvalidOperationException("Frame не встановлений. Викличте SetFrame() перед навігацією.");

            var page = Activator.CreateInstance<T>();
            _mainFrame.Navigate(page, parameter);
        }

        // Повернення назад (якщо можливо)
        public void GoBack()
        {
            if (_mainFrame?.CanGoBack == true)
                _mainFrame.GoBack();
        }
    }
}
