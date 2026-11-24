using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Threading.Tasks;
using EldersResidence;
using Model;
using BusinessLogical;

namespace Presenter
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Form1 form = new Form1();
            new Form1Presenter(form, new Resident());
            Application.Run(form);
        }
    }
}
