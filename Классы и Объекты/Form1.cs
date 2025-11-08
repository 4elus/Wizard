using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Классы_и_Объекты
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
           
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Person person1 = new Person();
            person1.name = "Alex";
            person1.age = 17;
            person1.height = 177;
            person1.profession = "Программист";
            Console.WriteLine(person1.name);
            person1.Run(70, progressBar1);
            label1.Text = person1.name;
        }
    }
}
