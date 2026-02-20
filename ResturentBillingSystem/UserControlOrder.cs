using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WFADBG;
using static System.Net.Mime.MediaTypeNames;

namespace ResturentBillingSystem
{
    public partial class UserControlOrder : UserControl
    {
        double GrandPrice = 0;
        double priceTotal = 0;
        double price = 0;
        double quantity = 0;
        public string Seller = null;

        DateTime purchaseDate = DateTime.Now;


        private DataAccess Da { get; set; }
        public UserControlOrder()
        {
            InitializeComponent();
            this.Da = new DataAccess();
            this.PopulateGidView();
        }

        public UserControlOrder(string text) : this() 
        {
            Seller = text;
        }

        public void PopulateGidView(string sql = "select *  from FoodItem ;")
        {
            var ds = this.Da.ExecuteQuery(sql);

            this.dgbFood.AutoGenerateColumns = false;
            this.dgbFood.DataSource = ds.Tables[0];

        }

        private void dgbFood_DoubleClick(object sender, EventArgs e)
        {
            this.mtxtFoodID.Text = dgbFood.CurrentRow.Cells["FoodID"].Value.ToString();
            this.mtxtItemName.Text = dgbFood.CurrentRow.Cells["FoodName"].Value.ToString();
            this.mtxtPrice.Text = dgbFood.CurrentRow.Cells["Price"].Value.ToString();
            
        }

        private bool IsValidToAdd()
        {
            if (String.IsNullOrEmpty(this.mtxtFoodID.Text) || String.IsNullOrEmpty(this.mtxtItemName.Text)
            || String.IsNullOrEmpty(this.mtxtPrice.Text) || String.IsNullOrEmpty(this.mcmbQuantity.Text))
                return false;
            else
                return true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (!this.IsValidToAdd())
                {
                    MessageBox.Show("Please fill all the information");
                    return;
                }
                var qt = this.mcmbQuantity.Text;
                if (!double.TryParse(qt, out quantity) || quantity <= 0)
                {
                    MessageBox.Show("Quantity must be a positive number.");
                    return;
                }

                var pp = this.mtxtPrice.Text;
                if (!double.TryParse(pp, out price) || price < 0)
                {
                    MessageBox.Show("Price is not a valid number.");
                    return;
                }

                this.CalculatePrice(quantity, price);

                // prevent empty item name
                var itemName = this.mtxtItemName.Text?.Trim();
                if (string.IsNullOrEmpty(itemName))
                {
                    MessageBox.Show("Item name is empty.");
                    return;
                }

                // add to cart
                dgvCart.Rows.Add(itemName, priceTotal);
                GrandPrice += priceTotal;
                lblTotalBill.Text = GrandPrice.ToString("0.00");
                this.clearAll();
            }

            catch (Exception exc)
            {
                MessageBox.Show("Error has occured:\n" + exc.Message);
            }
        }

        private void CalculatePrice(double quantity, double price)
        {
            priceTotal = quantity * price;
        }


        private void clearAll()
        {
            this.mtxtFoodID.Clear();
            this.mtxtItemName.Clear();
            this.mtxtPrice.Clear();
            this.mcmbQuantity.SelectedIndex = -1;
            this.dgbFood.ClearSelection();
        }


        private bool IsValidToOrder()
        {
            if (String.IsNullOrEmpty(this.txtCustomerName.Text) || String.IsNullOrEmpty(this.cmbPaymentMathod.Text) )
                return false;
            else
                return true;
        }
        private void btnConfirmOrder_Click(object sender, EventArgs e)
        {
            try
            {
                if (!this.IsValidToOrder())
                {
                    MessageBox.Show("Please Give Customer Name and Select Payment Mathod");
                    return;
                }
                // compute total amount from cart instead of trusting label
                double totalAmount = 0;
                foreach (DataGridViewRow r in dgvCart.Rows)
                {
                    if (r.Cells.Count > 1 && double.TryParse(r.Cells[1].Value?.ToString(), out var v)) totalAmount += v;
                }

                var purchaseTime = DateTime.Now.ToString("dd-MMM-yy hh:mm:ss tt");

                if (totalAmount <= 0)
                {
                    MessageBox.Show("Cart is empty or total is invalid.");
                    return;
                }

                var query1 = "INSERT INTO Bills (TotalBill, Seller, PaymentMathod, PurchaseTimeAndDate) VALUES (@total, @seller, @pmethod, @pdate);";
                var parameters1 = new System.Collections.Generic.Dictionary<string, object>()
                {
                    {"@total", totalAmount},
                    {"@seller", Seller ?? string.Empty},
                    {"@pmethod", this.cmbPaymentMathod.Text ?? string.Empty},
                    {"@pdate", purchaseTime}
                };

                var query2 = "INSERT INTO Customer (CustomerName, TotalPurchaseAmount, PaymentMathod, PurchaseTimeAndDate) VALUES (@cname, @total, @pmethod, @pdate);";
                var parameters2 = new System.Collections.Generic.Dictionary<string, object>()
                {
                    {"@cname", this.txtCustomerName.Text ?? string.Empty},
                    {"@total", totalAmount},
                    {"@pmethod", this.cmbPaymentMathod.Text ?? string.Empty},
                    {"@pdate", purchaseTime}
                };

                var count = this.Da.ExecuteDMLQuery(query1, parameters1);
                var count2 = this.Da.ExecuteDMLQuery(query2, parameters2);

                if (count > 0)
                {
                    MessageBox.Show($"Order Completed \nCustomer Name :{this.txtCustomerName.Text}\nTotal Amount :{totalAmount:0.00}\nPayment Method: {this.cmbPaymentMathod.Text}\nPurchase :{purchaseTime}");
                    GrandPrice = 0;
                    this.lblTotalBill.Text = "0.00";
                    this.dgvCart.Rows.Clear();
                    this.cmbPaymentMathod.SelectedIndex = -1;
                }
                else
                {
                    MessageBox.Show("Order failed");
                }


            }

            catch (Exception exc)
            {
                MessageBox.Show("Error has occured:\n" + exc.Message);
            }
        }

        private void btnSearchFood_Click(object sender, EventArgs e)
        {
            var sql = "select *  from FoodItem where FoodName like '%" + this.txtSearchFood.Text + "%';";
            this.PopulateGidView(sql);
        }

        private void txtSearchFood_TextChanged(object sender, EventArgs e)
        {
            var sql = "select *  from FoodItem where FoodName like '" + this.txtSearchFood.Text + "%';";
            this.PopulateGidView(sql);
        }


    }

}
