using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Классы_и_Объекты
{
    class Person
    {
        // параметры
        public string name;
        public int height;
        public int age;
        public string profession;

        // Метод
        public void Run(int value, ProgressBar progress)
        {
            progress.Value = value;
        }
    }
}
