using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace INF_1003F_Project_DZNWON001
{
    public partial class FrmCarwash : Form
    {
        public FrmCarwash() 
        {
            InitializeComponent();
        }

        string OrderSum = "";

        public string GetOrderSum() // create summary of order
        {
            OrderSum = "    Customer Order - "+ Convert.ToString(DateTime.Now) + "\r\n";
            OrderSum += "     Helped by Wonga Dzingwa \r\n\r\n";
            OrderSum += "Package selected: " + cmbPackage.SelectedItem +"\r\n"+ "Fragrance selected: " + cmbFrag.SelectedItem;
            OrderSum += " \r\n\r\nInterior specifications: \r\n";
            for (int i = 0; i < cmbInterior.Items.Count; i++)
            {
                OrderSum += cmbInterior.Items[i] + "\r\n";
            }

            OrderSum += "\r\nExterior specification: \r\n";

            for (int i = 0; i < cmbInterior.Items.Count; i++)
            {
                OrderSum += cmbExterior.Items[i] + "\r\n";
            }

            return OrderSum;
        }

        private void cmbPackage_SelectedIndexChanged(object sender, EventArgs e) // process when user selects package
        {
            if (!(cmbPackage.SelectedIndex == -1))
            {
                cmbExterior.Items.Clear();
                cmbInterior.Items.Clear();
                string level = cmbPackage.SelectedItem.ToString();
                char packageLetter = Convert.ToChar(level.Substring(0, 1));
                Packages packages = new Packages(packageLetter);
                cmbInterior.Items.AddRange(packages.GetInterior());
                cmbExterior.Items.AddRange(packages.GetExterior());
            }
        }

        

        private void label3_Click(object sender, EventArgs e)
        {
          
        }

        private void printOrderToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (cmbPackage.SelectedIndex == -1 || cmbFrag.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a package and a fragrance", "User input required", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
            else
            {
                printPreviewDialog1.Document = printDocument1;
                printPreviewDialog1.ShowDialog();
            }
            
            
        }

        private void printPreviewControl1_Click(object sender, EventArgs e)
        {

        }

        private void printDocument1_PrintPage(object sender, PrintPageEventArgs e)
        {
            string text = GetOrderSum(); // create order summary
            Font printFont = new System.Drawing.Font("Arial", 28, System.Drawing.FontStyle.Regular);
            e.Graphics.DrawString(text, printFont, Brushes.Black, 10, 10);
        }

        public void Clear() // clear form
        {
            cmbPackage.SelectedIndex = -1;
            cmbFrag.SelectedIndex = -1;
            cmbExterior.Items.Clear();
            cmbInterior.Items.Clear();
        }

        private void clearToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Clear();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Clear();
            Form2.ActiveForm.Close();
        }
    }

    class Packages
    {
        const string HWash = "Hand Wash", HWax = "Hand Wax",
        Engine = "Check Engine Fluids", DEngine = "Detail Engine Compartment",
        UnderCarr = "Detail Undercarriage", Frag = "Fragrance",
        ShampCarp = "Shampoo Carpets", ShampUphol = "Shampoo Upholstery",
        IntCoat = "Interior Protection Coat(dashboard & console)",
        Scotch = "Scotchgard";

        List<string> SpecInt = new List<string>() { Frag, ShampCarp, ShampUphol, IntCoat, Scotch }; // create list with string consts
        List<string> SpecExt = new List<string>() { HWash, HWax, Engine, DEngine, UnderCarr };  

        public Packages(char Package) //first letter of chosen package is passed to method 
        {
           
            switch (Package) 
            {
                case 'S': // if standard package create new list and items
                    SpecInt = new List<string>() {Frag};
                    SpecExt = new List<string>() {HWash};
                    break;
                case 'D': // if Deluxe package create new list and items
                    SpecInt = new List<string>() {Frag, ShampCarp};
                    SpecExt = new List<string>() {HWash, HWax };
                    break;
                case 'E': // if executive package remove unnecessary items
                    SpecInt.Remove(ShampUphol);
                    SpecInt.Remove(Scotch);
                    SpecExt.Remove(DEngine);
                    SpecExt.Remove(UnderCarr);
                    break;
                case 'L': // if luxury package remove unnecessary item
                    SpecInt.Remove(IntCoat); 
                    break;
            }
        }

        public string[] GetInterior() // return package specific arrays
        {
            return SpecInt.ToArray(); 
        }

        public string[] GetExterior()
        {
            return SpecExt.ToArray();
        }



    }
}
