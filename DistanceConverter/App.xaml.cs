using DistanceConverter.Views;

namespace DistanceConverter;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();

        TabbedPage tp = new TabbedPage();
        tp.Children.Add(new NavigationPage( new DistancePage()){Title = "Distance"});
        tp.Children.Add(new NavigationPage(new WeightPage()){Title = "Weight"});

        MainPage = tp;
    }
}