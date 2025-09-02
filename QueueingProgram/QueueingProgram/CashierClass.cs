using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QueueingProgram
{
    internal class CashierClass
    {

        private static int j;
        public static string getNumberInQueue = "";
        public static Queue<string> CashierQueue;
        public CashierClass()
        {
            j = 10007;
            CashierQueue = new Queue<string>();
        }
        public string CashierGeneratedNumber(string CashierNumber)
        {
            j++;
            CashierNumber = CashierNumber + j.ToString();
            return CashierNumber;
        }

    }
}
