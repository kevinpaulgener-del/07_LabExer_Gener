using System;
using System.Windows.Forms;

namespace RegistrationWithDB
{
    // Control names assumed: cbStudentID, txtLastName, txtFirstName, txtMiddleName, txtAge,
    // cbGender, cbProgram, btnConfirm
    public partial class FrmUpdateMember : Form
    {
        private ClubRegistrationQuery query = new ClubRegistrationQuery();

        public FrmUpdateMember()
        {
            InitializeComponent();
        }

        private void FrmUpdateMember_Load(object sender, EventArgs e)
        {
            cbGender.Items.AddRange(new object[] { "Male", "Female" });
            cbProgram.Items.AddRange(new object[] {
                "BS in Computer Science", "BS in Information Technology",
                "BS in Business Administration", "BS in Hospitality Management" });
            query.LoadStudentIds(cbStudentID);
            cbStudentID.SelectedIndex = -1;
        }

        private void cbStudentID_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbStudentID.SelectedIndex < 0) return;
            if (long.TryParse(cbStudentID.Text, out long id) && query.GetMember(id))
            {
                txtLastName.Text = query._LastName;
                txtFirstName.Text = query._FirstName;
                txtMiddleName.Text = query._MiddleName;
                txtAge.Text = query._Age.ToString();
                cbGender.Text = query._Gender;
                cbProgram.Text = query._Program;
            }
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            try
            {
                query.UpdateMember(long.Parse(cbStudentID.Text), txtFirstName.Text, txtMiddleName.Text,
                    txtLastName.Text, int.Parse(txtAge.Text), cbGender.Text, cbProgram.Text);
                MessageBox.Show("Member updated.");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
