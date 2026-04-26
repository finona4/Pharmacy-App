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
using System.Windows.Shapes;
using System.IO;

namespace Pharmacy_App
{
    /// <summary>
    /// Interaction logic for LogWindow.xaml
    /// </summary>
    /// https://stackoverflow.com/questions/20185015/how-to-write-log-file-in-c
    public partial class LogWindow : Window
    {
        private String fileDir;
        private String filename;
        public LogWindow()
        {
            InitializeComponent();
            fileDir = LogWriter.m_exePath;
            filename = LogWriter.filename;
            ReadLog();
        }
        public void ReadLog()
        {
            String filePathFull = System.IO.Path.Combine(fileDir, filename + ".log");
            if (File.Exists(filePathFull))
            {
                LogText.Text = File.ReadAllText(filePathFull);
            }
            else
            {
                LogText.Text = "File Not Found";
            }
        }
        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
