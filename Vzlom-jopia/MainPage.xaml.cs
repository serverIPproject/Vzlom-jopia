using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;

namespace Vzlom_jopia
{
    public sealed partial class MainPage : Page
    {
        public MainPage()
        {
            this.InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(VzlomPage));
        }
    }
}
