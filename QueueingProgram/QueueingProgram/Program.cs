using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QueueingProgram
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new QueueingForm());

            QueueingForm qForm = new QueueingForm();
            CashierWindowQueueForm cForm = new CashierWindowQueueForm();
            UpdateQueue customerView = new UpdateQueue();

            cForm.Show();
            customerView.Show();

            Application.Run(qForm);
        }
    }
}
