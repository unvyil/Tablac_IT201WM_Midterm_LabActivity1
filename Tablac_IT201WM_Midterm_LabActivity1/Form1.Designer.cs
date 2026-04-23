namespace Tablac_IT201WM_Midterm_LabActivity1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            pic_Employee = new PictureBox();
            txt_empNum = new TextBox();
            lbl_EmpNum = new Label();
            lbl_Dept = new Label();
            BI_rate = new Label();
            BI_nhrs = new Label();
            BI_income = new Label();
            label17 = new Label();
            label18 = new Label();
            txt_dept = new TextBox();
            txt_OIrate = new TextBox();
            txt_BInhrs = new TextBox();
            txt_BIincome = new TextBox();
            txt_HIrate = new TextBox();
            txt_OIincome = new TextBox();
            txt_OInhrs = new TextBox();
            txt_BIrate = new TextBox();
            txt_HInhrs = new TextBox();
            txt_HIincome = new TextBox();
            txt_GI = new TextBox();
            OI_income = new Label();
            OI_nhrs = new Label();
            OI_rate = new Label();
            HI_income = new Label();
            HI_nhrs = new Label();
            HI_rate = new Label();
            groupBox1 = new GroupBox();
            groupBox2 = new GroupBox();
            groupBox3 = new GroupBox();
            groupBox4 = new GroupBox();
            txt_NI = new TextBox();
            basicinfo = new Label();
            label4 = new Label();
            txt_mn = new TextBox();
            label5 = new Label();
            txt_fn = new TextBox();
            label6 = new Label();
            txt_cs = new TextBox();
            label7 = new Label();
            txt_sn = new TextBox();
            label8 = new Label();
            txt_desig = new TextBox();
            label9 = new Label();
            txt_empStat = new TextBox();
            label10 = new Label();
            label11 = new Label();
            txt_qds = new TextBox();
            groupBox5 = new GroupBox();
            RD_tax = new Label();
            txt_RDtax = new TextBox();
            RD_sss = new Label();
            RD_ph = new Label();
            RD_pagibig = new Label();
            txt_RDpagibig = new TextBox();
            txt_RDsss = new TextBox();
            txt_RDph = new TextBox();
            groupBox6 = new GroupBox();
            OD_other = new Label();
            txt_ODloan = new TextBox();
            OD_salary = new Label();
            txt_ODsalary = new TextBox();
            OD_fsl = new Label();
            txt_ODfsl = new TextBox();
            OD_sss = new Label();
            OD_pagibig = new Label();
            OD_fsd = new Label();
            txt_ODfsd = new TextBox();
            txt_ODsss = new TextBox();
            txt_ODpagibig = new TextBox();
            groupBox7 = new GroupBox();
            label24 = new Label();
            totaldeductions = new TextBox();
            btn_GI = new Button();
            btn_NI = new Button();
            btn_save = new Button();
            btn_upd = new Button();
            btn_new = new Button();
            openFileDialog1 = new OpenFileDialog();
            paydate = new DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)pic_Employee).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox4.SuspendLayout();
            groupBox5.SuspendLayout();
            groupBox6.SuspendLayout();
            groupBox7.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Dock = DockStyle.Top;
            label1.Font = new Font("Sora", 16F, FontStyle.Bold);
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(1248, 49);
            label1.TabIndex = 0;
            label1.Text = "MONTHLY PAYROLL SYSTEM";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pic_Employee
            // 
            pic_Employee.BorderStyle = BorderStyle.FixedSingle;
            pic_Employee.Location = new Point(50, 66);
            pic_Employee.Name = "pic_Employee";
            pic_Employee.Size = new Size(200, 182);
            pic_Employee.SizeMode = PictureBoxSizeMode.Zoom;
            pic_Employee.TabIndex = 1;
            pic_Employee.TabStop = false;
            pic_Employee.Click += pic_Employee_Click;
            // 
            // txt_empNum
            // 
            txt_empNum.BorderStyle = BorderStyle.FixedSingle;
            txt_empNum.Font = new Font("Sora", 8.25F);
            txt_empNum.Location = new Point(484, 87);
            txt_empNum.Name = "txt_empNum";
            txt_empNum.Size = new Size(210, 28);
            txt_empNum.TabIndex = 0;
            // 
            // lbl_EmpNum
            // 
            lbl_EmpNum.AutoSize = true;
            lbl_EmpNum.Font = new Font("Sora", 8F);
            lbl_EmpNum.Location = new Point(270, 85);
            lbl_EmpNum.Name = "lbl_EmpNum";
            lbl_EmpNum.Size = new Size(168, 25);
            lbl_EmpNum.TabIndex = 3;
            lbl_EmpNum.Text = "Employee Number:";
            // 
            // lbl_Dept
            // 
            lbl_Dept.AutoSize = true;
            lbl_Dept.Font = new Font("Sora", 8F);
            lbl_Dept.Location = new Point(270, 115);
            lbl_Dept.Name = "lbl_Dept";
            lbl_Dept.Size = new Size(115, 25);
            lbl_Dept.TabIndex = 4;
            lbl_Dept.Text = "Department:";
            // 
            // BI_rate
            // 
            BI_rate.AutoSize = true;
            BI_rate.Font = new Font("Sora", 8F);
            BI_rate.Location = new Point(7, 43);
            BI_rate.Name = "BI_rate";
            BI_rate.Size = new Size(108, 25);
            BI_rate.TabIndex = 6;
            BI_rate.Text = "Rate / Hour:";
            // 
            // BI_nhrs
            // 
            BI_nhrs.AutoSize = true;
            BI_nhrs.Font = new Font("Sora", 8F);
            BI_nhrs.Location = new Point(7, 73);
            BI_nhrs.Name = "BI_nhrs";
            BI_nhrs.Size = new Size(194, 25);
            BI_nhrs.TabIndex = 7;
            BI_nhrs.Text = "No. of Hours / Cut Off:";
            // 
            // BI_income
            // 
            BI_income.AutoSize = true;
            BI_income.Font = new Font("Sora", 8F);
            BI_income.Location = new Point(7, 103);
            BI_income.Name = "BI_income";
            BI_income.Size = new Size(151, 25);
            BI_income.TabIndex = 8;
            BI_income.Text = "Income / Cut Off:";
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Font = new Font("Sora", 8F);
            label17.Location = new Point(6, 44);
            label17.Name = "label17";
            label17.Size = new Size(151, 25);
            label17.TabIndex = 18;
            label17.Text = "GROSS INCOME:";
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Font = new Font("Sora", 8F);
            label18.Location = new Point(6, 73);
            label18.Name = "label18";
            label18.Size = new Size(125, 25);
            label18.TabIndex = 19;
            label18.Text = "NET INCOME:";
            // 
            // txt_dept
            // 
            txt_dept.BorderStyle = BorderStyle.FixedSingle;
            txt_dept.Font = new Font("Sora", 8.25F);
            txt_dept.Location = new Point(484, 117);
            txt_dept.Name = "txt_dept";
            txt_dept.Size = new Size(210, 28);
            txt_dept.TabIndex = 1;
            // 
            // txt_OIrate
            // 
            txt_OIrate.BorderStyle = BorderStyle.FixedSingle;
            txt_OIrate.Location = new Point(220, 44);
            txt_OIrate.Name = "txt_OIrate";
            txt_OIrate.Size = new Size(253, 30);
            txt_OIrate.TabIndex = 0;
            // 
            // txt_BInhrs
            // 
            txt_BInhrs.BorderStyle = BorderStyle.FixedSingle;
            txt_BInhrs.Location = new Point(220, 73);
            txt_BInhrs.Name = "txt_BInhrs";
            txt_BInhrs.Size = new Size(253, 30);
            txt_BInhrs.TabIndex = 1;
            // 
            // txt_BIincome
            // 
            txt_BIincome.BackColor = Color.Gainsboro;
            txt_BIincome.BorderStyle = BorderStyle.FixedSingle;
            txt_BIincome.Enabled = false;
            txt_BIincome.Location = new Point(220, 103);
            txt_BIincome.Name = "txt_BIincome";
            txt_BIincome.Size = new Size(253, 30);
            txt_BIincome.TabIndex = 2;
            // 
            // txt_HIrate
            // 
            txt_HIrate.BorderStyle = BorderStyle.FixedSingle;
            txt_HIrate.Location = new Point(220, 42);
            txt_HIrate.Name = "txt_HIrate";
            txt_HIrate.Size = new Size(253, 30);
            txt_HIrate.TabIndex = 0;
            // 
            // txt_OIincome
            // 
            txt_OIincome.BackColor = Color.Gainsboro;
            txt_OIincome.BorderStyle = BorderStyle.FixedSingle;
            txt_OIincome.Enabled = false;
            txt_OIincome.Location = new Point(220, 104);
            txt_OIincome.Name = "txt_OIincome";
            txt_OIincome.Size = new Size(253, 30);
            txt_OIincome.TabIndex = 2;
            // 
            // txt_OInhrs
            // 
            txt_OInhrs.BorderStyle = BorderStyle.FixedSingle;
            txt_OInhrs.Location = new Point(220, 74);
            txt_OInhrs.Name = "txt_OInhrs";
            txt_OInhrs.Size = new Size(253, 30);
            txt_OInhrs.TabIndex = 1;
            // 
            // txt_BIrate
            // 
            txt_BIrate.BorderStyle = BorderStyle.FixedSingle;
            txt_BIrate.Location = new Point(220, 43);
            txt_BIrate.Name = "txt_BIrate";
            txt_BIrate.Size = new Size(253, 30);
            txt_BIrate.TabIndex = 0;
            // 
            // txt_HInhrs
            // 
            txt_HInhrs.BorderStyle = BorderStyle.FixedSingle;
            txt_HInhrs.Location = new Point(220, 72);
            txt_HInhrs.Name = "txt_HInhrs";
            txt_HInhrs.Size = new Size(253, 30);
            txt_HInhrs.TabIndex = 1;
            // 
            // txt_HIincome
            // 
            txt_HIincome.BackColor = Color.Gainsboro;
            txt_HIincome.BorderStyle = BorderStyle.FixedSingle;
            txt_HIincome.Enabled = false;
            txt_HIincome.Location = new Point(220, 102);
            txt_HIincome.Name = "txt_HIincome";
            txt_HIincome.Size = new Size(253, 30);
            txt_HIincome.TabIndex = 2;
            // 
            // txt_GI
            // 
            txt_GI.BackColor = Color.Gainsboro;
            txt_GI.BorderStyle = BorderStyle.FixedSingle;
            txt_GI.Enabled = false;
            txt_GI.Location = new Point(220, 39);
            txt_GI.Name = "txt_GI";
            txt_GI.Size = new Size(253, 30);
            txt_GI.TabIndex = 1;
            // 
            // OI_income
            // 
            OI_income.AutoSize = true;
            OI_income.Font = new Font("Sora", 8F);
            OI_income.Location = new Point(6, 104);
            OI_income.Name = "OI_income";
            OI_income.Size = new Size(151, 25);
            OI_income.TabIndex = 33;
            OI_income.Text = "Income / Cut Off:";
            // 
            // OI_nhrs
            // 
            OI_nhrs.AutoSize = true;
            OI_nhrs.Font = new Font("Sora", 8F);
            OI_nhrs.Location = new Point(6, 74);
            OI_nhrs.Name = "OI_nhrs";
            OI_nhrs.Size = new Size(194, 25);
            OI_nhrs.TabIndex = 32;
            OI_nhrs.Text = "No. of Hours / Cut Off:";
            // 
            // OI_rate
            // 
            OI_rate.AutoSize = true;
            OI_rate.Font = new Font("Sora", 8F);
            OI_rate.Location = new Point(6, 44);
            OI_rate.Name = "OI_rate";
            OI_rate.Size = new Size(108, 25);
            OI_rate.TabIndex = 31;
            OI_rate.Text = "Rate / Hour:";
            // 
            // HI_income
            // 
            HI_income.AutoSize = true;
            HI_income.Font = new Font("Sora", 8F);
            HI_income.Location = new Point(6, 102);
            HI_income.Name = "HI_income";
            HI_income.Size = new Size(151, 25);
            HI_income.TabIndex = 36;
            HI_income.Text = "Income / Cut Off:";
            // 
            // HI_nhrs
            // 
            HI_nhrs.AutoSize = true;
            HI_nhrs.Font = new Font("Sora", 8F);
            HI_nhrs.Location = new Point(6, 72);
            HI_nhrs.Name = "HI_nhrs";
            HI_nhrs.Size = new Size(194, 25);
            HI_nhrs.TabIndex = 35;
            HI_nhrs.Text = "No. of Hours / Cut Off:";
            // 
            // HI_rate
            // 
            HI_rate.AutoSize = true;
            HI_rate.Font = new Font("Sora", 8F);
            HI_rate.Location = new Point(6, 42);
            HI_rate.Name = "HI_rate";
            HI_rate.Size = new Size(108, 25);
            HI_rate.TabIndex = 34;
            HI_rate.Text = "Rate / Hour:";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(BI_rate);
            groupBox1.Controls.Add(BI_nhrs);
            groupBox1.Controls.Add(BI_income);
            groupBox1.Controls.Add(txt_BIincome);
            groupBox1.Controls.Add(txt_BIrate);
            groupBox1.Controls.Add(txt_BInhrs);
            groupBox1.Font = new Font("Sora", 8.999999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(71, 273);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(486, 150);
            groupBox1.TabIndex = 37;
            groupBox1.TabStop = false;
            groupBox1.Text = "BASIC INCOME:";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(HI_rate);
            groupBox2.Controls.Add(txt_HIincome);
            groupBox2.Controls.Add(HI_nhrs);
            groupBox2.Controls.Add(HI_income);
            groupBox2.Controls.Add(txt_HIrate);
            groupBox2.Controls.Add(txt_HInhrs);
            groupBox2.Font = new Font("Sora", 8.999999F, FontStyle.Bold);
            groupBox2.Location = new Point(71, 429);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(486, 150);
            groupBox2.TabIndex = 38;
            groupBox2.TabStop = false;
            groupBox2.Text = "HONORARIUM INCOME:";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(OI_rate);
            groupBox3.Controls.Add(txt_OIrate);
            groupBox3.Controls.Add(txt_OIincome);
            groupBox3.Controls.Add(txt_OInhrs);
            groupBox3.Controls.Add(OI_income);
            groupBox3.Controls.Add(OI_nhrs);
            groupBox3.Font = new Font("Sora", 8.999999F, FontStyle.Bold);
            groupBox3.Location = new Point(71, 585);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(486, 150);
            groupBox3.TabIndex = 39;
            groupBox3.TabStop = false;
            groupBox3.Text = "OTHER INCOME:";
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(txt_NI);
            groupBox4.Controls.Add(label17);
            groupBox4.Controls.Add(label18);
            groupBox4.Controls.Add(txt_GI);
            groupBox4.Font = new Font("Sora", 8.999999F, FontStyle.Bold);
            groupBox4.Location = new Point(71, 741);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(486, 119);
            groupBox4.TabIndex = 40;
            groupBox4.TabStop = false;
            groupBox4.Text = "SUMMARY INCOME:";
            // 
            // txt_NI
            // 
            txt_NI.BackColor = Color.Gainsboro;
            txt_NI.BorderStyle = BorderStyle.FixedSingle;
            txt_NI.Enabled = false;
            txt_NI.Location = new Point(220, 68);
            txt_NI.Name = "txt_NI";
            txt_NI.Size = new Size(253, 30);
            txt_NI.TabIndex = 2;
            // 
            // basicinfo
            // 
            basicinfo.AutoSize = true;
            basicinfo.Font = new Font("Sora", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            basicinfo.Location = new Point(50, 38);
            basicinfo.Name = "basicinfo";
            basicinfo.Size = new Size(204, 25);
            basicinfo.TabIndex = 10;
            basicinfo.Text = "EMPLOYEE BASIC INFO";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Sora", 8F);
            label4.Location = new Point(269, 147);
            label4.Name = "label4";
            label4.Size = new Size(105, 25);
            label4.TabIndex = 43;
            label4.Text = "First Name:";
            // 
            // txt_mn
            // 
            txt_mn.BorderStyle = BorderStyle.FixedSingle;
            txt_mn.Font = new Font("Sora", 8.25F);
            txt_mn.Location = new Point(484, 177);
            txt_mn.Name = "txt_mn";
            txt_mn.Size = new Size(210, 28);
            txt_mn.TabIndex = 3;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Sora", 8F);
            label5.Location = new Point(269, 177);
            label5.Name = "label5";
            label5.Size = new Size(125, 25);
            label5.TabIndex = 44;
            label5.Text = "Middle Name:";
            // 
            // txt_fn
            // 
            txt_fn.BorderStyle = BorderStyle.FixedSingle;
            txt_fn.Font = new Font("Sora", 8.25F);
            txt_fn.Location = new Point(484, 147);
            txt_fn.Name = "txt_fn";
            txt_fn.Size = new Size(210, 28);
            txt_fn.TabIndex = 2;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Sora", 8F);
            label6.Location = new Point(269, 208);
            label6.Name = "label6";
            label6.Size = new Size(88, 25);
            label6.TabIndex = 47;
            label6.Text = "Surname:";
            // 
            // txt_cs
            // 
            txt_cs.BorderStyle = BorderStyle.FixedSingle;
            txt_cs.Font = new Font("Sora", 8.25F);
            txt_cs.Location = new Point(990, 87);
            txt_cs.Name = "txt_cs";
            txt_cs.Size = new Size(210, 28);
            txt_cs.TabIndex = 5;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Sora", 8F);
            label7.Location = new Point(718, 86);
            label7.Name = "label7";
            label7.Size = new Size(110, 25);
            label7.TabIndex = 48;
            label7.Text = "Civil Status:";
            // 
            // txt_sn
            // 
            txt_sn.BorderStyle = BorderStyle.FixedSingle;
            txt_sn.Font = new Font("Sora", 8.25F);
            txt_sn.Location = new Point(484, 207);
            txt_sn.Name = "txt_sn";
            txt_sn.Size = new Size(210, 28);
            txt_sn.TabIndex = 4;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Sora", 8F);
            label8.Location = new Point(718, 180);
            label8.Name = "label8";
            label8.Size = new Size(154, 25);
            label8.TabIndex = 55;
            label8.Text = "Employee Status:";
            // 
            // txt_desig
            // 
            txt_desig.BorderStyle = BorderStyle.FixedSingle;
            txt_desig.Font = new Font("Sora", 8.25F);
            txt_desig.Location = new Point(990, 207);
            txt_desig.Name = "txt_desig";
            txt_desig.Size = new Size(210, 28);
            txt_desig.TabIndex = 9;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Sora", 8F);
            label9.Location = new Point(718, 210);
            label9.Name = "label9";
            label9.Size = new Size(116, 25);
            label9.TabIndex = 56;
            label9.Text = "Designation:";
            // 
            // txt_empStat
            // 
            txt_empStat.BorderStyle = BorderStyle.FixedSingle;
            txt_empStat.Font = new Font("Sora", 8.25F);
            txt_empStat.Location = new Point(990, 177);
            txt_empStat.Name = "txt_empStat";
            txt_empStat.Size = new Size(210, 28);
            txt_empStat.TabIndex = 8;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Sora", 8F);
            label10.Location = new Point(718, 119);
            label10.Name = "label10";
            label10.Size = new Size(253, 25);
            label10.TabIndex = 45;
            label10.Text = "Qualified Dependents Status:";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Sora", 8F);
            label11.Location = new Point(718, 149);
            label11.Name = "label11";
            label11.Size = new Size(81, 25);
            label11.TabIndex = 52;
            label11.Text = "Paydate:";
            // 
            // txt_qds
            // 
            txt_qds.BorderStyle = BorderStyle.FixedSingle;
            txt_qds.Font = new Font("Sora", 8.25F);
            txt_qds.Location = new Point(990, 117);
            txt_qds.Name = "txt_qds";
            txt_qds.Size = new Size(210, 28);
            txt_qds.TabIndex = 6;
            // 
            // groupBox5
            // 
            groupBox5.Controls.Add(RD_tax);
            groupBox5.Controls.Add(txt_RDtax);
            groupBox5.Controls.Add(RD_sss);
            groupBox5.Controls.Add(RD_ph);
            groupBox5.Controls.Add(RD_pagibig);
            groupBox5.Controls.Add(txt_RDpagibig);
            groupBox5.Controls.Add(txt_RDsss);
            groupBox5.Controls.Add(txt_RDph);
            groupBox5.Font = new Font("Sora", 8.999999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox5.Location = new Point(642, 273);
            groupBox5.Name = "groupBox5";
            groupBox5.Size = new Size(533, 176);
            groupBox5.TabIndex = 38;
            groupBox5.TabStop = false;
            groupBox5.Text = "REGULAR DEDUCTIONS:";
            // 
            // RD_tax
            // 
            RD_tax.AutoSize = true;
            RD_tax.Font = new Font("Sora", 8F);
            RD_tax.Location = new Point(7, 133);
            RD_tax.Name = "RD_tax";
            RD_tax.Size = new Size(219, 25);
            RD_tax.TabIndex = 28;
            RD_tax.Text = "Income Tax Contribution:";
            // 
            // txt_RDtax
            // 
            txt_RDtax.BackColor = Color.Gainsboro;
            txt_RDtax.BorderStyle = BorderStyle.FixedSingle;
            txt_RDtax.Enabled = false;
            txt_RDtax.Location = new Point(265, 133);
            txt_RDtax.Name = "txt_RDtax";
            txt_RDtax.Size = new Size(253, 30);
            txt_RDtax.TabIndex = 3;
            // 
            // RD_sss
            // 
            RD_sss.AutoSize = true;
            RD_sss.Font = new Font("Sora", 8F);
            RD_sss.Location = new Point(7, 43);
            RD_sss.Name = "RD_sss";
            RD_sss.Size = new Size(160, 25);
            RD_sss.TabIndex = 6;
            RD_sss.Text = "SSS Contribution:";
            // 
            // RD_ph
            // 
            RD_ph.AutoSize = true;
            RD_ph.Font = new Font("Sora", 8F);
            RD_ph.Location = new Point(7, 73);
            RD_ph.Name = "RD_ph";
            RD_ph.Size = new Size(211, 25);
            RD_ph.TabIndex = 7;
            RD_ph.Text = "PhilHealth Contribution:";
            // 
            // RD_pagibig
            // 
            RD_pagibig.AutoSize = true;
            RD_pagibig.Font = new Font("Sora", 8F);
            RD_pagibig.Location = new Point(7, 103);
            RD_pagibig.Name = "RD_pagibig";
            RD_pagibig.Size = new Size(189, 25);
            RD_pagibig.TabIndex = 8;
            RD_pagibig.Text = "Pagibig Contribution:";
            // 
            // txt_RDpagibig
            // 
            txt_RDpagibig.BackColor = Color.Gainsboro;
            txt_RDpagibig.BorderStyle = BorderStyle.FixedSingle;
            txt_RDpagibig.Enabled = false;
            txt_RDpagibig.Location = new Point(265, 103);
            txt_RDpagibig.Name = "txt_RDpagibig";
            txt_RDpagibig.Size = new Size(253, 30);
            txt_RDpagibig.TabIndex = 2;
            // 
            // txt_RDsss
            // 
            txt_RDsss.BackColor = Color.Gainsboro;
            txt_RDsss.BorderStyle = BorderStyle.FixedSingle;
            txt_RDsss.Enabled = false;
            txt_RDsss.Location = new Point(265, 43);
            txt_RDsss.Name = "txt_RDsss";
            txt_RDsss.Size = new Size(253, 30);
            txt_RDsss.TabIndex = 0;
            // 
            // txt_RDph
            // 
            txt_RDph.BackColor = Color.Gainsboro;
            txt_RDph.BorderStyle = BorderStyle.FixedSingle;
            txt_RDph.Enabled = false;
            txt_RDph.Location = new Point(265, 73);
            txt_RDph.Name = "txt_RDph";
            txt_RDph.Size = new Size(253, 30);
            txt_RDph.TabIndex = 1;
            // 
            // groupBox6
            // 
            groupBox6.Controls.Add(OD_other);
            groupBox6.Controls.Add(txt_ODloan);
            groupBox6.Controls.Add(OD_salary);
            groupBox6.Controls.Add(txt_ODsalary);
            groupBox6.Controls.Add(OD_fsl);
            groupBox6.Controls.Add(txt_ODfsl);
            groupBox6.Controls.Add(OD_sss);
            groupBox6.Controls.Add(OD_pagibig);
            groupBox6.Controls.Add(OD_fsd);
            groupBox6.Controls.Add(txt_ODfsd);
            groupBox6.Controls.Add(txt_ODsss);
            groupBox6.Controls.Add(txt_ODpagibig);
            groupBox6.Font = new Font("Sora", 8.999999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox6.Location = new Point(642, 456);
            groupBox6.Name = "groupBox6";
            groupBox6.Size = new Size(533, 239);
            groupBox6.TabIndex = 58;
            groupBox6.TabStop = false;
            groupBox6.Text = "OTHER DEDUCTIONS:";
            // 
            // OD_other
            // 
            OD_other.AutoSize = true;
            OD_other.Font = new Font("Sora", 8F);
            OD_other.Location = new Point(7, 195);
            OD_other.Name = "OD_other";
            OD_other.Size = new Size(116, 25);
            OD_other.TabIndex = 32;
            OD_other.Text = "Other Loans:";
            // 
            // txt_ODloan
            // 
            txt_ODloan.BorderStyle = BorderStyle.FixedSingle;
            txt_ODloan.Location = new Point(265, 195);
            txt_ODloan.Name = "txt_ODloan";
            txt_ODloan.Size = new Size(253, 30);
            txt_ODloan.TabIndex = 5;
            // 
            // OD_salary
            // 
            OD_salary.AutoSize = true;
            OD_salary.Font = new Font("Sora", 8F);
            OD_salary.Location = new Point(7, 165);
            OD_salary.Name = "OD_salary";
            OD_salary.Size = new Size(109, 25);
            OD_salary.TabIndex = 30;
            OD_salary.Text = "Salary Loan:";
            // 
            // txt_ODsalary
            // 
            txt_ODsalary.BorderStyle = BorderStyle.FixedSingle;
            txt_ODsalary.Location = new Point(265, 165);
            txt_ODsalary.Name = "txt_ODsalary";
            txt_ODsalary.Size = new Size(253, 30);
            txt_ODsalary.TabIndex = 4;
            // 
            // OD_fsl
            // 
            OD_fsl.AutoSize = true;
            OD_fsl.Font = new Font("Sora", 8F);
            OD_fsl.Location = new Point(7, 133);
            OD_fsl.Name = "OD_fsl";
            OD_fsl.Size = new Size(186, 25);
            OD_fsl.TabIndex = 28;
            OD_fsl.Text = "Faculty Savings Loan:";
            // 
            // txt_ODfsl
            // 
            txt_ODfsl.BorderStyle = BorderStyle.FixedSingle;
            txt_ODfsl.Location = new Point(265, 133);
            txt_ODfsl.Name = "txt_ODfsl";
            txt_ODfsl.Size = new Size(253, 30);
            txt_ODfsl.TabIndex = 3;
            // 
            // OD_sss
            // 
            OD_sss.AutoSize = true;
            OD_sss.Font = new Font("Sora", 8F);
            OD_sss.Location = new Point(7, 43);
            OD_sss.Name = "OD_sss";
            OD_sss.Size = new Size(92, 25);
            OD_sss.TabIndex = 6;
            OD_sss.Text = "SSS Loan:";
            // 
            // OD_pagibig
            // 
            OD_pagibig.AutoSize = true;
            OD_pagibig.Font = new Font("Sora", 8F);
            OD_pagibig.Location = new Point(7, 73);
            OD_pagibig.Name = "OD_pagibig";
            OD_pagibig.Size = new Size(121, 25);
            OD_pagibig.TabIndex = 7;
            OD_pagibig.Text = "Pagibig Loan:";
            // 
            // OD_fsd
            // 
            OD_fsd.AutoSize = true;
            OD_fsd.Font = new Font("Sora", 8F);
            OD_fsd.Location = new Point(7, 103);
            OD_fsd.Name = "OD_fsd";
            OD_fsd.Size = new Size(213, 25);
            OD_fsd.TabIndex = 8;
            OD_fsd.Text = "Faculty Savings Deposit:";
            // 
            // txt_ODfsd
            // 
            txt_ODfsd.BorderStyle = BorderStyle.FixedSingle;
            txt_ODfsd.Location = new Point(265, 103);
            txt_ODfsd.Name = "txt_ODfsd";
            txt_ODfsd.Size = new Size(253, 30);
            txt_ODfsd.TabIndex = 2;
            // 
            // txt_ODsss
            // 
            txt_ODsss.BorderStyle = BorderStyle.FixedSingle;
            txt_ODsss.Location = new Point(265, 43);
            txt_ODsss.Name = "txt_ODsss";
            txt_ODsss.Size = new Size(253, 30);
            txt_ODsss.TabIndex = 0;
            // 
            // txt_ODpagibig
            // 
            txt_ODpagibig.BorderStyle = BorderStyle.FixedSingle;
            txt_ODpagibig.Location = new Point(265, 73);
            txt_ODpagibig.Name = "txt_ODpagibig";
            txt_ODpagibig.Size = new Size(253, 30);
            txt_ODpagibig.TabIndex = 1;
            // 
            // groupBox7
            // 
            groupBox7.Controls.Add(label24);
            groupBox7.Controls.Add(totaldeductions);
            groupBox7.Font = new Font("Sora", 8.999999F, FontStyle.Bold);
            groupBox7.Location = new Point(642, 701);
            groupBox7.Name = "groupBox7";
            groupBox7.Size = new Size(533, 82);
            groupBox7.TabIndex = 42;
            groupBox7.TabStop = false;
            groupBox7.Text = "DEDUCTION SUMMARY:";
            // 
            // label24
            // 
            label24.AutoSize = true;
            label24.Font = new Font("Sora", 8F);
            label24.Location = new Point(6, 44);
            label24.Name = "label24";
            label24.Size = new Size(157, 25);
            label24.TabIndex = 18;
            label24.Text = "Total Deductions:";
            // 
            // totaldeductions
            // 
            totaldeductions.BackColor = Color.Gainsboro;
            totaldeductions.BorderStyle = BorderStyle.FixedSingle;
            totaldeductions.Enabled = false;
            totaldeductions.Location = new Point(265, 41);
            totaldeductions.Name = "totaldeductions";
            totaldeductions.Size = new Size(253, 30);
            totaldeductions.TabIndex = 0;
            // 
            // btn_GI
            // 
            btn_GI.AccessibleRole = AccessibleRole.TitleBar;
            btn_GI.BackColor = Color.Pink;
            btn_GI.FlatStyle = FlatStyle.Flat;
            btn_GI.Font = new Font("Sora SemiBold", 8.25F, FontStyle.Bold);
            btn_GI.Location = new Point(642, 794);
            btn_GI.Name = "btn_GI";
            btn_GI.Size = new Size(99, 69);
            btn_GI.TabIndex = 11;
            btn_GI.Text = "GROSS INCOME";
            btn_GI.UseVisualStyleBackColor = false;
            btn_GI.Click += btn_GI_Click;
            // 
            // btn_NI
            // 
            btn_NI.AccessibleRole = AccessibleRole.TitleBar;
            btn_NI.BackColor = Color.Pink;
            btn_NI.FlatStyle = FlatStyle.Flat;
            btn_NI.Font = new Font("Sora SemiBold", 8.25F, FontStyle.Bold);
            btn_NI.Location = new Point(759, 794);
            btn_NI.Name = "btn_NI";
            btn_NI.Size = new Size(99, 69);
            btn_NI.TabIndex = 12;
            btn_NI.Text = "NET INCOME";
            btn_NI.UseVisualStyleBackColor = false;
            btn_NI.Click += btn_NI_Click;
            // 
            // btn_save
            // 
            btn_save.AccessibleRole = AccessibleRole.TitleBar;
            btn_save.BackColor = Color.LightGreen;
            btn_save.FlatStyle = FlatStyle.Flat;
            btn_save.Font = new Font("Sora SemiBold", 8.25F, FontStyle.Bold);
            btn_save.Location = new Point(875, 794);
            btn_save.Name = "btn_save";
            btn_save.Size = new Size(96, 69);
            btn_save.TabIndex = 13;
            btn_save.Text = "SAVE";
            btn_save.UseVisualStyleBackColor = false;
            btn_save.Click += btn_save_Click;
            // 
            // btn_upd
            // 
            btn_upd.AccessibleRole = AccessibleRole.TitleBar;
            btn_upd.BackColor = Color.LightSkyBlue;
            btn_upd.FlatStyle = FlatStyle.Flat;
            btn_upd.Font = new Font("Sora SemiBold", 8.25F, FontStyle.Bold);
            btn_upd.Location = new Point(990, 793);
            btn_upd.Name = "btn_upd";
            btn_upd.Size = new Size(96, 70);
            btn_upd.TabIndex = 14;
            btn_upd.Text = "UPDATE";
            btn_upd.UseVisualStyleBackColor = false;
            btn_upd.Click += btn_update_Click;
            // 
            // btn_new
            // 
            btn_new.AccessibleRole = AccessibleRole.TitleBar;
            btn_new.BackColor = Color.Khaki;
            btn_new.FlatStyle = FlatStyle.Flat;
            btn_new.Font = new Font("Sora SemiBold", 8.25F, FontStyle.Bold);
            btn_new.Location = new Point(1104, 793);
            btn_new.Name = "btn_new";
            btn_new.Size = new Size(96, 70);
            btn_new.TabIndex = 15;
            btn_new.Text = "NEW";
            btn_new.UseVisualStyleBackColor = false;
            btn_new.Click += btn_new_Click;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // paydate
            // 
            paydate.Font = new Font("Sora", 8.25F);
            paydate.Location = new Point(990, 147);
            paydate.Name = "paydate";
            paydate.Size = new Size(210, 28);
            paydate.TabIndex = 7;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(11F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1248, 919);
            Controls.Add(paydate);
            Controls.Add(btn_new);
            Controls.Add(btn_upd);
            Controls.Add(btn_save);
            Controls.Add(btn_NI);
            Controls.Add(btn_GI);
            Controls.Add(groupBox7);
            Controls.Add(groupBox6);
            Controls.Add(groupBox5);
            Controls.Add(label8);
            Controls.Add(txt_desig);
            Controls.Add(label9);
            Controls.Add(txt_empStat);
            Controls.Add(label10);
            Controls.Add(label11);
            Controls.Add(txt_qds);
            Controls.Add(label6);
            Controls.Add(txt_cs);
            Controls.Add(label7);
            Controls.Add(txt_sn);
            Controls.Add(label4);
            Controls.Add(txt_mn);
            Controls.Add(label5);
            Controls.Add(txt_fn);
            Controls.Add(basicinfo);
            Controls.Add(groupBox4);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(lbl_EmpNum);
            Controls.Add(txt_dept);
            Controls.Add(lbl_Dept);
            Controls.Add(txt_empNum);
            Controls.Add(pic_Employee);
            Controls.Add(label1);
            Font = new Font("Inter", 8.25F);
            Name = "Form1";
            Text = "Payroll Form";
            ((System.ComponentModel.ISupportInitialize)pic_Employee).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            groupBox5.ResumeLayout(false);
            groupBox5.PerformLayout();
            groupBox6.ResumeLayout(false);
            groupBox6.PerformLayout();
            groupBox7.ResumeLayout(false);
            groupBox7.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private PictureBox pic_Employee;
        private TextBox txt_empNum;
        private Label lbl_EmpNum;
        private Label lbl_Dept;
        private Label BI_rate;
        private Label BI_nhrs;
        private Label BI_income;
        private Label label17;
        private Label label18;
        private TextBox txt_dept;
        private TextBox txt_OIrate;
        private TextBox txt_BInhrs;
        private TextBox txt_BIincome;
        private TextBox txt_HIrate;
        private TextBox txt_OIincome;
        private TextBox txt_OInhrs;
        private TextBox txt_BIrate;
        private TextBox txt_HInhrs;
        private TextBox txt_HIincome;
        private TextBox txt_GI;
        private Label OI_income;
        private Label OI_nhrs;
        private Label OI_rate;
        private Label HI_income;
        private Label HI_nhrs;
        private Label HI_rate;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private GroupBox groupBox4;
        private TextBox txt_NI;
        private Label basicinfo;
        private Label label4;
        private TextBox txt_mn;
        private Label label5;
        private TextBox txt_fn;
        private Label label6;
        private TextBox txt_cs;
        private Label label7;
        private TextBox txt_sn;
        private Label label8;
        private TextBox txt_desig;
        private Label label9;
        private TextBox txt_empStat;
        private Label label10;
        private Label label11;
        private TextBox txt_qds;
        private GroupBox groupBox5;
        private Label RD_tax;
        private TextBox txt_RDtax;
        private Label RD_sss;
        private Label RD_ph;
        private Label RD_pagibig;
        private TextBox txt_RDpagibig;
        private TextBox txt_RDsss;
        private TextBox txt_RDph;
        private GroupBox groupBox6;
        private Label OD_other;
        private TextBox txt_ODloan;
        private Label OD_salary;
        private TextBox txt_ODsalary;
        private Label OD_fsl;
        private TextBox txt_ODfsl;
        private Label OD_sss;
        private Label OD_pagibig;
        private Label OD_fsd;
        private TextBox txt_ODfsd;
        private TextBox txt_ODsss;
        private TextBox txt_ODpagibig;
        private GroupBox groupBox7;
        private Label label24;
        private TextBox totaldeductions;
        private Button btn_GI;
        private Button btn_NI;
        private Button btn_save;
        private Button btn_upd;
        private Button btn_new;
        private OpenFileDialog openFileDialog1;
        private DateTimePicker paydate;
    }
}
