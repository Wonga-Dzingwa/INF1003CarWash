using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Globalization;

namespace INF_1003F_Project_DZNWON001
{
    public partial class FrmSale : Form
    {
        public FrmSale()
        {
            InitializeComponent();
        }

        


        double CarCost;
        private void btnCalc_Click(object sender, EventArgs e)
        {
            
        }

        private void calculateToolStripMenuItem_Click(object sender, EventArgs e) 
        {
            if (txtTradeIn.Text == "" || txtSalesPrice.Text == "")
            {
                MessageBox.Show("Trade in allowance and Sales price are required", "User input required", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            else 
            {
                double TradeIn = Convert.ToDouble(txtTradeIn.Text);
                double SalesPrice = Convert.ToDouble(txtSalesPrice.Text);
                Calculations calculate = new Calculations();  //create instance of class to use 

                calculate.GetStereo = chkStereo.Checked; //use get methods in class
                calculate.GetLeather = chkInterior.Checked;
                calculate.GetComputer = chkComputer.Checked;
                calculate.GetStandard = rdbStandard.Checked;
                calculate.GetPaint = rdbPearl.Checked;
                calculate.GetCustom = rdbCustom.Checked;

                txtAccess.Text = calculate.GetAccessPrice().ToString("C");   // use get methods in class
                txtSubtotal.Text = calculate.GetSubtotal(SalesPrice).ToString("C");
                txtTax.Text = calculate.GetTax().ToString("C");
                txtTotal.Text =   calculate.GetTotal().ToString("C");
                txtAmountDue.Text = calculate.GetAmountDue(TradeIn).ToString("C");
            }
        }

        public void ClearForm() // Method to clear form
        {
            txtAccess.Clear();
            txtSubtotal.Clear();
            txtTax.Clear();
            txtTotal.Clear();
            txtAmountDue.Clear();
            txtSalesPrice.Clear();
            txtTradeIn.Clear();
            chkComputer.Checked = false;
            chkStereo.Checked = false;
            chkInterior.Checked = false;
            rdbStandard.Checked = true;
        }

        private void clearToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        public string GetOrderSum() // method to compile receipt to be printed
        {
            string orderSum;
            bool none = true;
            orderSum = "         Car purchase - " + Convert.ToString(DateTime.Now) + "\r\n";
            orderSum += "Accessories chosen: \r\n";
            CheckBox[] Accessories = {chkComputer, chkInterior, chkStereo};
            foreach (CheckBox flag in Accessories)
            {
               
                if (flag.Checked)
                {
                    orderSum += Convert.ToString(flag.Text) + "\r\n";
                    none = false;
                }
            }
            if (none) { orderSum += "There are no accessories selected.\r\n"; }
            orderSum += "Exterior finish: ";
            if (rdbStandard.Checked)
            {
                orderSum += "Standard \r\n";
            }
            else if (rdbCustom.Checked)
            {
                orderSum += "Customized Detailing \r\n";
            }
            else { orderSum += "Pearlized \r\n"; }
            orderSum += "Subtotal: " + txtSubtotal.Text;
            orderSum += "\r\nSales Tax(8%): " + txtTax.Text;
            orderSum += "\r\nTotal: " + txtTotal.Text;
            orderSum += "\r\n       Thank you for your patronage!";
            return orderSum;
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            string text = GetOrderSum();
            Font printfont = new System.Drawing.Font("Arial", 28, System.Drawing.FontStyle.Regular);
            e.Graphics.DrawString(text, printfont, Brushes.Black, 10, 10);
        }

        private void printToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (txtTradeIn.Text == "" || txtSalesPrice.Text == "") // check user has entered information
            {
                MessageBox.Show("Trade in allowance and Sales price are required", "User input required", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            else
            {
                printPreviewDialog1.Document = printDocument1;
                printPreviewDialog1.ShowDialog();
            }
                
        }

        private void printPreviewDialog1_Load(object sender, EventArgs e)
        {
         
         
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ClearForm();
            FrmSale.ActiveForm.Close();
        }

        private void informationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Info infoform = new Info();
            infoform.ShowDialog();
        }

        private void helpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Enter the price of the car and then your trade in allowance.\r\n\r\nRequire further assistance?\r\nSend us an email to : HelpDesk@RondeboschAuto.co.za");
        }
    }
}
