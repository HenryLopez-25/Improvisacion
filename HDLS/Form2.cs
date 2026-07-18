using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace HDLS
{
    public partial class Form2 : Form
    {
        private ListBox? _comodin;
      
        public Form2(string a, string b, string c, string d, List<string> algo)
        {
            InitializeComponent();

            label2.Text = a;
            label4.Text = b;
            label6.Text = c;
            label8.Text = d;
           
            for (int i = 0; i < algo.Count; i++)
            {
                listBox1.Items.Add(algo[i]);
            }
         
        }

        //private void ComodinMistic(out string r, out string s, out string t, out string q)
        //{
        //    foreach (var item in _comodin.Items)
        //    {
        //        if (_comodin.Items.Count == 4)
        //        {
                   
        //        }
        //    }
        //}

        private void Form2_Load(object sender, EventArgs e)
        {
            
        }
    }
}
