using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QueueingProgram
{
    public partial class UpdateQueue : Form
    {
        private static UpdateQueue instance;

        public UpdateQueue()
        {
            InitializeComponent();
            instance = this;
        }

        public static void UpdateNowServing(string number)
        {
            if (instance != null)
            {
                instance.nowServing.Text = number;
            }
        }
    }
}
