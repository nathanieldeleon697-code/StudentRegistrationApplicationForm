using System;
using System.Drawing.Text;
using System.Windows.Forms;

namespace StudentRegistrationApplicationForm
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            LoadComboBoxes();
        }

        private void LoadComboBoxes()
        {
            // Existing date logic
            
            for (int i = 1; i <= 31; i++)
                cmbDay.Items.Add(i);
            string[] months = {
        "January", "February", "March", "April", "May", "June",
        "July", "August", "September", "October", "November", "December"
    };

            foreach (string monthName in months)
            {
                cmbMonth.Items.Add(monthName);
            }
            // Change 'i = 1' to 'i = 1900'
            for (int i = 1900; i <= 2026; i++)
            {
                cmbYear.Items.Add(i);
            }

            // --- ADDED: Load Programs ---
            cmbProgram.Items.Add("Bachelor of Science in Information Technology");
            cmbProgram.Items.Add("Bachelor of Science in Computer Science");
            cmbProgram.Items.Add("Bachelor of Science in Computer Engineering");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string last = txtLast.Text;
            string first = txtFirst.Text;
            string middle = txtMiddle.Text;

            string gender = "";
            if (rdoMale.Checked)
                gender = "Male";
            else if (rdoFemale.Checked)
                gender = "Female";

            string day = cmbDay.Text;
            string month = cmbMonth.Text;
            string year = cmbYear.Text;

            // --- ADDED: Get Selected Program ---
            string program = cmbProgram.Text;

            // Updated MessageBox to show the Program
            MessageBox.Show(
                "Student name: " + last + ", " + first + " " + middle +
                "\nGender: " + gender +
                "\nDate of birth: " + day + "/" + month + "/" + year +
                "\nProgram: " + program,
                "Student Information"
            );
        }
    }
}