using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Media;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Pharmacy_App
{
    public static class LogWriter
    {
        public static string m_exePath = System.IO.Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
        public static string filename = "DrugIncrementTest";

        public static void CreateLog()
        {
            /*
             * Write START to the file at application launch
             * 
             * Returns: none
             */
            try
            {
                File.WriteAllText(Path.Combine(m_exePath, filename + ".log"), ""); //overwrites if existing, creates if not
                LogWrite("START");
            }
            catch (Exception ex)
            {
                SystemSounds.Exclamation.Play();
                System.Diagnostics.Debug.WriteLine(ex); //to print to VS debug console
                WarningWindow modalWindow = new WarningWindow();
                modalWindow.ShowDialog();
            }
        }
        public static void LogWrite(string logMessage)
        {
            /*
             * Write a message to the log file
             * 
             * Returns: none
             */
            try
            {
                using (StreamWriter w = File.AppendText(Path.Combine(m_exePath, filename + ".log")))
                {
                    Log(logMessage, w);
                }
            }
            catch (Exception ex)
            {
                SystemSounds.Exclamation.Play();
                System.Diagnostics.Debug.WriteLine(ex);
                WarningWindow modalWindow = new WarningWindow();
                modalWindow.ShowDialog();
            }
        }

        private static void Log(string logMessage, TextWriter txtWriter)
        {
            /*
             * Write a message to the log file (helper)
             * 
             * Returns: none
             */
            try
            {
                //write the formatted date and time
                DateTime now = DateTime.Now;
                string formattedDate = now.ToString("MM/dd/yy HH:mm:ss");
                txtWriter.WriteLine(formattedDate);
                //write the message
                txtWriter.WriteLine("  :{0}\r\n", logMessage);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static String FormatDrugInfo(String drug, int prevCount, int currCount)
        {
            /*
             * Get the full drug name depending on the tag, format counts
             * 
             * Returns: 
             *      String - Formatted drug name and counts
             */
            String drugInfo = drug + "\n";
            drugInfo += $"Previous Count: {prevCount}\n";
            drugInfo += $"Current Count: {currCount}\n";
            return drugInfo;

        }
    }
}
