using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace Pharmacy_App
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private void InfoButton_Click(Object sender, RoutedEventArgs e)
        {
            //for the information icon buttons to open wiki links
            String tag = ((Button)sender).Tag.ToString();
            String url = "";
            switch (tag)
            {
                case "Aceto":
                    url = "https://en.wikipedia.org/wiki/Paracetamol";
                    break;
                case "Oxy":
                    url = "https://en.wikipedia.org/wiki/Oxycodone";
                    break;
                case "Ibu":
                    url = "https://en.wikipedia.org/wiki/Ibuprofen";
                    break;
                default:
                    url = "https://en.wikipedia.org/wiki/Main_Page";
                    break;
            }
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(url) { UseShellExecute = true });
        }
    }
}
