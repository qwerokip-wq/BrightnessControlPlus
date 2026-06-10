using System;
using System.Reflection;
using System.Threading;
using System.Windows.Forms;
using BrightnessControl.UI;

namespace BrightnessControl
{
    static class Program
    {
        private static readonly Mutex mutex = new Mutex(false, Assembly.GetExecutingAssembly().GetName().Name);

        [STAThread]
        static void Main()
        {
            if (!mutex.WaitOne(0, false))
                return;

            Application.Run(new TrayIcon());
        }
    }
}
