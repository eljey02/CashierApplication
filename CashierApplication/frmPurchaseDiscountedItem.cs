using System;
using System.Windows.Forms;
using ItemNamespace;

namespace CashierApplication
{
	public partial class frmPurchaseDiscountedItem : Form
	{
		private DiscountedItem?  discountedItem;

		public frmPurchaseDiscountedItem()
		{
			InitializeComponent();
			btnCompute.Click += btnCompute_Click;  // add this
			btnSubmit.Click += btnSubmit_Click;   // add this
		}

		private void btnCompute_Click(object sender, EventArgs e)
		{
			try
			{
				string name = txtItem.Text;
				double price = Convert.ToDouble(txtPrice.Text);
				int quantity = Convert.ToInt32(txtQuantity.Text);
				double discount = Convert.ToDouble(txtDiscount.Text);

				discountedItem = new DiscountedItem(name, price, quantity, discount);

				double total = discountedItem.getTotalPrice();
				lblTotalAmount.Text = total.ToString("F2");
			}
			catch (Exception ex)
			{
				MessageBox.Show("Error: " + ex.Message);
			}
		}

		private void btnSubmit_Click(object sender, EventArgs e)
		{
			if (discountedItem == null)
			{
				MessageBox.Show("Please click Compute first.", "Notice",
								MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			double payment = Convert.ToDouble(txtPayment.Text);
			discountedItem.setPayment(payment);

			double change = discountedItem.getChange();
			lblChange.Text = change.ToString("F2");
		}
	}
}