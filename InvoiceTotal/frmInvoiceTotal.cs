namespace InvoiceTotal
{
    public partial class frmInvoiceTotal : Form
    {
        public frmInvoiceTotal()
        {
            InitializeComponent();
        }

        int numberOfInvoices = 0;
        decimal totalOfInvoices = 0m;
        decimal avgOfInvoices = 0m;

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtEnterSubtotal.Text, out decimal subtotal))
            {
                MessageBox.Show("Please enter a valid subtotal.", "Invalid Entry",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEnterSubtotal.Focus();
                return;
            }

            if (subtotal < 0m)
            {
                MessageBox.Show("Subtotal cannot be negative.", "Invalid Entry",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEnterSubtotal.Focus();
                return;
            }

            decimal discountPct = .25m;
            decimal discountAmt = Math.Round(subtotal * discountPct, 2);
            decimal invoiceTotal = Math.Round(subtotal - discountAmt, 2);

            txtSubtotal.Text = subtotal.ToString("c");
            txtDiscountPct.Text = discountPct.ToString("p1");
            txtDiscountAmt.Text = discountAmt.ToString("c");
            txtTotal.Text = invoiceTotal.ToString("c");

            numberOfInvoices++;
            totalOfInvoices += invoiceTotal;
            avgOfInvoices = totalOfInvoices / numberOfInvoices;

            txtNumberOfInvoices.Text = numberOfInvoices.ToString();
            txtTotalOfInvoices.Text = totalOfInvoices.ToString("c");
            txtAvgOfInvoices.Text = avgOfInvoices.ToString("c");

            txtEnterSubtotal.Text = "";
            txtEnterSubtotal.Focus();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            numberOfInvoices = 0;
            totalOfInvoices = 0m;
            avgOfInvoices = 0m;

            txtNumberOfInvoices.Text = "";
            txtTotalOfInvoices.Text = "";
            txtAvgOfInvoices.Text = "";

            // Clear entry and per-invoice display fields
            txtEnterSubtotal.Text = "";
            txtSubtotal.Text = "";
            txtDiscountPct.Text = "";
            txtDiscountAmt.Text = "";
            txtTotal.Text = "";

            txtEnterSubtotal.Focus();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}