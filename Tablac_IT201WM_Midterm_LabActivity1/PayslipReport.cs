using System;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Tablac_IT201WM_Midterm_LabActivity1
{
    public partial class PayslipReport : Form
    {
        public PayslipReport(string name, string code, string dept, string date,
                             string bDays, string bTax,
                             string hDays, string hTax,
                             string sDays, string sTax,
                             string tax, string sss, string ph, string pagibig,
                             string gross, string deduc, string net)
        {
            InitializeComponent();

            lbl_company.Text = "Lyceum of the Philippines University-Cavite";
            lbl_empName.Text = name;
            lbl_empCode.Text = code;
            lbl_dpt.Text = dept;
            lbl_cutoff.Text = date;
            lbl_payPeriod.Text = date;

            bpTax.Text = bTax;
            honoTax.Text = hTax;
            subTax.Text = sTax;

            bpDays.Text = bDays;
            honoDays.Text = hDays;
            subDays.Text = sDays;

            bpNonTax.Text = "0.00";
            honoNonTax.Text = "0.00";
            subNonTax.Text = "0.00";

            lbl_tax.Text = tax;
            lbl_sss.Text = sss;
            lbl_ph.Text = ph;
            lbl_hdmf.Text = pagibig;
            lbl_wisp.Text = "750.00";

            ge_overall.Text = gross;
            deduc_overall.Text = deduc;
            np_overall.Text = net;
            earningsTotal.Text = gross;
            deducTotal.Text = deduc;
        }

        private void PayslipReport_Load(object sender, EventArgs e)
        {
        }
    }
}