using AdminApp.Forms;
using AdminApp.Forms.Internal;
using AdminApp.Forms.Internal.GV;
using AdminApp.Forms.Internal.NVCB;
using AdminApp.Forms.Internal.NVPCTSV;
using AdminApp.Forms.Internal.NVPDT;
using AdminApp.Forms.Internal.NVPKT;
using AdminApp.Forms.Internal.NVTCHC;
using AdminApp.Forms.Internal.TRGĐV;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AdminApp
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
            Application.Run(new NVPCTSV());
        }
    }
}
