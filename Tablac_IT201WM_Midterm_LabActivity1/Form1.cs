using System;
using System.Drawing;
using System.Windows.Forms;

namespace Tablac_IT201WM_Midterm_LabActivity1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private double GetVal(TextBox t)
        {
            if (t.Text == "") return 0;
            return Convert.ToDouble(t.Text);
        }

        private void pic_Employee_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "Images|*.jpg;*.png;*.bmp";

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                pic_Employee.SizeMode = PictureBoxSizeMode.Zoom;
                pic_Employee.Image = Image.FromFile(openFileDialog1.FileName);
            }
        }

        private void btn_GI_Click(object sender, EventArgs e)
        {
            double basic = GetVal(txt_BIrate) * GetVal(txt_BInhrs);
            txt_BIincome.Text = basic.ToString("0.00");

            double hono = GetVal(txt_HIrate) * GetVal(txt_HInhrs);
            txt_HIincome.Text = hono.ToString("0.00");

            double other = GetVal(txt_OIrate) * GetVal(txt_OInhrs);
            txt_OIincome.Text = other.ToString("0.00");

            double gross = basic + hono + other;
            txt_GI.Text = gross.ToString("0.00");

            double ph = (basic * 0.05);
            if (basic <= 10000) ph = 500;
            else if (basic >= 100000) ph = 5000;
            txt_RDph.Text = (ph / 2).ToString("0.00");

            double sss = 0;
            if (basic < 5250) sss = 250;
            else if (basic < 14750) sss = (basic * 0.045);
            else if (basic < 15250) sss = 1000;
            else sss = 1125;
            txt_RDsss.Text = sss.ToString("0.00");

            txt_RDpagibig.Text = "200.00";

            double tax = 0;
            if (gross <= 10417) tax = 0;
            else if (gross <= 16667) tax = (gross - 10417) * 0.15;
            else if (gross <= 33333) tax = 937.50 + (gross - 16667) * 0.20;
            else tax = 4270.83 + (gross - 33333) * 0.25;
            txt_RDtax.Text = tax.ToString("0.00");
        }

        private void btn_NI_Click(object sender, EventArgs e)
        {
            if (txt_GI.Text == "") return;

            double regDeduc = GetVal(txt_RDsss) + GetVal(txt_RDph) + GetVal(txt_RDpagibig) + GetVal(txt_RDtax);
            double otherDeduc = GetVal(txt_ODsss) + GetVal(txt_ODpagibig) + GetVal(txt_ODfsd) + GetVal(txt_ODfsl) + GetVal(txt_ODsalary) + GetVal(txt_ODloan);

            double total = regDeduc + otherDeduc;
            totaldeductions.Text = total.ToString("0.00");

            double net = GetVal(txt_GI) - total;
            txt_NI.Text = net.ToString("0.00");
        }

        private void btn_update_Click(object sender, EventArgs e)
        {
            btn_GI_Click(sender, e);
            btn_NI_Click(sender, e);
            MessageBox.Show("Updated!");
        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            if (txt_NI.Text == "") return;

            PayslipReport report = new PayslipReport(
                txt_sn.Text + ", " + txt_fn.Text + " " + txt_mn.Text, 
                txt_empNum.Text,      
                txt_dept.Text,        
                paydate.Text,         
                txt_BInhrs.Text,      
                txt_BIincome.Text,    
                txt_HInhrs.Text,      
                txt_HIincome.Text,    
                txt_OInhrs.Text,      
                txt_OIincome.Text,    
                txt_RDtax.Text,       
                txt_RDsss.Text,       
                txt_RDph.Text,        
                txt_RDpagibig.Text,   
                txt_GI.Text,          
                totaldeductions.Text, 
                txt_NI.Text         
            );

            report.ShowDialog();
        }

        private void btn_new_Click(object sender, EventArgs e)
        {
            ClearAll(this);
            pic_Employee.Image = null;
        }

        private void ClearAll(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is TextBox)
                {
                    ((TextBox)c).Clear();
                }

                if (c.HasChildren)
                {
                    ClearAll(c);
                }
            }
        }
    }
}