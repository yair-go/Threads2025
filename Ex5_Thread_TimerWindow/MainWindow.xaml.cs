using System.Diagnostics;
using System.Dynamic;
using System.Globalization;
using System.Runtime.Intrinsics.Arm;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Ex5_Thread_TimerWindow
{
    public partial class MainWindow : Window
    {
        Stopwatch stopwatch;
        volatile bool isTimerRun = false;
        Thread? timerThread;
        public MainWindow()
        {
            InitializeComponent();
            stopwatch = new Stopwatch();
        }

        private void startTimerButton_Click(object sender, RoutedEventArgs e)
        {
            if (!isTimerRun)
            {
                stopwatch.Restart();

                isTimerRun = true;

                timerThread = new Thread(runTimer);
                timerThread.Start();
                //runTimer();   //will not work here,
                //since it will run on the same thread of the window
                //and we will not be able to press the stop button
            }
        }

        private void stopTimerButton_Click(object sender, RoutedEventArgs e)
        {
            if (isTimerRun)
            {
                stopwatch.Stop();
                isTimerRun = false;
            }
        }

        private void Window_Closed(object sender, EventArgs e)
        {
            if (isTimerRun)
            {
                stopwatch.Stop();
                isTimerRun = false;
            }
        }

        void runTimer()
        {
            while (isTimerRun)
            {
                string timerText = stopwatch.Elapsed.ToString();
                // 00:00:00.000000 ==> 00:00:00
                timerText = timerText.Substring(0, 8); //00:12:32

                //timerTextBlock.Text = timerText; //!!!
                //System.InvalidOperationException
                //The calling thread cannot access this object because a different thread owns it.

                Action<string> action = setTextInvoke_opt1;

                //option 1 - get the UI main Dispatcher from the MainWindow
                //and run the function setTextInvoke_opt1 using it
                this.Dispatcher.Invoke(action, timerText);

                //option 2 - get the UI main Dispatcher from the timerTextBlock
                //and run the function setTextInvoke_opt1 using it
                //timerTextBlock.Dispatcher.BeginInvoke(action, timerText); 

                //option 3 - call the setTextInvoke_opt2 and inside this function
                //it will get the UI main Dispatcher
                //setTextInvoke_opt2(timerText);

                //pause the current thread for 1 second, to enable action of other threads
                Thread.Sleep(1000);
            }
        }

        void setTextInvoke_opt1(string text)
        {
            this.timerTextBlock.Text = text;
        }

        void setTextInvoke_opt2(string text)
        {
            if (!CheckAccess())//if the current method is not belong to the current process
            {
                Action<string> d = setTextInvoke_opt1;
                Dispatcher.BeginInvoke(d, text);
            }
            else
            {
                this.timerTextBlock.Text = text;
            }
        }

        //void runTimer()
        //{
        //    while (isTimerRun)
        //    {
        //        string timerText = stopwatch.Elapsed.ToString();
        //        // 00:00:00.000000 ==> 00:00:00
        //        timerText = timerText.Substring(0, 8);

        //        //this.timerTextBlock.Text = timerText; //will not work in case 
        //                                                //the runTimer function is run from a different thread
        //                                                //setTextInvoke_opt1(timerText); //also wrong

        //        Action<string> action = setTextInvoke_opt1;

        //        //option 1.A - get the UI main Dispatcher from the MainWindow
        //        //and run the function setTextInvoke_opt1 using it
        //        //this.Dispatcher.BeginInvoke(action, timerText);

        //        //option 1.B - get the UI main Dispatcher from the timerTextBlock
        //        //and run the function setTextInvoke_opt1 using it
        //        //timerTextBlock.Dispatcher.BeginInvoke(action, timerText); 

        //        //option 2 - call the setTextInvoke_opt2 and inside this function
        //        //it will get the UI main Dispatcher
        //        setTextInvoke_opt2(timerText);

        //        //pause the current thread for 1 second,
        //        //to enable action of other threads
        //        Thread.Sleep(1000);
        //    }
        //}
    }
}