using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BANGIT_IT202NS_Lesson3Activity
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void SoCGrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void textBox82_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cboCourses.Items.Add("BS Information Technology");
            cboCourses.Items.Add("BS Computer Engineering");
            cboCourses.Items.Add("BS Electrical Engineering");
            cboCourses.Items.Add("BS Computer Science");
            cboCourses.Items.Add("BS Mechanical Engineering");
            cboCourses.Items.Add("BS Industrial Engineering");

            cboYr.Items.Add("1st");
            cboYr.Items.Add("2nd");
            cboYr.Items.Add("3rd");
            cboYr.Items.Add("4th");

            cboMode.Items.Add("Online");
            cboMode.Items.Add("Offline");

            cboSc.Items.Add("Academic Scholarship");
            cboSc.Items.Add("Need-Based Scholarship");
            cboSc.Items.Add("Residential Scholarship");
            cboSc.Items.Add("Merit-Based Scholarship");
        }

        private void textBox11_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox13_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox14_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox12_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox18_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox17_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox16_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox15_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ClearControls(Control.ControlCollection controls)
        {
            foreach (Control c in controls)
            {
                if (c is TextBox)
                {
                    ((TextBox)c).Clear();
                }
                else if (c is ComboBox)
                {
                    ((ComboBox)c).SelectedIndex = -1;
                }
                else if (c is DateTimePicker)
                {
                    ((DateTimePicker)c).Value = DateTime.Now; 
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            ClearControls(groupBox2.Controls);
        }

        private void button3_Click(object sender, EventArgs e)
        {   
            ClearControls(groupBox1.Controls);
        }

        private void cboCourses_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboCourses.SelectedItem != null)
            {
                string selectedProgram = cboCourses.SelectedItem.ToString();

                switch (selectedProgram)
                {
                       case "BS Information Technology":
                        cc1.Text = "DCSN05C";
                        cc2.Text = "ELECL2C";
                        cc3.Text = "ICTN04C";
                        cc4.Text = "ICTN05C";
                        s1.Text = "IT 202 NS";
                        s2.Text = "IT 202 NS";
                        s3.Text = "IT 202 NS";
                        s4.Text = "IT 202 NS";
                        d1.Text = "Information Management";
                        d2.Text = "Cybersec";
                        d3.Text = "Accounting";
                        d4.Text = "Programming";
                        lcu1.Text = "1";
                        lcu2.Text = "1";
                        lcu3.Text = "2";
                        lcu4.Text = "1";
                        lbu1.Text = "1";
                        lbu2.Text = "1";
                        lbu3.Text = "0";
                        lbu4.Text = "1";
                        cu1.Text = "2";
                        cu2.Text = "2";
                        cu3.Text = "2";
                        cu4.Text = "2";
                        t1.Text = "7:00AM";
                        t1.Text = "10:00AM";
                        t1.Text = "12:00PM";
                        t1.Text = "2:00PM";
                        dd1.Text = "Monday";
                        dd2.Text = "Tuesday";
                        dd3.Text = "Wednesday";
                        dd4.Text = "Thursday";
                        r1.Text = "Lab 101"; r2.Text = "Lab 102"; r3.Text = "Hall A"; r4.Text = "Room 304";
                        TCU.Text = "8";
                        break;

                    case "BS Computer Engineering":
                        cc1.Text = "CPE101"; cc2.Text = "CPE102"; cc3.Text = "CPE103"; cc4.Text = "MATH104";
                        s1.Text = "CPE 202"; s2.Text = "CPE 202"; s3.Text = "CPE 202"; s4.Text = "CPE 202";
                        d1.Text = "Electric Circuits"; d2.Text = "Logic Circuits"; d3.Text = "OOP C++"; d4.Text = "Diff Equations";
                        lcu1.Text = "3"; lcu2.Text = "2"; lcu3.Text = "2"; lcu4.Text = "3"; 
                        lbu1.Text = "1"; lbu2.Text = "2"; lbu3.Text = "2"; lbu4.Text = "0";
                        cu1.Text = "4"; cu2.Text = "4"; cu3.Text = "4"; cu4.Text = "3";
                        t1.Text = "7:00AM"; t2.Text = "10:00AM"; t3.Text = "1:00PM"; t4.Text = "3:00PM";
                        dd1.Text = "Monday"; dd2.Text = "Tuesday"; dd3.Text = "Wednesday"; dd4.Text = "Thursday";
                        r1.Text = "Eng Lab"; r2.Text = "Circuit Lab"; r3.Text = "Room 101"; r4.Text = "Math Rm";
                        TCU.Text = "15";
                        break;
                    case "BS Electrical Engineering":
                        cc1.Text = "EE101"; cc2.Text = "EE102"; cc3.Text = "CIR101"; cc4.Text = "PWR101";
                        s1.Text = "EE 201"; s2.Text = "EE 201"; s3.Text = "EE 201"; s4.Text = "EE 201";
                        d1.Text = "Electromagnetics"; d2.Text = "Circuit Analysis"; d3.Text = "Digital Systems"; d4.Text = "Power Systems";
                        lcu1.Text = "3"; lcu2.Text = "3"; lcu3.Text = "2"; lcu4.Text = "3";
                        lbu1.Text = "1"; lbu2.Text = "1"; lbu3.Text = "2"; lbu4.Text = "1";
                        cu1.Text = "4"; cu2.Text = "4"; cu3.Text = "4"; cu4.Text = "4";
                        t1.Text = "8:00AM"; t2.Text = "10:00AM"; t3.Text = "1:00PM"; t4.Text = "3:00PM";
                        dd1.Text = "Monday"; dd2.Text = "Tuesday"; dd3.Text = "Wednesday"; dd4.Text = "Thursday";
                        r1.Text = "Lab A"; r2.Text = "Lab B"; r3.Text = "Room 302"; r4.Text = "Hall 1";
                        TCU.Text = "16";
                        break;
                    case "BS Computer Science":
                        cc1.Text = "CS101"; cc2.Text = "DS101"; cc3.Text = "ALG101"; cc4.Text = "AI101";
                        s1.Text = "CS 201"; s2.Text = "CS 201"; s3.Text = "CS 201"; s4.Text = "CS 201";
                        d1.Text = "Intro to Computing"; d2.Text = "Data Structures"; d3.Text = "Algorithms"; d4.Text = "Artificial Intel";
                        lcu1.Text = "2"; lcu2.Text = "3"; lcu3.Text = "3"; lcu4.Text = "2";
                        lbu1.Text = "2"; lbu2.Text = "1"; lbu3.Text = "1"; lbu4.Text = "2";
                        cu1.Text = "4"; cu2.Text = "4"; cu3.Text = "4"; cu4.Text = "4";
                        t1.Text = "9:00AM"; t2.Text = "11:00AM"; t3.Text = "2:00PM"; t4.Text = "4:00PM";
                        dd1.Text = "Monday"; dd2.Text = "Tuesday"; dd3.Text = "Wednesday"; dd4.Text = "Thursday";
                        r1.Text = "Power Lab"; r2.Text = "Circuits Lab"; r3.Text = "Room 401"; r4.Text = "Lecture Hall";
                        TCU.Text = "16";
                        break;
                    case "BS Mechanical Engineering":
                        cc1.Text = "ME101"; cc2.Text = "THER1"; cc3.Text = "FLUD1"; cc4.Text = "MECH1";
                        s1.Text = "ME 201"; s2.Text = "ME 201"; s3.Text = "ME 201"; s4.Text = "ME 201";
                        d1.Text = "Eng. Graphics"; d2.Text = "Thermodynamics"; d3.Text = "Fluid Mechanics"; d4.Text = "Statics";
                        lcu1.Text = "2"; lcu2.Text = "3"; lcu3.Text = "3"; lcu4.Text = "3";
                        lbu1.Text = "2"; lbu2.Text = "0"; lbu3.Text = "1"; lbu4.Text = "0";
                        cu1.Text = "4"; cu2.Text = "3"; cu3.Text = "4"; cu4.Text = "3";
                        t1.Text = "7:30AM"; t2.Text = "9:30AM"; t3.Text = "1:30PM"; t4.Text = "3:30PM";
                        dd1.Text = "Monday"; dd2.Text = "Tuesday"; dd3.Text = "Wednesday"; dd4.Text = "Thursday";
                        r1.Text = "Coding Lab 1"; r2.Text = "Server Room"; r3.Text = "Lab 202"; r4.Text = "Room 105";
                        TCU.Text = "14";
                        break;
                    case "BS Industrial Engineering":
                        cc1.Text = "IE101"; cc2.Text = "OPS101"; cc3.Text = "ERG101"; cc4.Text = "STAT1";
                        s1.Text = "IE 201"; s2.Text = "IE 201"; s3.Text = "IE 201"; s4.Text = "IE 201";
                        d1.Text = "Methods Eng"; d2.Text = "Ops Research"; d3.Text = "Ergonomics"; d4.Text = "Quality Control";
                        lcu1.Text = "3"; lcu2.Text = "3"; lcu3.Text = "2"; lcu4.Text = "3";
                        lbu1.Text = "0"; lbu2.Text = "0"; lbu3.Text = "2"; lbu4.Text = "1";
                        cu1.Text = "3"; cu2.Text = "3"; cu3.Text = "4"; cu4.Text = "4";
                        t1.Text = "8:30AM"; t2.Text = "10:30AM"; t3.Text = "1:00PM"; t4.Text = "3:00PM";
                        dd1.Text = "Monday"; dd2.Text = "Tuesday"; dd3.Text = "Wednesday"; dd4.Text = "Thursday";
                        r1.Text = "Machine Shop"; r2.Text = "Thermo Lab"; r3.Text = "Room 205"; r4.Text = "Annex Hall";
                        TCU.Text = "14";
                        break;
                }
            }
        
        }

        private void textBox56_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            double LecFee = 1500.00;
            double LabFee = 2500.00;
            double CisLabFee = 4500.00;
            double ExamBk = 450.00;
            double SAPTuiFee = 2000.00;
            double DownPay = 8000.00;
            double TotalTuiFee = 1500.00 * 5;
            double ComLabFee = 2500.00 * 3;
            double MiscFee = CisLabFee + ComLabFee + SAPTuiFee + ExamBk;
            double OtherFee = CisLabFee + ComLabFee + SAPTuiFee + ExamBk;
            double FullTuio = TotalTuiFee + MiscFee;
            double remainingBalance = FullTuio - DownPay;
            double installmentAmount = remainingBalance / 3;

            TTF.Text = TotalTuiFee.ToString("N2");
            TMF.Text = MiscFee.ToString("N2");
            CLF.Text = ComLabFee.ToString("N2");
            SAPF.Text = SAPTuiFee.ToString("N2");
            CSLF.Text = CisLabFee.ToString("N2");
            EBF.Text = ExamBk.ToString("N2");
            TOF.Text = OtherFee.ToString("N2");
            TTAF.Text = FullTuio.ToString("N2");
            MOD.Text = "Downpayment";
            DP.Text = DownPay.ToString("N2");
            FI.Text = installmentAmount.ToString("N2");
            SI.Text = installmentAmount.ToString("N2");
            TI.Text = installmentAmount.ToString("N2");
            AD.Text = remainingBalance.ToString("N2");
            GT.Text = FullTuio.ToString("N2");
        }
    }
}
