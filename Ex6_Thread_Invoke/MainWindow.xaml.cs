using System.Reflection.Emit;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Ex6_Thread_Invoke
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            // יצירת תהליכון רקע
            Thread backgroundThread = new Thread(
                () =>
            {
                // סימולציה של חישוב כבד
                for (int i = 1; i <= 4; i++)
                {
                    Thread.Sleep(3000); // הדמיה של עיכוב
                    string result = $"part {i} of computation ended ...";

                    //נסיון לעדכן רכיב גרפי מתהליכון שאינו התהליכון הגרפי הראשי יזרוק חריגה
                    // MyLabel.Content = result; //runtime error!!! exception

                    // Update UI Label using Dispatcher.Invoke
                    Dispatcher.Invoke(() =>
                    {
                        MyLabel.Content = result; // עדכון התווית עם התוצאה
                    });
                }

                Dispatcher.BeginInvoke(() =>
                {
                    MyLabel.Content = "Computation ended!";
                });
            });

            // הפעלת תהליכון הרקע מתוך התהיכון הגרפי הראשי
            backgroundThread.Start();

            MyLabel.Content = "waiting for long computation ...";
        }
    }

}
