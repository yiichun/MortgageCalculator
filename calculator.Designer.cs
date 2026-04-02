namespace _1131520_hw1
{
    partial class frmCalculator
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
            this.label1 = new System.Windows.Forms.Label();
            this.grpOutput = new System.Windows.Forms.GroupBox();
            this.lblTotalPrice = new System.Windows.Forms.Label();
            this.txtTotalPrice = new System.Windows.Forms.TextBox();
            this.lblDownPayment = new System.Windows.Forms.Label();
            this.rbDownPaymentPercent = new System.Windows.Forms.RadioButton();
            this.rbDownPaymentAmount = new System.Windows.Forms.RadioButton();
            this.txtDownPaymentValue = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtInterestRate = new System.Windows.Forms.TextBox();
            this.txtLoanTerm = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txtGracePeriod = new System.Windows.Forms.TextBox();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.lblTotalLoan = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.lblMonthlyPayment = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.lblFirstInterest = new System.Windows.Forms.Label();
            this.lblFirstPrincipal = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.lblTotalInterest = new System.Windows.Forms.Label();
            this.lblTotalPayback = new System.Windows.Forms.Label();
            this.label21 = new System.Windows.Forms.Label();
            this.label22 = new System.Windows.Forms.Label();
            this.lblDPUnit = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.grpInput.SuspendLayout();
            this.grpOutput.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpInput
            // 
            this.grpInput.Controls.Add(this.label19);
            this.grpInput.Controls.Add(this.label16);
            this.grpInput.Controls.Add(this.label17);
            this.grpInput.Controls.Add(this.lblDPUnit);
            this.grpInput.Controls.Add(this.txtGracePeriod);
            this.grpInput.Controls.Add(this.label6);
            this.grpInput.Controls.Add(this.label5);
            this.grpInput.Controls.Add(this.txtLoanTerm);
            this.grpInput.Controls.Add(this.txtInterestRate);
            this.grpInput.Controls.Add(this.label4);
            this.grpInput.Controls.Add(this.label3);
            this.grpInput.Controls.Add(this.label2);
            this.grpInput.Controls.Add(this.txtDownPaymentValue);
            this.grpInput.Controls.Add(this.rbDownPaymentAmount);
            this.grpInput.Controls.Add(this.rbDownPaymentPercent);
            this.grpInput.Controls.Add(this.lblDownPayment);
            this.grpInput.Controls.Add(this.txtTotalPrice);
            this.grpInput.Controls.Add(this.lblTotalPrice);
            this.grpInput.Font = new System.Drawing.Font("標楷體", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.grpInput.ForeColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.grpInput.Location = new System.Drawing.Point(25, 111);
            this.grpInput.Name = "grpInput";
            this.grpInput.Size = new System.Drawing.Size(791, 770);
            this.grpInput.TabIndex = 0;
            this.grpInput.TabStop = false;
            this.grpInput.Text = "輸入您的資料";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("微軟正黑體", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(529, 76);
            this.label1.TabIndex = 1;
            this.label1.Text = "🏘️個人房貸計算器";
            // 
            // grpOutput
            // 
            this.grpOutput.Controls.Add(this.label22);
            this.grpOutput.Controls.Add(this.label21);
            this.grpOutput.Controls.Add(this.lblTotalPayback);
            this.grpOutput.Controls.Add(this.lblTotalInterest);
            this.grpOutput.Controls.Add(this.label12);
            this.grpOutput.Controls.Add(this.label18);
            this.grpOutput.Controls.Add(this.lblFirstPrincipal);
            this.grpOutput.Controls.Add(this.lblFirstInterest);
            this.grpOutput.Controls.Add(this.label15);
            this.grpOutput.Controls.Add(this.label13);
            this.grpOutput.Controls.Add(this.lblMonthlyPayment);
            this.grpOutput.Controls.Add(this.label14);
            this.grpOutput.Controls.Add(this.lblTotalLoan);
            this.grpOutput.Controls.Add(this.label11);
            this.grpOutput.Controls.Add(this.label10);
            this.grpOutput.Controls.Add(this.label9);
            this.grpOutput.Controls.Add(this.label8);
            this.grpOutput.Controls.Add(this.label7);
            this.grpOutput.Font = new System.Drawing.Font("標楷體", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.grpOutput.ForeColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.grpOutput.Location = new System.Drawing.Point(822, 111);
            this.grpOutput.Name = "grpOutput";
            this.grpOutput.Size = new System.Drawing.Size(791, 894);
            this.grpOutput.TabIndex = 2;
            this.grpOutput.TabStop = false;
            this.grpOutput.Text = "計算您的結果";
            // 
            // lblTotalPrice
            // 
            this.lblTotalPrice.AutoSize = true;
            this.lblTotalPrice.Font = new System.Drawing.Font("標楷體", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lblTotalPrice.ForeColor = System.Drawing.Color.SaddleBrown;
            this.lblTotalPrice.Location = new System.Drawing.Point(17, 89);
            this.lblTotalPrice.Name = "lblTotalPrice";
            this.lblTotalPrice.Size = new System.Drawing.Size(229, 42);
            this.lblTotalPrice.TabIndex = 0;
            this.lblTotalPrice.Text = "🏡房屋總價";
            // 
            // txtTotalPrice
            // 
            this.txtTotalPrice.Location = new System.Drawing.Point(270, 81);
            this.txtTotalPrice.Name = "txtTotalPrice";
            this.txtTotalPrice.Size = new System.Drawing.Size(352, 58);
            this.txtTotalPrice.TabIndex = 1;
            // 
            // lblDownPayment
            // 
            this.lblDownPayment.AutoSize = true;
            this.lblDownPayment.Font = new System.Drawing.Font("標楷體", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lblDownPayment.ForeColor = System.Drawing.Color.SaddleBrown;
            this.lblDownPayment.Location = new System.Drawing.Point(17, 171);
            this.lblDownPayment.Name = "lblDownPayment";
            this.lblDownPayment.Size = new System.Drawing.Size(271, 42);
            this.lblDownPayment.TabIndex = 2;
            this.lblDownPayment.Text = "💰️自備款方式";
            // 
            // rbDownPaymentPercent
            // 
            this.rbDownPaymentPercent.AutoSize = true;
            this.rbDownPaymentPercent.Font = new System.Drawing.Font("標楷體", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.rbDownPaymentPercent.ForeColor = System.Drawing.Color.SaddleBrown;
            this.rbDownPaymentPercent.Location = new System.Drawing.Point(325, 173);
            this.rbDownPaymentPercent.Name = "rbDownPaymentPercent";
            this.rbDownPaymentPercent.Size = new System.Drawing.Size(216, 37);
            this.rbDownPaymentPercent.TabIndex = 3;
            this.rbDownPaymentPercent.TabStop = true;
            this.rbDownPaymentPercent.Text = "自備款比例";
            this.rbDownPaymentPercent.UseVisualStyleBackColor = true;
            this.rbDownPaymentPercent.CheckedChanged += new System.EventHandler(this.rbDownPaymentPercent_CheckedChanged);
            // 
            // rbDownPaymentAmount
            // 
            this.rbDownPaymentAmount.AutoSize = true;
            this.rbDownPaymentAmount.Font = new System.Drawing.Font("標楷體", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.rbDownPaymentAmount.ForeColor = System.Drawing.Color.SaddleBrown;
            this.rbDownPaymentAmount.Location = new System.Drawing.Point(556, 173);
            this.rbDownPaymentAmount.Name = "rbDownPaymentAmount";
            this.rbDownPaymentAmount.Size = new System.Drawing.Size(216, 37);
            this.rbDownPaymentAmount.TabIndex = 4;
            this.rbDownPaymentAmount.TabStop = true;
            this.rbDownPaymentAmount.Text = "自備款金額";
            this.rbDownPaymentAmount.UseVisualStyleBackColor = true;
            this.rbDownPaymentAmount.CheckedChanged += new System.EventHandler(this.rbDownPaymentAmount_CheckedChanged);
            // 
            // txtDownPaymentValue
            // 
            this.txtDownPaymentValue.Location = new System.Drawing.Point(325, 229);
            this.txtDownPaymentValue.Name = "txtDownPaymentValue";
            this.txtDownPaymentValue.Size = new System.Drawing.Size(374, 58);
            this.txtDownPaymentValue.TabIndex = 5;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("標楷體", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label2.ForeColor = System.Drawing.Color.SaddleBrown;
            this.label2.Location = new System.Drawing.Point(628, 89);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(60, 42);
            this.label2.TabIndex = 6;
            this.label2.Text = "元";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("標楷體", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label3.ForeColor = System.Drawing.Color.SaddleBrown;
            this.label3.Location = new System.Drawing.Point(320, 315);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(194, 27);
            this.label3.TabIndex = 7;
            this.label3.Text = "(預設值為20%)";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("標楷體", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label4.ForeColor = System.Drawing.Color.SaddleBrown;
            this.label4.Location = new System.Drawing.Point(18, 384);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(312, 42);
            this.label4.TabIndex = 8;
            this.label4.Text = "貸款利率(%/年)";
            // 
            // txtInterestRate
            // 
            this.txtInterestRate.Location = new System.Drawing.Point(428, 376);
            this.txtInterestRate.Name = "txtInterestRate";
            this.txtInterestRate.Size = new System.Drawing.Size(315, 58);
            this.txtInterestRate.TabIndex = 9;
            // 
            // txtLoanTerm
            // 
            this.txtLoanTerm.Location = new System.Drawing.Point(428, 500);
            this.txtLoanTerm.Name = "txtLoanTerm";
            this.txtLoanTerm.Size = new System.Drawing.Size(315, 58);
            this.txtLoanTerm.TabIndex = 10;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("標楷體", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label5.ForeColor = System.Drawing.Color.SaddleBrown;
            this.label5.Location = new System.Drawing.Point(18, 508);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(270, 42);
            this.label5.TabIndex = 11;
            this.label5.Text = "貸款年限(年)";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("標楷體", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label6.ForeColor = System.Drawing.Color.SaddleBrown;
            this.label6.Location = new System.Drawing.Point(17, 655);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(354, 42);
            this.label6.TabIndex = 12;
            this.label6.Text = "貸款期(年)(選填)";
            // 
            // txtGracePeriod
            // 
            this.txtGracePeriod.Location = new System.Drawing.Point(428, 647);
            this.txtGracePeriod.Name = "txtGracePeriod";
            this.txtGracePeriod.Size = new System.Drawing.Size(315, 58);
            this.txtGracePeriod.TabIndex = 13;
            // 
            // btnCalculate
            // 
            this.btnCalculate.BackColor = System.Drawing.SystemColors.Info;
            this.btnCalculate.Font = new System.Drawing.Font("微軟正黑體", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btnCalculate.ForeColor = System.Drawing.Color.DimGray;
            this.btnCalculate.Location = new System.Drawing.Point(67, 916);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(288, 153);
            this.btnCalculate.TabIndex = 3;
            this.btnCalculate.Text = "開始計算";
            this.btnCalculate.UseVisualStyleBackColor = false;
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.SystemColors.Info;
            this.btnClear.Font = new System.Drawing.Font("微軟正黑體", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btnClear.ForeColor = System.Drawing.Color.DimGray;
            this.btnClear.Location = new System.Drawing.Point(407, 916);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(288, 153);
            this.btnClear.TabIndex = 4;
            this.btnClear.Text = "清除所有資料";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("標楷體", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label7.ForeColor = System.Drawing.Color.SaddleBrown;
            this.label7.Location = new System.Drawing.Point(40, 89);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(271, 42);
            this.label7.TabIndex = 14;
            this.label7.Text = "💸貸款總金額";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("標楷體", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label8.ForeColor = System.Drawing.Color.SaddleBrown;
            this.label8.Location = new System.Drawing.Point(95, 405);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(229, 42);
            this.label8.TabIndex = 15;
            this.label8.Text = "💸首期利息";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("標楷體", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label9.ForeColor = System.Drawing.Color.SaddleBrown;
            this.label9.Location = new System.Drawing.Point(40, 247);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(418, 42);
            this.label9.TabIndex = 16;
            this.label9.Text = "💸每月總金額(本+息)";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("標楷體", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label10.ForeColor = System.Drawing.Color.SaddleBrown;
            this.label10.Location = new System.Drawing.Point(95, 486);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(229, 42);
            this.label10.TabIndex = 17;
            this.label10.Text = "💸首期本金";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("標楷體", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label11.ForeColor = System.Drawing.Color.SaddleBrown;
            this.label11.Location = new System.Drawing.Point(40, 575);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(271, 42);
            this.label11.TabIndex = 18;
            this.label11.Text = "💸總利息支出";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("標楷體", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label12.ForeColor = System.Drawing.Color.SaddleBrown;
            this.label12.Location = new System.Drawing.Point(40, 718);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(271, 42);
            this.label12.TabIndex = 19;
            this.label12.Text = "💸總還款金額";
            // 
            // lblTotalLoan
            // 
            this.lblTotalLoan.BackColor = System.Drawing.SystemColors.Window;
            this.lblTotalLoan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblTotalLoan.Font = new System.Drawing.Font("標楷體", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lblTotalLoan.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblTotalLoan.Location = new System.Drawing.Point(95, 154);
            this.lblTotalLoan.Name = "lblTotalLoan";
            this.lblTotalLoan.Size = new System.Drawing.Size(582, 66);
            this.lblTotalLoan.TabIndex = 19;
            this.lblTotalLoan.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("標楷體", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label14.ForeColor = System.Drawing.Color.SaddleBrown;
            this.label14.Location = new System.Drawing.Point(693, 166);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(60, 42);
            this.label14.TabIndex = 20;
            this.label14.Text = "元";
            // 
            // lblMonthlyPayment
            // 
            this.lblMonthlyPayment.BackColor = System.Drawing.SystemColors.Window;
            this.lblMonthlyPayment.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblMonthlyPayment.Font = new System.Drawing.Font("標楷體", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lblMonthlyPayment.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblMonthlyPayment.Location = new System.Drawing.Point(95, 315);
            this.lblMonthlyPayment.Name = "lblMonthlyPayment";
            this.lblMonthlyPayment.Size = new System.Drawing.Size(582, 66);
            this.lblMonthlyPayment.TabIndex = 21;
            this.lblMonthlyPayment.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("標楷體", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label13.ForeColor = System.Drawing.Color.SaddleBrown;
            this.label13.Location = new System.Drawing.Point(693, 327);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(60, 42);
            this.label13.TabIndex = 22;
            this.label13.Text = "元";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("標楷體", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label15.ForeColor = System.Drawing.Color.SaddleBrown;
            this.label15.Location = new System.Drawing.Point(693, 405);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(60, 42);
            this.label15.TabIndex = 23;
            this.label15.Text = "元";
            // 
            // lblFirstInterest
            // 
            this.lblFirstInterest.BackColor = System.Drawing.SystemColors.Window;
            this.lblFirstInterest.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblFirstInterest.Font = new System.Drawing.Font("標楷體", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lblFirstInterest.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblFirstInterest.Location = new System.Drawing.Point(369, 393);
            this.lblFirstInterest.Name = "lblFirstInterest";
            this.lblFirstInterest.Size = new System.Drawing.Size(308, 66);
            this.lblFirstInterest.TabIndex = 24;
            this.lblFirstInterest.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblFirstPrincipal
            // 
            this.lblFirstPrincipal.BackColor = System.Drawing.SystemColors.Window;
            this.lblFirstPrincipal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblFirstPrincipal.Font = new System.Drawing.Font("標楷體", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lblFirstPrincipal.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblFirstPrincipal.Location = new System.Drawing.Point(369, 474);
            this.lblFirstPrincipal.Name = "lblFirstPrincipal";
            this.lblFirstPrincipal.Size = new System.Drawing.Size(306, 66);
            this.lblFirstPrincipal.TabIndex = 25;
            this.lblFirstPrincipal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("標楷體", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label18.ForeColor = System.Drawing.Color.SaddleBrown;
            this.label18.Location = new System.Drawing.Point(693, 486);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(60, 42);
            this.label18.TabIndex = 26;
            this.label18.Text = "元";
            // 
            // lblTotalInterest
            // 
            this.lblTotalInterest.BackColor = System.Drawing.SystemColors.Window;
            this.lblTotalInterest.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblTotalInterest.Font = new System.Drawing.Font("標楷體", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lblTotalInterest.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblTotalInterest.Location = new System.Drawing.Point(95, 638);
            this.lblTotalInterest.Name = "lblTotalInterest";
            this.lblTotalInterest.Size = new System.Drawing.Size(582, 66);
            this.lblTotalInterest.TabIndex = 27;
            this.lblTotalInterest.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblTotalPayback
            // 
            this.lblTotalPayback.BackColor = System.Drawing.SystemColors.Window;
            this.lblTotalPayback.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblTotalPayback.Font = new System.Drawing.Font("標楷體", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lblTotalPayback.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblTotalPayback.Location = new System.Drawing.Point(95, 782);
            this.lblTotalPayback.Name = "lblTotalPayback";
            this.lblTotalPayback.Size = new System.Drawing.Size(582, 66);
            this.lblTotalPayback.TabIndex = 28;
            this.lblTotalPayback.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Font = new System.Drawing.Font("標楷體", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label21.ForeColor = System.Drawing.Color.SaddleBrown;
            this.label21.Location = new System.Drawing.Point(693, 650);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(60, 42);
            this.label21.TabIndex = 29;
            this.label21.Text = "元";
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Font = new System.Drawing.Font("標楷體", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label22.ForeColor = System.Drawing.Color.SaddleBrown;
            this.label22.Location = new System.Drawing.Point(693, 794);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(60, 42);
            this.label22.TabIndex = 30;
            this.label22.Text = "元";
            // 
            // lblDPUnit
            // 
            this.lblDPUnit.BackColor = System.Drawing.SystemColors.Window;
            this.lblDPUnit.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblDPUnit.Location = new System.Drawing.Point(705, 234);
            this.lblDPUnit.Name = "lblDPUnit";
            this.lblDPUnit.Size = new System.Drawing.Size(56, 48);
            this.lblDPUnit.TabIndex = 14;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("標楷體", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label17.ForeColor = System.Drawing.Color.SaddleBrown;
            this.label17.Location = new System.Drawing.Point(423, 457);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(166, 27);
            this.label17.TabIndex = 16;
            this.label17.Text = "(例如2.15%)";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("標楷體", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label16.ForeColor = System.Drawing.Color.SaddleBrown;
            this.label16.Location = new System.Drawing.Point(423, 587);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(152, 27);
            this.label16.TabIndex = 17;
            this.label16.Text = "(例如20年)";
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Font = new System.Drawing.Font("標楷體", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label19.ForeColor = System.Drawing.Color.SaddleBrown;
            this.label19.Location = new System.Drawing.Point(25, 718);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(656, 27);
            this.label19.TabIndex = 18;
            this.label19.Text = "(前幾年只繳利息不繳本金)    (不可大於貸款年限)";
            // 
            // frmCalculator
            // 
            this.AcceptButton = this.btnCalculate;
            this.AutoScaleDimensions = new System.Drawing.SizeF(14F, 27F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(1776, 1211);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnCalculate);
            this.Controls.Add(this.grpOutput);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.grpInput);
            this.KeyPreview = true;
            this.Name = "frmCalculator";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "房貸計算器";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmCalculator_KeyDown);
            this.grpInput.ResumeLayout(false);
            this.grpInput.PerformLayout();
            this.grpOutput.ResumeLayout(false);
            this.grpOutput.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpInput;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox grpOutput;
        private System.Windows.Forms.Label lblTotalPrice;
        private System.Windows.Forms.Label lblDownPayment;
        private System.Windows.Forms.TextBox txtTotalPrice;
        private System.Windows.Forms.RadioButton rbDownPaymentAmount;
        private System.Windows.Forms.RadioButton rbDownPaymentPercent;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtDownPaymentValue;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtInterestRate;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtLoanTerm;
        private System.Windows.Forms.TextBox txtGracePeriod;
        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Label lblTotalLoan;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label lblMonthlyPayment;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.Label lblTotalPayback;
        private System.Windows.Forms.Label lblTotalInterest;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label lblFirstPrincipal;
        private System.Windows.Forms.Label lblFirstInterest;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label lblDPUnit;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label19;
    }
}

