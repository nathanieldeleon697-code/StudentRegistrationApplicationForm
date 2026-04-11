using System;
using System.Drawing;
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


            string program = cmbProgram.Text;


            MessageBox.Show(
                "Student name: " + last + ", " + first + " " + middle +
                "\nGender: " + gender +
                "\nDate of birth: " + day + "/" + month + "/" + year +
                "\nProgram: " + program,
                "Student Information"
            );
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            {
                // 1. Create an instance of the OpenFileDialog
                OpenFileDialog open = new OpenFileDialog();

                // 2. Set filters so the user only sees image files
                open.Filter = "Image Files(*.jpg; *.jpeg; *.png; *.bmp)|*.jpg; *.jpeg; *.png; *.bmp";

                // 3. Show the dialog and check if the user clicked "OK"
                if (open.ShowDialog() == DialogResult.OK)
                {
                    // 4. Load the selected image into the PictureBox
                    pictureBox1.Image = new Bitmap(open.FileName);

                    // 5. Optional: Set the SizeMode to ensure the photo fits nicely
                    pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
                }
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
        }
      
        public void DisplayStudentInfo(string lastName, string firstName, string middleName, string gender, string bday, string program)
        {
            MessageBox.Show($"Student name: {firstName} {middleName} {lastName}\n" +
                            $"Gender: {gender}\n" +
                            $"Date of birth: {bday}\n" +
                            $"Program: {program}");
        }

        
        public void DisplayStudentInfo(string lastName, string firstName, string middleName, string program)
        {
            MessageBox.Show($"Student name: {firstName} {middleName} {lastName}\n" +
                            $"Program: {program}");
        }
        public void DisplayStudentInfo(string lastName, string firstName, string program)
        {
            MessageBox.Show($"Student name: {firstName} {lastName}\n" +
                            $"Program: {cbPrograms}");

            string lName = txtLastName.Text;
            string fName = txtFirstName.Text;
            string mName = txtMiddleName.Text;
            string gender = rdoMale.Checked ? "Male" : "Female";
            string cbProgram = cbPrograms.Text;
            string bDay = $"{cmbDay.Text}/{cmbMonth.Text}/{cmbYear.Text}";

            DisplayStudentInfo(lName, fName, mName, gender, bDay, program);
            DisplayStudentInfo(lName, fName, mName, program);               
            DisplayStudentInfo(lName, fName, program);                      
        }
    }
}
    
