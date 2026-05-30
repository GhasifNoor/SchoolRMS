using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SchoolRMS.Database
{
    public static class DB
    {
      
        //  The database "SchoolRMS_DB" will be created automatically.
        
        private static string _server = @"LAPTOP-TUTCGGU0\SQLEXPRESS"; // Match the Connection Strong to your database
        private static string _database = "SchoolRMS_DB";

        public static string ConnectionString =>
            $"Server={_server};Database={_database};Integrated Security=True;";

        //  STEP 1 — Create the database itself if it doesn't exist            
        private static void EnsureDatabaseExists()
        {
            // Connect to the "master" database to create ours
            string masterConn = $"Server={_server};Database=master;Integrated Security=True;";
            using (var conn = new SqlConnection(masterConn))
            {
                conn.Open();
                string sql = $@"
                    IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'{_database}')
                    BEGIN
                        CREATE DATABASE [{_database}]
                    END";
                using (var cmd = new SqlCommand(sql, conn))
                    cmd.ExecuteNonQuery();
            }
        }

        // ------------------------------------------------------------------ //
        //  STEP 2 — Create tables + seed default data                         //
        // ------------------------------------------------------------------ //
        public static void Initialize()
        {
            try
            {
                EnsureDatabaseExists();

                using (var conn = new SqlConnection(ConnectionString))
                {
                    conn.Open();

                    string[] tables = {
                        // Users table
                        @"IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Users' AND xtype='U')
                          CREATE TABLE Users (
                              Id       INT IDENTITY(1,1) PRIMARY KEY,
                              Username NVARCHAR(50)  NOT NULL UNIQUE,
                              Password NVARCHAR(100) NOT NULL,
                              Role     NVARCHAR(20)  NOT NULL
                          )",

                        // Students table
                        @"IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Students' AND xtype='U')
                          CREATE TABLE Students (
                              Id      INT IDENTITY(1,1) PRIMARY KEY,
                              Name    NVARCHAR(100) NOT NULL,
                              RollNo  NVARCHAR(20)  NOT NULL UNIQUE,
                              Class   NVARCHAR(10)  NOT NULL,
                              Section NVARCHAR(5)
                          )",

                        // Subjects table
                        @"IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Subjects' AND xtype='U')
                          CREATE TABLE Subjects (
                              Id          INT IDENTITY(1,1) PRIMARY KEY,
                              SubjectName NVARCHAR(100) NOT NULL,
                              Class       NVARCHAR(10)  NOT NULL,
                              TotalMarks  INT NOT NULL DEFAULT 100
                          )",

                        // Results table
                        @"IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Results' AND xtype='U')
                          CREATE TABLE Results (
                              Id            INT IDENTITY(1,1) PRIMARY KEY,
                              StudentId     INT NOT NULL REFERENCES Students(Id),
                              SubjectId     INT NOT NULL REFERENCES Subjects(Id),
                              ObtainedMarks FLOAT NOT NULL,
                              ExamType      NVARCHAR(30) NOT NULL DEFAULT 'Annual',
                              Year          INT NOT NULL
                          )"
                    };

                    foreach (var sql in tables)
                        new SqlCommand(sql, conn).ExecuteNonQuery();

                    SeedData(conn);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Database connection failed!\n\n{ex.Message}\n\n" +
                    $"Make sure SQL Server is running and the server name is correct.\n" +
                    $"Current server: {_server}\n\n" +
                    "To change it, open Database\\DB.cs and update the _server field.",
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void SeedData(SqlConnection conn)
        {
            // Helper: insert only if not exists
            void InsertIfMissing(string check, string insert)
            {
                using (var cmd = new SqlCommand(check, conn))
                {
                    int count = (int)cmd.ExecuteScalar();
                    if (count == 0)
                        new SqlCommand(insert, conn).ExecuteNonQuery();
                }
            }

            // Default users
            InsertIfMissing("SELECT COUNT(*) FROM Users WHERE Username='admin'",
                "INSERT INTO Users(Username,Password,Role) VALUES('admin','admin123','Admin')");
            InsertIfMissing("SELECT COUNT(*) FROM Users WHERE Username='teacher1'",
                "INSERT INTO Users(Username,Password,Role) VALUES('teacher1','teach123','Teacher')");
            InsertIfMissing("SELECT COUNT(*) FROM Users WHERE Username='001'",
                "INSERT INTO Users(Username,Password,Role) VALUES('001','student123','Student')");

            // Sample students
            InsertIfMissing("SELECT COUNT(*) FROM Students WHERE RollNo='001'",
                "INSERT INTO Students(Name,RollNo,Class,Section) VALUES('Ali Hassan','001','9','A')");
            InsertIfMissing("SELECT COUNT(*) FROM Students WHERE RollNo='002'",
                "INSERT INTO Students(Name,RollNo,Class,Section) VALUES('Fatima Noor','002','9','A')");
            InsertIfMissing("SELECT COUNT(*) FROM Students WHERE RollNo='003'",
                "INSERT INTO Students(Name,RollNo,Class,Section) VALUES('Bilal Ahmed','003','9','B')");
            InsertIfMissing("SELECT COUNT(*) FROM Students WHERE RollNo='004'",
                "INSERT INTO Students(Name,RollNo,Class,Section) VALUES('Zara Malik','004','10','A')");

            // Sample subjects
            InsertIfMissing("SELECT COUNT(*) FROM Subjects WHERE SubjectName='Mathematics' AND Class='9'",
                "INSERT INTO Subjects(SubjectName,Class,TotalMarks) VALUES('Mathematics','9',100)");
            InsertIfMissing("SELECT COUNT(*) FROM Subjects WHERE SubjectName='English' AND Class='9'",
                "INSERT INTO Subjects(SubjectName,Class,TotalMarks) VALUES('English','9',100)");
            InsertIfMissing("SELECT COUNT(*) FROM Subjects WHERE SubjectName='Physics' AND Class='9'",
                "INSERT INTO Subjects(SubjectName,Class,TotalMarks) VALUES('Physics','9',100)");
            InsertIfMissing("SELECT COUNT(*) FROM Subjects WHERE SubjectName='Chemistry' AND Class='9'",
                "INSERT INTO Subjects(SubjectName,Class,TotalMarks) VALUES('Chemistry','9',100)");
            InsertIfMissing("SELECT COUNT(*) FROM Subjects WHERE SubjectName='Urdu' AND Class='9'",
                "INSERT INTO Subjects(SubjectName,Class,TotalMarks) VALUES('Urdu','9',100)");
            InsertIfMissing("SELECT COUNT(*) FROM Subjects WHERE SubjectName='Mathematics' AND Class='10'",
                "INSERT INTO Subjects(SubjectName,Class,TotalMarks) VALUES('Mathematics','10',100)");
            InsertIfMissing("SELECT COUNT(*) FROM Subjects WHERE SubjectName='English' AND Class='10'",
                "INSERT INTO Subjects(SubjectName,Class,TotalMarks) VALUES('English','10',100)");
        }

        // ------------------------------------------------------------------ //
        //  Public helpers                                                      //
        // ------------------------------------------------------------------ //
        public static DataTable Query(string sql, SqlParameter[] p = null)
        {
            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand(sql, conn))
                {
                    if (p != null) cmd.Parameters.AddRange(p);
                    var dt = new DataTable();
                    new SqlDataAdapter(cmd).Fill(dt);
                    return dt;
                }
            }
        }

        public static int NonQuery(string sql, SqlParameter[] p = null)
        {
            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand(sql, conn))
                {
                    if (p != null) cmd.Parameters.AddRange(p);
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        public static object Scalar(string sql, SqlParameter[] p = null)
        {
            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand(sql, conn))
                {
                    if (p != null) cmd.Parameters.AddRange(p);
                    return cmd.ExecuteScalar();
                }
            }
        }
    }
}
