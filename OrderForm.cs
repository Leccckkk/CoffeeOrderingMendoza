using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Schema;

namespace CoffeeOrderingMendoza
{
    public partial class OrderForm : Form
    {

        public OrderForm()
        {
            InitializeComponent();

        }
        
        double Total = 0; 
        int Count = 0;
        double[,] BevPriceArray = { { 130, 140, 140, 145, 120, 120, 135, 140 }, { 145, 155, 155, 160, 130, 140, 145, 150 }, { 155, 165, 165, 170, 140, 150, 155, 160 } };
        double[] PasPriceArray = { 80, 100, 80, 90, 85, 120 };
        string[] SizeArray = { "Tall", "Grande", "Venti" }, BeveragesArray = { "Mocha", "Cappucino", "Coffee Jelly", "Java Chip" }, PastriesArray = { "Choco Donut", "Sticky Cinnamon", "Pizza Slice", "Ham and Cheese Sandwich", "Chip Cookies", "Sliced Cake" };
        string[] CustItem = new string[100], CustType = new string[100], CustSize = new string[100], CustQuantity = new string[100], CustAmount = new string[100];
        private void AddOrderBtn_Click(object sender, EventArgs e)
        {

            
            // Errors
            if (OrdTypeCmbox.SelectedIndex == -1)
            { 
                MessageBox.Show("Choose Order Type!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (ItemCmbox.SelectedIndex == -1)
            {
                MessageBox.Show("Choose an Item!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (OrdTypeCmbox.SelectedIndex == 0 && SizeCmbox.SelectedIndex == -1)
            {
                MessageBox.Show("Choose a size for your Beverage!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (OrdTypeCmbox.SelectedIndex == 0 && BevTypeCmbox.SelectedIndex == -1)
            {
                MessageBox.Show("Choose Beverage Type!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            // Arrays
            // y = size, x = item
            else
            {
                string Size="", Item="", Type = "";
                double Price = 0;
                int x = 0, Quantity = 0;
                if (BevTypeCmbox.SelectedIndex == 1)
                {
                    x += 4;
                }
                if (OrdTypeCmbox.SelectedIndex == 0)
                {
                    
                    Price = BevPriceArray[SizeCmbox.SelectedIndex, ItemCmbox.SelectedIndex + x];
                    Size = SizeArray[SizeCmbox.SelectedIndex];
                    Item = BeveragesArray[ItemCmbox.SelectedIndex];
                    if (BevTypeCmbox.SelectedIndex == 0)
                    {
                        Type = "Frappe";
                    }
                    else if (BevTypeCmbox.SelectedIndex == 1)
                    {
                        Type = "Hot Beverage";
                    }
                }
                else if (OrdTypeCmbox.SelectedIndex == 1)
                {
                    Size = "N/A";
                    Item = PastriesArray[ItemCmbox.SelectedIndex];
                }
                if (OrdTypeCmbox.SelectedIndex == 1)
                {
                    Price = PasPriceArray[ItemCmbox.SelectedIndex];
                    Type = "Pastry";
                }
                Quantity = Convert.ToInt16(numericUpDown1.Value);
                
                Total += Price*Quantity;
                OrderDetTxt.AppendText(Environment.NewLine + Item + " - " + Type + " - " + Size + " - " + Quantity + "pc/s - " + Price*Quantity + "php");
                TotalTxt.Text = Convert.ToString(Total + "php");

                // Summary Arrays
                
                CustItem[Count] = Item;
                CustType[Count] = Type;
                CustSize[Count] = Size;
                CustQuantity[Count] = Convert.ToString(Quantity);
                CustAmount[Count] = Convert.ToString(Price*Quantity);
                Count += 1;
                
            }
        }
            
            
                

                

        private void OrdTypeCmbox_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            if (OrdTypeCmbox.SelectedIndex == 0)
            {
                ItemCmbox.Items.Clear();
                for (int n=0; n < 4; n++)
                {
                    ItemCmbox.Items.Add(BeveragesArray[n]);
                }
                
                SizeCmbox.SelectedIndex = -1;
                BevTypeCmbox.SelectedIndex = -1;
                SizeCmbox.Enabled = true;
                BevTypeCmbox.Enabled = true;
            }
            else if (OrdTypeCmbox.SelectedIndex == 1)
            {
                ItemCmbox.Items.Clear();
                for (int n = 0; n < 6; n++)
                {
                    ItemCmbox.Items.Add(PastriesArray[n]);
                }
                SizeCmbox.SelectedIndex = -1;
                BevTypeCmbox.SelectedIndex = -1;
                SizeCmbox.Enabled = false;
                BevTypeCmbox.Enabled = false;
            }
        }

        private void ClearBtn_Click(object sender, EventArgs e)
        {
            OrdTypeCmbox.SelectedIndex = -1;
            ItemCmbox.Items.Clear();
            SizeCmbox.SelectedIndex = -1;
            BevTypeCmbox.SelectedIndex = -1;
            numericUpDown1.Value = 1;
            SizeCmbox.Enabled = false;
            BevTypeCmbox.Enabled = false;
        }

        public void ComOrderBtn_Click(object sender, EventArgs e)
        {
            
            string[] CustItem2 = CustItem;
            string[] CustType2 = CustType;
            string[] CustSize2 = CustSize;
            string[] CustQuantity2 = CustQuantity;
            string[] CustAmount2 = CustAmount;

            GlobalData.CustItemArray = CustItem2;
            GlobalData.CustTypeArray = CustType2;
            GlobalData.CustSizeArray = CustSize2;
            GlobalData.CustQuantityArray = CustQuantity2;
            GlobalData.CustAmountArray = CustAmount2;
            GlobalData.Total = TotalTxt.Text;
            SummaryForm thirdForm = new SummaryForm();
            thirdForm.Show();
            this.Hide();
        }
    }
}
