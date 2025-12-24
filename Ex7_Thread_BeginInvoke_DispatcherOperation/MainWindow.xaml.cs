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
using System.Windows.Threading;

namespace Ex7_Thread_BeginInvoke_DispatcherOperation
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

        private void Button_Click1(object sender, RoutedEventArgs e)
        {
            // שולחים פעולה אסינכרונית ל-Dispatcher ומחזירים ערך
            DispatcherOperation operation = Dispatcher.BeginInvoke(() =>
            {
                Thread.Sleep(3000);
                return "Hello from Dispatcher - event Completed!";
            });

            // שינוי העדיפות לאחר הקריאה ל-BeginInvoke
            operation.Priority = DispatcherPriority.Send; // עדיפות גבוהה ביותר

            // מאזינים להשלמת הפעולה
            operation.Completed += (s, args) =>
            {
                // מקבלים את הערך המוחזר ומעדכנים את התצוגה
                string result = operation.Result as string;
                MyLabel1.Content = result; // מעדכן את הלייבל עם התוצאה
            };
        }

        private void Button_Click2(object sender, RoutedEventArgs e)
        {
            // שולחים פעולה אסינכרונית ל-Dispatcher ומחזירים ערך
            DispatcherOperation operation = Dispatcher.BeginInvoke(() =>
            {
                Thread.Sleep(3000);
                return "Hello from Dispatcher -  wait method!";
            });

            // שינוי העדיפות לאחר הקריאה ל-BeginInvoke
            operation.Priority = DispatcherPriority.Normal; // עדיפות אחת פחות מהגבוהה ביותר
            //...
            // ממתינים לסיום הפעולה
            operation.Wait();

            // מקבלים את הערך המוחזר לאחר שהפעולה הסתיימה
            string result = operation.Result as string;

            // מעדכנים את התצוגה
            MyLabel2.Content = result; // מעדכן את הלייבל עם התוצאה
        }

        private void Button_Click3(object sender, RoutedEventArgs e)
        {
            // שולחים פעולה אסינכרונית ל-Dispatcher
            DispatcherOperation operation = Dispatcher.BeginInvoke(() =>
            {
                System.Threading.Thread.Sleep(3000);
                return "Hello from Dispatcher - Abort method! - will never happend!";
            });

            // מאזינים להשלמת הפעולה (במקרה שהיא לא בוטלה)
            operation.Completed += (s, args) =>
            {
                string result = operation.Result as string;
                MyLabel3.Content = result; // מציג את התוצאה
            };

            // מבצעים ביטול של הפעולה
            operation.Abort();
        }

    }
}