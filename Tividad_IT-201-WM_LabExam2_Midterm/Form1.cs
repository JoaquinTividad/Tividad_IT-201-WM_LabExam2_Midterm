using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tividad_IT_201_WM_LabExam2_Midterm
{
    public partial class PointofSale : Form
    {
        private int qty;
        private double price;
        private double discount_amt;
        private double discounted_amt;
        private double rendered;
        private double qtytotal;
        private double discount_totalgiven;
        private double discounted_total;
        private double change;

        private void quantext()
        {
            quan_textBox.Clear();
            quan_textBox.Focus();
        }

        private void priceConvert()
        {
            qty = Convert.ToInt32(quan_textBox.Text);
            price = Convert.ToDouble(price_textbox.Text);
        }

        private void computedisplay()
        {
            discounted_amt = (qty * price) - discount_amt;
            discount_textBox.Text = discount_amt.ToString("n");
            discounted_textBox.Text = discounted_amt.ToString("n");
        }

        public void pricevalue(string itemname, string price)
        {
            itemname_textBox.Text = itemname;
            price_textbox.Text = price;
        }

        public PointofSale()
        {
            InitializeComponent();
        }

        private void quan_textBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            pricevalue("Combo Meal", "89.50");
            quantext();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            pricevalue(name2lbl.Text, "101.50");
            quantext();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            pricevalue(name3lbl.Text, "100.50");
            quantext();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            pricevalue(name4lbl.Text, "111.50");
            quantext();
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            pricevalue(name5lbl.Text, "120.50");
            quantext();
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            pricevalue(name6lbl.Text, "90.50");
            quantext();
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
            pricevalue(name7lbl.Text, "101.50");
            quantext();
        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {
            pricevalue(name8lbl.Text, "123.50");
            quantext();
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            pricevalue(name9lbl.Text, "188.00");
            quantext();
        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {
            pricevalue(name10lbl.Text, "680.50");
            quantext();
        }

        private void pictureBox11_Click(object sender, EventArgs e)
        {
            pricevalue(name11lbl.Text, "199.50");
            quantext();
        }

        private void pictureBox12_Click(object sender, EventArgs e)
        {
            pricevalue(name12lbl.Text, "99.00");
            quantext();
        }

        private void pictureBox13_Click(object sender, EventArgs e)
        {
            pricevalue(name13lbl.Text, "190.50");
            quantext();
        }

        private void pictureBox14_Click(object sender, EventArgs e)
        {
            pricevalue(name14lbl.Text, "121.50");
            quantext();
        }

        private void pictureBox15_Click(object sender, EventArgs e)
        {
            pricevalue(name15lbl.Text, "599.50");
            quantext();
        }

        private void SeniorCitizenradioButton_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                priceConvert();
                discount_amt = (qty * price) * 0.30;
                computedisplay();
                DiscradioButton.Checked = false;
                EmployeeDiscradioButton.Checked = false;
                NoDiscountradioButton.Checked = false;
            }

            catch (Exception)
            {
                MessageBox.Show("Please add the Quantity first.");
                quantext();
                SeniorCitizenradioButton.Checked = false;
                DiscradioButton.Checked = false;
                EmployeeDiscradioButton.Checked = false;
                NoDiscountradioButton.Checked = false;
            }
        }

        private void pictureBox16_Click(object sender, EventArgs e)
        {
            pricevalue(name16lbl.Text, "91.50");
            quantext();
        }

        private void pictureBox17_Click(object sender, EventArgs e)
        {
            pricevalue(name17lbl.Text, "81.50");
            quantext();
        }

        private void pictureBox18_Click(object sender, EventArgs e)
        {
            pricevalue(name18lbl.Text, "71.50");
            quantext();
        }

        private void pictureBox19_Click(object sender, EventArgs e)
        {
            pricevalue(name19lbl.Text, "211.50");
            quantext();
        }

        private void pictureBox20_Click(object sender, EventArgs e)
        {
            pricevalue(name20lbl.Text, "576.00");
            quantext();
        }

        private void DiscradioButton_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                priceConvert();
                discount_amt = (qty * price) * 0.10;
                computedisplay();
                SeniorCitizenradioButton.Checked = false;
                EmployeeDiscradioButton.Checked = false;
                NoDiscountradioButton.Checked = false;
            }

            catch (Exception)
            {
                MessageBox.Show("Please add the Quantity first.");
                quantext();
                SeniorCitizenradioButton.Checked = false;
                DiscradioButton.Checked = false;
                EmployeeDiscradioButton.Checked = false;
                NoDiscountradioButton.Checked = false;
            }
        }

        private void EmployeeDiscradioButton_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                priceConvert();
                discount_amt = (qty * price) * 0.15;
                computedisplay();
                SeniorCitizenradioButton.Checked = false;
                DiscradioButton.Checked = false;
                NoDiscountradioButton.Checked = false;
            }

            catch (Exception)
            {
                MessageBox.Show("Please add the Quantity first.");
                quantext();
                SeniorCitizenradioButton.Checked = false;
                DiscradioButton.Checked = false;
                EmployeeDiscradioButton.Checked = false;
                NoDiscountradioButton.Checked = false;
            }
        }

        private void NoDiscountradioButton_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                priceConvert();
                discount_amt = (qty * price) * 0;
                computedisplay();
                SeniorCitizenradioButton.Checked = false;
                DiscradioButton.Checked = false;
                EmployeeDiscradioButton.Checked = false;
            }

            catch (Exception)
            {
                MessageBox.Show("Please add the Quantity first.");
                quantext();
                SeniorCitizenradioButton.Checked = false;
                DiscradioButton.Checked = false;
                EmployeeDiscradioButton.Checked = false;
                NoDiscountradioButton.Checked = false;
            }
        }

        private void PointofSale_Load(object sender, EventArgs e)
        {

        }

        private void Exitbutton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Newbutton_Click(object sender, EventArgs e)
        {
            itemname_textBox.Clear();
            quan_textBox.Clear();
            price_textbox.Clear();
            discount_textBox.Clear();
            discounted_textBox.Clear();
            totalquan_textBox.Clear();
            totdisgiv_textBox.Clear();
            discountedgiv_textBox.Clear();

            SeniorCitizenradioButton.Checked = false;
            DiscradioButton.Checked = false;
            EmployeeDiscradioButton.Checked = false;
            NoDiscountradioButton.Checked = false;
        }


        private void Calculatebutton_Click(object sender, EventArgs e)
        {
            try
            {
                qty = Convert.ToInt32(quan_textBox.Text);
                discount_amt = Convert.ToDouble(discount_textBox.Text);
                discounted_amt = Convert.ToDouble(discounted_textBox.Text);
                rendered = Convert.ToDouble(renderedtextBox.Text);

                qtytotal += qty;
                discount_totalgiven += discount_amt;
                discounted_total += discounted_amt;

                change = rendered - discounted_amt;

                if (change < 0)
                {
                    MessageBox.Show("Insufficient Cash Rendered.");
                }

                else
                {
                    totalquan_textBox.Text = qtytotal.ToString();
                    totdisgiv_textBox.Text = discount_totalgiven.ToString("n");
                    discountedgiv_textBox.Text = discounted_total.ToString("n");
                    changedtextBox.Text = change.ToString("n");
                }
            }
            catch (Exception)
            {
                if(string.IsNullOrWhiteSpace(renderedtextBox.Text))
                {
                    MessageBox.Show("Invalid Input. Please input the cash Rendered");
                }

            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            renderedtextBox.Text += "1";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            renderedtextBox.Text += "2";
        }

        private void button11_Click(object sender, EventArgs e)
        {
            renderedtextBox.Text += "3";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            renderedtextBox.Text += "4";
        }

        private void button5_Click(object sender, EventArgs e)
        {
            renderedtextBox.Text += "5";
        }

        private void button6_Click(object sender, EventArgs e)
        {
            renderedtextBox.Text += "6";
        }

        private void button7_Click(object sender, EventArgs e)
        {
            renderedtextBox.Text += "7";
        }

        private void button8_Click(object sender, EventArgs e)
        {
            renderedtextBox.Text += "8";
        }

        private void button9_Click(object sender, EventArgs e)
        {
            renderedtextBox.Text += "9";
        }

        private void button0_Click(object sender, EventArgs e)
        {
            renderedtextBox.Text += "0";
        }

        private void buttondot_Click(object sender, EventArgs e)
        {
            if(renderedtextBox.Text.Contains("."))
            {
                renderedtextBox.Text += ".";
            }
        }

        private void Biggiebutton_Click(object sender, EventArgs e)
        {
            renderedtextBox.Clear();
        }
    }
}
