using System;
using System.Windows.Forms;

namespace RegistrationWithDB
{
    // Control names assumed: txtStudentID, txtLastName, txtFirstName, txtMiddleName, txtAge,
    // cbGender, cbProgram, dataGridView, btnRegister, btnUpdate, btnRefresh
    public partial class FrmClubRegistration : Form
    {
        private ClubRegistrationQuery clubRegistrationQuery;
        private int ID, Age, count;
        private string FirstName, MiddleName, LastName, Gender, Program;
        private long StudentId;

        public FrmClubRegistration()
        {
            InitializeComponent();
        }

        private void FrmClubRegistration_Load(object sender, EventArgs e)
        {
            clubRegistrationQuery = new ClubRegistrationQuery();
            count = clubRegistrationQuery.GetMaxID();   // avoids duplicate IDs after restart
            cbGender.Items.AddRange(new object[] { "Male", "Female" });
            cbProgram.Items.AddRange(new object[] {
                "BS in Computer Science", "BS in Information Technology",
                "BS in Business Administration", "BS in Hospitality Management" });
            RefreshListOfClubMembers();
        }

        private void RefreshListOfClubMembers()
        {
            clubRegistrationQuery.DisplayList();
            dataGridView.DataSource = clubRegistrationQuery.bindingSource;
        }

        private int RegistrationID()
        {
            count++;
            return count;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            try
            {
                ID = RegistrationID();
                StudentId = long.Parse(txtStudentID.Text);
                FirstName = txtFirstName.Text;
                MiddleName = txtMiddleName.Text;
                LastName = txtLastName.Text;
                Age = int.Parse(txtAge.Text);
                Gender = cbGender.Text;
                Program = cbProgram.Text;

                clubRegistrationQuery.RegisterStudent(ID, StudentId, FirstName, MiddleName, LastName, Age, Gender, Program);
                RefreshListOfClubMembers();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshListOfClubMembers();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            new FrmUpdateMember().ShowDialog();
            RefreshListOfClubMembers();
        }
    }
}
