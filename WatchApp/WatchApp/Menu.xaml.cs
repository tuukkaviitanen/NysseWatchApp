using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace WatchApp
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class Menu : ContentPage
    {
        
        public ObservableCollection<string> Items { get; set; }

        public Menu()
        {
            InitializeComponent();
            MyListView.BackgroundColor = Color.FromRgb(28, 87, 207);

            Items = new ObservableCollection<string>
            {
                "Kaleva",
                "Rautatieasema",
                "Tulli",
                "Sammonaukio",
                "Koskipuisto",
                "Keskustori",
                "Tuulensuu",
                "Uintikeskus",
                "Sorin aukio",
                "Kalevan Kirkko",
                "Pyynikin Tori",
                "Hippos",
                "TAYS",
                "Kaupin kampus",
                "Kalevan rinne",
                "Hakametsä",
                "Turtola",
                "Hallila",
                "Pohjois-Hervanta",
                "Opiskelija",
                "Hervantakeskus",
                "Hervannan kampus",
                "Etelä-Hervanta",
                "Hervantajärvi"
            };
            Items = new ObservableCollection<string>(Items.OrderBy(i => i));
            MyListView.ItemsSource = Items;
        }

        async void Handle_ItemTapped(object sender, ItemTappedEventArgs e)
        {
            if (e.Item == null)
                return;
            //await DisplayAlert("Item Tapped", e.Item + "An item was tapped.", "OK");
            switch (e.Item)
            {
                case "Kaleva":
                    await Navigation.PushAsync(new MainPage("https://tremonitori.digitransit.fi/view?cont=XhDUulUY-bajPmOWgjic9w=="));//
                    break;
                case "Rautatieasema":
                    await Navigation.PushAsync(new MainPage("https://tremonitori.digitransit.fi/view?cont=WUM2KSUl9pGgwcSd+354uw=="));//
                    break;
                case "Tulli":
                    await Navigation.PushAsync(new MainPage("https://tremonitori.digitransit.fi/view?cont=Rw8qsPoKhKC2RTPORPzBQg=="));//
                    break;
                case "Keskustori":
                    await Navigation.PushAsync(new MainPage("https://tremonitori.digitransit.fi/view?cont=Gp-VqATZTaQANab6eg9+VA=="));//
                    break;
                case "Sammonaukio":
                    await Navigation.PushAsync(new MainPage("https://tremonitori.digitransit.fi/view?cont=EQCfKQk1O+ZnL0IaxJKb8g=="));//
                    break;
                case "Koskipuisto":
                    await Navigation.PushAsync(new MainPage("https://tremonitori.digitransit.fi/view?cont=GJzeGNYiOc0sTZre0oVvcg=="));//
                    break;
                case "Tuulensuu":
                    await Navigation.PushAsync(new MainPage("https://tremonitori.digitransit.fi/view?cont=Va4wykkHMwTzeXUN5PZYag=="));//
                    break;
                case "Uintikeskus":
                    await Navigation.PushAsync(new MainPage("https://tremonitori.digitransit.fi/view?cont=Lx55hJEAM2HyIWZxXQatMA=="));//
                    break;
                case "Sorin aukio":
                    await Navigation.PushAsync(new MainPage("https://tremonitori.digitransit.fi/view?cont=DUsjHQIz2NvdudiGR0yIgw=="));//
                    break;
                case "Kalevan Kirkko":
                    await Navigation.PushAsync(new MainPage("https://tremonitori.digitransit.fi/view?cont=xwDziuHv182AhDKV7UrfOQ=="));//
                    break;
                case "Pyynikin Tori":
                    await Navigation.PushAsync(new MainPage("https://tremonitori.digitransit.fi/view?cont=8uum6uN6-LjMFcKHyQgsUQ=="));//
                    break;
                case "Hippos":
                    await Navigation.PushAsync(new MainPage("https://tremonitori.digitransit.fi/view?cont=CIaDdF4TOEDOhaUlxjk3KQ=="));//
                    break;
                case "TAYS":
                    await Navigation.PushAsync(new MainPage("https://tremonitori.digitransit.fi/view?cont=Q9N0FazoG31RTTDqvMBN-g=="));//
                    break;
                case "Kaupin kampus":
                    await Navigation.PushAsync(new MainPage("https://tremonitori.digitransit.fi/view?cont=Lu-MiZsjWEHfFg64aKgH7A=="));//
                    break;
                case "Hakametsä":
                    await Navigation.PushAsync(new MainPage("https://tremonitori.digitransit.fi/view?cont=vN5j7j31apRqgnjbERUs8w=="));//
                    break;
                case "Turtola":
                    await Navigation.PushAsync(new MainPage("https://tremonitori.digitransit.fi/view?cont=8QYbdVExh0y4lzrrxamtEg=="));//
                    break;
                case "Hallila":
                    await Navigation.PushAsync(new MainPage("https://tremonitori.digitransit.fi/view?cont=WUM2KSUl9pGgwcSd+354uw=="));//
                    break;
                case "Pohjois-Hervanta":
                    await Navigation.PushAsync(new MainPage("https://tremonitori.digitransit.fi/view?cont=np+oLIcSvX1lKHzrO7Fzlg=="));//
                    break;
                case "Opiskelija":
                    await Navigation.PushAsync(new MainPage("https://tremonitori.digitransit.fi/view?cont=sPvv5QlwFV6wa-SriYAtqA=="));//
                    break;
                case "Hervantakeskus":
                    await Navigation.PushAsync(new MainPage("https://tremonitori.digitransit.fi/view?cont=1JUABgrSqRe3oWgkNqlCQQ=="));//
                    break;
                case "Hervannan kampus":
                    await Navigation.PushAsync(new MainPage("https://tremonitori.digitransit.fi/view?cont=HssXdbKCMEeKXxsaP6XKkg=="));//
                    break;
                case "Etelä-Hervanta":
                    await Navigation.PushAsync(new MainPage("https://tremonitori.digitransit.fi/view?cont=I3n0twTkfCqgOIBwAlY1AA=="));//
                    break;
                case "Hervantajärvi":
                    await Navigation.PushAsync(new MainPage("https://tremonitori.digitransit.fi/view?cont=ETC53qMq3GmJVBLIBxIlEw=="));//
                    break;

                default:
                    return;
            }
            //Deselect Item
            ((ListView)sender).SelectedItem = null;
        }
    }
}
