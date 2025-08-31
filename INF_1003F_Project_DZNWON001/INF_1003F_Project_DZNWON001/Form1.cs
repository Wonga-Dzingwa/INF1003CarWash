using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace INF_1003F_Project_DZNWON001
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        //WHen user clicks on the picture or the label the relevent forms are shown

        FrmCarwash carWashForm = new FrmCarwash();

        public void ShowSaleForm()
        {
            saleForm.ShowDialog();
        }

        public void ShowCarWash()
        {
            carWashForm.ShowDialog();
        }

        public void ShowInfo()
        {
            infoForm.ShowDialog();
        }

        public void ShowPartsForm()
        {
            partsForm.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
        }

        FrmSale saleForm = new FrmSale();

        private void button3_Click(object sender, EventArgs e)
        {
            
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            ShowSaleForm();
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            ShowCarWash();
        }

        Info infoForm = new Info();
        private void pictureBox4_Click(object sender, EventArgs e)
        {
            ShowInfo();
            
        }

        Form2 partsForm = new Form2();
        private void pictureBox6_Click(object sender, EventArgs e)
        {
            ShowPartsForm();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            ShowSaleForm();
        }

        private void label6_Click(object sender, EventArgs e)
        {
            ShowPartsForm();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            ShowCarWash();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            ShowInfo();
        }

        // Close the program
        private void pictureBox7_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label7_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
