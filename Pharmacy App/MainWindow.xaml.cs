using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Media;
using System.Net;
using System.Reflection;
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

namespace Pharmacy_App
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private int acetoCounter;
        private int oxyCounter;
        private int ibuCounter;
        public MainWindow()
        {
            InitializeComponent();
            LogWriter.CreateLog(); //for START
            acetoCounter = 0;
            oxyCounter = 0;
            ibuCounter = 0;
        }

        private void IncrButtons_Click(object sender, RoutedEventArgs e)
        {
            /*
             * To increase the counts of the respective drug and log the change in the log file
             * 
             * Returns: none
             */
            var clickSound = new SoundPlayer(Pharmacy_App.Properties.Resources.click);
            clickSound.Play();
            String tag = ((Button)sender).Tag.ToString();
            Label drugName;
            Label labelToIncr;
            String drugInfo = "INCREMENT\n";
            int counterDisplay;
            switch (tag)
            {
                case "Aceto":
                    drugName = AcetoLabel;
                    labelToIncr = AcetoCountLabel;
                    acetoCounter++;
                    counterDisplay = acetoCounter;
                    drugInfo += LogWriter.FormatDrugInfo(drugName.Content.ToString(), acetoCounter-1, acetoCounter); //name, counts
                    LogWriter.LogWrite(drugInfo);
                    break;
                case "Oxy":
                    drugName = OxyLabel;
                    labelToIncr = OxyCountLabel;
                    oxyCounter++;
                    counterDisplay = oxyCounter;
                    drugInfo += LogWriter.FormatDrugInfo(drugName.Content.ToString(), oxyCounter-1, oxyCounter); //name, counts
                    LogWriter.LogWrite(drugInfo);
                    break;
                case "Ibu":
                    drugName = IbuLabel;
                    labelToIncr= IbuCountLabel;
                    ibuCounter++;
                    counterDisplay = ibuCounter;
                    drugInfo += LogWriter.FormatDrugInfo(drugName.Content.ToString(), ibuCounter-1, ibuCounter); //name, counts
                    LogWriter.LogWrite(drugInfo);
                    break;
                default:
                    labelToIncr = AcetoCountLabel;
                    counterDisplay = acetoCounter; //wont affect anything
                    break;
            }

            labelToIncr.Content = counterDisplay; //update label in app

        }
        private void DecrButtons_Click(object sender, RoutedEventArgs e)
        {
            /*
             * To decrease the counts of the respective drug and log the change in the log file
             * 
             * Returns: none
             */
            var clickSound = new SoundPlayer(Pharmacy_App.Properties.Resources.click);
            clickSound.Play();
            String tag = ((Button)sender).Tag.ToString();
            Label drugName;
            Label labelToIncr;

            String drugInfo = "";
            int counterDisplay;
            switch (tag)
            {
                case "Aceto":
                    drugName = AcetoLabel;
                    labelToIncr = AcetoCountLabel;
                    //should only change if valid decrement
                    if (acetoCounter>0)
                    {
                        acetoCounter--;
                        drugInfo += "DECREMENT\n" + LogWriter.FormatDrugInfo(drugName.Content.ToString(), acetoCounter+1, acetoCounter); //name, counts
                        LogWriter.LogWrite(drugInfo);
                    }   
                    counterDisplay = acetoCounter;
                    break;
                case "Oxy":
                    drugName = OxyLabel;
                    labelToIncr = OxyCountLabel;
                    if (oxyCounter > 0)
                    {
                        oxyCounter--;
                        drugInfo += "DECREMENT\n" + LogWriter.FormatDrugInfo(drugName.Content.ToString(), oxyCounter+1, oxyCounter); //name, counts
                        LogWriter.LogWrite(drugInfo);
                    }
                    counterDisplay = oxyCounter;
                    break;
                case "Ibu":
                    drugName = IbuLabel;
                    labelToIncr = IbuCountLabel;
                    if (ibuCounter > 0)
                    {
                        ibuCounter--;
                        drugInfo += "DECREMENT\n" + LogWriter.FormatDrugInfo(drugName.Content.ToString(), ibuCounter+1, ibuCounter); //name, counts
                        LogWriter.LogWrite(drugInfo);
                    }
                    counterDisplay = ibuCounter;
                    break;
                default:
                    labelToIncr = AcetoCountLabel;
                    counterDisplay = acetoCounter; //wont affect anything
                    break;
            }

            labelToIncr.Content = counterDisplay; //update label in app
            
        }

        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            /*
             * To set all counts to 0 and log the change in the log file
             * 
             * Returns: none
             */
            int tempAcetoCounter = acetoCounter;
            int tempOxyCounter  = oxyCounter;
            int tempIbuCounter = ibuCounter;
            //set all counter vals to 0
            acetoCounter = 0;
            oxyCounter = 0;
            ibuCounter = 0;
            //update in window
            AcetoCountLabel.Content = acetoCounter;
            OxyCountLabel.Content = oxyCounter;
            IbuCountLabel.Content = ibuCounter;
            //write to log
            LogWriter.LogWrite("RESET\n" + LogWriter.FormatDrugInfo(AcetoLabel.Content.ToString(), tempAcetoCounter, acetoCounter) 
                + LogWriter.FormatDrugInfo(OxyLabel.Content.ToString(), tempOxyCounter, oxyCounter)
                + LogWriter.FormatDrugInfo(IbuLabel.Content.ToString(), tempIbuCounter, ibuCounter));
        }

        private void ViewLogButton_Click(object sender, RoutedEventArgs e)
        {
            /*
             * To open the log window to view the contents of the file
             * 
             * Returns: none
             */
            LogWindow modalWindow = new LogWindow();
            modalWindow.ShowDialog(); //makes the window modal
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            /*
             * To close the window
             * 
             * Returns: none
             */
            this.Close();
        }
    }

}
