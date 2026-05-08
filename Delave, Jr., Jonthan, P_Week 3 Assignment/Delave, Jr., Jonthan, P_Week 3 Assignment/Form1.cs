using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Delave__Jr.__Jonthan__P_Week_3_Assignment
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            // 1. Clear any old errors
            errorProvider1.Clear();
            bool isValid = true;

            // 2. Check if Name is blank
            if (txtName.Text == "")
            {
                errorProvider1.SetError(txtName, "Please type your name.");
                isValid = false;
            }

            // 3. Check if Email is blank
            if (txtEmail.Text == "")
            {
                errorProvider1.SetError(txtEmail, "Please type your email.");
                isValid = false;
            }

            // 4. Check if Password is blank
            if (txtPassword.Text == "")
            {
                errorProvider1.SetError(txtPassword, "Please type a password.");
                isValid = false;
            }

            // 5. Check if Country is chosen
            if (cmbCountry.SelectedIndex == -1)
            {
                errorProvider1.SetError(cmbCountry, "Please select a country.");
                isValid = false;
            }

            // 6. Check if Gender is chosen
            if (rdoMale.Checked == false && rdoFemale.Checked == false && rdoOther.Checked == false)
            {
                errorProvider1.SetError(groupBox1, "Please select a gender.");
                isValid = false;
            }

            // 7. Check if Terms box is checked
            if (chkTerms.Checked == false)
            {
                errorProvider1.SetError(chkTerms, "You must agree to the terms.");
                isValid = false;
            }

            // 8. If everything is good, say Success!
            if (isValid == true)
            {
                MessageBox.Show("Registration Successful!", "Success!");
            }
        }
    }
}
