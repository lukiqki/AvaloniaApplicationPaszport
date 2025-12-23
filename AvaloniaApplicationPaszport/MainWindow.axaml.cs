using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media.Imaging;

namespace AvaloniaApplicationPaszport;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }
    
    private void NumerTextBox_OnLostFocus(object? sender, RoutedEventArgs e)
    {
        string numer = NumerTextBox.Text;

        if (numer == "111")
        {
            ImgProfilowe.Source = new Bitmap("D:\\RIDER_PROJECTS\\AvaloniaApplicationPaszport\\AvaloniaApplicationPaszport\\Assets\\111-zdjecie.jpg");
            ImgOdcisk.Source = new Bitmap("D:\\RIDER_PROJECTS\\AvaloniaApplicationPaszport\\AvaloniaApplicationPaszport\\Assets\\111-odcisk.jpg");
        }
        else if (numer == "222")
        {
            ImgProfilowe.Source = new Bitmap("D:\\RIDER_PROJECTS\\AvaloniaApplicationPaszport\\AvaloniaApplicationPaszport\\Assets\\000-zdjecie.jpg");
            ImgOdcisk.Source = new Bitmap("D:\\RIDER_PROJECTS\\AvaloniaApplicationPaszport\\AvaloniaApplicationPaszport\\Assets\\000-odcisk.jpg");
        }
        else if (numer == "333")
        {
            ImgProfilowe.Source = new Bitmap("D:\\RIDER_PROJECTS\\AvaloniaApplicationPaszport\\AvaloniaApplicationPaszport\\Assets\\333-zdjecie.jpg");
            ImgOdcisk.Source = new Bitmap("D:\\RIDER_PROJECTS\\AvaloniaApplicationPaszport\\AvaloniaApplicationPaszport\\Assets\\333-odcisk.jpg");
        }
    }
    
    private void Click(object sender, RoutedEventArgs e)
    {
        var PodsumowanieWindow = new PodsumowanieWindow();
        string numer = NumerTextBox.Text;
        string imie = ImieTextBox.Text;
        string nazwisko = NazwiskoTextBox.Text;
        string koloroczu = "";

        if (Niebieskie.IsChecked == true)
        {
            koloroczu = "niebieskie";
        }
        else if (Zielone.IsChecked == true)
        {
            koloroczu = "zielone";
        }
        else if (Piwne.IsChecked == true)
        {
            koloroczu = "piwne";
        }
        
        PodsumowanieWindow.PodsumowanieTextBlock.Text = $"{imie} {nazwisko} twój numer {numer} kolor oczu:  {koloroczu}";
        PodsumowanieWindow.Show(); 
    }

   
}