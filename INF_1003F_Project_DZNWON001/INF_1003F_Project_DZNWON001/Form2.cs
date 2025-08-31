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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        SortedList<string, string> BrandA = new SortedList<string, string>() // use soorted lists to store the VB part num alongside the brand part num, specific to the brand
        {
            { "MR43T","PR214" },
            { "R43"  ,"PR223" },
            { "R43N" ,"PR224" },
            { "R46N" ,"PR246" },
            { "R46TS","PR247" },
            { "R46TX","PR248" },
            { "S46"  ,"PR324" },
            { "SR46E","PR326" },
            { "47L"  ,"PR444" }
        };

        SortedList<string, string> BrandC = new SortedList<string, string>()
        {
            {"RBL8"   ,"PR214"},
            {"R6"     ,"PR223"},
            {"RN4"    ,"PR224"},
            {"RN8"    ,"PR246"},
            {"RBL17Y" ,"PR247"},
            {"RBL12-6","PR248"},
            {"J11"    ,"PR324"},
            {"XEJ8"   ,"PR326"},
            {"H12"    ,"PR444"}
        };

        SortedList<string, string> BrandX = new SortedList<string, string>()
        {
            {"14K22","PR214"},
            {"14K24","PR223"},
            {"14K30","PR224"},
            {"14K44","PR246"},
            {"14K33","PR247"},
            {"14K35","PR248"},
            {"14K38","PR324"},
            {"14K40","PR326"},
            {"14K45","PR444"} //changed last BrandX product code because there was another identical one (14K44)
        };

        SortedList<string, string>[] BrandLists = new SortedList<string, string>[3]; // create array of sorted lists 



        public string FindPart(SortedList<string, string> list, string part)
        {
            string VBNum;
           if (list.TryGetValue(part, out VBNum))  // if part number is found as key in list assign the value to VBNum 
            {
                return VBNum; 
            }
           else return "Fail"; // if part num isn't found return fail
        }

        private void btnLookup_Click(object sender, EventArgs e)
        {

            if (txtPartNum.Text == "" || cbxBrand.SelectedIndex == -1)
            {
                MessageBox.Show("Part number and Brand must be entered", "User input required", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            else
            {
                string partNum = txtPartNum.Text;
                int Brand = cbxBrand.SelectedIndex; 
                string RacNum;
                BrandLists[0] = BrandA; // populate array with the lists
                BrandLists[1] = BrandC;
                BrandLists[2] = BrandX;
                RacNum = FindPart(BrandLists[Brand], partNum); // use  method to find part num
                if (RacNum == "Fail") // if part wasn't found 
                {
                    MessageBox.Show("Part Number could not be found", "Enter valid part number", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    txtPartNum.Clear();
                    lblPartNum.Text = "";
                }
                else { lblPartNum.Text = RacNum; lblHeading.Visible = true; } // Display part num and make heading visible
            }

        }

        private void btnClear_Click(object sender, EventArgs e)
        {

        }

        public void ClearForm() // clear textboxes and remove heading
        {
            txtPartNum.Clear();
            lblPartNum.Text = "";
            cbxBrand.SelectedIndex = -1;
            lblHeading.Visible = false;
        }
        private void clearToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ClearForm();
            Form2.ActiveForm.Close();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void informationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Info infoform = new Info();
            infoform.ShowDialog();
        }
    }
}
