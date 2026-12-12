using System;
using System.Windows.Forms;

namespace simple_payroll_system
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            btnCalculate.Click += btnCalculate_Click;
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            string employeeName = txtEmployeeName.Text.Trim();

            // Check employee name
            if (employeeName.Length < 3)
            {
                MessageBox.Show("Name must contain at least 3 characters.");
                return;
            }

            if (employeeName[0] < 'A' || employeeName[0] > 'Z')
            {
                MessageBox.Show("Name must start with a capital letter.");
                return;
            }

            foreach (char ch in employeeName)
            {
                if (char.IsDigit(ch))
                {
                    MessageBox.Show("Name must not contain numbers.");
                    return;
                }
            }

            int basicSalary;
            int overtimeHours;
            int bonus;

            // Convert input
            try
            {
                basicSalary = int.Parse(txtBasicSalary.Text);
                overtimeHours = int.Parse(txtOvertimeHours.Text);
                bonus = int.Parse(txtBonus.Text);
            }
            catch
            {
                MessageBox.Show("Please enter valid numbers.");
                return;
            }

            // Validate salary
            if (!ValidateSalary(basicSalary, overtimeHours, bonus))
            {
                return;
            }

            int overtimePayment = CalculateOvertime(overtimeHours);

            int grossSalary = CalculateGrossSalary(
                basicSalary, overtimePayment, bonus);

            double tax = CalculateTax(grossSalary);

            double netSalary = CalculateNetSalary(grossSalary, tax);

            DisplayResult(grossSalary, tax, netSalary);
        }

        // Validate Salary
        private bool ValidateSalary(int basicSalary,
                                    int overtimeHours,
                                    int bonus)
        {
            if (basicSalary <= 0)
            {
                MessageBox.Show("Basic salary must be greater than 0.");
                return false;
            }

            if (overtimeHours < 0 || overtimeHours > 100)
            {
                MessageBox.Show("Overtime must be between 0 and 100.");
                return false;
            }

            if (bonus < 0 || bonus > 10000)
            {
                MessageBox.Show("Bonus must be between 0 and 10000.");
                return false;
            }

            return true;
        }

        // Calculate Overtime
        private int CalculateOvertime(int overtimeHours)
        {
            return overtimeHours * 15;
        }

        // Calculate Gross Salary
        private int CalculateGrossSalary(int basicSalary,
                                         int overtimePayment,
                                         int bonus)
        {
            return basicSalary + overtimePayment + bonus;
        }

        // Calculate Tax
        private double CalculateTax(int grossSalary)
        {
            return grossSalary * 0.05;
        }

        // Calculate Net Salary
        private double CalculateNetSalary(int grossSalary, double tax)
        {
            return grossSalary - tax;
        }

        // Display Results
        private void DisplayResult(int grossSalary,
                                   double tax,
                                   double netSalary)
        {
            txtGross.Text = grossSalary.ToString("N0");
            lblTax.Text = tax.ToString("N2");
            txtNet.Text = netSalary.ToString("N2");
        }

        // Ref Parameter and Default Argument
        private void AddBonus(ref int salary, int bonus = 100)
        {
            salary = salary + bonus;
        }

        // Existing Designer Events
        private void textBox4_TextChanged(object sender, EventArgs e)
        {
        }

        private void textBox4_TextChanged_1(object sender, EventArgs e)
        {
        }
    }
}