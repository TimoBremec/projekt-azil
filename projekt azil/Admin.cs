using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace projekt_azil
{
    internal class Admin
    {
        public static void SpremiZivotinju(string zapis)
        {
            StreamWriter sw = new StreamWriter("zivotinja.txt");
            sw.Write(zapis);
            sw.Close();
        }
    }
}
