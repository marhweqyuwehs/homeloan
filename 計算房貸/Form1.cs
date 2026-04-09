using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace 計算房貸
{
    public partial class Form1 : Form
    {
        private bool darkMode = false;

        class HistoryItem
        {
            public double HousePrice;
            public string Currency;
            public string DownType;
            public double DownValue;
            public double Rate;
            public int Years;
            public int GraceYears;

            public override string ToString()
            {
                return "總價:" + HousePrice.ToString("N2") +
                       "萬, 幣值:" + Currency +
                       ", 自備款方式:" + DownType +
                       ", 自備:" + DownValue.ToString("N2") +
                       ", 利率:" + Rate.ToString("N2") + "%" +
                       ", 年限:" + Years + "年" +
                       ", 寬限:" + GraceYears + "年";
            }
        }

        private List<HistoryItem> historyData = new List<HistoryItem>();

        public Form1()
        {
            InitializeComponent();
            this.Size = new Size(1200, 720);
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cboCurrency.Items.Clear();
            cboCurrency.Items.Add("新台幣");
            cboCurrency.Items.Add("美元");
            cboCurrency.Items.Add("日圓");
            cboCurrency.SelectedIndex = 0;

            cboDownType.Items.Clear();
            cboDownType.Items.Add("比例(%)");
            cboDownType.Items.Add("金額(萬)");
            cboDownType.SelectedIndex = 0;

            txtHousePrice.Text = "11111";
            txtDownPayment.Text = "20";
            txtRate.Text = "2.15";
            txtYears.Text = "30";
            txtGraceYears.Text = "0";

            lblLoanAmount.Text = "貸款總金額：";
            lblMonthlyPayment.Text = "每月應繳金額：";
            lblFirstInterest.Text = "首期利息：";
            lblFirstPrincipal.Text = "首期本金：";
            lblTotalInterest.Text = "總利息支出：";
            lblTotalPayment.Text = "總還款金額：";

            dgvSchedule.Columns.Clear();
            dgvSchedule.Rows.Clear();
            dgvSchedule.Columns.Add("Month", "月份");
            dgvSchedule.Columns.Add("Principal", "本金");
            dgvSchedule.Columns.Add("Interest", "利息");
            dgvSchedule.Columns.Add("Balance", "剩餘貸款");

            dgvSchedule.AllowUserToAddRows = false;
            dgvSchedule.ReadOnly = true;
            dgvSchedule.RowHeadersVisible = false;
            dgvSchedule.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            double housePrice;
            double downValue;
            double annualRate;
            int years;
            int graceYears;

            if (!double.TryParse(txtHousePrice.Text, out housePrice))
            {
                MessageBox.Show("房屋總價輸入錯誤");
                return;
            }

            if (!double.TryParse(txtDownPayment.Text, out downValue))
            {
                MessageBox.Show("自備款輸入錯誤");
                return;
            }

            if (!double.TryParse(txtRate.Text, out annualRate))
            {
                MessageBox.Show("貸款利率輸入錯誤");
                return;
            }

            if (!int.TryParse(txtYears.Text, out years))
            {
                MessageBox.Show("貸款年限輸入錯誤");
                return;
            }

            if (!int.TryParse(txtGraceYears.Text, out graceYears))
            {
                MessageBox.Show("寬限期輸入錯誤");
                return;
            }

            if (housePrice <= 0 || downValue < 0 || annualRate < 0 || years <= 0 || graceYears < 0)
            {
                MessageBox.Show("請輸入合理的數值");
                return;
            }

            if (graceYears > years)
            {
                MessageBox.Show("寬限期不能大於貸款年限");
                return;
            }

            double downPaymentAmountWan;

            if (cboDownType.Text == "比例(%)")
            {
                downPaymentAmountWan = housePrice * downValue / 100.0;
            }
            else
            {
                downPaymentAmountWan = downValue;
            }

            if (downPaymentAmountWan >= housePrice)
            {
                MessageBox.Show("自備款不可大於或等於房屋總價");
                return;
            }

            double loanAmountWan = housePrice - downPaymentAmountWan;
            double loanAmount = loanAmountWan * 10000.0;

            double monthlyRate = annualRate / 100.0 / 12.0;
            int totalMonths = years * 12;
            int graceMonths = graceYears * 12;
            int repayMonths = totalMonths - graceMonths;

            double monthlyPayment = 0;
            double firstInterest = 0;
            double firstPrincipal = 0;
            double totalInterest = 0;
            double totalPayment = 0;

            dgvSchedule.Rows.Clear();

            double balance = loanAmount;

            if (monthlyRate == 0)
            {
                if (graceMonths > 0)
                {
                    monthlyPayment = balance / repayMonths;
                }
                else
                {
                    monthlyPayment = balance / totalMonths;
                }
            }

            if (graceMonths > 0)
            {
                for (int i = 1; i <= graceMonths; i++)
                {
                    double interest = balance * monthlyRate;
                    double principal = 0;

                    if (i == 1)
                    {
                        firstInterest = interest;
                        firstPrincipal = principal;
                    }

                    totalInterest += interest;

                    dgvSchedule.Rows.Add(
                        i.ToString(),
                        principal.ToString("N2"),
                        interest.ToString("N2"),
                        balance.ToString("N2")
                    );
                }
            }

            if (repayMonths > 0)
            {
                if (monthlyRate != 0)
                {
                    monthlyPayment = balance * monthlyRate * Math.Pow(1 + monthlyRate, repayMonths)
                                   / (Math.Pow(1 + monthlyRate, repayMonths) - 1);
                }

                for (int i = 1; i <= repayMonths; i++)
                {
                    double interest = balance * monthlyRate;
                    double principal = monthlyPayment - interest;
                    balance -= principal;

                    if (graceMonths == 0 && i == 1)
                    {
                        firstInterest = interest;
                        firstPrincipal = principal;
                    }

                    totalInterest += interest;

                    dgvSchedule.Rows.Add(
                        (graceMonths + i).ToString(),
                        principal.ToString("N2"),
                        interest.ToString("N2"),
                        Math.Max(balance, 0).ToString("N2")
                    );
                }
            }

            totalPayment = loanAmount + totalInterest;

            string currency = cboCurrency.Text;

            lblLoanAmount.Text = "貸款總金額：" + loanAmount.ToString("N2") + " " + currency;
            lblMonthlyPayment.Text = "每月應繳金額：" + monthlyPayment.ToString("N2") + " " + currency;
            lblFirstInterest.Text = "首期利息：" + firstInterest.ToString("N2") + " " + currency;
            lblFirstPrincipal.Text = "首期本金：" + firstPrincipal.ToString("N2") + " " + currency;
            lblTotalInterest.Text = "總利息支出：" + totalInterest.ToString("N2") + " " + currency;
            lblTotalPayment.Text = "總還款金額：" + totalPayment.ToString("N2") + " " + currency;

            HistoryItem item = new HistoryItem();
            item.HousePrice = housePrice;
            item.Currency = currency;
            item.DownType = cboDownType.Text;
            item.DownValue = downValue;
            item.Rate = annualRate;
            item.Years = years;
            item.GraceYears = graceYears;

            historyData.Add(item);
            lstHistory.Items.Add(item.ToString());
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtHousePrice.Text = "11111";
            cboCurrency.SelectedIndex = 0;
            cboDownType.SelectedIndex = 0;
            txtDownPayment.Text = "20";
            txtRate.Text = "2.15";
            txtYears.Text = "30";
            txtGraceYears.Text = "0";

            lblLoanAmount.Text = "貸款總金額：";
            lblMonthlyPayment.Text = "每月應繳金額：";
            lblFirstInterest.Text = "首期利息：";
            lblFirstPrincipal.Text = "首期本金：";
            lblTotalInterest.Text = "總利息支出：";
            lblTotalPayment.Text = "總還款金額：";

            dgvSchedule.Rows.Clear();
        }

        private void btnNote_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "1. 房屋總價以萬元輸入。\n" +
                "2. 自備款方式可選比例或金額。\n" +
                "3. 寬限期內只繳利息，不繳本金。\n" +
                "4. 右側表格為每月還款明細。",
                "註解"
            );
        }

        private void btnApplyHistory_Click(object sender, EventArgs e)
        {
            if (lstHistory.SelectedIndex < 0)
            {
                MessageBox.Show("請先選擇一筆歷史紀錄");
                return;
            }

            HistoryItem item = historyData[lstHistory.SelectedIndex];

            txtHousePrice.Text = item.HousePrice.ToString();
            cboCurrency.Text = item.Currency;
            cboDownType.Text = item.DownType;
            txtDownPayment.Text = item.DownValue.ToString();
            txtRate.Text = item.Rate.ToString();
            txtYears.Text = item.Years.ToString();
            txtGraceYears.Text = item.GraceYears.ToString();
        }

        private void btnExportCsv_Click(object sender, EventArgs e)
        {
            if (dgvSchedule.Rows.Count == 0)
            {
                MessageBox.Show("沒有資料可匯出");
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "CSV檔案|*.csv";
            sfd.FileName = "loan_schedule.csv";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                using (StreamWriter sw = new StreamWriter(sfd.FileName, false, Encoding.UTF8))
                {
                    sw.WriteLine("月份,本金,利息,剩餘貸款");

                    for (int i = 0; i < dgvSchedule.Rows.Count; i++)
                    {
                        sw.WriteLine(
                            dgvSchedule.Rows[i].Cells[0].Value + "," +
                            dgvSchedule.Rows[i].Cells[1].Value + "," +
                            dgvSchedule.Rows[i].Cells[2].Value + "," +
                            dgvSchedule.Rows[i].Cells[3].Value
                        );
                    }
                }

                MessageBox.Show("匯出完成");
            }
        }

        private void btnDarkMode_Click(object sender, EventArgs e)
        {
            darkMode = !darkMode;

            if (darkMode)
            {
                this.BackColor = Color.FromArgb(45, 45, 48);

                grpInput.BackColor = Color.FromArgb(45, 45, 48);
                grpInput.ForeColor = Color.White;

                grpResult.BackColor = Color.FromArgb(45, 45, 48);
                grpResult.ForeColor = Color.White;

                grpHistory.BackColor = Color.FromArgb(45, 45, 48);
                grpHistory.ForeColor = Color.White;

                lstHistory.BackColor = Color.FromArgb(30, 30, 30);
                lstHistory.ForeColor = Color.White;

                dgvSchedule.BackgroundColor = Color.FromArgb(30, 30, 30);
                dgvSchedule.DefaultCellStyle.BackColor = Color.FromArgb(30, 30, 30);
                dgvSchedule.DefaultCellStyle.ForeColor = Color.White;
                dgvSchedule.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(60, 60, 60);
                dgvSchedule.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                dgvSchedule.EnableHeadersVisualStyles = false;
            }
            else
            {
                this.BackColor = Color.WhiteSmoke;

                grpInput.BackColor = SystemColors.Control;
                grpInput.ForeColor = Color.Black;

                grpResult.BackColor = SystemColors.Control;
                grpResult.ForeColor = Color.Black;

                grpHistory.BackColor = SystemColors.Control;
                grpHistory.ForeColor = Color.Black;

                lstHistory.BackColor = Color.White;
                lstHistory.ForeColor = Color.Black;

                dgvSchedule.BackgroundColor = Color.White;
                dgvSchedule.DefaultCellStyle.BackColor = Color.White;
                dgvSchedule.DefaultCellStyle.ForeColor = Color.Black;
                dgvSchedule.ColumnHeadersDefaultCellStyle.BackColor = SystemColors.Control;
                dgvSchedule.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
                dgvSchedule.EnableHeadersVisualStyles = true;
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void grpInput_Enter(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void vScrollBar1_Scroll(object sender, ScrollEventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void lblPrice_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void cboCurrency_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cboDownType_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click_1(object sender, EventArgs e)
        {

        }

        private void dgvSchedule_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void lstHistory_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}