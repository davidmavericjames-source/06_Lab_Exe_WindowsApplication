using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace _06_Lab_Exe
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

            string[] months = { "January","February","March","April","May","June","July","August","September","October","November","December"
            };
            foreach (string month in months)
            {
                cmbBox2.Items.Add(month);
            }

            ArrayList programs = new ArrayList();
            programs.Add("Bachelor of Science in Computer Science");
            programs.Add("Bachelor of Science in Information Technology");
            programs.Add("Bachelor of Science in Information Systems");
            programs.Add("Bachelor of Science in Computer Engineering");

            foreach (string program in programs)
            {
                cmbBox4.Items.Add(program);
            }


            {

                for (int dAy = 1; dAy <= 31; dAy++)
                {
                    cmbBox1.Items.Add(dAy);
                }


                for (int mONTh = 1; mONTh <= 12; mONTh++)
                {
                    cmbBox2.Items.Add(mONTh);
                }


                int presentYear = DateTime.Now.Year;

                for (int yeAr = 1900; yeAr <= presentYear; yeAr++)
                {
                    cmbBox3.Items.Add(yeAr);
                }
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            {
                string lstName = txtBox1.Text;
                string frstName = txtBox2.Text;
                string midName = txtBox3.Text;

                string gen = "";

                if (rdButton1.Checked)
                {
                    gen = "Male";
                }
                else if (rdButton2.Checked)
                {
                    gen = "Female";
                }
                else
                {
                    gen = "Not specified";
                }
                string Bday = cmbBox1.Text + "/" + cmbBox2.Text + "/" + cmbBox3.Text;

                string selectedProgram = cmbBox4.Text;

                ViewStudent(frstName, midName, lstName, gen, Bday, selectedProgram);
                ViewStudent(frstName, midName, lstName, selectedProgram);
                ViewStudent(frstName, lstName);

            }

        }
        private void button2_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "Image Files|*.j[g;*.jpeg;*.png;*.bmp";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.Image = Image.FromFile(openFileDialog1.FileName);
            }
        }

        public void ViewStudent(string frstName, string midName, string lstName, string gen,  string Bday, string selectedProgram)
        {
            MessageBox.Show(
         "Student name: " + frstName + " " + midName + " " + lstName +
         "\nGender: " + gen +
         "\nDate of birth: " + Bday + "\n" +
         "Program:" + selectedProgram,
         "Student Information"
         );
        }
        public void ViewStudent(string frstName, string midName, string lstName, string selectedProgram)
        {
            MessageBox.Show(
         "Student name: " + frstName + " " + midName + " " + lstName +
         "\nProgram:" + selectedProgram,
         "Student Information"
         );
        }
        public void ViewStudent(string frstName, string lstName)
        {
            MessageBox.Show(
         "Student name: " + frstName + " " + lstName,
         "Student Information"
         );
        }

        private void txtBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}


    

