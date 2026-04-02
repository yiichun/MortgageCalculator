using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _1131520_hw1
{
    public partial class frmCalculator : Form
    {
        public frmCalculator()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            rbDownPaymentPercent.Checked = true;
            txtDownPaymentValue.Text = "20"; 
        }

        private void rbDownPaymentPercent_CheckedChanged(object sender, EventArgs e)
        {
            if (rbDownPaymentPercent.Checked)
                lblDPUnit.Text = "%";
        }

        private void rbDownPaymentAmount_CheckedChanged(object sender, EventArgs e)
        {
            if (rbDownPaymentAmount.Checked)
                lblDPUnit.Text = "元";
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            //防呆機制
            //房屋總價
            if (!double.TryParse(txtTotalPrice.Text, out double totalPrice) || totalPrice <= 0)
            {
                MessageBox.Show("房屋總價請輸入大於 0 的數字");
                txtTotalPrice.Focus();
                return;
            }
            //自備款
            if (!double.TryParse(txtDownPaymentValue.Text, out double dpValue) || dpValue < 0)
            {
                MessageBox.Show("自備款請輸入數字（不可為負數）");
                txtDownPaymentValue.Focus();
                return;
            }
            //貸款利率
            if (!double.TryParse(txtInterestRate.Text, out double annualRatePct) || annualRatePct < 0)
            {
                MessageBox.Show("貸款利率請輸入數字（不可為負數）");
                txtInterestRate.Focus();
                return;
            }
            //貸款年限
            if (!double.TryParse(txtLoanTerm.Text, out double loanYears) || loanYears <= 0)
            {
                MessageBox.Show("貸款年限請輸入大於 0 的數字");
                txtLoanTerm.Focus();
                return;
            }
            //貸款期
            double graceYears = 0;
            if (!string.IsNullOrWhiteSpace(txtGracePeriod.Text))
            {
                if (!double.TryParse(txtGracePeriod.Text, out graceYears) || graceYears < 0)
                {
                    MessageBox.Show("寬限期請輸入有效數字", "輸入錯誤");
                    txtGracePeriod.Focus();
                    return;
                }
                if (graceYears >= loanYears)
                {
                    MessageBox.Show("寬限期必須「小於」貸款年限", "邏輯錯誤");
                    txtGracePeriod.Focus();
                    return;
                }
            }

            //先確認自備款方式有寫
            double downPaymentAmount = rbDownPaymentPercent.Checked ?
                                       totalPrice * (dpValue / 100) : dpValue;

            //自備款不可以大於房屋總價
            if (downPaymentAmount >= totalPrice)
            {
                MessageBox.Show("自備款不可大於房屋總價");
                return;
            }

            //計算
            double loanAmount = totalPrice - downPaymentAmount;
            double monthlyRate = (annualRatePct / 100) / 12;
            int totalMonths = (int)(loanYears * 12);
            int graceMonths = (int)(graceYears * 12);
            int paymentMonths = totalMonths - graceMonths;

            //本息平均攤還
            double averageRepaymentRate = (Math.Pow(1 + monthlyRate, paymentMonths) * monthlyRate)
                                         / (Math.Pow(1 + monthlyRate, paymentMonths) - 1);
            double monthlyPayment = loanAmount * averageRepaymentRate;
            double firstMonthInterest = loanAmount * monthlyRate;
            double firstMonthPrincipal = (graceMonths > 0) ? 0 : (monthlyPayment - firstMonthInterest);

            //總支出
            double totalRepayment = (firstMonthInterest * graceMonths) + (monthlyPayment * paymentMonths);
            double totalInterest = totalRepayment - loanAmount;

            //輸出結果
            lblTotalLoan.Text = loanAmount.ToString("N2");
            lblMonthlyPayment.Text = monthlyPayment.ToString("N2");
            lblFirstInterest.Text = firstMonthInterest.ToString("N2");
            lblFirstPrincipal.Text = firstMonthPrincipal.ToString("N2");
            lblTotalInterest.Text = totalInterest.ToString("N2");
            lblTotalPayback.Text = (totalRepayment + downPaymentAmount).ToString("N2");
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            //input
            txtTotalPrice.Clear();
            txtDownPaymentValue.Text = "20";
            rbDownPaymentPercent.Checked = true;
            txtInterestRate.Clear();
            txtLoanTerm.Clear();
            txtGracePeriod.Clear();

            //output
            lblTotalLoan.Text = "0.00";
            lblMonthlyPayment.Text = "0.00";
            lblFirstInterest.Text = "0.00";
            lblFirstPrincipal.Text = "0.00";
            lblTotalInterest.Text = "0.00";
            lblTotalPayback.Text = "0.00";
        }

        private void frmCalculator_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                btnClear_Click(sender, e);
            }
        }
    }
}
