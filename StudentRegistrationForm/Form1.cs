using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
namespace StudentRegistrationForm
{
    public partial class btnUploadd : Form
    {
        public btnUploadd()
        {
            InitializeComponent();
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {

            /*  string name = txtName.Text;
              string email = txtEmail.Text;
              string password = txtPassword.Text;
              string gender = rdoMale.Checked ? "Male" : rdoFemale.Checked ? "Female" :
          "Other";
              string birthdate = dtpBirthdate.Value.ToShortDateString();
              string country = cmbCountry.SelectedItem?.ToString() ?? "Not Selected";
              string color = lblSelectedColor.Text.Replace("Selected Color: ", ""); 
           lblResult.Text = $"Name: {name}\nEmail: {email}\nGender: {gender}\n" +
                   $"Birthdate: {birthdate}\nCountry: {country}\nFavorite Color: {color}";*/

            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Name is required!", "Validation Error",
        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return;
            }

            if (!Regex.IsMatch(txtEmail.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("Enter a valid email address!", "Validation Error",
        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return;
            }

            if (txtPassword.Text.Length < 6)
            {
                MessageBox.Show("Password must be at least 6 characters long!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }

            if (!rdoMale.Checked && !rdoFemale.Checked && !rdoOther.Checked)
            {
                MessageBox.Show("Please select a gender!", "Validation Error",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

          if (cmbCountry.SelectedItem == null)
            {
                MessageBox.Show("Please select a country!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbCountry.Focus();
                return;
            }
        
            if (lblSelectedColor.Text == "No Color Selected")
            {
                MessageBox.Show("Please select your favorite color!", "Validation Error",MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string name = txtName.Text;
            string email = txtEmail.Text;
            string password = txtPassword.Text;
            string gender = rdoMale.Checked ? "Male" : rdoFemale.Checked ? "Female" : "Other ";
            string birthdate = dtpBirthdate.Value.ToShortDateString();
            string country = cmbCountry.SelectedItem.ToString();
            string Color = lblSelectedColor.Text.Replace("Selected Color: ", "");
            lblResult.Text = $"Name: {name}\nEmail: {email}\nGender: {gender}\n +$ Birthdate: {birthdate}\nCountry: {country}\nFavorite Color: {Color}";
        }

        private void btnPickColor_Click(object sender, EventArgs e)
        {
            ColorDialog colorDialog = new ColorDialog();
            if (colorDialog.ShowDialog() == DialogResult.OK)
            {
                lblSelectedColor.Text = $"Selected Color: {colorDialog.Color.Name}";
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            /*
            txtName.Text = "";
            txtEmail.Text = "";
            txtPassword.Text = "";
            rdoMale.Checked = false;
            rdoFemale.Checked = false;
            rdoOther.Checked = false;
            rdoFemale.Checked = false;
            rdoOther.Checked = false;
            cmbCountry.SelectedIndex = -1;
            dtpBirthdate.Value = DateTime.Now;
            lblSelectedColor.Text = "No Color Selected";
            lblResult.Text = "";
            txtName.Focus();*/

            picStudentt.Image = null;
            txtName.Text = "";
            txtEmail.Text = "";
            txtPassword.Text = "";
            rdoMale.Checked = false;
            rdoFemale.Checked = false;
            rdoOther.Checked = false;
            cmbCountry.SelectedIndex = -1;
            dtpBirthdate.Value = DateTime.Now;
            lblSelectedColor.Text = "No Color Selected";
            lblResult.Text = "";
            picStudentt.Image = null;
            txtName.Focus();
        }

        private void btnUpload_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();

            openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                picStudentt.Image = Image.FromFile(openFileDialog.FileName);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) ||
            string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Please fill in at least Name and Email before saving!",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string data = $"{txtName.Text}\n" +
                          $"{txtEmail.Text}\n" +
                          $"{txtPassword.Text}\n" +
                          $"{(rdoMale.Checked ? "Male" : rdoFemale.Checked ? "Female" : "Other")}\n" +
                          $"{dtpBirthdate.Value.ToShortDateString()}\n" +
                          $"{cmbCountry.SelectedItem?.ToString()}\n" +
                          $"{lblSelectedColor.Text.Replace("Selected Color: ", "")}\n" +
                  $"{(picStudentt.Image != null ? "student_picture.jpg" : "NoImage")}\n";
            File.WriteAllText("student_data.txt", data);
            if (picStudentt.Image != null)
            {
                picStudentt.Image.Save("student_picture.jpg");

                MessageBox.Show("Data saved successfully!", "Success",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

        }

        private void btnLoadd_Click(object sender, EventArgs e)
        {


            if (!File.Exists("student_data.txt"))
            {
                MessageBox.Show("No saved data found!", "Error", MessageBoxButtons.OK,
        MessageBoxIcon.Error);
                return;
            }

            //  يصنلا فلملا نم رطسلأا عيمج ةءارق 
            string[] lines = File.ReadAllLines("student_data.txt");

            // رطسلأا نم عقوتملا ددعلا ىلع يوتحي فلملا نأ نم ققحتلا 
            if (lines.Length < 8)
            {
                MessageBox.Show("Saved data is incomplete or corrupted!", "Error",
        MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

        txtName.Text = lines[0]; 
        txtEmail.Text = lines[1]; 
        txtPassword.Text = lines[2]; 
 
        if (lines[3] == "Male") rdoMale.Checked = true; 
        else if (lines[3] == "Female") rdoFemale.Checked = true; 
        else rdoOther.Checked = true; 
        dtpBirthdate.Value = DateTime.Parse(lines[4]); 
        cmbCountry.SelectedItem = lines[5]; 
         lblSelectedColor.Text = "Selected Color: " + lines[6]; 
  
         if (File.Exists("student_picture.jpg") && lines[7] == "student_picture.jpg") 
         { 
         picStudentt.Image = Image.FromFile("student_picture.jpg"); 
           } 
          else 
          { 
           picStudentt.Image = null; 
           }

          MessageBox.Show("Data loaded successfully!", "Success", MessageBoxButtons.OK,
          MessageBoxIcon.Information); 
           }
        }
    } 

    
    

