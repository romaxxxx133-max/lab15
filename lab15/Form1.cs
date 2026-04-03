using System;
using System.Windows.Forms;

namespace lab15
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            cmbBank.Items.Add("PrivatBank");
            cmbBank.Items.Add("OschadBank");
            cmbBank.Items.Add("MonoBank");

            cmbBank.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBank.SelectedIndex = 0;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            double amount;
            int months;

            if (!double.TryParse(txtAmount.Text, out amount) || amount <= 0)
            {
                MessageBox.Show("¬вед≥ть коректну суму кредиту!");
                return;
            }

            if (!int.TryParse(txtMonths.Text, out months) || months <= 0)
            {
                MessageBox.Show("¬вед≥ть коректний терм≥н у м≥с€ц€х!");
                return;
            }

            ICreditStrategy strategy = null;

            switch (cmbBank.SelectedItem.ToString())
            {
                case "PrivatBank":
                    strategy = new PrivatBankStrategy();
                    break;

                case "OschadBank":
                    strategy = new OschadBankStrategy();
                    break;

                case "MonoBank":
                    strategy = new MonoBankStrategy();
                    break;

                default:
                    MessageBox.Show("ќбер≥ть банк!");
                    return;
            }

            CreditCalculator calculator = new CreditCalculator(strategy);
            double overpayment = calculator.Calculate(amount, months);

            label5.Text = overpayment.ToString("0.00") + " грн";
        }
    }
}