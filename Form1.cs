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
    public partial class CustomerForm : Form
    {
        public CustomerForm()
        {
            InitializeComponent();
        }

        private void OrderBtn_Click(object sender, EventArgs e)
        {
            // Error
            if (string.IsNullOrWhiteSpace(CustNameInp.Text))
            {
                MessageBox.Show("Enter Customer Name!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (CustTypeCmbox.SelectedIndex == -1)
            {
                MessageBox.Show("Choose Customer Type!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            
            // Everything
            else
            {
                {
                    string CustName = CustNameInp.Text;
                    string CustType = CustTypeCmbox.Text;
                    string Date = dateTimePicker1.Text;
                    string Time = dateTimePicker2.Text;
                    GlobalData.CustomerName = CustName;
                    GlobalData.CustomerType = CustType;
                    GlobalData.Date = Date;
                    GlobalData.Time = Time;
                    OrderForm secondForm = new OrderForm();
                    secondForm.Show();             
                    this.Hide();
                }
            }
        }

        private void ClearBtn_Click(object sender, EventArgs e)
        {
            CustNameInp.Clear();
            CustTypeCmbox.SelectedIndex = -1;
        }
    }
}
