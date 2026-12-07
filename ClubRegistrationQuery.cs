using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace RegistrationWithDB
{
    class ClubRegistrationQuery
    {
        private SqlConnection sqlConnect;
        private SqlCommand sqlCommand;
        private SqlDataAdapter sqlAdapter;
        private SqlDataReader sqlReader;

        public DataTable dataTable;
        public BindingSource bindingSource;

        private string connectionString;

        public string _FirstName, _MiddleName, _LastName, _Gender, _Program;
        public int _Age;

        public ClubRegistrationQuery()
        {
            // 1) Find (or create) ClubDB.mdf and use its FULL path
            //    (|DataDirectory| is not resolved correctly on modern .NET)
            string dbFolder = FindDatabaseFolder();
            string mdfPath = System.IO.Path.Combine(dbFolder, "ClubDB.mdf");

            // 2) Build the connection string
            var sb = new SqlConnectionStringBuilder
            {
                DataSource = @"(LocalDB)\MSSQLLocalDB",
                AttachDBFilename = mdfPath,
                IntegratedSecurity = true
            };
            connectionString = sb.ConnectionString;

            sqlConnect = new SqlConnection(connectionString);
            dataTable = new DataTable();
            bindingSource = new BindingSource();

            // 3) Make sure the ClubMembers table exists
            EnsureTable();
        }

        // Looks for ClubDB.mdf next to the .exe, then walks up to the project folder.
        // If it does not exist anywhere, it is created in the project folder.
        private static string FindDatabaseFolder()
        {
            string start = AppDomain.CurrentDomain.BaseDirectory;
            string dir = start;
            string projectDir = null;

            for (int i = 0; i < 8 && !string.IsNullOrEmpty(dir); i++)
            {
                if (System.IO.File.Exists(System.IO.Path.Combine(dir, "ClubDB.mdf")))
                    return dir.TrimEnd('\\');
                if (projectDir == null && System.IO.Directory.GetFiles(dir, "*.csproj").Length > 0)
                    projectDir = dir.TrimEnd('\\');
                dir = System.IO.Path.GetDirectoryName(dir.TrimEnd('\\'));
            }

            string target = projectDir ?? start.TrimEnd('\\');
            CreateDatabaseFile(target);
            return target;
        }

        // Creates ClubDB.mdf in the given folder using LocalDB.
        private static void CreateDatabaseFile(string folder)
        {
            try
            {
                string mdf = System.IO.Path.Combine(folder, "ClubDB.mdf");
                string ldf = System.IO.Path.Combine(folder, "ClubDB_log.ldf");
                string master = @"Data Source=(LocalDB)\MSSQLLocalDB;Initial Catalog=master;Integrated Security=True";

                using (var con = new SqlConnection(master))
                {
                    con.Open();
                    string sql =
                        "IF DB_ID('ClubDB') IS NOT NULL EXEC sp_detach_db 'ClubDB'; " +
                        "CREATE DATABASE ClubDB ON (NAME = ClubDB_data, FILENAME = '" + mdf + "') " +
                        "LOG ON (NAME = ClubDB_log, FILENAME = '" + ldf + "'); " +
                        "EXEC sp_detach_db 'ClubDB';";
                    using (var cmd = new SqlCommand(sql, con))
                        cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not create ClubDB.mdf.\nIs LocalDB installed? (run 'sqllocaldb info' in Command Prompt)\n\n" + ex.Message);
            }
        }

        // Creates the table from Table 1 if it is not there yet.
        private void EnsureTable()
        {
            try
            {
                string sql =
                    "IF OBJECT_ID('dbo.ClubMembers', 'U') IS NULL " +
                    "CREATE TABLE dbo.ClubMembers (" +
                    "ID INT NOT NULL PRIMARY KEY, StudentId BIGINT NOT NULL, " +
                    "FirstName VARCHAR(50), MiddleName VARCHAR(50), LastName VARCHAR(50), " +
                    "Age INT, Gender VARCHAR(50), Program VARCHAR(50))";
                using (var cmd = new SqlCommand(sql, sqlConnect))
                {
                    sqlConnect.Open();
                    cmd.ExecuteNonQuery();
                    sqlConnect.Close();
                }
            }
            catch (Exception ex)
            {
                if (sqlConnect.State != ConnectionState.Closed) sqlConnect.Close();
                MessageBox.Show("Database error:\n\n" + ex.Message);
            }
        }

        public bool DisplayList()
        {
            string ViewClubMembers = "SELECT StudentId, FirstName, MiddleName, LastName, Age, Gender, Program FROM ClubMembers";
            sqlAdapter = new SqlDataAdapter(ViewClubMembers, sqlConnect);
            dataTable.Clear();
            sqlAdapter.Fill(dataTable);
            bindingSource.DataSource = dataTable;
            return true;
        }

        // Fixed version of the code given in Step 8
        public bool RegisterStudent(int ID, long StudentID, string FirstName, string MiddleName,
                                    string LastName, int Age, string Gender, string Program)
        {
            sqlCommand = new SqlCommand(
                "INSERT INTO ClubMembers (ID, StudentId, FirstName, MiddleName, LastName, Age, Gender, Program) " +
                "VALUES (@ID, @StudentID, @FirstName, @MiddleName, @LastName, @Age, @Gender, @Program)",
                sqlConnect);

            sqlCommand.Parameters.Add("@ID", SqlDbType.Int).Value = ID;
            sqlCommand.Parameters.Add("@StudentID", SqlDbType.BigInt).Value = StudentID;
            sqlCommand.Parameters.Add("@FirstName", SqlDbType.VarChar).Value = FirstName;
            sqlCommand.Parameters.Add("@MiddleName", SqlDbType.VarChar).Value = MiddleName;
            sqlCommand.Parameters.Add("@LastName", SqlDbType.VarChar).Value = LastName;
            sqlCommand.Parameters.Add("@Age", SqlDbType.Int).Value = Age;
            sqlCommand.Parameters.Add("@Gender", SqlDbType.VarChar).Value = Gender;
            sqlCommand.Parameters.Add("@Program", SqlDbType.VarChar).Value = Program;

            sqlConnect.Open();
            sqlCommand.ExecuteNonQuery();
            sqlConnect.Close();
            return true;
        }

        public int GetMaxID()
        {
            using (var cmd = new SqlCommand("SELECT ISNULL(MAX(ID), 0) FROM ClubMembers", sqlConnect))
            {
                sqlConnect.Open();
                int max = (int)cmd.ExecuteScalar();
                sqlConnect.Close();
                return max;
            }
        }

        // ---- Challenge exercise ----
        public void LoadStudentIds(ComboBox cb)
        {
            var dt = new DataTable();
            new SqlDataAdapter("SELECT StudentId FROM ClubMembers", sqlConnect).Fill(dt);
            cb.DataSource = dt;
            cb.DisplayMember = "StudentId";
        }

        public bool GetMember(long studentId)
        {
            sqlCommand = new SqlCommand("SELECT FirstName, MiddleName, LastName, Age, Gender, Program FROM ClubMembers WHERE StudentId = @id", sqlConnect);
            sqlCommand.Parameters.Add("@id", SqlDbType.BigInt).Value = studentId;
            sqlConnect.Open();
            sqlReader = sqlCommand.ExecuteReader();
            bool found = sqlReader.Read();
            if (found)
            {
                _FirstName = sqlReader["FirstName"].ToString();
                _MiddleName = sqlReader["MiddleName"].ToString();
                _LastName = sqlReader["LastName"].ToString();
                _Age = Convert.ToInt32(sqlReader["Age"]);
                _Gender = sqlReader["Gender"].ToString();
                _Program = sqlReader["Program"].ToString();
            }
            sqlReader.Close();
            sqlConnect.Close();
            return found;
        }

        public bool UpdateMember(long studentId, string first, string middle, string last, int age, string gender, string program)
        {
            sqlCommand = new SqlCommand(
                "UPDATE ClubMembers SET FirstName=@f, MiddleName=@m, LastName=@l, Age=@a, Gender=@g, Program=@p WHERE StudentId=@id", sqlConnect);
            sqlCommand.Parameters.Add("@f", SqlDbType.VarChar).Value = first;
            sqlCommand.Parameters.Add("@m", SqlDbType.VarChar).Value = middle;
            sqlCommand.Parameters.Add("@l", SqlDbType.VarChar).Value = last;
            sqlCommand.Parameters.Add("@a", SqlDbType.Int).Value = age;
            sqlCommand.Parameters.Add("@g", SqlDbType.VarChar).Value = gender;
            sqlCommand.Parameters.Add("@p", SqlDbType.VarChar).Value = program;
            sqlCommand.Parameters.Add("@id", SqlDbType.BigInt).Value = studentId;
            sqlConnect.Open();
            sqlCommand.ExecuteNonQuery();
            sqlConnect.Close();
            return true;
        }
    }
}