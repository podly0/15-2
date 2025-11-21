using System.Diagnostics.Eventing.Reader;

namespace CloneCustomer
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private Customer customer = null!;

        private void Form1_Load(object sender, EventArgs e)
        {
            customer = new("John", "Mendez", "jmendez@msysco.com");
            lblCustomer.Text = customer.GetDisplayText();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private CustomList<IDisplayable> MakeCopiesForDisplay(int Clones, ICloneable obj)
        {

            CustomList<IDisplayable> list = new();

            for (int i = 0; i < Clones; i++)
            {
                IDisplayable copy = (IDisplayable)obj.Clone();
                list.Add(copy);
            }

            return list;

        }

        private void btnClone_Click(object sender, EventArgs e)
        {
            string errorMessage = Validator.IsInt32(txtCopies.Text, "Clones");

            if (string.IsNullOrEmpty(errorMessage))
            {

                int clones = Convert.ToInt32(txtCopies.Text);
                CustomList<IDisplayable> list = MakeCopiesForDisplay(clones, customer);

                lstCustomers.Items.Clear();
                foreach (IDisplayable item in list)
                {
                    lstCustomers.Items.Add(item.GetDisplayText());
                }
            }
            else
            {
                MessageBox.Show(errorMessage, "Input Error");
            }
        }
    }

}