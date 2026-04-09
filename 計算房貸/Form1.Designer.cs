namespace 計算房貸
{
    partial class Form1
    {
        /// <summary>
        /// 設計工具所需的變數。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清除任何使用中的資源。
        /// </summary>
        /// <param name="disposing">如果應該處置受控資源則為 true，否則為 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 設計工具產生的程式碼

        /// <summary>
        /// 此為設計工具支援所需的方法 - 請勿使用程式碼編輯器修改
        /// 這個方法的內容。
        /// </summary>
        private void InitializeComponent()
        {
            this.grpInput = new System.Windows.Forms.GroupBox();
            this.txtGraceYears = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtGrace = new System.Windows.Forms.Label();
            this.cboDownType = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.cboCurrency = new System.Windows.Forms.ComboBox();
            this.lblRate = new System.Windows.Forms.Label();
            this.lblYear = new System.Windows.Forms.Label();
            this.txtDownPercent = new System.Windows.Forms.Label();
            this.lblPrice = new System.Windows.Forms.Label();
            this.txtYears = new System.Windows.Forms.TextBox();
            this.txtRate = new System.Windows.Forms.TextBox();
            this.txtDownPayment = new System.Windows.Forms.TextBox();
            this.txtHousePrice = new System.Windows.Forms.TextBox();
            this.grpResult = new System.Windows.Forms.GroupBox();
            this.lblTotalPayment = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.lblFirstPrincipal = new System.Windows.Forms.Label();
            this.lblTotalInterest = new System.Windows.Forms.Label();
            this.lblFirstInterest = new System.Windows.Forms.Label();
            this.lblMonthlyPayment = new System.Windows.Forms.Label();
            this.lblLoanAmount = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.pageSetupDialog1 = new System.Windows.Forms.PageSetupDialog();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.grpHistory = new System.Windows.Forms.GroupBox();
            this.btnApplyHistory = new System.Windows.Forms.Button();
            this.lstHistory = new System.Windows.Forms.ListBox();
            this.dgvSchedule = new System.Windows.Forms.DataGridView();
            this.btnExportCsv = new System.Windows.Forms.Button();
            this.grpInput.SuspendLayout();
            this.grpResult.SuspendLayout();
            this.grpHistory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSchedule)).BeginInit();
            this.SuspendLayout();
            // 
            // grpInput
            // 
            this.grpInput.Controls.Add(this.txtGraceYears);
            this.grpInput.Controls.Add(this.label2);
            this.grpInput.Controls.Add(this.txtGrace);
            this.grpInput.Controls.Add(this.cboDownType);
            this.grpInput.Controls.Add(this.label1);
            this.grpInput.Controls.Add(this.cboCurrency);
            this.grpInput.Controls.Add(this.lblRate);
            this.grpInput.Controls.Add(this.lblYear);
            this.grpInput.Controls.Add(this.txtDownPercent);
            this.grpInput.Controls.Add(this.lblPrice);
            this.grpInput.Controls.Add(this.txtYears);
            this.grpInput.Controls.Add(this.txtRate);
            this.grpInput.Controls.Add(this.txtDownPayment);
            this.grpInput.Controls.Add(this.txtHousePrice);
            this.grpInput.Location = new System.Drawing.Point(32, 28);
            this.grpInput.Name = "grpInput";
            this.grpInput.Size = new System.Drawing.Size(580, 300);
            this.grpInput.TabIndex = 0;
            this.grpInput.TabStop = false;
            this.grpInput.Text = "輸入";
            this.grpInput.Enter += new System.EventHandler(this.grpInput_Enter);
            // 
            // txtGraceYears
            // 
            this.txtGraceYears.Location = new System.Drawing.Point(173, 217);
            this.txtGraceYears.Name = "txtGraceYears";
            this.txtGraceYears.Size = new System.Drawing.Size(160, 27);
            this.txtGraceYears.TabIndex = 15;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(30, 224);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(137, 17);
            this.label2.TabIndex = 14;
            this.label2.Text = "寬限期(年，選填)";
            // 
            // txtGrace
            // 
            this.txtGrace.AutoSize = true;
            this.txtGrace.Location = new System.Drawing.Point(16, 227);
            this.txtGrace.Name = "txtGrace";
            this.txtGrace.Size = new System.Drawing.Size(0, 17);
            this.txtGrace.TabIndex = 13;
            // 
            // cboDownType
            // 
            this.cboDownType.FormattingEnabled = true;
            this.cboDownType.Location = new System.Drawing.Point(173, 87);
            this.cboDownType.Name = "cboDownType";
            this.cboDownType.Size = new System.Drawing.Size(120, 25);
            this.cboDownType.TabIndex = 12;
            this.cboDownType.SelectedIndexChanged += new System.EventHandler(this.cboDownType_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(339, 43);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(42, 17);
            this.label1.TabIndex = 10;
            this.label1.Text = "幣值";
            // 
            // cboCurrency
            // 
            this.cboCurrency.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCurrency.FormattingEnabled = true;
            this.cboCurrency.Items.AddRange(new object[] {
            "新台幣",
            "美元",
            "日圓"});
            this.cboCurrency.Location = new System.Drawing.Point(387, 40);
            this.cboCurrency.Name = "cboCurrency";
            this.cboCurrency.Size = new System.Drawing.Size(120, 25);
            this.cboCurrency.TabIndex = 9;
            this.cboCurrency.SelectedIndexChanged += new System.EventHandler(this.cboCurrency_SelectedIndexChanged);
            // 
            // lblRate
            // 
            this.lblRate.AutoSize = true;
            this.lblRate.Location = new System.Drawing.Point(59, 136);
            this.lblRate.Name = "lblRate";
            this.lblRate.Size = new System.Drawing.Size(99, 17);
            this.lblRate.TabIndex = 8;
            this.lblRate.Text = "貸款利率(%)";
            this.lblRate.Click += new System.EventHandler(this.label4_Click);
            // 
            // lblYear
            // 
            this.lblYear.AutoSize = true;
            this.lblYear.Location = new System.Drawing.Point(86, 180);
            this.lblYear.Name = "lblYear";
            this.lblYear.Size = new System.Drawing.Size(69, 17);
            this.lblYear.TabIndex = 7;
            this.lblYear.Text = "年限(年)";
            this.lblYear.Click += new System.EventHandler(this.label3_Click);
            // 
            // txtDownPercent
            // 
            this.txtDownPercent.AutoSize = true;
            this.txtDownPercent.Location = new System.Drawing.Point(99, 90);
            this.txtDownPercent.Name = "txtDownPercent";
            this.txtDownPercent.Size = new System.Drawing.Size(59, 17);
            this.txtDownPercent.TabIndex = 6;
            this.txtDownPercent.Text = "自備款";
            this.txtDownPercent.Click += new System.EventHandler(this.label2_Click);
            // 
            // lblPrice
            // 
            this.lblPrice.AutoSize = true;
            this.lblPrice.Location = new System.Drawing.Point(28, 43);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(139, 17);
            this.lblPrice.TabIndex = 5;
            this.lblPrice.Text = "房屋總價(萬元)(P)";
            this.lblPrice.Click += new System.EventHandler(this.lblPrice_Click);
            // 
            // txtYears
            // 
            this.txtYears.Location = new System.Drawing.Point(173, 170);
            this.txtYears.Name = "txtYears";
            this.txtYears.Size = new System.Drawing.Size(90, 27);
            this.txtYears.TabIndex = 3;
            // 
            // txtRate
            // 
            this.txtRate.Location = new System.Drawing.Point(173, 126);
            this.txtRate.Name = "txtRate";
            this.txtRate.Size = new System.Drawing.Size(90, 27);
            this.txtRate.TabIndex = 2;
            // 
            // txtDownPayment
            // 
            this.txtDownPayment.Location = new System.Drawing.Point(299, 85);
            this.txtDownPayment.Name = "txtDownPayment";
            this.txtDownPayment.Size = new System.Drawing.Size(160, 27);
            this.txtDownPayment.TabIndex = 1;
            // 
            // txtHousePrice
            // 
            this.txtHousePrice.Location = new System.Drawing.Point(173, 38);
            this.txtHousePrice.Name = "txtHousePrice";
            this.txtHousePrice.Size = new System.Drawing.Size(160, 27);
            this.txtHousePrice.TabIndex = 0;
            // 
            // grpResult
            // 
            this.grpResult.Controls.Add(this.lblTotalPayment);
            this.grpResult.Controls.Add(this.label11);
            this.grpResult.Controls.Add(this.lblFirstPrincipal);
            this.grpResult.Controls.Add(this.lblTotalInterest);
            this.grpResult.Controls.Add(this.lblFirstInterest);
            this.grpResult.Controls.Add(this.lblMonthlyPayment);
            this.grpResult.Controls.Add(this.lblLoanAmount);
            this.grpResult.Controls.Add(this.label5);
            this.grpResult.Location = new System.Drawing.Point(20, 410);
            this.grpResult.Name = "grpResult";
            this.grpResult.Size = new System.Drawing.Size(580, 230);
            this.grpResult.TabIndex = 1;
            this.grpResult.TabStop = false;
            this.grpResult.Text = "計算結果";
            this.grpResult.Enter += new System.EventHandler(this.groupBox2_Enter);
            // 
            // lblTotalPayment
            // 
            this.lblTotalPayment.AutoSize = true;
            this.lblTotalPayment.Location = new System.Drawing.Point(310, 85);
            this.lblTotalPayment.Name = "lblTotalPayment";
            this.lblTotalPayment.Size = new System.Drawing.Size(93, 17);
            this.lblTotalPayment.TabIndex = 7;
            this.lblTotalPayment.Text = "總還款金額";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(63, 250);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(93, 17);
            this.label11.TabIndex = 6;
            this.label11.Text = "總還款金額";
            // 
            // lblFirstPrincipal
            // 
            this.lblFirstPrincipal.AutoSize = true;
            this.lblFirstPrincipal.Location = new System.Drawing.Point(30, 175);
            this.lblFirstPrincipal.Name = "lblFirstPrincipal";
            this.lblFirstPrincipal.Size = new System.Drawing.Size(76, 17);
            this.lblFirstPrincipal.TabIndex = 5;
            this.lblFirstPrincipal.Text = "首期本金";
            // 
            // lblTotalInterest
            // 
            this.lblTotalInterest.AutoSize = true;
            this.lblTotalInterest.Location = new System.Drawing.Point(310, 40);
            this.lblTotalInterest.Name = "lblTotalInterest";
            this.lblTotalInterest.Size = new System.Drawing.Size(93, 17);
            this.lblTotalInterest.TabIndex = 4;
            this.lblTotalInterest.Text = "總利息支出";
            // 
            // lblFirstInterest
            // 
            this.lblFirstInterest.AutoSize = true;
            this.lblFirstInterest.Location = new System.Drawing.Point(30, 130);
            this.lblFirstInterest.Name = "lblFirstInterest";
            this.lblFirstInterest.Size = new System.Drawing.Size(76, 17);
            this.lblFirstInterest.TabIndex = 3;
            this.lblFirstInterest.Text = "首期利息";
            // 
            // lblMonthlyPayment
            // 
            this.lblMonthlyPayment.AutoSize = true;
            this.lblMonthlyPayment.Location = new System.Drawing.Point(28, 86);
            this.lblMonthlyPayment.Name = "lblMonthlyPayment";
            this.lblMonthlyPayment.Size = new System.Drawing.Size(114, 17);
            this.lblMonthlyPayment.TabIndex = 2;
            this.lblMonthlyPayment.Text = "每月應繳金額 ";
            // 
            // lblLoanAmount
            // 
            this.lblLoanAmount.AutoSize = true;
            this.lblLoanAmount.Location = new System.Drawing.Point(30, 40);
            this.lblLoanAmount.Name = "lblLoanAmount";
            this.lblLoanAmount.Size = new System.Drawing.Size(93, 17);
            this.lblLoanAmount.TabIndex = 1;
            this.lblLoanAmount.Text = "貸款總金額";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(160, 65);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(0, 17);
            this.label5.TabIndex = 0;
            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(80, 340);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(100, 45);
            this.btnReset.TabIndex = 3;
            this.btnReset.Text = "重置(E)";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnCalculate
            // 
            this.btnCalculate.Location = new System.Drawing.Point(240, 340);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(100, 45);
            this.btnCalculate.TabIndex = 4;
            this.btnCalculate.Text = "計算(C)";
            this.btnCalculate.UseVisualStyleBackColor = true;
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(650, 20);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(76, 17);
            this.label3.TabIndex = 5;
            this.label3.Text = "歷史紀錄";
            // 
            // grpHistory
            // 
            this.grpHistory.Controls.Add(this.btnApplyHistory);
            this.grpHistory.Controls.Add(this.lstHistory);
            this.grpHistory.Location = new System.Drawing.Point(650, 20);
            this.grpHistory.Name = "grpHistory";
            this.grpHistory.Size = new System.Drawing.Size(500, 300);
            this.grpHistory.TabIndex = 6;
            this.grpHistory.TabStop = false;
            this.grpHistory.Text = "歷史紀錄";
            // 
            // btnApplyHistory
            // 
            this.btnApplyHistory.Location = new System.Drawing.Point(20, 254);
            this.btnApplyHistory.Name = "btnApplyHistory";
            this.btnApplyHistory.Size = new System.Drawing.Size(460, 40);
            this.btnApplyHistory.TabIndex = 7;
            this.btnApplyHistory.Text = "套用選取紀錄";
            this.btnApplyHistory.UseVisualStyleBackColor = true;
            this.btnApplyHistory.Click += new System.EventHandler(this.btnApplyHistory_Click);
            // 
            // lstHistory
            // 
            this.lstHistory.FormattingEnabled = true;
            this.lstHistory.ItemHeight = 17;
            this.lstHistory.Location = new System.Drawing.Point(20, 40);
            this.lstHistory.Name = "lstHistory";
            this.lstHistory.Size = new System.Drawing.Size(460, 191);
            this.lstHistory.TabIndex = 0;
            this.lstHistory.SelectedIndexChanged += new System.EventHandler(this.lstHistory_SelectedIndexChanged);
            // 
            // dgvSchedule
            // 
            this.dgvSchedule.AllowUserToAddRows = false;
            this.dgvSchedule.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSchedule.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSchedule.Location = new System.Drawing.Point(650, 380);
            this.dgvSchedule.Name = "dgvSchedule";
            this.dgvSchedule.ReadOnly = true;
            this.dgvSchedule.RowHeadersVisible = false;
            this.dgvSchedule.RowHeadersWidth = 51;
            this.dgvSchedule.RowTemplate.Height = 27;
            this.dgvSchedule.Size = new System.Drawing.Size(500, 260);
            this.dgvSchedule.TabIndex = 7;
            this.dgvSchedule.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSchedule_CellContentClick);
            // 
            // btnExportCsv
            // 
            this.btnExportCsv.Location = new System.Drawing.Point(836, 326);
            this.btnExportCsv.Name = "btnExportCsv";
            this.btnExportCsv.Size = new System.Drawing.Size(120, 45);
            this.btnExportCsv.TabIndex = 8;
            this.btnExportCsv.Text = "匯出CSV";
            this.btnExportCsv.UseVisualStyleBackColor = true;
            this.btnExportCsv.Click += new System.EventHandler(this.btnExportCsv_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1330, 763);
            this.Controls.Add(this.btnExportCsv);
            this.Controls.Add(this.dgvSchedule);
            this.Controls.Add(this.grpHistory);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btnCalculate);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.grpResult);
            this.Controls.Add(this.grpInput);
            this.Font = new System.Drawing.Font("新細明體", 10F);
            this.Name = "Form1";
            this.Text = "個人房貸試算器";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.grpInput.ResumeLayout(false);
            this.grpInput.PerformLayout();
            this.grpResult.ResumeLayout(false);
            this.grpResult.PerformLayout();
            this.grpHistory.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSchedule)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpInput;
        private System.Windows.Forms.Label lblRate;
        private System.Windows.Forms.Label lblYear;
        private System.Windows.Forms.Label txtDownPercent;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.TextBox txtYears;
        private System.Windows.Forms.TextBox txtRate;
        private System.Windows.Forms.TextBox txtDownPayment;
        private System.Windows.Forms.TextBox txtHousePrice;
        private System.Windows.Forms.GroupBox grpResult;
        private System.Windows.Forms.Label lblMonthlyPayment;
        private System.Windows.Forms.Label lblLoanAmount;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblFirstInterest;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label lblFirstPrincipal;
        private System.Windows.Forms.Label lblTotalInterest;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cboCurrency;
        private System.Windows.Forms.ComboBox cboDownType;
        private System.Windows.Forms.Label txtGrace;
        private System.Windows.Forms.PageSetupDialog pageSetupDialog1;
        private System.Windows.Forms.TextBox txtGraceYears;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.Label lblTotalPayment;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox grpHistory;
        private System.Windows.Forms.ListBox lstHistory;
        private System.Windows.Forms.Button btnApplyHistory;
        private System.Windows.Forms.DataGridView dgvSchedule;
        private System.Windows.Forms.Button btnExportCsv;
    }
}

