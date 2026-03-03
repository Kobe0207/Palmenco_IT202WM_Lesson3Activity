using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Palmenco_IT202WM_Lesson3Activity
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

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void textBox15_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox16_TextChanged(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void studnobox_TextChanged(object sender, EventArgs e)
        {

        }

        private void modebox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox72_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox73_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
                    }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void compfees_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
                    }

        private void amountdue_TextChanged(object sender, EventArgs e)
        {

        }

        private void compfees_Click_1(object sender, EventArgs e)
        {
            if (int.TryParse(lecunits.Text, out int currentVal) && int.TryParse(labunits.Text, out int currentVal2))
            {
                int totalUnits = currentVal + currentVal2;
                int totalFees = (currentVal * 1000) + (currentVal2 * 1500);

                totalcred.Text = totalUnits.ToString();
                amountdue.Text = totalFees.ToString();

            }
            else
            {
                amountdue.Text = "Invalid Input";
                totalcred.Text = "Invalid Input";
            }

            if (int.TryParse(lecunits.Text, out int currentVal3) && int.TryParse(lecfee.Text, out int currentVal4))
            {
                decimal total_tuition = currentVal3 * currentVal4;

                totaltuition.Text = total_tuition.ToString();
            }

            else
            {
                totaltuition.Text = "Invalid Input";
            }

            if (decimal.TryParse(comlabfee.Text, out decimal currentVal5) && decimal.TryParse(sapfee.Text, out decimal currentVal6)
                && decimal.TryParse(ciscofee.Text, out decimal currentVal7) && decimal.TryParse(exambookletfee.Text, out decimal currentVal8))
            {
                decimal total_misc = currentVal5 + currentVal6 + currentVal7 + currentVal8;
                miscfees.Text = total_misc.ToString();
                totalothfee.Text = total_misc.ToString();
            }

            else
            {
                miscfees.Text = "Invalid Input";
                totalothfee.Text = "Invalid Input";
            }

            if (decimal.TryParse(totaltuition.Text, out decimal currentVal9) && decimal.TryParse(miscfees.Text, out decimal currentVal10))
            {
                decimal total_amount = currentVal9 + currentVal10;
                totaltuitionandfee.Text = total_amount.ToString();
                grandtotal.Text = total_amount.ToString();
            }

            else
            {
                totaltuitionandfee.Text = "Invalid Input";

            }

            if (decimal.TryParse(totaltuitionandfee.Text, out decimal currentVal11) && decimal.TryParse(downpayment.Text, out decimal currentVal12))
            {
                if (decimal.TryParse(totaltuitionandfee.Text, out decimal total) &&
                    decimal.TryParse(downpayment.Text, out decimal downpay))
                {

                    decimal balanceToSplit = total - downpay;

                    decimal installmentAmount = balanceToSplit / 3;

                    firstins.Text = installmentAmount.ToString("N2");
                    secondins.Text = installmentAmount.ToString("N2");
                    thirdins.Text = installmentAmount.ToString("N2");

                    amountdue.Text = balanceToSplit.ToString("N2");
                }
                else
                {
                    amountdue.Text = "Invalid Input";
                }
            }
        }
               

        private void exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void clearsched_Click(object sender, EventArgs e)
        {
            coursecode.Clear();
            section.Clear();
            desc.Clear();
            lecunits.Clear();
            labunits.Clear();
            credunits.Clear();
            time.Clear();
            day.Clear();
            room.Clear();


        }

        private void exambookletfee_TextChanged(object sender, EventArgs e)
        {

        }

        private void label16_Click(object sender, EventArgs e)
        {

        }

        private void ciscofee_TextChanged(object sender, EventArgs e)
        {

        }

        private void clearstudent_Click(object sender, EventArgs e)
        {
            namebox.Clear();
            studnobox.Clear();
            modebox.SelectedIndex = -1;
            programbox.Text = "";
            yearbox.SelectedIndex = -1;
            scholarbox.SelectedIndex = -1;
            comlabfee.Clear();
            sapfee.Clear();
            ciscofee.Clear();
            exambookletfee.Clear();
            lecfee.Clear();
            totaltuition.Clear();
            miscfees.Clear();
            totaltuitionandfee.Clear();
            modepayment1.SelectedIndex = -1;
            installment.Clear();
            firstins.Clear(); secondins.Clear(); thirdins.Clear();
            totalothfee.Clear();
        }
          

        private void downpayment_TextChanged(object sender, EventArgs e)
        {
            downpayment.Text = "8000";
        }
    }
}
