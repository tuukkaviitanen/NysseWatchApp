using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace WatchApp
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class MainPage : ContentPage
    {
        public MainPage(string url)
        {
            InitializeComponent();
            webView.Source = url;
            
            BackgroundColor = Color.FromRgb(28, 87, 207);
        }
    }
}