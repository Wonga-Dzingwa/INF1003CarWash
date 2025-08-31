using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace INF_1003F_Project_DZNWON001
{
    class Calculations
    {
        private int Stereo = 5999;
        private int Interior = 29999;
        private int Computer = 15900;
        private int Standard = 0;
        private int Paint = 9999;
        private int CustomDetail = 12999;
        private double TaxPerc = 0.15;
        public double CarCost;
        private bool getstereo;
        private bool getleather;
        private bool getcomputer;
        private bool getstandard;
        private bool getpaint;
        private bool getcustom;
        public double Subtotal = 0;
        public double AccessCost = 0;
        public double TaxAmount  = 0;
        public double Total = 0;
        public double AmountDue = 0;

        //check what accessories and which exterior finish the user has selected 
        public bool GetStereo
        {
            get { return getstereo; }
            set { getstereo = value; }
        }

        public bool GetLeather
        {
            get { return getleather; }
            set { getleather = value; }
        }

        public bool GetComputer
        {
            get { return getcomputer; }
            set { getcomputer = value; }
        }

        public bool GetStandard
        {
            get { return getstandard; }
            set { getstandard = value; }
        }

        public bool GetPaint
        {
            get { return getpaint; }
            set { getpaint = value; }
        }

        public bool GetCustom
        {
            get { return getcustom; }
            set { getcustom = value; }
        }

        
        public double GetAccessPrice() // add cost of accessory to AccessCost if user has selected it
        {
            if (getstereo) { AccessCost += Stereo; }
            if (getleather) { AccessCost += Interior; }
            if (getcomputer) { AccessCost += Computer; }
            if (getstandard) { AccessCost += Standard; }
            if (getpaint) { AccessCost += Paint; }
            if (getcustom) { AccessCost += CustomDetail; }
            return AccessCost;
        }

        public double GetSubtotal(double SalesPrice)
        {
            Subtotal = SalesPrice + AccessCost;
            return Subtotal;
        }

        public double GetTax()
        {
            TaxAmount = Subtotal * TaxPerc;
            return TaxAmount;
        }

        public double GetTotal()
        {
            Total = Subtotal + TaxAmount;
            return Total;
        }

        public double GetAmountDue(double TradeIn)
        {
            return Total - TradeIn;
        }



    }
}
