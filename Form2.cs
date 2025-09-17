using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CoffeeOrderingMendoza
{
    public partial class SummaryForm : Form
    {
        public SummaryForm()
        {
            InitializeComponent();
        }

        string CustomerName = GlobalData.CustomerName;
        string CustomerType = GlobalData.CustomerType;
        string Date = GlobalData.Date;
        string Time = GlobalData.Time;
        string Total = GlobalData.Total;
        string[] ArrayItem = GlobalData.CustItemArray;
        string[] TypeArray = GlobalData.CustTypeArray;
        string[] SizeArray = GlobalData.CustSizeArray;
        string[] QuantityArray = GlobalData.CustQuantityArray;
        string[] AmountArray = GlobalData.CustAmountArray;

        private void SummaryForm_Activated(object sender, EventArgs e)
        {
            // Customer Details
            NameTxt.Text = CustomerName;
            CusTypeTxt.Text = CustomerType;
            DateTxt.Text = Date;
            TimeTxt.Text = Time;
            TotalTxt.Text = Total;

            // Summary
            for (int n = 0; n < ArrayItem.Length; n++)
            {
                if (ArrayItem[n] != null)
                {
                    ItemTxt.AppendText(Environment.NewLine + ArrayItem[n]);
                    TypeTxt.AppendText(Environment.NewLine + TypeArray[n]);
                    SizeTxt.AppendText(Environment.NewLine + SizeArray[n]);
                    QuanTxt.AppendText(Environment.NewLine + QuantityArray[n] + "pc/s");
                    AmountTxt.AppendText(Environment.NewLine + AmountArray[n] + "p");
                }
            }

        }

        private void ExitBtn_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void OrderAgainBtn_Click(object sender, EventArgs e)
        {
            CustomerForm firstForm = new CustomerForm();
            firstForm.Show();
            this.Hide();
        }
    }
}
