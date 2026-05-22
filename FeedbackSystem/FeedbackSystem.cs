using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using System.Text.Json;
using System.Data;
using CustomControls.ModernControls;
using System.Windows.Forms.DataVisualization.Charting;
using System.Linq;
using Konscious.Security.Cryptography;
using MySqlX.XDevAPI.Relational;
using System.Collections;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Bcpg.OpenPgp;
using K4os.Compression.LZ4.Internal;

namespace FeedbackSystem
{
    public partial class FeedbackAppForm : Form
    {
        private static readonly string database_command = @"server=localhost;userid=root;password=;";
        private readonly string cs = database_command + @"database=feedback_database";
        private bool viewStudentFeedback = true, viewCurrentFeedback = true; 
        private bool viewCurrentStats = true, viewCurrentTop = true, openedFromMenu = false, viewCurrentOverall = true;
        private int loginMode = 1, questionNum = 2; // 1 = student, 2 = admin
        private string username = "", selectedProfName = "", statsProfName = "";
        bool firstCreate = false;
        bool isHovering = false;
        bool sectionSelected = false, subjectSelected = false;
        bool allow_write = false;

        public FeedbackAppForm()
        {
            InitializeComponent();
            feedbackTable.ReadOnly = true;
            subjectsTable.ReadOnly = true;
            professorsData.ReadOnly = true;
            professorTable.ReadOnly = true;
            coursesTable.ReadOnly = true;
            LoadQuestionsFromFile("form_layout.json");
            professorsPanel.Visible = false;
            professorsPanel.Controls.Remove(profCoursesPanel);
            professorsPanel.Controls.Remove(profSubjectsPanel);
            professorsPanel.Controls.Remove(profSectionsPanel);
            professorsPanel.Location = new Point(235, 10);
            professorsPanel.Size = new Size(965, 620);
            extraAdminInput.Visible = false;
            extraAdminInput.Location = new Point(165, 175);
            studentDashboardPanel.Visible = false;
            studentDashboardPanel.Size = new Size(803, 576);
            adminDashboardPanel.Visible = false;
            adminDashboardPanel.Size = new Size(990, 600);
            adminDashboardPanel.Location = new Point(235, 20);
            studentDashboardPanel.Location = new Point(310, 20);
            loginAdminPanel.Location = new Point(265, 40);
            loginAdminPanel.Size = new Size(915, 458);
            editQuestionPanel.Location = new Point(280, 8);
            editQuestionPanel.Size = new Size(863, 623);
            editQuestionPanel.Visible = false;
            coursesPanel.Visible = false;
            coursesPanel.Size = new Size(990, 610);
            coursesPanel.Location = new Point(225, 13);
            studentsFeedbackPanel.Location = new Point(250, 5);
            studentsFeedbackPanel.Size = new Size(956, 609);
            studentsFeedbackPanel.Visible = false;
            step1Label.Visible = false;
            step2Label.Visible = false;
            step3Label.Visible = false;
            step4Label.Visible = false;
            step5Label.Visible = false;
            step6Label.Visible = false;
            step7Label.Visible = false;
            manageSubjectPanel.Size = new Size(798, 605);
            manageSubjectPanel.Location = new Point(330, 12);
            manageSubjectPanel.Visible = false;
            coursesPanel.Controls.Remove(courseSectionsPanel);
            viewCurrentData.CheckedChanged -= ViewCurrentData_CheckedChanged;
            viewCurrentData.Checked = true;
            viewCurrentData.CheckedChanged += ViewCurrentData_CheckedChanged;
            currentTopTen.CheckedChanged -= CurrentTopTen_CheckedChanged;
            currentTopTen.Checked = !archiveTopTen.Checked;
            currentTopTen.CheckedChanged += CurrentTopTen_CheckedChanged;
            viewCurrentStatsData.CheckedChanged -= ViewCurrentStatsData_CheckedChanged;
            viewCurrentStatsData.Checked = true;
            viewCurrentStatsData.CheckedChanged += ViewCurrentStatsData_CheckedChanged;
            currentOverallStudent.CheckedChanged -= CurrentOverallStudent_CheckedChanged;
            currentOverallStudent.Checked = true;
            currentOverallStudent.CheckedChanged += CurrentOverallStudent_CheckedChanged;
            professorStatisticsPanel.Size = new Size(1000, 610);
            professorStatisticsPanel.Location = new Point(215, 15);
            professorStatisticsPanel.Visible = false;
            string question = "";
            foreach (Control control in firstCommentPanel.Controls)
            {
                if (control is Label label)
                {
                    question = label.Text;
                    break;
                }
            }
            fontSizeMenu.SelectedIndex = 2;
            fontStyleMenu.SelectedIndex = 0;
            commentQuestionLabel.Text = question;
            AdjustElements();
            MySqlCommand command2 = new MySqlCommand($"");
            using (var connect = new MySqlConnection(database_command))
            {
                connect.Open();
                using (var command = new MySqlCommand("CREATE DATABASE IF NOT EXISTS feedback_database;", connect))
                {
                    command.ExecuteNonQuery();
                }
            }
            using (var connect = new MySqlConnection(cs))
            {
                connect.Open();
                using (var command = new MySqlCommand("CREATE TABLE IF NOT EXISTS admins (admin_username VARCHAR(50) NOT NULL, hash VARCHAR(150) NOT NULL, salt VARCHAR(150) NOT NULL, PRIMARY KEY (admin_username));", connect))
                {
                    command.ExecuteNonQuery();
                }
                using (var command = new MySqlCommand("CREATE TABLE IF NOT EXISTS professors (prof_name VARCHAR(100) NOT NULL, prof_1styear_1stsem_courses VARCHAR(250) NOT NULL, prof_1styear_2ndsem_courses VARCHAR(250) NOT NULL, prof_1styear_1stsem_sections VARCHAR(250) NOT NULL, prof_1styear_2ndsem_sections VARCHAR(250) NOT NULL, prof_2ndyear_1stsem_courses VARCHAR(250) NOT NULL, prof_2ndyear_2ndsem_courses VARCHAR(250) NOT NULL, prof_2ndyear_1stsem_sections VARCHAR(250) NOT NULL, prof_2ndyear_2ndsem_sections VARCHAR(250) NOT NULL, prof_3rdyear_1stsem_courses VARCHAR(250) NOT NULL, prof_3rdyear_2ndsem_courses VARCHAR(250) NOT NULL, prof_3rdyear_1stsem_sections VARCHAR(250) NOT NULL, prof_3rdyear_2ndsem_sections VARCHAR(250) NOT NULL, prof_4thyear_1stsem_courses VARCHAR(250) NOT NULL, prof_4thyear_2ndsem_courses VARCHAR(250) NOT NULL, prof_4thyear_1stsem_sections VARCHAR(250) NOT NULL, prof_4thyear_2ndsem_sections VARCHAR(250) NOT NULL, prof_dep VARCHAR(500) DEFAULT 'N/A' NOT NULL, prof_1styr_1stsem_subs VARCHAR(500) DEFAULT 'N/A' NOT NULL, prof_1styr_2ndsem_subs VARCHAR(500) DEFAULT 'N/A' NOT NULL, prof_2ndyr_1stsem_subs VARCHAR(500) DEFAULT 'N/A' NOT NULL, prof_2ndyr_2ndsem_subs VARCHAR(500) DEFAULT 'N/A' NOT NULL, prof_3rdyr_1stsem_subs VARCHAR(500) DEFAULT 'N/A' NOT NULL, prof_3rdyr_2ndsem_subs VARCHAR(500) DEFAULT 'N/A' NOT NULL, prof_4thyr_1stsem_subs VARCHAR(500) DEFAULT 'N/A' NOT NULL, prof_4thyr_2ndsem_subs VARCHAR(500) DEFAULT 'N/A' NOT NULL, PRIMARY KEY (prof_name));", connect))
                {
                    command.ExecuteNonQuery();
                }
                LoadProfessors(command2);
                using (var command = new MySqlCommand("CREATE TABLE IF NOT EXISTS courses (course_name VARCHAR(100) NOT NULL, course_abbre VARCHAR(50) NOT NULL, course_1styr_1stsem_section VARCHAR(250) DEFAULT 'N/A' NOT NULL, course_1styr_2ndsem_section VARCHAR(250) DEFAULT 'N/A' NOT NULL, course_2ndyr_1stsem_section VARCHAR(250) DEFAULT 'N/A' NOT NULL, course_2ndyr_2ndsem_section VARCHAR(250) DEFAULT 'N/A' NOT NULL, course_3rdyr_1stsem_section VARCHAR(100) DEFAULT 'N/A' NOT NULL, course_3rdyr_2ndsem_section VARCHAR(100) DEFAULT 'N/A' NOT NULL, course_4thyr_1stsem_section VARCHAR(100) DEFAULT 'N/A' NOT NULL, course_4thyr_2ndsem_section VARCHAR(100) DEFAULT 'N/A' NOT NULL, PRIMARY KEY (course_abbre));", connect))
                {
                    command.ExecuteNonQuery();
                }
                LoadCourses(command2);
                LoadCoursesToBox();
                if (coursesMenu.Items.Count > 0) { coursesMenu.SelectedIndex = 0; }
                using (var command = new MySqlCommand("CREATE TABLE IF NOT EXISTS subjects (subject_name VARCHAR(100) NOT NULL, subject_code VARCHAR(10) DEFAULT 'N/A', subject_desc TEXT DEFAULT 'N/A', subject_yearlevel VARCHAR (10) NOT NULL, subject_semester VARCHAR(3) NOT NULL, subject_courses VARCHAR(100) NOT NULL, PRIMARY KEY (subject_name))", connect))
                {
                    command.ExecuteNonQuery();
                }
                LoadSubjectsTable(command2);
                using (var command = new MySqlCommand("CREATE TABLE IF NOT EXISTS professors_feedback (prof_name VARCHAR(100) NOT NULL, prof_semester TINYINT(3) UNSIGNED NOT NULL DEFAULT 0, prof_school_yr VARCHAR(11) NOT NULL DEFAULT '0000 - 0000', prof_subject VARCHAR(100) NOT NULL DEFAULT 'N/A', prof_score DOUBLE UNSIGNED NOT NULL DEFAULT 0.0, prof_feedbackamount INT UNSIGNED NOT NULL DEFAULT 0, prof_q1_amount INT UNSIGNED NOT NULL DEFAULT 0, prof_q2_amount INT UNSIGNED NOT NULL DEFAULT 0);", connect))
                {
                    command.ExecuteNonQuery();
                }
                using (var command = new MySqlCommand("CREATE TABLE IF NOT EXISTS students_feedback (stud_course VARCHAR(6) NOT NULL, stud_section VARCHAR(3) NOT NULL, stud_year TINYINT(3) UNSIGNED NOT NULL DEFAULT 0, stud_school_yr VARCHAR(11) NOT NULL DEFAULT '0000 - 0000', stud_semester TINYINT UNSIGNED NOT NULL DEFAULT 1, prof_name VARCHAR(100) NOT NULL, prof_subject VARCHAR(200) NOT NULL, feedback_score DOUBLE UNSIGNED NOT NULL DEFAULT 0.0, feedback_question1 TEXT DEFAULT 'N/A', feedback_question2 TEXT DEFAULT 'N/A', responses TEXT DEFAULT 'N/A');", connect))
                {
                    command.ExecuteNonQuery();
                }
                LoadFeedback(command2);
                using (var command = new MySqlCommand("CREATE TABLE IF NOT EXISTS archived_professors_feedback (prof_name VARCHAR(100) NOT NULL, prof_semester TINYINT(3) UNSIGNED NOT NULL DEFAULT 0, prof_school_yr VARCHAR(11) NOT NULL DEFAULT '0000 - 0000', prof_subject VARCHAR(100) NOT NULL DEFAULT 'N/A', prof_score DOUBLE UNSIGNED NOT NULL DEFAULT 0.0, prof_feedbackamount INT UNSIGNED NOT NULL DEFAULT 0,  prof_q1_amount INT UNSIGNED NOT NULL DEFAULT 0, prof_q2_amount INT UNSIGNED NOT NULL DEFAULT 0);", connect))
                {
                    command.ExecuteNonQuery();
                }
                using (var command = new MySqlCommand("CREATE TABLE IF NOT EXISTS archived_students_feedback (stud_course VARCHAR(6) NOT NULL, stud_section VARCHAR(3) NOT NULL, stud_year TINYINT(3) UNSIGNED NOT NULL DEFAULT 0, stud_school_yr VARCHAR(11) NOT NULL DEFAULT '0000-0000', stud_semester TINYINT UNSIGNED NOT NULL DEFAULT 1, prof_name VARCHAR(100) NOT NULL, prof_subject VARCHAR(200) NOT NULL, feedback_score DOUBLE UNSIGNED NOT NULL DEFAULT 0.0, feedback_question1 TEXT DEFAULT 'N/A', feedback_question2 TEXT DEFAULT 'N/A', responses TEXT DEFAULT 'N/A');", connect))
                {
                    command.ExecuteNonQuery();
                }
            }
            topTenSemesterMenu.SelectedIndex = 0;
            overStudSemester.SelectedIndex = 0;
            statsSemesterMenu.SelectedIndex = 0;
            topNMenu.SelectedIndex = 0;
        }

        public bool VerifyPassword(string password, string storedHash, string storedSalt)
        {
            byte[] salt = Convert.FromBase64String(storedSalt);
            byte[] storedHashBytes = Convert.FromBase64String(storedHash);

            using (var argon2 = new Argon2id(Encoding.UTF8.GetBytes(password)))
            {
                argon2.Salt = salt;
                argon2.MemorySize = 65536; // Same memory cost
                argon2.Iterations = 8; // Same number of iterations
                argon2.DegreeOfParallelism = 2; // Same degree of parallelism

                byte[] computedHash = argon2.GetBytes(32); // Hash length

                return Convert.ToBase64String(computedHash) == storedHash; // Compare hashes
            }
        }

        public (string Hash, string Salt) HashPassword(string password)
        {
            // Generate a random salt
            byte[] salt = new byte[16];
            using (var rng = new System.Security.Cryptography.RNGCryptoServiceProvider())
            {
                rng.GetBytes(salt);
            }

            // Hash the password using Argon2id
            using (var argon2 = new Argon2id(Encoding.UTF8.GetBytes(password)))
            {
                argon2.Salt = salt;
                argon2.MemorySize = 65536; // Example memory cost in KB
                argon2.Iterations = 8; // Number of iterations
                argon2.DegreeOfParallelism = 2; // Degree of parallelism

                byte[] hash = argon2.GetBytes(32); // Output hash size
                return (Convert.ToBase64String(hash), Convert.ToBase64String(salt)); // Store both
            }
        }

        private Color ColorCode(double point)
        {
            if (point == 5.0) { return Color.FromArgb(255, 215, 0); }
            else if (point >= 4.0) { return Color.FromArgb(0, 0, 255); }
            else if (point >= 3.0) { return Color.FromArgb(0, 128, 0); }
            else if (point >= 2.0) { return Color.FromArgb(255, 165, 0); }
            return Color.FromArgb(255, 0, 0);
        }

        GraphicsPath GetRoundPath(RectangleF Rect, int radius)
        {
            float m = 3F;
            float r2 = radius / 2F;
            GraphicsPath GraphPath = new GraphicsPath();

            GraphPath.AddArc(Rect.X + m, Rect.Y + m, radius, radius, 180, 90);
            GraphPath.AddLine(Rect.X + r2 + m, Rect.Y + m, Rect.Width - r2 - m, Rect.Y + m);
            GraphPath.AddArc(Rect.X + Rect.Width - radius - m, Rect.Y + m, radius, radius, 270, 90);
            GraphPath.AddLine(Rect.Width - m, Rect.Y + r2, Rect.Width - m, Rect.Height - r2 - m);
            GraphPath.AddArc(Rect.X + Rect.Width - radius - m,
                           Rect.Y + Rect.Height - radius - m, radius, radius, 0, 90);
            GraphPath.AddLine(Rect.Width - r2 - m, Rect.Height - m, Rect.X + r2 - m, Rect.Height - m);
            GraphPath.AddArc(Rect.X + m, Rect.Y + Rect.Height - radius - m, radius, radius, 90, 90);
            GraphPath.AddLine(Rect.X + m, Rect.Height - r2 - m, Rect.X + m, Rect.Y + r2 + m);

            GraphPath.CloseFigure();
            return GraphPath;
        }

        private void RoundedButton_Convert(object sender, PaintEventArgs e)
        {
            Button target = sender as Button;
            target.Padding = new Padding(4, 0, 1, 0);
            int borderRadius = 25;
            float borderThickness = 2F;
            RectangleF Rect = new RectangleF(0, 0, target.Width, target.Height);
            GraphicsPath GraphPath = GetRoundPath(Rect, borderRadius);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            target.Region = new Region(GraphPath);
            using (Pen pen = new Pen(Color.Gray, borderThickness))
            {
                pen.Alignment = PenAlignment.Inset;
                e.Graphics.DrawPath(pen, GraphPath);
            }
        }

        private void AdjustElements()
        {
            if (loginMode == 1)  // Student
            {
                createAdminButton.Enabled = false;
                removeAdminButton.Enabled = false;
                editAdminButton.Enabled = false;
                logoutButton.Enabled = false;
                loginAdminButton.Enabled = true;
                buttonProfessorPanel.Visible = false;
                topProfPanel.Visible = false;
                profCoursesLabel.Visible = false;
                profSectionsLabel.Visible = false;
                profSubjectsLabel.Visible = false;
                extraProfessorPanel.Size = new Size(946, 680);
                professorTable.Size = new Size(902, 430);
                viewProfStatsButton.Enabled = false;
                manageFeedbacksButton.Enabled = false;
                manageCoursesButton.Enabled = false;
                manageFormButton.Enabled = false;
                manageSubjectsButton.Enabled = false;
            }
            else if (loginMode == 2)  // Admin
            {
                buttonProfessorPanel.Visible = true;
                topProfPanel.Visible = true;
                profCoursesLabel.Visible = true;
                profSectionsLabel.Visible = true;
                profSubjectsLabel.Visible = true;
                extraProfessorPanel.Size = new Size(946, 630);
                createAdminButton.Enabled = true;
                removeAdminButton.Enabled = true;
                editAdminButton.Enabled = true;
                professorTable.Size = new Size(902, 370);
                logoutButton.Enabled = true;
                loginAdminButton.Enabled = false;
                viewProfStatsButton.Enabled = true;
                manageFeedbacksButton.Enabled = true;
                manageCoursesButton.Enabled = true;
                manageSubjectsButton.Enabled = true;
                if (allow_write)
                {
                    topProfPanel.Visible = true;
                    buttonProfessorPanel.Visible = true;
                    profCoursesLabel.Visible = true;
                    profCoursesPanel.Visible = true;
                    profSectionsLabel.Visible = true;
                    profSectionsPanel.Visible = true;
                    profSubjectsLabel.Visible = true;
                    profSubjectsPanel.Visible = true;
                    topManageCoursesPanel.Visible = true;
                    courseSectionsLabel.Visible = true;
                    courseSectionsPanel.Visible = true;
                    courseButtonPanel.Visible = true;
                    topSubjectPanel.Visible = true;
                    manageFormButton.Enabled = true;
                }
                else
                {
                    topProfPanel.Visible = false;
                    buttonProfessorPanel.Visible = false;
                    profCoursesLabel.Visible = false;
                    profCoursesPanel.Visible = false;
                    profSectionsLabel.Visible = false;
                    profSectionsPanel.Visible = false;
                    profSubjectsLabel.Visible = false;
                    profSubjectsPanel.Visible = false;
                    topManageCoursesPanel.Visible = false;
                    courseSectionsLabel.Visible = false;
                    courseSectionsPanel.Visible = false;
                    courseButtonPanel.Visible = false;
                    topSubjectPanel.Visible = false;
                    manageFormButton.Enabled = false;
                }
            }
        }

        private void ShowAdminPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (showAdminPassword.Checked) { adminPassword.PasswordChar = false; }
            else { adminPassword.PasswordChar = true; }
        }

        private void ShowAdminUpdateForm_CheckedChanged(object sender, EventArgs e)
        {
            if (showAdminUpdateForm.Checked)
            {
                mainAdminInput.Location = new Point(165, 80);
                extraAdminInput.Visible = true;
            }
            else
            {
                mainAdminInput.Location = new Point(165, 155);
                extraAdminInput.Visible = false;
            }
        }

        private void ShowNewAdminPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (showNewAdminPassword.Checked) { newAdminPassword.PasswordChar = false; }
            else { newAdminPassword.PasswordChar = true; }
        }

        private void RemoveAdminButton_Click(object sender, EventArgs e)
        {
            string title1 = "Remove account confirmation";
            string message1 = "Are you sure you want to remove your account?";
            MessageBoxButtons button = MessageBoxButtons.YesNo; 
            DialogResult result1 = MessageBox.Show(message1, title1, button);
            if (result1 == DialogResult.Yes)
            {
                using (var connect = new MySqlConnection(cs))
                {
                    connect.Open(); // Open the database connection
                    using (MySqlCommand command = new MySqlCommand("DELETE FROM admins WHERE admin_username = @username", connect))
                    {
                        command.Parameters.AddWithValue("@username", username);
                        command.ExecuteNonQuery();
                        title1 = "Remove account successful";
                        message1 = "This administrator account has been removed, you've been logged out.";
                        button = MessageBoxButtons.OK;
                        result1 = MessageBox.Show(message1, title1, button, MessageBoxIcon.Information);
                        loginMode = 1;
                        AdjustElements();
                        FirstCreateCheck();
                    }
                }
            }
        }

        private void CreateAdminButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(newAdminUsername.Texts) || string.IsNullOrWhiteSpace(newAdminPassword.Texts))
            {
                MessageBox.Show("Please ensure that all inputs are not blank", "Account creation unsuccessful", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            using (var connect = new MySqlConnection(cs))
            {
                connect.Open(); // Open the database connection
                using (MySqlCommand command = new MySqlCommand($"SELECT COUNT(*) from admins WHERE admin_username = @new_username", connect))
                {
                    command.Parameters.AddWithValue("@new_username", newAdminUsername.Texts);
                    int result = Convert.ToInt32(command.ExecuteScalar());
                    if (result != 0)
                    {
                        string title2 = "Account creation unsuccessful";
                        string message2 = "This username is unavailable, please select a new one.";
                        MessageBoxButtons button2 = MessageBoxButtons.OK;
                        MessageBox.Show(message2, title2, button2, MessageBoxIcon.Error);
                        return;
                    }
                    command.CommandText = "INSERT INTO admins VALUES (@new_user, @new_hash, @new_salt, @has_write)";
                    command.Parameters.Clear();
                    var p_result = HashPassword(newAdminPassword.Texts);
                    command.Parameters.AddWithValue("@new_user", newAdminUsername.Texts);
                    command.Parameters.AddWithValue("@new_hash", p_result.Hash);
                    command.Parameters.AddWithValue("@new_salt", p_result.Salt);
                    command.Parameters.AddWithValue("@has_write", false);
                    command.ExecuteNonQuery();
                    string title1 = "Add account successful";
                    string message1 = "This administrator account can now be used to log into the system.";
                    newAdminUsername.Texts = "";
                    newAdminPassword.Texts = "";
                    MessageBoxButtons button = MessageBoxButtons.OK;
                    DialogResult result1 = MessageBox.Show(message1, title1, button, MessageBoxIcon.Information);
                    if (firstCreate == true)
                    {
                        createAdminButton.Enabled = false;
                        loginAdminButton.Enabled = true;
                        showAdminUpdateForm.Checked = false;
                    }
                }
            }
        }

        private void LoginAdminButton_Click(object sender, EventArgs e)
        {
            using (var connect = new MySqlConnection(cs))
            {
                string cur_hash = "";
                string cur_salt = "";
                connect.Open();
                using (MySqlCommand command = new MySqlCommand($"SELECT hash, salt from admins WHERE admin_username = @username", connect))
                {
                    command.Parameters.AddWithValue("@username", adminUsername.Texts);
                    bool matched = false;
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            cur_hash = reader[0]?.ToString();
                            cur_salt = reader[1]?.ToString();
                            if (!string.IsNullOrEmpty(cur_hash) && !string.IsNullOrEmpty(cur_salt))
                            {
                                if (VerifyPassword(adminPassword.Texts, cur_hash, cur_salt))
                                {
                                    matched = true;
                                    break;
                                }
                            }
                        }
                    }
                    if (matched)
                    {
                        command.CommandText = $"SELECT has_write FROM admins WHERE admin_username = @username AND hash = @c_hash AND salt = @c_salt";
                        command.Parameters.AddWithValue("@c_hash", cur_hash);
                        command.Parameters.AddWithValue("@c_salt", cur_salt);
                        var resultObj = command.ExecuteScalar();
                        allow_write = resultObj != null && Convert.ToBoolean(resultObj);
                        loginMode = 2;
                        string title1 = "Login Successful";
                        string message1 = "You have successfully logged in as an administrator.";
                        MessageBoxButtons button = MessageBoxButtons.OK;
                        MessageBox.Show(message1, title1, button, MessageBoxIcon.Information);
                        AdjustElements();
                        username = adminUsername.Texts;
                        adminUsername.Texts = "";
                        adminPassword.Texts = "";
                    }
                    if (matched == false)
                    {
                        string title1 = "Login Unsuccessful";
                        string message1 = "Login failed, make sure that the credentials are valid.";
                        MessageBoxButtons button = MessageBoxButtons.OK;
                        MessageBox.Show(message1, title1, button, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void EditAdminButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(adminPassword.Texts))
            {
                string title1 = "Blank input";
                string message1 = "Please ensure that the password or username is not blank.";
                MessageBoxButtons button = MessageBoxButtons.YesNo;
                DialogResult result1 = MessageBox.Show(message1, title1, button);
                return;
            }
            if (string.IsNullOrWhiteSpace(newAdminUsername.Texts) && string.IsNullOrWhiteSpace(newAdminPassword.Texts))
            {
                string title3 = "Incorrect input";
                string message3 = "Please ensure that at least 1 input box is not blank";
                MessageBoxButtons button3 = MessageBoxButtons.OK;
                DialogResult result3 = MessageBox.Show(message3, title3, button3);
                return;
            }
            using (var connect = new MySqlConnection(cs))
            {
                connect.Open();
                using (MySqlCommand command = new MySqlCommand($"SELECT COUNT(*) from admins WHERE admin_username = @new_username", connect))
                {
                    command.Parameters.AddWithValue("@new_username", newAdminUsername.Texts);
                    int result = Convert.ToInt32(command.ExecuteScalar());
                    if (result != 0)
                    {
                        string title1 = "Update unsuccessful";
                        string message1 = "This username is unavailable, please select a new one.";
                        MessageBoxButtons button = MessageBoxButtons.OK;
                        MessageBox.Show(message1, title1, button, MessageBoxIcon.Error);
                        return;
                    }
                    command.CommandText = $"SELECT hash, salt FROM admins WHERE admin_username = @username";
                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@username", username);
                    bool foundMatch = false;
                    string storedHash = "", storedSalt = "";
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string hash = reader[0]?.ToString();
                            string salt = reader[1]?.ToString();
                            if (!string.IsNullOrEmpty(salt) && !string.IsNullOrEmpty(hash))
                            {
                                if (VerifyPassword(adminPassword.Texts, hash, salt))
                                {
                                    foundMatch = true;
                                    storedHash = hash; 
                                    storedSalt = salt;
                                    break;
                                }
                            }
                        }
                    }
                    if (foundMatch == false)
                    {
                        string title1 = "Update unsuccessful";
                        string message1 = "Please ensure that the provided credentials are valid.";
                        MessageBoxButtons button = MessageBoxButtons.OK;
                        MessageBox.Show(message1, title1, button);
                        return;
                    }
                    else
                    {
                        StringBuilder cur_command = new StringBuilder($"UPDATE admins SET ");
                        command.CommandText = "";
                        command.Parameters.Clear();
                        bool hasUser = false;
                        var new_pass = HashPassword("i");
                        if (!string.IsNullOrWhiteSpace(newAdminUsername.Texts))
                        {
                            hasUser = true;
                            cur_command.Append("admin_username = @new_username");
                            command.Parameters.AddWithValue("@new_username", newAdminUsername.Texts);
                        }
                        if (!string.IsNullOrWhiteSpace(newAdminPassword.Texts))
                        {
                            if (hasUser) { cur_command.Append(", "); }
                            new_pass = HashPassword(newAdminPassword.Texts);
                            cur_command.Append("hash = @new_hash");
                            cur_command.Append(", salt = @new_salt");
                            command.Parameters.AddWithValue("@new_hash", new_pass.Item1);
                            command.Parameters.AddWithValue("@new_salt", new_pass.Item2);
                        }
                        cur_command.Append(" WHERE admin_username = @username AND hash = @cur_hash AND salt = @cur_salt");
                        command.CommandText = cur_command.ToString();
                        command.Parameters.AddWithValue("@username", username);
                        command.Parameters.AddWithValue("@cur_hash", storedHash);
                        command.Parameters.AddWithValue("@cur_salt", storedSalt);
                        command.ExecuteNonQuery();
                        string title1 = "Update successful";
                        string message1 = "Your changes have been applied successfully.";
                        username = newAdminUsername.Texts;
                        newAdminUsername.Texts = "";
                        newAdminPassword.Texts = "";
                        adminPassword.Texts = "";
                        adminUsername.Texts = "";
                        MessageBoxButtons button = MessageBoxButtons.OK;
                        MessageBox.Show(message1, title1, button, MessageBoxIcon.Information);
                    }
                }
            }
        }

        private void LogoutAdminButton_Click(object sender, EventArgs e)
        {
            string title1 = "Logout confirmation";
            string message1 = "Are you sure you want to logout?";
            MessageBoxButtons button = MessageBoxButtons.YesNo; 
            DialogResult result1 = MessageBox.Show(message1, title1, button);
            if (result1 == DialogResult.Yes)
            {
                loginMode = 1;
                username = "";
                title1 = "Logout account successful";
                message1 = "You have been logged out.";
                button = MessageBoxButtons.OK; 
                result1 = MessageBox.Show(message1, title1, button);
                AdjustElements();
                FirstCreateCheck();
            }
        }

        private void ProfessorButton_Click(object sender, EventArgs e)
        {
            professorStatisticsPanel.Visible = false;
            professorsPanel.Visible = true;
            studentDashboardPanel.Visible = false;
            coursesPanel.Visible = false;
            editQuestionPanel.Visible = false;
            studentsFeedbackPanel.Visible = false;
            loginAdminPanel.Visible = false;
            adminDashboardPanel.Visible = false;
            openedFromMenu = false;
            manageSubjectPanel.Visible = false;
        }

        private void DashboardButton_Click(object sender, EventArgs e)
        {
            professorStatisticsPanel.Visible = false;
            if (loginMode == 1) { studentDashboardPanel.Visible = true; }
            else if (loginMode == 2) 
            { 
                adminDashboardPanel.Visible = true;
                UpdateOverallChart();
            }
            professorsPanel.Visible = false;
            coursesPanel.Visible = false;
            editQuestionPanel.Visible = false;
            studentsFeedbackPanel.Visible = false;
            loginAdminPanel.Visible = false;
            openedFromMenu = false;
            manageSubjectPanel.Visible = false;
        }

        private void FirstCreateCheck()
        {
            using (var connect = new MySqlConnection(cs))
            {
                connect.Open(); // Open the database connection
                using (MySqlCommand command = new MySqlCommand("SELECT EXISTS(SELECT 1 FROM admins LIMIT 1)", connect))
                {
                    int result = Convert.ToInt32(command.ExecuteScalar());
                    if (result == 0)
                    {
                        createAdminButton.Enabled = true;
                        loginAdminButton.Enabled = false;
                        showAdminUpdateForm.Checked = true;
                        firstCreate = true;
                    }
                }
            }
        }

        private void LoginMenuButton_Click(object sender, EventArgs e)
        {
            professorStatisticsPanel.Visible = false;
            loginAdminPanel.Visible = true;
            professorsPanel.Visible = false;
            studentDashboardPanel.Visible = false;
            adminDashboardPanel.Visible = false;
            openedFromMenu = false;
            coursesPanel.Visible = false;
            editQuestionPanel.Visible = false;
            studentsFeedbackPanel.Visible = false;
            manageSubjectPanel.Visible = false;
            FirstCreateCheck();
        }

        private void AddQuestionButton_Click(object sender, EventArgs e)
        {
            FontStyle fontStyle = FontStyle.Regular;
            int font_size = Convert.ToInt32(fontSizeMenu.SelectedItem);
            switch (fontStyleMenu.Text)
            {
                case "Bold":
                    fontStyle = FontStyle.Bold;
                    break;
                case "Italic":
                    fontStyle = FontStyle.Italic;
                    break;
                case "Underline":
                    fontStyle = FontStyle.Underline;
                    break;
            }
            Font font = new Font("Segoe UI", font_size, fontStyle);
            AddQuestion(questionBox.Texts, removeQuestionBox.Texts, font);
        }

        private void AddQuestion(string question, string pos, Font font)
        {
            if (question.Length < 10)
            {
                MessageBox.Show("Please provide a valid question", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            var panel = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.TopDown,
                AutoSize = true
            };

            var questionLabel = new Label
            {
                Text = $"{question}",
                Font = font,
                AutoSize = true
            };
            questionLabel.Margin = new Padding(7, 13, 5, 4);

            StarRating rating = new StarRating();
            rating.StarCount = 5;
            rating.StarSpacing = 46;
            rating.StarColor = Color.Transparent;
            rating.SelectedStarColor = Color.Gold;
            rating.HoverStarColor = Color.Goldenrod;
            rating.RemoveStarColor = Color.IndianRed;
            rating.Size = new Size(320, 29);
            rating.Margin = new Padding(245, 11, 0, 1);
            rating.OutlineThickness = 2.5F;

            var ratingLabel = new Label
            {
                Text = "Bad            Poor         Neutral        Good           Best",
                Font = new Font("Segoe UI", 9.75F, FontStyle.Regular),
                AutoSize = true,
                Margin = new Padding(246, 11, 0, 1)
            };

            panel.Controls.Add(questionLabel);
            panel.Controls.Add(rating);
            panel.Controls.Add(ratingLabel);
            panel.DoubleClick += Panel_DoubleClick;

            string target = pos;
            int index = 0;
            bool tryConvert = int.TryParse(target, out index);

            if (string.IsNullOrWhiteSpace(target))
            {
                // Add the panel containing the label and trackbar to the form
                questionFormPanel.Controls.Remove(secondCommentPanel);
                questionFormPanel.Controls.Remove(firstCommentPanel);
                questionFormPanel.Controls.Remove(questionFormButtonsPanel);
                questionFormPanel.Controls.Add(panel);
                questionFormPanel.Controls.Add(firstCommentPanel);
                questionFormPanel.Controls.Add(secondCommentPanel);
                questionFormPanel.Controls.Add(questionFormButtonsPanel);
                questionBox.Texts = "";
                return;
            }

            if (tryConvert && index < questionFormPanel.Controls.Count)
            {
                questionFormPanel.Controls.Add(panel);
                questionFormPanel.Controls.SetChildIndex(panel, index);
                questionBox.Texts = "";
            }
            else
            {
                MessageBox.Show("Invalid question number, please indicate a valid number", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RemoveQuestionButton_Click(object sender, EventArgs e)
        {
            string target = removeQuestionBox.Texts;
            if (target.Length == 0 && questionFormPanel.Controls.Count != 1) { RemoveQuestion(questionFormPanel.Controls.Count - 1); return; }
            int index = 0;
            bool tryConvert = int.TryParse(target, out index);
            if (tryConvert == true && index > 0 && index < questionFormPanel.Controls.Count) { --index; RemoveQuestion(index); }
            else
            {
                MessageBox.Show("Invalid column number, please indicate a valid number", "Invalid number", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RemoveQuestion(int target)
        {
            // Get the FlowLayoutPanel
            var item = questionFormPanel.Controls[target];

            // Remove the panel from the FlowLayoutPanel
            if (item != secondCommentPanel && item != firstCommentPanel)
            {
                questionFormPanel.Controls.Remove(item);
                if (item is FlowLayoutPanel panel)
                {
                    item.DoubleClick -= Panel_DoubleClick;
                }
                else if (item is Label label)
                {
                    item.DoubleClick -= Label_DoubleClick;
                }
                item.Dispose();
                removeQuestionBox.Texts = "";
                editTextBox.Texts = "";
            }
        }

        private void AddLabelButton_Click(object sender, EventArgs e)
        {
            FontStyle fontStyle = FontStyle.Regular;
            int font_size = Convert.ToInt32(fontSizeMenu.SelectedItem);
            switch (fontStyleMenu.Text)
            {
                case "Bold":
                    fontStyle = FontStyle.Bold;
                    break;
                case "Italic":
                    fontStyle = FontStyle.Italic;
                    break;
                case "Underline":
                    fontStyle = FontStyle.Underline;
                    break;
            }
            Font font = new Font("Segoe UI", font_size, fontStyle);
            AddLabel(labelBox.Texts, removeQuestionBox.Texts, font);
        }

        private void AddLabel(string text, string pos, Font font)
        {
            if (text.Length < 10)
            {
                MessageBox.Show("Please provide a valid label", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            var guideLabel = new Label
            {
                Text = $"{text}",
                Font = font,
                AutoSize = true
            };
            if (questionFormPanel.Controls.Count == 0)
            {
                guideLabel.Margin = new Padding(11, 7, 5, 2);
            }
            else
            {
                guideLabel.Margin = new Padding(11, 15, 5, 2);
            }

            string target = pos;
            int index = 0;
            bool tryConvert = int.TryParse(target, out index);
            if (index >= 1) { --index; }
            guideLabel.DoubleClick += Label_DoubleClick;
            if (string.IsNullOrWhiteSpace(target))
            {
                // Add the panel containing the label and trackbar to the form
                questionFormPanel.Controls.Remove(secondCommentPanel);
                questionFormPanel.Controls.Remove(firstCommentPanel);
                questionFormPanel.Controls.Remove(questionFormButtonsPanel);
                questionFormPanel.Controls.Add(guideLabel);
                questionFormPanel.Controls.Add(firstCommentPanel);
                questionFormPanel.Controls.Add(secondCommentPanel);
                questionFormPanel.Controls.Add(questionFormButtonsPanel);
                labelBox.Texts = "";
                return;
            }

            if (tryConvert && index >= 0 && index < questionFormPanel.Controls.Count)
            {
                guideLabel.Margin = new Padding(11, 15, 5, 2);
                questionFormPanel.Controls.Add(guideLabel);
                questionFormPanel.Controls.SetChildIndex(guideLabel, index);
                labelBox.Texts = "";
            }
            else
            {
                MessageBox.Show("Invalid label number, please indicate a valid number", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string ItemFormat(bool isBox, string begin, Label label)
        {
            Font font = label.Font;
            StringBuilder sb = new StringBuilder();
            sb.Append(begin);
            if (isBox) { sb.Append(";"); }
            sb.Append(font.Size.ToString());
            string font_style = "";
            switch (font.Style)
            {
                case FontStyle.Regular:
                    font_style = "Regular";
                    break;
                case FontStyle.Bold:
                    font_style = "Bold";
                    break;
                case FontStyle.Italic:
                    font_style = "Italic";
                    break;
                case FontStyle.Underline:
                    font_style = "Underline";
                    break;
            }
            sb.Append(";");
            sb.Append(font_style);
            sb.Append(";");
            sb.Append(label.Text);
            return sb.ToString();
        }

        private void SaveQuestionsToFile(string filePath)
        {
            var questions = new List<string>();
            foreach (Control control in questionFormPanel.Controls)
            {
                if (control is FlowLayoutPanel questionPanel)
                {
                    // Extract the question label
                    var label = questionPanel.Controls[0] as Label;
                    if (label != null)
                    {
                        questions.Add(ItemFormat(false, "Question: ", label));
                    }
                }
                else if (control is Label guide)
                {
                    if (control != null)
                    {
                        questions.Add(ItemFormat(false, "Label: ", guide));
                    }
                }
                else if (control is TableLayoutPanel panel)
                {
                    StringBuilder sb = new StringBuilder();
                    if (control == firstCommentPanel)
                    {
                        sb.Append(hideFirstBox.Checked ? "Box 1: 0" : "Box 1: 1");
                    }
                    else if (control == secondCommentPanel)
                    {
                        sb.Append(hideSecondBox.Checked ? "Box 2: 0" : "Box 2: 1");
                    }
                    Label target = panel.GetControlFromPosition(0, 0) as Label;
                    questions.Add(ItemFormat(true, sb.ToString(), target));
                }
            }

            // Serialize to JSON and save to file
            var json = JsonSerializer.Serialize(questions);
            File.WriteAllText(filePath, json);
        }

        private (Font, int) FontFormat(int start, string target)
        {
            StringBuilder sb = new StringBuilder();
            FontStyle fontStyle = FontStyle.Regular;
            int font_size = 0;
            int i = start;
            for (; i < target.Length; ++i)
            {
                if (target[i] == ';') { ++i; break; }
                sb.Append(target[i]);
            }
            bool test_parse = int.TryParse(sb.ToString(), out font_size);
            if (test_parse == false) { font_size = 12; }
            sb.Clear();
            for (; i < target.Length; ++i)
            {
                if (target[i] == ';') { ++i; break; }
                sb.Append(target[i]);
            }
            switch (sb.ToString())
            {
                case "Bold":
                    fontStyle = FontStyle.Bold;
                    break;
                case "Italic":
                    fontStyle = FontStyle.Italic;
                    break;
                case "Underline":
                    fontStyle = FontStyle.Underline;
                    break;
            }
            sb.Clear();
            Font font = new Font("Segoe UI", font_size, fontStyle);
            return (font, i);
        }

        private void LoadQuestionsFromFile(string filePath)
        {
            if (!File.Exists(filePath)) { return; }

            string json;
            try { json = File.ReadAllText(filePath); }
            catch (IOException)
            {
                MessageBox.Show($"The file seems to be corrupted, please consider replacing it with a backup or a new copy.", "File error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            List<string> questions;
            try { questions = JsonSerializer.Deserialize<List<string>>(json); }
            catch (JsonException)
            {
                MessageBox.Show($"The JSON file is not correctly formatted, please check the file and correct any formatting mistakes.", "JSON parsing error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (questions == null) { return; }
            StringBuilder unknown = new StringBuilder();
            foreach (var questionText in questions)
            {
                string target = questionText.Trim();
                if (target.Contains("Question: ") && target.Length > 17)
                {
                    StringBuilder sb = new StringBuilder();
                    int start = 10;
                    var result = FontFormat(start, target);
                    for (int i = result.Item2; i < target.Length; ++i)
                    {
                        sb.Append(target[i]);
                    }
                    AddQuestion(sb.ToString(), "", result.Item1);
                }
                else if (target.Contains("Label: ") && target.Length > 14)
                {
                    StringBuilder sb = new StringBuilder();
                    int start = 7;
                    var result = FontFormat(start, target);
                    for (int i = result.Item2; i < target.Length; ++i)
                    {
                        sb.Append(target[i]);
                    }
                    AddLabel(sb.ToString(), "", result.Item1);
                }
                else if (target.Contains("Box 1: ") && target.Length > 7)
                {
                    if (target[7] == '0') { hideFirstBox.Checked = true; }
                    StringBuilder sb = new StringBuilder();
                    var result = FontFormat(9, target);
                    for (int i = result.Item2; i < target.Length; ++i)
                    {
                        sb.Append(target[i]);
                    }
                    var control = firstCommentPanel.GetControlFromPosition(0, 0);
                    if (control is Label label1)
                    {
                        control.Text = sb.ToString();
                        control.Font = result.Item1;
                    }
                }
                else if (target.Contains("Box 2: ") && target.Length > 7)
                {
                    if (target[7] == '0') { hideSecondBox.Checked = true; }
                    StringBuilder sb = new StringBuilder();
                    var result = FontFormat(9, target);
                    for (int i = result.Item2; i < target.Length; ++i)
                    {
                        sb.Append(target[i]);
                    }
                    var control = secondCommentPanel.GetControlFromPosition(0, 0);
                    if (control is Label label1)
                    {
                        control.Text = sb.ToString();
                        control.Font = result.Item1;
                    }
                }
                else { unknown.Append(target + "\n"); }
            }
            if (unknown.Length > 0)
            {
                MessageBox.Show("The following sentences have not been rendered due to invalid identifiers:\n" + unknown.ToString() + "Valid identifiers are 'Question: ' and 'Label: ', without quotes.", "Invalid identifier", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void Label_DoubleClick(object sender, EventArgs e)
        {
            Label target = sender as Label;
            editTextBox.Texts = target.Text;
            int pos = questionFormPanel.Controls.IndexOf(target) + 1;
            removeQuestionBox.Texts = pos.ToString();
        }

        private void Panel_DoubleClick(object sender, EventArgs e)
        {
            FlowLayoutPanel target = sender as FlowLayoutPanel;
            editTextBox.Texts = target.Controls[0].Text;
            int pos = questionFormPanel.Controls.IndexOf(target) + 1;
            removeQuestionBox.Texts = pos.ToString();
        }

        private void EditTextButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(editTextBox.Texts))
            {
                MessageBox.Show("New text cannot be empty.\nTo remove an item, click 'Remove item' instead.", "Blank new text", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int index = -1;
            bool tryConvert = int.TryParse(removeQuestionBox.Texts, out index);
            if (index > 0) { --index; }
            if (tryConvert == false || index < 0 || index > questionFormPanel.Controls.Count)
            {
                MessageBox.Show("The specified position is invalid.", "Invalid column number", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var item = questionFormPanel.Controls[index];
            FontStyle fontStyle = FontStyle.Regular;
            switch (fontStyleMenu.Text)
            {
                case "Bold":
                    fontStyle = FontStyle.Bold;
                    break;
                case "Italic":
                    fontStyle = FontStyle.Italic;
                    break;
                case "Underline":
                    fontStyle = FontStyle.Underline;
                    break;
            }
            Font font = new Font("Segoe UI", Convert.ToInt32(fontSizeMenu.SelectedItem), fontStyle);
            if (item is Label label)
            {
                item.Text = editTextBox.Texts;
                item.Font = font;
            }
            else if (item is FlowLayoutPanel panel)
            {
                item.Controls[0].Text = editTextBox.Texts;
                item.Controls[0].Font = font;
            }
            else if (item is TableLayoutPanel table)
            {
                var control = table.GetControlFromPosition(0, 0);
                if (control is Label label1)
                {
                    control.Text = editTextBox.Texts;
                    control.Font = font;
                }
            }
            editTextBox.Texts = "";
        }

        private void ManageCoursesButton_Click(object sender, EventArgs e)
        {
            professorStatisticsPanel.Visible = false;
            coursesPanel.Visible = true;
            studentDashboardPanel.Visible = false;
            professorsPanel.Visible = false;
            editQuestionPanel.Visible = false;
            studentsFeedbackPanel.Visible = false;
            loginAdminPanel.Visible = false;
            adminDashboardPanel.Visible = false;
            openedFromMenu = false;
            manageSubjectPanel.Visible = false;
        }

        private void ViewCurrentData_CheckedChanged(object sender, EventArgs e)
        {
            viewArchivedData.CheckedChanged -= ViewArchivedData_CheckedChanged;
            viewCurrentFeedback = true;         
            viewArchivedData.Checked = !viewCurrentData.Checked;
            viewArchivedData.CheckedChanged += ViewArchivedData_CheckedChanged;
        }

        private void ViewArchivedData_CheckedChanged(object sender, EventArgs e)
        {
            viewCurrentData.CheckedChanged -= ViewCurrentData_CheckedChanged;
            viewCurrentFeedback = false;
            viewCurrentData.Checked = !viewArchivedData.Checked;
            viewCurrentData.CheckedChanged += ViewCurrentData_CheckedChanged;
        }

        private void ManageFormButton_Click(object sender, EventArgs e)
        {
            professorStatisticsPanel.Visible = false;
            editQuestionPanel.Visible = true;
            studentDashboardPanel.Visible = false;
            professorsPanel.Visible = false;
            coursesPanel.Visible = false;
            studentsFeedbackPanel.Visible = false;
            loginAdminPanel.Visible = false;
            adminDashboardPanel.Visible = false;
            openedFromMenu = false;
            manageSubjectPanel.Visible = false;
            if (questionFormPanel.Visible == false) { questionFormPanel.Visible = true; }
        }

        private void StudentFeedbackButton_Click(object sender, EventArgs e)
        {
            viewStudentFeedback = true;
            studentsFeedbackSearch.Visible = true;
            professorsFeedbackSearch.Visible = false;
            StringBuilder query = new StringBuilder($"SELECT stud_course as 'Student Course', stud_section as 'Student Section', stud_year as 'Student Year Level', stud_school_yr as 'Student School Year', stud_semester as 'Student Semester', prof_name as 'Professor Name', prof_subject as 'Professor Subject', feedback_score as 'Rating', feedback_question1, feedback_question2, responses as 'Responses' ");
            if (viewCurrentFeedback == true) { query.Append("FROM students_feedback"); }
            else { query.Append("FROM archived_students_feedback"); }
            MySqlCommand command = new MySqlCommand();
            command.CommandText = query.ToString();
            LoadFeedback(command);
        }

        private void ProfessorFeedbackButton_Click(object sender, EventArgs e)
        {
            viewStudentFeedback = false;
            studentsFeedbackSearch.Visible = false;
            professorsFeedbackSearch.Visible = true;
            StringBuilder query = new StringBuilder("SELECT prof_name as 'Professor Name', prof_subject as 'Professor Subject', prof_semester as 'Feedback Semester', prof_school_yr as 'Feedback School Year', prof_score as 'Rating', prof_feedbackamount as 'Feedback Amount', prof_q1_amount as 'Question 1 Response Amount', prof_q2_amount as 'Question 2 Response Amount' ");
            if (viewCurrentFeedback == true) { query.Append("FROM professors_feedback"); }
            else { query.Append("FROM archived_professors_feedback"); }
            MySqlCommand command = new MySqlCommand();
            command.CommandText = query.ToString();
            LoadFeedback(command);
        }

        private void ManageFeedbacksButton_Click(object sender, EventArgs e)
        {
            professorStatisticsPanel.Visible = false;
            studentDashboardPanel.Visible = false;
            professorsPanel.Visible = false;
            coursesPanel.Visible = false;
            editQuestionPanel.Visible = false;
            studentsFeedbackPanel.Visible = true;
            loginAdminPanel.Visible = false;
            adminDashboardPanel.Visible = false;
            openedFromMenu = false;
            manageSubjectPanel.Visible = false;
            MySqlCommand query = new MySqlCommand("");
            LoadFeedback(query);
        }

        private void SaveChangesButton_Click(object sender, EventArgs e)
        {
            SaveQuestionsToFile("form_layout.json");
            MessageBox.Show("The form changes have been saved successfully", "Form saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ExitProgramButton_Click(object sender, EventArgs e)
        {
            string title = "Exit program confirmation";
            string message = "Are you sure you want to close the program?";
            MessageBoxButtons button = MessageBoxButtons.YesNo;
            DialogResult answer = MessageBox.Show(message, title, button, MessageBoxIcon.Question);
            if (answer == DialogResult.Yes)
            {
                this.Dispose();
                this.Close();
            }
        }

        private void UpdateCourseButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(courseName.Texts) && string.IsNullOrWhiteSpace(courseAbbre.Texts))
            {
                MessageBox.Show("Please ensure that the course name or abbreviation is not blank.", "Update course unsuccessful", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string target = "", a_target = "";
            if (string.IsNullOrWhiteSpace(courseName.Texts)) { target = "N/A"; }
            else { target = courseName.Texts; }
            if (string.IsNullOrWhiteSpace(courseAbbre.Texts)) { a_target = "N/A"; }
            else { a_target = courseAbbre.Texts; }

            using (var connect = new MySqlConnection(cs))
            {
                connect.Open();
                using (MySqlCommand command = new MySqlCommand($"SELECT EXISTS(SELECT 1 from courses WHERE course_name = @c_name or course_abbre = @c_abbre LIMIT 1)", connect))
                {
                    command.Parameters.AddWithValue("@c_name", target);
                    command.Parameters.AddWithValue("@c_abbre", a_target);
                    int result = Convert.ToInt32(command.ExecuteScalar());
                    if (result == 0)
                    {
                        string title1 = "Update course unsuccessful";
                        string message1 = "The specified course does not exist in the database.";
                        MessageBoxButtons button1 = MessageBoxButtons.OK;
                        MessageBox.Show(message1, title1, button1, MessageBoxIcon.Error);
                        return;
                    }
                    StringBuilder sb = new StringBuilder($"UPDATE courses SET ");
                    command.CommandText = "";
                    command.Parameters.Clear();
                    int appends = 0;
                    if (!string.IsNullOrWhiteSpace(newCourseName.Texts))
                    {
                        using (MySqlCommand check = new MySqlCommand($"SELECT EXISTS(SELECT 1 from courses WHERE course_name = @c_name LIMIT 1)", connect))
                        {
                            check.Parameters.AddWithValue("@c_name", newCourseName.Texts);
                            result = Convert.ToInt32(check.ExecuteScalar());
                            if (result != 0)
                            {
                                string title1 = "Update course unsuccessful";
                                string message1 = "This course name already exists in the database.";
                                MessageBoxButtons button1 = MessageBoxButtons.OK;
                                MessageBox.Show(message1, title1, button1, MessageBoxIcon.Error);
                                return;
                            }
                        }
                        if (appends >= 1) { sb.Append(", "); }
                        if (newCourseName.Texts.ToLower() == "clear") { sb.Append("course_name = 'N/A'"); }
                        else
                        {
                            if (ValidCourseName(newCourseName.Texts, false) == false)
                            {
                                DisplayWrongMessage("course name");
                                return;
                            }
                            sb.Append("course_name = @c_name");
                            command.Parameters.AddWithValue("@c_name", newCourseName.Texts.Trim());                      
                        }
                        ++appends;
                    }
                    if (!string.IsNullOrWhiteSpace(newCourseAbbre.Texts))
                    {
                        using (MySqlCommand check = new MySqlCommand($"SELECT COUNT(*) from courses WHERE course_abbre = @c_abbre", connect))
                        {
                            check.Parameters.AddWithValue("@c_abbre", newCourseAbbre.Texts);
                            result = Convert.ToInt32(check.ExecuteScalar());
                            if (result != 0)
                            {
                                string title1 = "Update course unsuccessful";
                                string message1 = "This course abbreviation already exists in the database.";
                                MessageBoxButtons button1 = MessageBoxButtons.OK;
                                MessageBox.Show(message1, title1, button1, MessageBoxIcon.Error);
                                return;
                            }
                        }
                        if (appends >= 1) { sb.Append(", "); }
                        if (newCourseAbbre.Texts.ToLower() == "clear") { sb.Append("course_abbre = 'N/A'"); }
                        else
                        {
                            if (ValidCourseName(newCourseAbbre.Texts, true) == false)
                            {
                                DisplayWrongMessage("course abbreviation");
                                return;
                            }
                            sb.Append("course_abbre = @c_abbre");
                            command.Parameters.AddWithValue("@c_abbre", newCourseAbbre.Texts.Trim());                       
                        }
                        ++appends;
                    }
                    if (!string.IsNullOrWhiteSpace(firstYear1stSemSections.Texts))
                    {
                        if (appends >= 1) { sb.Append(", "); }
                        if (firstYear1stSemSections.Texts.ToLower() == "clear") { sb.Append("course_1styr_1stsem_section = 'N/A'"); }
                        else
                        {
                            if (ValidCourseSection(firstYear1stSemSections.Texts) == false)
                            {
                                DisplayWrongMessage("first year 1st semester section");
                                return;
                            }
                            sb.Append("course_1styr_1stsem_section = @firstyr1stsemsect");
                            command.Parameters.AddWithValue("@firstyr1stsemsect", firstYear1stSemSections.Texts.Trim());                           
                        }
                        ++appends;
                    }
                    if (!string.IsNullOrWhiteSpace(firstYear2ndSemSections.Texts))
                    {
                        if (appends >= 1) { sb.Append(", "); }
                        if (firstYear2ndSemSections.Texts.ToLower() == "clear") { sb.Append("course_1styr_2ndsem_section = 'N/A'"); }
                        else
                        {
                            if (ValidCourseSection(firstYear2ndSemSections.Texts) == false)
                            {
                                DisplayWrongMessage("first year 2nd semester section");
                                return;
                            }
                            sb.Append("course_1styr_2ndsem_section = @firstyr2ndsemsect");
                            command.Parameters.AddWithValue("@firstyr2ndsemsect", firstYear2ndSemSections.Texts.Trim());
                        }
                        ++appends;
                    }
                    if (!string.IsNullOrWhiteSpace(secondYear1stSemSections.Texts))
                    {
                        if (appends >= 1) { sb.Append(", "); }
                        if (secondYear1stSemSections.Texts.ToLower() == "clear") { sb.Append("course_2ndyr_1stsem_section = 'N/A'"); }
                        else
                        {
                            if (ValidCourseSection(secondYear1stSemSections.Texts) == false)
                            {
                                DisplayWrongMessage("second year 1st semester section");
                                return;
                            }
                            sb.Append("course_2ndyr_1stsem_section = @secondyr1stsemsect");
                            command.Parameters.AddWithValue("@secondyr1stsemsect", secondYear1stSemSections.Texts.Trim());                       
                        }
                        ++appends;
                    }
                    if (!string.IsNullOrWhiteSpace(secondYear2ndSemSections.Texts))
                    {
                        if (appends >= 1) { sb.Append(", "); }
                        if (secondYear2ndSemSections.Texts.ToLower() == "clear") { sb.Append("course_2ndyr_2ndsem_section = 'N/A'"); }
                        else
                        {
                            if (ValidCourseSection(secondYear2ndSemSections.Texts) == false)
                            {
                                DisplayWrongMessage("second year 2nd semester section");
                                return;
                            }
                            sb.Append("course_2ndyr_2ndsem_section = @secondyr2ndsemsect");
                            command.Parameters.AddWithValue("@secondyr2ndsemsect", secondYear2ndSemSections.Texts.Trim());
                        }
                        ++appends;
                    }
                    if (!string.IsNullOrWhiteSpace(thirdYear1stSemSections.Texts))
                    {
                        if (appends >= 1) { sb.Append(", "); }
                        if (thirdYear1stSemSections.Texts.ToLower() == "clear") { sb.Append("course_3rdyr_1stsem_section = 'N/A'"); }
                        else
                        {
                            if (ValidCourseSection(thirdYear1stSemSections.Texts) == false)
                            {
                                DisplayWrongMessage("third year 1st semester section");
                                return;
                            }
                            sb.Append("course_3rdyr_1stsem_section = @thirdyr1stsemsect");
                            command.Parameters.AddWithValue("@thirdyr1stsemsect", thirdYear1stSemSections.Texts.Trim());                 
                        }
                        ++appends;
                    }
                    if (!string.IsNullOrWhiteSpace(thirdYear2ndSemSections.Texts))
                    {
                        if (appends >= 1) { sb.Append(", "); }
                        if (thirdYear2ndSemSections.Texts.ToLower() == "clear") { sb.Append("course_3rdyr_2ndsem_section = 'N/A'"); }
                        else
                        {
                            if (ValidCourseSection(thirdYear2ndSemSections.Texts) == false)
                            {
                                DisplayWrongMessage("third year 2nd semester section");
                                return;
                            }
                            sb.Append("course_3rdyr_2ndsem_section = @thirdyr2ndsemsect");
                            command.Parameters.AddWithValue("@thirdyr2ndsemsect", thirdYear2ndSemSections.Texts.Trim());
                        }
                        ++appends;
                    }
                    if (!string.IsNullOrWhiteSpace(fourthYear1stSemSections.Texts))
                    {
                        if (appends >= 1) { sb.Append(", "); }
                        if (fourthYear1stSemSections.Texts.ToLower() == "clear") { sb.Append("course_4thyr_1stsem_section = 'N/A'"); }
                        else
                        {
                            if (ValidCourseSection(fourthYear1stSemSections.Texts) == false)
                            {
                                DisplayWrongMessage("fourth year 1st semester section");
                                return;
                            }
                            sb.Append("course_4thyr_1stsem_section = @fourthyr1stsemsect");
                            command.Parameters.AddWithValue("@fourthyr1stsemsect", fourthYear1stSemSections.Texts.Trim());                       
                        }
                        ++appends;
                    }
                    if (!string.IsNullOrWhiteSpace(fourthYear2ndSemSections.Texts))
                    {
                        if (appends >= 1) { sb.Append(", "); }
                        if (fourthYear2ndSemSections.Texts.ToLower() == "clear") { sb.Append("course_4thyr_2ndsem_section = 'N/A'"); }
                        else
                        {
                            if (ValidCourseSection(fourthYear2ndSemSections.Texts) == false)
                            {
                                DisplayWrongMessage("fourth year 2nd semester section");
                                return;
                            }
                            sb.Append("course_4thyr_2ndsem_section = @fourthyr2ndsemsect");
                            command.Parameters.AddWithValue("@fourthyr2ndsemsect", fourthYear2ndSemSections.Texts.Trim());
                        }
                        ++appends;
                    }
                    if (appends > 0)
                    {
                        sb.Append(" WHERE course_name = @c_name or course_abbre = @c_abbre LIMIT 1");
                        command.CommandText = sb.ToString();
                        command.Parameters.AddWithValue("@c_name", courseName.Texts);
                        command.Parameters.AddWithValue("@c_abbre", courseAbbre.Texts);
                        command.ExecuteNonQuery();
                        MessageBox.Show("Course details has been updated with the specified changes.", "Update course successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        MySqlCommand command2 = new MySqlCommand($"");
                        LoadCourses(command2);
                    }
                }
            }
        }

        private void SearchCourseButton_Click(object sender, EventArgs e)
        {
            SearchCourses(courseNameTarget.Texts, courseSubjectTarget.Texts);
        }

        private bool ValidCourseSection(string target)
        {
            if (target == "N/A") { return true; }
            if (target.Length != 0)
            {
                int n = target.Length - 1;
                for (int i = 0; i < n; ++i)
                {
                    char current = target[i], next = target[i + 1];
                    if (current == ' ' && !char.IsLetterOrDigit(next)) { return false; }
                    if (current == ',' && next != ' ') { return false; }
                    if (current != ' ' && current != ',' && !char.IsLetterOrDigit(current)) { return false; }
                }
                if (!char.IsLetterOrDigit(target[n])) { return false; }
                return true;
            }
            return false;
        }

        private bool ValidSubCode(string target)
        {
            if (target == "N/A") { return true; }
            if (target.Length != 0)
            {
                int n = target.Length - 1;
                for (int i = 0; i < n; ++i)
                {
                    char current = target[i], next = target[i + 1];
                    if ((current == '-' || current == '_') && !char.IsLetterOrDigit(next)) { return false; }
                    if (!char.IsLetterOrDigit(current) && current != '-' && current != '_') { return false; }
                }
                if (!char.IsLetterOrDigit(target[n])) { return false; }
                return true;
            }
            return false;
        }

        private bool ValidCourseName(string target, bool isAbbre)
        {
            if (target.Length != 0)
            {
                int n = target.Length - 1;
                for (int i = 0; i < n; ++i)
                {
                    char current = target[i], next = target[i + 1];
                    if (isAbbre == false)
                    {
                        if (current == ' ' && !char.IsLetter(next)) { return false; }
                        if (current != ' ' && !char.IsLetter(current)) { return false; }
                    }
                    else
                    {
                        if (!char.IsLetter(current)) { return false; }
                    }
                }
                if (!char.IsLetter(target[n])) { return false; }
                return true;
            }
            return false;
        }

        private bool ValidSubCourse(string target)
        {
            if (target.Length != 0)
            {
                int n = target.Length - 1;
                for (int i = 0; i < n; ++i)
                {
                    char current = target[i], next = target[i + 1];
                    if (current == ' ' && !char.IsLetter(next)) { return false; }
                    if (current == ',' && next != ' ') { return false; }
                    if (!char.IsLetter(current) && current != ',' && current != ' ') { return false; }
                }
                if (!char.IsLetter(target[n])) { return false; }
                return true;
            }
            return false;
        }

        private void AddCourseButton_Click(object sender, EventArgs e)
        {
            string firstyear1stsemsect = "N/A", secondyear1stsemsect = "N/A", thirdyear1stsemsect = "N/A", fourthyear1stsemsect = "N/A";
            string firstyear2ndsemsect = "N/A", secondyear2ndsemsect = "N/A", thirdyear2ndsemsect = "N/A", fourthyear2ndsemsect = "N/A";

            if (string.IsNullOrWhiteSpace(newCourseName.Texts) || string.IsNullOrWhiteSpace(newCourseAbbre.Texts))
            {
                MessageBox.Show("Please ensure that the course name or abbreviation is not blank.", "Add course unsuccessful", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            using (var connect = new MySqlConnection(cs))
            {
                connect.Open();
                using (MySqlCommand command = new MySqlCommand($"SELECT EXISTS(SELECT 1 from courses WHERE course_name = @c_name or course_abbre = @c_abbre LIMIT 1)", connect))
                {
                    command.Parameters.AddWithValue("@c_name", newCourseName.Texts);
                    command.Parameters.AddWithValue("@c_abbre", newCourseAbbre.Texts);
                    int result = Convert.ToInt32(command.ExecuteScalar());
                    if (result != 0)
                    {
                        string title1 = "Add course unsuccessful";
                        string message1 = "This course already exists in the database.";
                        MessageBoxButtons button = MessageBoxButtons.OK;
                        MessageBox.Show(message1, title1, button, MessageBoxIcon.Error);
                        return;
                    }
                    if (ValidCourseName(newCourseName.Texts, false) == false)
                    {
                        DisplayWrongMessage("course name");
                        return;
                    }
                    if (ValidCourseName(newCourseAbbre.Texts, true) == false)
                    {
                        DisplayWrongMessage("course abbreviation");
                        return;
                    }
                    if (!string.IsNullOrWhiteSpace(firstYear1stSemSections.Texts))
                    {
                        if (ValidCourseSection(firstYear1stSemSections.Texts) == false)
                        {
                            DisplayWrongMessage("first year 1st semester sections");
                            return;
                        }
                        firstyear1stsemsect = firstYear1stSemSections.Texts;
                    }
                    if (!string.IsNullOrWhiteSpace(secondYear1stSemSections.Texts))
                    {
                        if (ValidCourseSection(secondYear1stSemSections.Texts) == false)
                        {
                            DisplayWrongMessage("second year 1st semester sections");
                            return;
                        }
                        secondyear1stsemsect = secondYear1stSemSections.Texts;
                    }
                    if (!string.IsNullOrWhiteSpace(firstYear2ndSemSections.Texts))
                    {
                        if (ValidCourseSection(firstYear2ndSemSections.Texts) == false)
                        {
                            DisplayWrongMessage("first year 2nd semester sections");
                            return;
                        }
                        firstyear2ndsemsect = firstYear2ndSemSections.Texts;
                    }
                    if (!string.IsNullOrWhiteSpace(secondYear2ndSemSections.Texts))
                    {
                        if (ValidCourseSection(secondYear2ndSemSections.Texts) == false)
                        {
                            DisplayWrongMessage("second year 2nd semester sections");
                            return;
                        }
                        secondyear2ndsemsect = secondYear2ndSemSections.Texts;
                    }
                    if (!string.IsNullOrWhiteSpace(thirdYear1stSemSections.Texts))
                    {
                        if (ValidCourseSection(thirdYear1stSemSections.Texts) == false)
                        {
                            DisplayWrongMessage("third year 1st semester sections");
                            return;
                        }
                        thirdyear1stsemsect = thirdYear1stSemSections.Texts;
                    }
                    if (!string.IsNullOrWhiteSpace(fourthYear1stSemSections.Texts))
                    {
                        if (ValidCourseSection(fourthYear1stSemSections.Texts) == false)
                        {
                            DisplayWrongMessage("fourth year 1st semester sections");
                            return;
                        }
                        fourthyear1stsemsect = fourthYear1stSemSections.Texts;
                    }
                    if (!string.IsNullOrWhiteSpace(thirdYear2ndSemSections.Texts))
                    {
                        if (ValidCourseSection(thirdYear2ndSemSections.Texts) == false)
                        {
                            DisplayWrongMessage("third year 2nd semester sections");
                            return;
                        }
                        thirdyear2ndsemsect = thirdYear2ndSemSections.Texts;
                    }
                    if (!string.IsNullOrWhiteSpace(fourthYear2ndSemSections.Texts))
                    {
                        if (ValidCourseSection(fourthYear2ndSemSections.Texts) == false)
                        {
                            DisplayWrongMessage("fourth year 2nd semester sections");
                            return;
                        }
                        fourthyear2ndsemsect = fourthYear2ndSemSections.Texts;
                    }

                    StringBuilder sb = new StringBuilder($"INSERT INTO courses VALUES(@course_name, @course_abbre, @firstyr_1stsemsect, @firstyr_2ndsemsect, @secondyr_1stsemsect, @secondyr_2ndsemsect");
                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@course_name", newCourseName.Texts);
                    command.Parameters.AddWithValue("@course_abbre", newCourseAbbre.Texts);
                    command.Parameters.AddWithValue("@firstyr_1stsemsect", firstyear1stsemsect);
                    command.Parameters.AddWithValue("@firstyr_2ndsemsect", firstyear2ndsemsect);
                    command.Parameters.AddWithValue("@secondyr_1stsemsect", secondyear1stsemsect);
                    command.Parameters.AddWithValue("@secondyr_2ndsemsect", secondyear2ndsemsect);
                    sb.Append(", @thirdyr_1stsemsect, @thirdyr_2ndsemsect, @fourthyr_1stsemsect, @fourthyr_2ndsemsect");
                    command.Parameters.AddWithValue("@thirdyr_1stsemsect", thirdyear1stsemsect);
                    command.Parameters.AddWithValue("@thirdyr_2ndsemsect", thirdyear2ndsemsect);
                    command.Parameters.AddWithValue("@fourthyr_1stsemsect", fourthyear1stsemsect);
                    command.Parameters.AddWithValue("@fourthyr_2ndsemsect", fourthyear2ndsemsect);
                    sb.Append(")");
                    command.CommandText = sb.ToString();
                    command.ExecuteNonQuery();
                    MessageBox.Show("The course has been added to the database.", "Add course successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    MySqlCommand command2 = new MySqlCommand($"");
                    LoadCourses(command2);
                }
            }
        }

        private void RemoveCourseButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(courseName.Texts) && string.IsNullOrWhiteSpace(courseAbbre.Texts))
            {
                MessageBox.Show("Please ensure that the course name or abbreviation is not blank.", "Remove course unsuccessful", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string target = "", a_target = "";
            if (string.IsNullOrWhiteSpace(courseName.Texts)) { target = "N/A"; }
            else { target = courseName.Texts; }
            if (string.IsNullOrWhiteSpace(courseAbbre.Texts)) { a_target = "N/A"; }
            else { a_target = courseAbbre.Texts; }
            using (var connect = new MySqlConnection(cs))
            {
                connect.Open();
                using (MySqlCommand command = new MySqlCommand($"SELECT EXISTS(SELECT 1 from courses WHERE course_name = @c_name or course_abbre = @c_abbre LIMIT 1)", connect))
                {
                    command.Parameters.AddWithValue("@c_name", target);
                    command.Parameters.AddWithValue("@c_abbre", a_target);
                    int result = Convert.ToInt32(command.ExecuteScalar());
                    if (result == 0)
                    {
                        string title1 = "Remove course unsuccessful";
                        string message1 = "The specified course does not exist in the database.";
                        MessageBoxButtons button1 = MessageBoxButtons.OK;
                        MessageBox.Show(message1, title1, button1, MessageBoxIcon.Error);
                        return;
                    }
                    string title = "Remove course confirmation";
                    string message = "Are you sure you want to remove this course?";
                    MessageBoxButtons button = MessageBoxButtons.YesNo;
                    DialogResult answer = MessageBox.Show(message, title, button, MessageBoxIcon.Question);
                    if (answer == DialogResult.Yes)
                    {
                        command.CommandText = $"DELETE FROM courses WHERE course_name = @c_name OR course_abbre = @c_abbre";
                        command.ExecuteNonQuery();
                        MessageBox.Show("The course has been removed from the database.", "Remove course successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        MySqlCommand command2 = new MySqlCommand($"");
                        LoadCourses(command2);
                    }
                }
            }
        }

        private void FillCourseButton_Click(object sender, EventArgs e)
        {
            string target = "";
            if (string.IsNullOrWhiteSpace(courseName.Texts) && string.IsNullOrWhiteSpace(courseAbbre.Texts))
            {
                MessageBox.Show("Please ensure that the course name or abbreviation is not blank.", "Fill information unsuccessful", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!string.IsNullOrWhiteSpace(courseName.Texts)) { target = courseName.Texts; }
            else if (!string.IsNullOrWhiteSpace(courseAbbre.Texts)) { target = courseAbbre.Texts; }
            using (var connect = new MySqlConnection(cs))
            {
                connect.Open();
                using (MySqlCommand command = new MySqlCommand($"SELECT * FROM courses WHERE course_name = @c_name OR course_abbre = @c_name LIMIT 1", connect))
                {
                    command.Parameters.AddWithValue("@c_name", target);
                    DataTable table = new DataTable();
                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(command))
                    {
                        adapter.Fill(table);
                    }                       
                    if (table.Rows.Count <= 0)
                    {
                        string title1 = "No data found";
                        string message1 = "The target does not exist in the database.";
                        MessageBoxButtons button = MessageBoxButtons.OK;
                        DialogResult result1 = MessageBox.Show(message1, title1, button);
                        return;
                    }
                    else
                    {
                        courseName.Texts = table.Rows[0][0].ToString();
                        firstYear1stSemSections.Texts = table.Rows[0][2].ToString();
                        firstYear2ndSemSections.Texts = table.Rows[0][3].ToString();
                        secondYear1stSemSections.Texts = table.Rows[0][4].ToString();
                        secondYear2ndSemSections.Texts = table.Rows[0][5].ToString();
                        thirdYear1stSemSections.Texts = table.Rows[0][6].ToString();
                        thirdYear2ndSemSections.Texts = table.Rows[0][7].ToString();
                        fourthYear1stSemSections.Texts = table.Rows[0][8].ToString();
                        fourthYear2ndSemSections.Texts = table.Rows[0][9].ToString();
                    }
                }
            }
        }

        private void CourseClearInputButton_Click(object sender, EventArgs e)
        {
            courseName.Texts = "";
            courseAbbre.Texts = "";
            newCourseName.Texts = "";
            newCourseAbbre.Texts = "";
            firstYear1stSemSections.Texts = "";
            firstYear2ndSemSections.Texts = "";
            secondYear1stSemSections.Texts = "";
            secondYear2ndSemSections.Texts = "";
            thirdYear1stSemSections.Texts = "";
            thirdYear2ndSemSections.Texts = "";
            fourthYear1stSemSections.Texts = "";
            fourthYear2ndSemSections.Texts = "";
            courseNameTarget.Texts = "";
            courseSubjectTarget.Texts = "";
        }

        private void SearchCourses(string name, string sub)
        {
            if (string.IsNullOrWhiteSpace(name) || name.Contains("\\")) { name = "%"; }
            if (string.IsNullOrWhiteSpace(sub) || sub.Contains("\\")) { sub = "%"; }
            StringBuilder queryBuilder = new StringBuilder();
            queryBuilder.Append("SELECT c.course_name as 'Course Name', ");
            queryBuilder.Append("c.course_abbre as 'Course Abbreviation', ");
            queryBuilder.Append("c.course_1styr_1stsem_section as '1st Year 1st Semester Sections', ");
            queryBuilder.Append("c.course_1styr_2ndsem_section as '1st Year 1st Semester Sections', ");
            queryBuilder.Append("c.course_2ndyr_1stsem_section as '2nd Year 1st Semester Sections', ");
            queryBuilder.Append("c.course_2ndyr_2ndsem_section as '2nd Year 1st Semester Sections', ");
            queryBuilder.Append("c.course_3rdyr_1stsem_section as '3rd Year 1st Semester Sections', ");
            queryBuilder.Append("c.course_3rdyr_2ndsem_section as '3rd Year 1st Semester Sections', ");
            queryBuilder.Append("c.course_4thyr_1stsem_section as '4th Year 1st Semester Sections', ");
            queryBuilder.Append("c.course_4thyr_2ndsem_section as '4th Year 1st Semester Sections' ");
            queryBuilder.Append("FROM courses c ");
            queryBuilder.Append("LEFT JOIN subjects s ON FIND_IN_SET(@sub_name, s.subject_courses) > 0 ");
            queryBuilder.Append("WHERE c.course_name LIKE CONCAT('%', @c_name, '%') ");
            queryBuilder.Append("OR c.course_abbre LIKE CONCAT('%', @c_name, '%');");
            MySqlCommand command = new MySqlCommand(queryBuilder.ToString());
            command.Parameters.AddWithValue("@c_name", name);
            command.Parameters.AddWithValue("@sub_name", sub);
            LoadCourses(command);
        }

        private void LoadCourses(MySqlCommand query)
        {
            if (string.IsNullOrWhiteSpace(query.CommandText))
            {
                query.CommandText = "SELECT course_name as 'Course Name', course_abbre as 'Course Abbreviation', course_1styr_1stsem_section as '1st Year 1st Semester Sections', course_1styr_2ndsem_section as '1st Year 2nd Semester Sections', course_2ndyr_1stsem_section as '2nd Year 1st Semester Sections', course_2ndyr_2ndsem_section as '2nd Year 2nd Semester Sections', course_3rdyr_1stsem_section as '3rd Year 1st Semester Sections', course_3rdyr_2ndsem_section as '3rd Year 2nd Semester Sections', course_4thyr_1stsem_section as '4th Year 1st Semester Sections', course_4thyr_2ndsem_section as '4th Year 2nd Semester Sections' from courses";
            }
            using (var connect = new MySqlConnection(cs))
            {
                using (query)
                {
                    query.Connection = connect;
                    connect.Open();
                    DataTable table = new DataTable();
                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(query))
                    {
                        adapter.Fill(table);
                    }
                    coursesTable.DataSource = table;
                    coursesTable.AllowUserToAddRows = false;
                    query.CommandText = "";
                }
            }
        }

        private void CoursesTable_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                courseAbbre.Texts = coursesTable.Rows[e.RowIndex].Cells[1].Value as string;
            }
        }

        private void DisplayWrongMessage(string origin)
        {
            string title1 = "Operation unsuccessful";
            string message1 = $"Please ensure that the {origin} input is correctly formatted.\nNewlines are not allowed on the input.";
            MessageBoxButtons button1 = MessageBoxButtons.OK;
            MessageBox.Show(message1, title1, button1, MessageBoxIcon.Error);
        }

        private void AddProfessorButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(newProfessorName.Texts))
            {
                MessageBox.Show("Please ensure that the professor name is valid.", "Add professor unsuccessful", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            using (var connect = new MySqlConnection(cs))
            {
                connect.Open();
                using (MySqlCommand command = new MySqlCommand($"SELECT COUNT(*) from professors WHERE prof_name = @professor_name", connect))
                {
                    command.Parameters.AddWithValue("@professor_name", newProfessorName.Texts);
                    int result = Convert.ToInt32(command.ExecuteScalar());
                    if (result != 0)
                    {
                        string title1 = "Add professor unsuccessful";
                        string message1 = "This professor already exists in the database.";
                        MessageBoxButtons button = MessageBoxButtons.OK;
                        MessageBox.Show(message1, title1, button, MessageBoxIcon.Error);
                        return;
                    }
                    if (ValidName(newProfessorName.Texts) == false)
                    {
                        DisplayWrongMessage("professor name");
                        return;
                    }
                    StringBuilder sb = new StringBuilder($"INSERT INTO professors VALUES(@prof_name");
                    command.CommandText = "";
                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@prof_name", newProfessorName.Texts);
                    if (!string.IsNullOrWhiteSpace(prof1stYear1stSemCourses.Texts))
                    {
                        if (FormatChecker(prof1stYear1stSemCourses.Texts) == false)
                        {
                            DisplayWrongMessage("1st year 1st semester professor course");
                            return;
                        }
                        if (CoursesEval(prof1stYear1stSemCourses.Texts) == false)
                        {
                            MessageBox.Show("Some, or all indicated 1st year 1st semester courses do not exist in the database.", "Unknown courses", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                        else
                        {
                            sb.Append(", @prof_1styr1stsemcourses");
                            command.Parameters.AddWithValue("@prof_1styr1stsemcourses", prof1stYear1stSemCourses.Texts);
                        }
                    }
                    else { sb.Append(", 'N/A'"); }
                    if (!string.IsNullOrWhiteSpace(prof1stYear2ndSemCourses.Texts))
                    {
                        if (FormatChecker(prof1stYear2ndSemCourses.Texts) == false)
                        {
                            DisplayWrongMessage("1st year 2nd semester professor course");
                            return;
                        }
                        if (CoursesEval(prof1stYear2ndSemCourses.Texts) == false)
                        {
                            MessageBox.Show("Some, or all indicated 1st year 2nd semester courses do not exist in the database.", "Unknown courses", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                        else
                        {
                            sb.Append(", @prof_1styr2ndsemcourses");
                            command.Parameters.AddWithValue("@prof_1styr2ndsemcourses", prof1stYear2ndSemCourses.Texts);
                        }
                    }
                    else { sb.Append(", 'N/A'"); }
                    if (!string.IsNullOrWhiteSpace(prof1stYear1stSemSections.Texts))
                    {
                        if (ValidCourseSection(prof1stYear1stSemSections.Texts) == false)
                        {
                            DisplayWrongMessage("1st year 1st semester professor sections");
                            return;
                        }
                        else
                        {
                            sb.Append(", @prof_1styr1stsemsections");
                            command.Parameters.AddWithValue("@prof_1styr1stsemsections", prof1stYear1stSemSections.Texts);
                        }
                    }
                    else { sb.Append(", 'N/A'"); }
                    if (!string.IsNullOrWhiteSpace(prof1stYear2ndSemSections.Texts))
                    {
                        if (ValidCourseSection(prof1stYear2ndSemSections.Texts) == false)
                        {
                            DisplayWrongMessage("1st year 2nd semester professor sections");
                            return;
                        }
                        else
                        {
                            sb.Append(", @prof_1styr2ndsemsections");
                            command.Parameters.AddWithValue("@prof_1styr2ndsemsections", prof1stYear2ndSemSections.Texts);
                        }
                    }
                    else { sb.Append(", 'N/A'"); }
                    if (!string.IsNullOrWhiteSpace(prof2ndYear1stSemCourses.Texts))
                    {
                        if (FormatChecker(prof2ndYear1stSemCourses.Texts) == false)
                        {
                            DisplayWrongMessage("2nd year 1st semester professor course");
                            return;
                        }
                        if (CoursesEval(prof2ndYear1stSemCourses.Texts) == false)
                        {
                            MessageBox.Show("Some, or all indicated 2nd year 1st semester courses do not exist in the database.", "Unknown courses", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                        else
                        {
                            sb.Append(", @prof_2ndyr1stsemcourses");
                            command.Parameters.AddWithValue("@prof_2ndyr1stsemcourses", prof2ndYear1stSemCourses.Texts);
                        }
                    }
                    else { sb.Append(", 'N/A'"); }
                    if (!string.IsNullOrWhiteSpace(prof2ndYear2ndSemCourses.Texts))
                    {
                        if (FormatChecker(prof2ndYear2ndSemCourses.Texts) == false)
                        {
                            DisplayWrongMessage("2nd year 2nd semester professor course");
                            return;
                        }
                        if (CoursesEval(prof2ndYear2ndSemCourses.Texts) == false)
                        {
                            MessageBox.Show("Some, or all indicated 2nd year 2nd semester courses do not exist in the database.", "Unknown courses", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                        else
                        {
                            sb.Append(", @prof_2ndyr2ndsemcourses");
                            command.Parameters.AddWithValue("@prof_2ndyr2ndsemcourses", prof2ndYear2ndSemCourses.Texts);
                        }
                    }
                    else { sb.Append(", 'N/A'"); }
                    if (!string.IsNullOrWhiteSpace(prof2ndYear1stSemSections.Texts))
                    {
                        if (ValidCourseSection(prof2ndYear1stSemSections.Texts) == false)
                        {
                            DisplayWrongMessage("2nd year 1st semester professor sections");
                            return;
                        }
                        else
                        {
                            sb.Append(", @prof_2ndyr1stsemsections");
                            command.Parameters.AddWithValue("@prof_2ndyr1stsemsections", prof2ndYear1stSemSections.Texts);
                        }
                    }
                    else { sb.Append(", 'N/A'"); }
                    if (!string.IsNullOrWhiteSpace(prof2ndYear2ndSemSections.Texts))
                    {
                        if (ValidCourseSection(prof2ndYear2ndSemSections.Texts) == false)
                        {
                            DisplayWrongMessage("2nd year 2nd semester professor sections");
                            return;
                        }
                        else
                        {
                            sb.Append(", @prof_2ndyr2ndsemsections");
                            command.Parameters.AddWithValue("@prof_2ndyr2ndsemsections", prof2ndYear2ndSemSections.Texts);
                        }
                    }
                    else { sb.Append(", 'N/A'"); }
                    if (!string.IsNullOrWhiteSpace(prof3rdYear1stSemCourses.Texts))
                    {
                        if (FormatChecker(prof3rdYear1stSemCourses.Texts) == false)
                        {
                            DisplayWrongMessage("3rd year 1st semester professor course");
                            return;
                        }
                        if (CoursesEval(prof3rdYear1stSemCourses.Texts) == false)
                        {
                            MessageBox.Show("Some, or all indicated 3rd year 1st semester courses do not exist in the database.", "Unknown courses", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                        else
                        {
                            sb.Append(", @prof_3rdyr1stsemcourses");
                            command.Parameters.AddWithValue("@prof_3rdyr1stsemcourses", prof3rdYear1stSemCourses.Texts);
                        }
                    }
                    else { sb.Append(", 'N/A'"); }
                    if (!string.IsNullOrWhiteSpace(prof3rdYear2ndSemCourses.Texts))
                    {
                        if (FormatChecker(prof3rdYear2ndSemCourses.Texts) == false)
                        {
                            DisplayWrongMessage("3rd year 2nd semester professor course");
                            return;
                        }
                        if (CoursesEval(prof3rdYear2ndSemCourses.Texts) == false)
                        {
                            MessageBox.Show("Some, or all indicated 3rd year 2nd semester courses do not exist in the database.", "Unknown courses", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                        else
                        {
                            sb.Append(", @prof_3rdyr2ndsemcourses");
                            command.Parameters.AddWithValue("@prof_3rdyr2ndsemcourses", prof3rdYear2ndSemCourses.Texts);
                        }
                    }
                    else { sb.Append(", 'N/A'"); }
                    if (!string.IsNullOrWhiteSpace(prof3rdYear1stSemSections.Texts))
                    {
                        if (ValidCourseSection(prof3rdYear1stSemSections.Texts) == false)
                        {
                            DisplayWrongMessage("3rd year 1st semester professor sections");
                            return;
                        }
                        else
                        {
                            sb.Append(", @prof_3rdyr1stsemsections");
                            command.Parameters.AddWithValue("@prof_3rdyr1stsemsections", prof3rdYear1stSemSections.Texts);
                        }
                    }
                    else { sb.Append(", 'N/A'"); }
                    if (!string.IsNullOrWhiteSpace(prof3rdYear2ndSemSections.Texts))
                    {
                        if (ValidCourseSection(prof3rdYear2ndSemSections.Texts) == false)
                        {
                            DisplayWrongMessage("3rd year 2nd semester professor sections");
                            return;
                        }
                        else
                        {
                            sb.Append(", @prof_3rdyr2ndsemsections");
                            command.Parameters.AddWithValue("@prof_3rdyr2ndsemsections", prof3rdYear2ndSemSections.Texts);
                        }
                    }
                    else { sb.Append(", 'N/A'"); }
                    if (!string.IsNullOrWhiteSpace(prof4thYear1stSemCourses.Texts))
                    {
                        if (FormatChecker(prof4thYear1stSemCourses.Texts) == false)
                        {
                            DisplayWrongMessage("4th year 1st semester professor course");
                            return;
                        }
                        if (CoursesEval(prof4thYear1stSemCourses.Texts) == false)
                        {
                            MessageBox.Show("Some, or all indicated 4th year 1st semester courses do not exist in the database.", "Unknown courses", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                        else
                        {
                            sb.Append(", @prof_4thyr1stsemcourses");
                            command.Parameters.AddWithValue("@prof_4thyr1stsemcourses", prof4thYear1stSemCourses.Texts);
                        }
                    }
                    else { sb.Append(", 'N/A'"); }
                    if (!string.IsNullOrWhiteSpace(prof4thYear2ndSemCourses.Texts))
                    {
                        if (FormatChecker(prof4thYear2ndSemCourses.Texts) == false)
                        {
                            DisplayWrongMessage("4th year 2nd semester professor course");
                            return;
                        }
                        if (CoursesEval(prof4thYear2ndSemCourses.Texts) == false)
                        {
                            MessageBox.Show("Some, or all indicated 4th year 2nd semester courses do not exist in the database.", "Unknown courses", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                        else
                        {
                            sb.Append(", @prof_4thyr2ndsemcourses");
                            command.Parameters.AddWithValue("@prof_4thyr2ndsemcourses", prof4thYear2ndSemCourses.Texts);
                        }
                    }
                    else { sb.Append(", 'N/A'"); }
                    if (!string.IsNullOrWhiteSpace(prof4thYear1stSemSections.Texts))
                    {
                        if (ValidCourseSection(prof4thYear1stSemSections.Texts) == false)
                        {
                            DisplayWrongMessage("4th year 1st semester professor sections");
                            return;
                        }
                        else
                        {
                            sb.Append(", @prof_4thyr1stsemsections");
                            command.Parameters.AddWithValue("@prof_4thyr1stsemsections", prof4thYear1stSemSections.Texts);
                        }
                    }
                    else { sb.Append(", 'N/A'"); }
                    if (!string.IsNullOrWhiteSpace(prof4thYear2ndSemSections.Texts))
                    {
                        if (ValidCourseSection(prof4thYear2ndSemSections.Texts) == false)
                        {
                            DisplayWrongMessage("4th year 2nd semester professor sections");
                            return;
                        }
                        else
                        {
                            sb.Append(", @prof_4thyr2ndsemsections");
                            command.Parameters.AddWithValue("@prof_4thyr2ndsemsections", prof4thYear2ndSemSections.Texts);
                        }
                    }
                    else { sb.Append(", 'N/A'"); }
                    if (!string.IsNullOrWhiteSpace(newProfDepartment.Texts))
                    {
                        if (FormatChecker(newProfDepartment.Texts) == false)
                        {
                            DisplayWrongMessage("professor department");
                            return;
                        }
                        sb.Append(", @prof_dep");
                        command.Parameters.AddWithValue("@prof_dep", newProfDepartment.Texts.Trim());
                    }
                    else { sb.Append(", 'N/A'"); }
                    if (!string.IsNullOrWhiteSpace(prof1stYr1stSemSubs.Texts))
                    {
                        if (FormatChecker(prof1stYr1stSemSubs.Texts) == false)
                        {
                            DisplayWrongMessage("1st year 1st semester subject");
                            return;
                        }
                        if (SubjectsEval(prof1stYr1stSemSubs.Texts) == false)
                        {
                            MessageBox.Show("Please ensure that the subjects in 1st Year 1st Semester are valid.", "Invalid subjects", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                            return;
                        }
                        sb.Append(", @firstyr1stsemsubs");
                        command.Parameters.AddWithValue("@firstyr1stsemsubs", prof1stYr1stSemSubs.Texts.Trim());
                    }
                    else { sb.Append(", 'N/A'"); }
                    if (!string.IsNullOrWhiteSpace(prof1stYr2ndSemSubs.Texts))
                    {
                        if (FormatChecker(prof1stYr2ndSemSubs.Texts) == false)
                        {
                            DisplayWrongMessage("1st year 2nd semester subject");
                            return;
                        }
                        if (SubjectsEval(prof1stYr2ndSemSubs.Texts) == false)
                        {
                            MessageBox.Show("Please ensure that the subjects in 1st Year 2nd Semester are valid.", "Invalid subjects", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                            return;
                        }
                        sb.Append(", @firstyr2ndsemsubs");
                        command.Parameters.AddWithValue("@firstyr2ndsemsubs", prof1stYr2ndSemSubs.Texts.Trim());
                    }
                    else { sb.Append(", 'N/A'"); }
                    if (!string.IsNullOrWhiteSpace(prof2ndYr1stSemSubs.Texts))
                    {
                        if (FormatChecker(prof2ndYr1stSemSubs.Texts) == false)
                        {
                            DisplayWrongMessage("2nd year 1st semester subject");
                            return;
                        }
                        if (SubjectsEval(prof2ndYr1stSemSubs.Texts) == false)
                        {
                            MessageBox.Show("Please ensure that the subjects in 2nd Year 1st Semester are valid.", "Invalid subjects", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                            return;
                        }
                        sb.Append(", @secondyr1stsemsubs");
                        command.Parameters.AddWithValue("@secondyr1stsemsubs", prof2ndYr1stSemSubs.Texts.Trim());
                    }
                    else { sb.Append(", 'N/A'"); }
                    if (!string.IsNullOrWhiteSpace(prof2ndYr2ndSemSubs.Texts))
                    {
                        if (FormatChecker(prof2ndYr2ndSemSubs.Texts) == false)
                        {
                            DisplayWrongMessage("2nd year 2nd semester subject");
                            return;
                        }
                        if (SubjectsEval(prof2ndYr2ndSemSubs.Texts) == false)
                        {
                            MessageBox.Show("Please ensure that the subjects in 2nd Year 2nd Semester are valid.", "Invalid subjects", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                            return;
                        }
                        sb.Append(", @secondyr2ndsemsubs");
                        command.Parameters.AddWithValue("@secondyr2ndsemsubs", prof2ndYr2ndSemSubs.Texts.Trim());
                    }
                    else { sb.Append(", 'N/A'"); }
                    if (!string.IsNullOrWhiteSpace(prof3rdYr1stSemSubs.Texts))
                    {
                        if (FormatChecker(prof3rdYr1stSemSubs.Texts) == false)
                        {
                            DisplayWrongMessage("3rd year 1st semester subject");
                            return;
                        }
                        if (SubjectsEval(prof3rdYr1stSemSubs.Texts) == false)
                        {
                            MessageBox.Show("Please ensure that the subjects in 3rd Year 1st Semester are valid.", "Invalid subjects", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                            return;
                        }
                        sb.Append(", @thirdyr1stsemsubs");
                        command.Parameters.AddWithValue("@thirdyr1stsemsubs", prof3rdYr1stSemSubs.Texts.Trim());
                    }
                    else { sb.Append(", 'N/A'"); }
                    if (!string.IsNullOrWhiteSpace(prof3rdYr2ndSemSubs.Texts))
                    {
                        if (FormatChecker(prof3rdYr2ndSemSubs.Texts) == false)
                        {
                            DisplayWrongMessage("3rd year 2nd semester subject");
                            return;
                        }
                        if (SubjectsEval(prof3rdYr2ndSemSubs.Texts) == false)
                        {
                            MessageBox.Show("Please ensure that the subjects in 3rd Year 2nd Semester are valid.", "Invalid subjects", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                            return;
                        }
                        sb.Append(", @thirdyr2ndsemsubs");
                        command.Parameters.AddWithValue("@thirdyr2ndsemsubs", prof3rdYr2ndSemSubs.Texts.Trim());
                    }
                    else { sb.Append(", 'N/A'"); }
                    if (!string.IsNullOrWhiteSpace(prof4thYr1stSemSubs.Texts))
                    {
                        if (FormatChecker(prof4thYr1stSemSubs.Texts) == false)
                        {
                            DisplayWrongMessage("4th year 1st semester subject");
                            return;
                        }
                        if (SubjectsEval(prof4thYr1stSemSubs.Texts) == false)
                        {
                            MessageBox.Show("Please ensure that the subjects in 4th Year 1st Semester are valid.", "Invalid subjects", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                            return;
                        }
                        sb.Append(", @fourthyr1stsemsubs");
                        command.Parameters.AddWithValue("@fourthyr1stsemsubs", prof4thYr1stSemSubs.Texts.Trim());
                    }
                    else { sb.Append(", 'N/A'"); }
                    if (!string.IsNullOrWhiteSpace(prof4thYr2ndSemSubs.Texts))
                    {
                        if (FormatChecker(prof4thYr2ndSemSubs.Texts) == false)
                        {
                            DisplayWrongMessage("4th year 2nd semester subject");
                            return;
                        }
                        if (SubjectsEval(prof4thYr2ndSemSubs.Texts) == false)
                        {
                            MessageBox.Show("Please ensure that the subjects in 4th Year 1st Semester are valid.", "Invalid subjects", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                            return;
                        }
                        sb.Append(", @fourthyr2ndsemsubs");
                        command.Parameters.AddWithValue("@fourthyr2ndsemsubs", prof4thYr2ndSemSubs.Texts.Trim());
                    }
                    else { sb.Append(", 'N/A'"); }
                    sb.Append(")");
                    command.CommandText = sb.ToString();
                    command.ExecuteNonQuery();
                    MessageBox.Show("The professor details are now added to the database.", "Add professor successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    MySqlCommand command2 = new MySqlCommand($"");
                    LoadProfessors(command2);
                }
            }
        }

        private void EditProfessorButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(professorName.Texts))
            {
                MessageBox.Show("Please ensure that the professor name is not blank.", "Update professor unsuccessful", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            using (var connect = new MySqlConnection(cs))
            {
                connect.Open();
                using (MySqlCommand command = new MySqlCommand($"SELECT COUNT(*) from professors WHERE prof_name = @professor_name", connect))
                {
                    command.Parameters.AddWithValue("@professor_name", professorName.Texts);
                    int result = Convert.ToInt32(command.ExecuteScalar());
                    if (result == 0)
                    {
                        string title1 = "Update professor unsuccessful";
                        string message1 = "The specified professor does not exist in the database.";
                        MessageBoxButtons button1 = MessageBoxButtons.OK;
                        MessageBox.Show(message1, title1, button1, MessageBoxIcon.Error);
                        return;
                    }

                    StringBuilder sb = new StringBuilder($"UPDATE professors SET ");
                    command.CommandText = "";
                    command.Parameters.Clear();
                    int appends = 0;
                    if (!string.IsNullOrWhiteSpace(newProfessorName.Texts))
                    {
                        using (MySqlCommand check = new MySqlCommand($"SELECT COUNT(*) from professors WHERE prof_name = @professor_name", connect))
                        {
                            check.Parameters.AddWithValue("@professor_name", newProfessorName.Texts);
                            result = Convert.ToInt32(check.ExecuteScalar());
                            if (result != 0)
                            {
                                string title1 = "Update professor unsuccessful";
                                string message1 = "This professor already exists in the database.";
                                MessageBoxButtons button1 = MessageBoxButtons.OK;
                                MessageBox.Show(message1, title1, button1, MessageBoxIcon.Error);
                                return;
                            }
                        }
                        if (appends >= 1) { sb.Append(", "); }
                        if (ValidName(newProfessorName.Texts) == false)
                        {
                            DisplayWrongMessage("professor name");
                            return;
                        }
                        sb.Append("prof_name = @new_prof_name");
                        command.Parameters.AddWithValue("@new_prof_name", newProfessorName.Texts.Trim());
                        ++appends;
                    }
                    if (!string.IsNullOrWhiteSpace(prof1stYear1stSemCourses.Texts))
                    {
                        if (appends >= 1) { sb.Append(", "); }
                        if (prof1stYear1stSemCourses.Texts.ToLower() == "clear") { sb.Append("prof_1styear_1stsem_courses = 'N/A'"); }
                        else
                        {
                            if (FormatChecker(prof1stYear1stSemCourses.Texts) == false)
                            {
                                DisplayWrongMessage("1st year 1st semester professor course");
                                return;
                            }
                            if (CoursesEval(prof1stYear1stSemCourses.Texts) == false)
                            {
                                MessageBox.Show("Please ensure that all the indicated 1st year 1st semester courses has been added to the database.", "Unknown courses", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }
                            sb.Append("prof_1styear_1stsem_courses = @new_prof_1styr_1stsem_courses");
                            command.Parameters.AddWithValue("@new_prof_1styr_1stsem_courses", prof1stYear1stSemCourses.Texts.Trim());
                        }
                        ++appends;
                    }
                    if (!string.IsNullOrWhiteSpace(prof1stYear2ndSemCourses.Texts))
                    {
                        if (appends >= 1) { sb.Append(", "); }
                        if (prof1stYear2ndSemCourses.Texts.ToLower() == "clear") { sb.Append("prof_1styear_2ndsem_courses = 'N/A'"); }
                        else
                        {
                            if (FormatChecker(prof1stYear2ndSemCourses.Texts) == false)
                            {
                                DisplayWrongMessage("1st year 2nd semester professor course");
                                return;
                            }
                            if (CoursesEval(prof1stYear2ndSemCourses.Texts) == false)
                            {
                                MessageBox.Show("Please ensure that all the indicated 1st year 2nd semester courses has been added to the database.", "Unknown courses", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }
                            sb.Append("prof_1styear_2ndsem_courses = @new_prof_1styr_2ndsem_courses");
                            command.Parameters.AddWithValue("@new_prof_1styr_2ndsem_courses", prof1stYear2ndSemCourses.Texts.Trim());
                        }
                        ++appends;
                    }
                    if (!string.IsNullOrWhiteSpace(prof2ndYear1stSemCourses.Texts))
                    {
                        if (appends >= 1) { sb.Append(", "); }
                        if (prof2ndYear1stSemCourses.Texts.ToLower() == "clear") { sb.Append("prof_2ndyear_1stsem_courses = 'N/A'"); }
                        else
                        {
                            if (FormatChecker(prof2ndYear1stSemCourses.Texts) == false)
                            {
                                DisplayWrongMessage("2nd year 1st semester professor course");
                                return;
                            }
                            if (CoursesEval(prof2ndYear1stSemCourses.Texts) == false)
                            {
                                MessageBox.Show("Please ensure that all the indicated 2nd year 1st semester courses has been added to the database.", "Unknown courses", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }
                            sb.Append("prof_2ndyear_1stsem_courses = @new_prof_2ndyr_1stsem_courses");
                            command.Parameters.AddWithValue("@new_prof_2ndyr_1stsem_courses", prof2ndYear1stSemCourses.Texts.Trim());
                        }
                        ++appends;
                    }
                    if (!string.IsNullOrWhiteSpace(prof2ndYear2ndSemCourses.Texts))
                    {
                        if (appends >= 1) { sb.Append(", "); }
                        if (prof2ndYear2ndSemCourses.Texts.ToLower() == "clear") { sb.Append("prof_2ndyear_2ndsem_courses = 'N/A'"); }
                        else
                        {
                            if (FormatChecker(prof2ndYear2ndSemCourses.Texts) == false)
                            {
                                DisplayWrongMessage("2nd year 2nd semester professor course");
                                return;
                            }
                            if (CoursesEval(prof2ndYear2ndSemCourses.Texts) == false)
                            {
                                MessageBox.Show("Please ensure that all the indicated 2nd year 2nd semester courses has been added to the database.", "Unknown courses", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }
                            sb.Append("prof_2ndyear_2ndsem_courses = @new_prof_2ndyr_2ndsem_courses");
                            command.Parameters.AddWithValue("@new_prof_2ndyr_2ndsem_courses", prof2ndYear2ndSemCourses.Texts.Trim());
                        }
                        ++appends;
                    }
                    if (!string.IsNullOrWhiteSpace(prof3rdYear1stSemCourses.Texts))
                    {
                        if (appends >= 1) { sb.Append(", "); }
                        if (prof3rdYear1stSemCourses.Texts.ToLower() == "clear") { sb.Append("prof_3rdyear_1stsem_courses = 'N/A'"); }
                        else
                        {
                            if (FormatChecker(prof3rdYear1stSemCourses.Texts) == false)
                            {
                                DisplayWrongMessage("3rd year 1st semester professor course");
                                return;
                            }
                            if (CoursesEval(prof3rdYear1stSemCourses.Texts) == false)
                            {
                                MessageBox.Show("Please ensure that all the indicated 3rd year 1st semester courses has been added to the database.", "Unknown courses", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }
                            sb.Append("prof_3rdyear_1stsem_courses = @new_prof_3rdyr_1stsem_courses");
                            command.Parameters.AddWithValue("@new_prof_3rdyr_1stsem_courses", prof3rdYear1stSemCourses.Texts.Trim());
                        }
                        ++appends;
                    }
                    if (!string.IsNullOrWhiteSpace(prof3rdYear2ndSemCourses.Texts))
                    {
                        if (appends >= 1) { sb.Append(", "); }
                        if (prof3rdYear2ndSemCourses.Texts.ToLower() == "clear") { sb.Append("prof_3rdyear_2ndsem_courses = 'N/A'"); }
                        else
                        {
                            if (FormatChecker(prof3rdYear2ndSemCourses.Texts) == false)
                            {
                                DisplayWrongMessage("3rd year 2nd semester professor course");
                                return;
                            }
                            if (CoursesEval(prof3rdYear2ndSemCourses.Texts) == false)
                            {
                                MessageBox.Show("Please ensure that all the indicated 3rd year 2nd semester courses has been added to the database.", "Unknown courses", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }
                            sb.Append("prof_3rdyear_2ndsem_courses = @new_prof_3rdyr_2ndsem_courses");
                            command.Parameters.AddWithValue("@new_prof_3rdyr_2ndsem_courses", prof3rdYear2ndSemCourses.Texts.Trim());
                        }
                        ++appends;
                    }
                    if (!string.IsNullOrWhiteSpace(prof4thYear1stSemCourses.Texts))
                    {
                        if (appends >= 1) { sb.Append(", "); }
                        if (prof4thYear1stSemCourses.Texts.ToLower() == "clear") { sb.Append("prof_4thyear_1stsem_courses = 'N/A'"); }
                        else
                        {
                            if (FormatChecker(prof4thYear1stSemCourses.Texts) == false)
                            {
                                DisplayWrongMessage("4th year 1st semester professor course");
                                return;
                            }
                            if (CoursesEval(prof4thYear1stSemCourses.Texts) == false)
                            {
                                MessageBox.Show("Please ensure that all the indicated 4th year 1st semester courses has been added to the database.", "Unknown courses", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }
                            sb.Append("prof_4thyear_1stsem_courses = @new_prof_4thyr_1stsem_courses");
                            command.Parameters.AddWithValue("@new_prof_4thyr_1stsem_courses", prof4thYear1stSemCourses.Texts.Trim());
                        }
                        ++appends;
                    }
                    if (!string.IsNullOrWhiteSpace(prof4thYear2ndSemCourses.Texts))
                    {
                        if (appends >= 1) { sb.Append(", "); }
                        if (prof4thYear2ndSemCourses.Texts.ToLower() == "clear") { sb.Append("prof_4thyear_2ndsem_courses = 'N/A'"); }
                        else
                        {
                            if (FormatChecker(prof4thYear2ndSemCourses.Texts) == false)
                            {
                                DisplayWrongMessage("4th year 2nd semester professor course");
                                return;
                            }
                            if (CoursesEval(prof4thYear2ndSemCourses.Texts) == false)
                            {
                                MessageBox.Show("Please ensure that all the indicated 4th year 2nd semester courses has been added to the database.", "Unknown courses", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }
                            sb.Append("prof_4thyear_2ndsem_courses = @new_prof_4thyr_2ndsem_courses");
                            command.Parameters.AddWithValue("@new_prof_4thyr_2ndsem_courses", prof4thYear2ndSemCourses.Texts.Trim());
                        }
                        ++appends;
                    }
                    if (!string.IsNullOrWhiteSpace(newProfDepartment.Texts))
                    {
                        if (appends >= 1) { sb.Append(", "); }
                        if (newProfDepartment.Texts.ToLower() == "clear") { sb.Append("prof_dep = 'N/A'"); }
                        else
                        {
                            if (FormatChecker(newProfDepartment.Texts) == false)
                            {
                                DisplayWrongMessage("professor department");
                                return;
                            }
                            sb.Append("prof_dep = @new_prof_dep");
                            command.Parameters.AddWithValue("@new_prof_dep", newProfDepartment.Texts.Trim());
                        }
                        ++appends;
                    }
                    if (!string.IsNullOrWhiteSpace(prof1stYear1stSemSections.Texts))
                    {
                        if (appends >= 1) { sb.Append(", "); }
                        if (prof1stYear1stSemSections.Texts.ToLower() == "clear") { sb.Append("prof_1styear_1stsem_sections = 'N/A'"); }
                        else
                        {
                            if (ValidCourseSection(prof1stYear1stSemSections.Texts) == false)
                            {
                                DisplayWrongMessage("1st year 1st semester professor sections");
                                return;
                            }
                            sb.Append("prof_1styear_1stsem_sections = @new_prof_1styr_1stsem_sections");
                            command.Parameters.AddWithValue("@new_prof_1styr_1stsem_sections", prof1stYear1stSemSections.Texts.Trim());
                        }
                        ++appends;
                    }
                    if (!string.IsNullOrWhiteSpace(prof1stYear2ndSemSections.Texts))
                    {
                        if (appends >= 1) { sb.Append(", "); }
                        if (prof1stYear2ndSemSections.Texts.ToLower() == "clear") { sb.Append("prof_1styear_2ndsem_sections = 'N/A'"); }
                        else
                        {
                            if (ValidCourseSection(prof1stYear2ndSemSections.Texts) == false)
                            {
                                DisplayWrongMessage("1st year 2nd semester professor sections");
                                return;
                            }
                            sb.Append("prof_1styear_2ndsem_sections = @new_prof_1styr_2ndsem_sections");
                            command.Parameters.AddWithValue("@new_prof_1styr_2ndsem_sections", prof1stYear2ndSemSections.Texts.Trim());
                        }
                        ++appends;
                    }
                    if (!string.IsNullOrWhiteSpace(prof2ndYear1stSemSections.Texts))
                    {
                        if (appends >= 1) { sb.Append(", "); }
                        if (prof2ndYear1stSemSections.Texts.ToLower() == "clear") { sb.Append("prof_2ndyear_1stsem_sections = 'N/A'"); }
                        else
                        {
                            if (ValidCourseSection(prof2ndYear1stSemSections.Texts) == false)
                            {
                                DisplayWrongMessage("2nd year 1st semester professor sections");
                                return;
                            }
                            sb.Append("prof_2ndyear_1stsem_sections = @new_prof_2ndyr_1stsem_sections");
                            command.Parameters.AddWithValue("@new_prof_2ndyr_1stsem_sections", prof2ndYear1stSemSections.Texts.Trim());
                        }
                        ++appends;
                    }
                    if (!string.IsNullOrWhiteSpace(prof2ndYear2ndSemSections.Texts))
                    {
                        if (appends >= 1) { sb.Append(", "); }
                        if (prof2ndYear2ndSemSections.Texts.ToLower() == "clear") { sb.Append("prof_2ndyear_2ndsem_sections = 'N/A'"); }
                        else
                        {
                            if (ValidCourseSection(prof2ndYear2ndSemSections.Texts) == false)
                            {
                                DisplayWrongMessage("2nd year 2nd semester professor sections");
                                return;
                            }
                            sb.Append("prof_2ndyear_2ndsem_sections = @new_prof_2ndyr_2ndsem_sections");
                            command.Parameters.AddWithValue("@new_prof_2ndyr_2ndsem_sections", prof2ndYear2ndSemSections.Texts.Trim());
                        }
                        ++appends;
                    }
                    if (!string.IsNullOrWhiteSpace(prof3rdYear1stSemSections.Texts))
                    {
                        if (appends >= 1) { sb.Append(", "); }
                        if (prof3rdYear1stSemSections.Texts.ToLower() == "clear") { sb.Append("prof_3rdyear_1stsem_sections = 'N/A'"); }
                        else
                        {
                            if (ValidCourseSection(prof3rdYear1stSemSections.Texts) == false)
                            {
                                DisplayWrongMessage("3rd year 1st semester professor sections");
                                return;
                            }
                            sb.Append("prof_3rdyear_1stsem_sections = @new_prof_3rdyr_1stsem_sections");
                            command.Parameters.AddWithValue("@new_prof_3rdyr_1stsem_sections", prof3rdYear1stSemSections.Texts.Trim());
                        }
                        ++appends;
                    }
                    if (!string.IsNullOrWhiteSpace(prof3rdYear2ndSemSections.Texts))
                    {
                        if (appends >= 1) { sb.Append(", "); }
                        if (prof3rdYear2ndSemSections.Texts.ToLower() == "clear") { sb.Append("prof_3rdyear_2ndsem_sections = 'N/A'"); }
                        else
                        {
                            if (ValidCourseSection(prof3rdYear2ndSemSections.Texts) == false)
                            {
                                DisplayWrongMessage("3rd year 2nd semester professor sections");
                                return;
                            }
                            sb.Append("prof_3rdyear_2ndsem_sections = @new_prof_3rdyr_2ndsem_sections");
                            command.Parameters.AddWithValue("@new_prof_3rdyr_2ndsem_sections", prof3rdYear2ndSemSections.Texts.Trim());
                        }
                        ++appends;
                    }
                    if (!string.IsNullOrWhiteSpace(prof4thYear1stSemSections.Texts))
                    {
                        if (appends >= 1) { sb.Append(", "); }
                        if (prof4thYear1stSemSections.Texts.ToLower() == "clear") { sb.Append("prof_4thyear_1stsem_sections = 'N/A'"); }
                        else
                        {
                            if (ValidCourseSection(prof4thYear1stSemSections.Texts) == false)
                            {
                                DisplayWrongMessage("4th year 1st semester professor sections");
                                return;
                            }
                            sb.Append("prof_4thyear_1stsem_sections = @new_prof_4thyr_1stsem_sections");
                            command.Parameters.AddWithValue("@new_prof_4thyr_1stsem_sections", prof4thYear1stSemSections.Texts.Trim());
                        }
                        ++appends;
                    }
                    if (!string.IsNullOrWhiteSpace(prof4thYear2ndSemSections.Texts))
                    {
                        if (appends >= 1) { sb.Append(", "); }
                        if (prof4thYear2ndSemSections.Texts.ToLower() == "clear") { sb.Append("prof_4thyear_2ndsem_sections = 'N/A'"); }
                        else
                        {
                            if (ValidCourseSection(prof4thYear2ndSemSections.Texts) == false)
                            {
                                DisplayWrongMessage("4th year 2nd semester professor sections");
                                return;
                            }
                            sb.Append("prof_4thyear_2ndsem_sections = @new_prof_4thyr_2ndsem_sections");
                            command.Parameters.AddWithValue("@new_prof_4thyr_2ndsem_sections", prof4thYear2ndSemSections.Texts.Trim());
                        }
                        ++appends;
                    }
                    if (!string.IsNullOrWhiteSpace(prof1stYr1stSemSubs.Texts))
                    {
                        if (appends >= 1) { sb.Append(", "); }
                        if (prof1stYr1stSemSubs.Texts.ToLower() == "clear") { sb.Append("prof_1styr_1stsem_subs = 'N/A'"); }
                        else
                        {
                            if (FormatChecker(prof1stYr1stSemSubs.Texts) == false)
                            {
                                DisplayWrongMessage("1st year 1st semester subject");
                                return;
                            }
                            if (SubjectsEval(prof1stYr1stSemSubs.Texts) == false)
                            {
                                MessageBox.Show("Please ensure that the subjects in 1st Year 1st Semester are valid.", "Invalid subjects", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                                return;
                            }
                            sb.Append("prof_1styr_1stsem_subs = @firstyr1stsemsubs");
                            command.Parameters.AddWithValue("@firstyr1stsemsubs", prof1stYr1stSemSubs.Texts.Trim());
                        }
                        ++appends;
                    }
                    if (!string.IsNullOrWhiteSpace(prof1stYr2ndSemSubs.Texts))
                    {
                        if (appends >= 1) { sb.Append(", "); }
                        if (prof1stYr2ndSemSubs.Texts.ToLower() == "clear") { sb.Append("prof_1styr_2ndsem_subs = 'N/A'"); }
                        else
                        {
                            if (FormatChecker(prof1stYr2ndSemSubs.Texts) == false)
                            {
                                DisplayWrongMessage("1st year 2nd semester subject");
                                return;
                            }
                            if (SubjectsEval(prof1stYr2ndSemSubs.Texts) == false)
                            {
                                MessageBox.Show("Please ensure that the subjects in 1st Year 2nd Semester are valid.", "Invalid subjects", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                                return;
                            }
                            sb.Append("prof_1styr_2ndsem_subs = @firstyr2ndsemsubs");
                            command.Parameters.AddWithValue("@firstyr2ndsemsubs", prof1stYr2ndSemSubs.Texts.Trim());
                        }
                        ++appends;
                    }
                    if (!string.IsNullOrWhiteSpace(prof2ndYr1stSemSubs.Texts))
                    {
                        if (appends >= 1) { sb.Append(", "); }
                        if (prof2ndYr1stSemSubs.Texts.ToLower() == "clear") { sb.Append("prof_2ndyr_1stsem_subs = 'N/A'"); }
                        else
                        {
                            if (FormatChecker(prof2ndYr1stSemSubs.Texts) == false)
                            {
                                DisplayWrongMessage("2nd year 1st semester subject");
                                return;
                            }
                            if (SubjectsEval(prof2ndYr1stSemSubs.Texts) == false)
                            {
                                MessageBox.Show("Please ensure that the subjects in 2nd Year 1st Semester are valid.", "Invalid subjects", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                                return;
                            }
                            sb.Append("prof_2ndyr_1stsem_subs = @secondyr1stsemsubs");
                            command.Parameters.AddWithValue("@secondyr1stsemsubs", prof2ndYr1stSemSubs.Texts.Trim());
                        }
                        ++appends;
                    }
                    if (!string.IsNullOrWhiteSpace(prof2ndYr2ndSemSubs.Texts))
                    {
                        if (appends >= 1) { sb.Append(", "); }
                        if (prof2ndYr2ndSemSubs.Texts.ToLower() == "clear") { sb.Append("prof_2ndyr_2ndsem_subs = 'N/A'"); }
                        else
                        {
                            if (FormatChecker(prof2ndYr2ndSemSubs.Texts) == false)
                            {
                                DisplayWrongMessage("2nd year 2nd semester subject");
                                return;
                            }
                            if (SubjectsEval(prof2ndYr2ndSemSubs.Texts) == false)
                            {
                                MessageBox.Show("Please ensure that the subjects in 2nd Year 2nd Semester are valid.", "Invalid subjects", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                                return;
                            }
                            sb.Append("prof_2ndyr_2ndsem_subs = @secondyr2ndsemsubs");
                            command.Parameters.AddWithValue("@secondyr2ndsemsubs", prof2ndYr2ndSemSubs.Texts.Trim());
                        }
                        ++appends;
                    }
                    if (!string.IsNullOrWhiteSpace(prof3rdYr1stSemSubs.Texts))
                    {
                        if (appends >= 1) { sb.Append(", "); }
                        if (prof3rdYr1stSemSubs.Texts.ToLower() == "clear") { sb.Append("prof_3rdyr_1stsem_subs = 'N/A'"); }
                        else
                        {
                            if (FormatChecker(prof3rdYr1stSemSubs.Texts) == false)
                            {
                                DisplayWrongMessage("3rd year 1st semester subject");
                                return;
                            }
                            if (SubjectsEval(prof3rdYr1stSemSubs.Texts) == false)
                            {
                                MessageBox.Show("Please ensure that the subjects in 3rd Year 1st Semester are valid.", "Invalid subjects", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                                return;
                            }
                            sb.Append("prof_3rdyr_1stsem_subs = @thirdyr1stsemsubs");
                            command.Parameters.AddWithValue("@thirdyr1stsemsubs", prof3rdYr1stSemSubs.Texts.Trim());
                        }
                        ++appends;
                    }
                    if (!string.IsNullOrWhiteSpace(prof3rdYr2ndSemSubs.Texts))
                    {
                        if (appends >= 1) { sb.Append(", "); }
                        if (prof3rdYr2ndSemSubs.Texts.ToLower() == "clear") { sb.Append("prof_3rdyr_2ndsem_subs = 'N/A'"); }
                        else
                        {
                            if (FormatChecker(prof3rdYr2ndSemSubs.Texts) == false)
                            {
                                DisplayWrongMessage("3rd year 2nd semester subject");
                                return;
                            }
                            if (SubjectsEval(prof3rdYr2ndSemSubs.Texts) == false)
                            {
                                MessageBox.Show("Please ensure that the subjects in 3rd Year 2nd Semester are valid.", "Invalid subjects", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                                return;
                            }
                            sb.Append("prof_3rdyr_2ndsem_subs = @thirdyr2ndsemsubs");
                            command.Parameters.AddWithValue("@thirdyr2ndsemsubs", prof3rdYr2ndSemSubs.Texts.Trim());
                        }
                        ++appends;
                    }
                    if (!string.IsNullOrWhiteSpace(prof4thYr1stSemSubs.Texts))
                    {
                        if (appends >= 1) { sb.Append(", "); }
                        if (prof4thYr1stSemSubs.Texts.ToLower() == "clear") { sb.Append("prof_4thyr_1stsem_subs = 'N/A'"); }
                        else
                        {
                            if (FormatChecker(prof4thYr1stSemSubs.Texts) == false)
                            {
                                DisplayWrongMessage("4th year 1st semester subject");
                                return;
                            }
                            if (SubjectsEval(prof4thYr1stSemSubs.Texts) == false)
                            {
                                MessageBox.Show("Please ensure that the subjects in 4th Year 1st Semester are valid.", "Invalid subjects", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                                return;
                            }
                            sb.Append("prof_4thyr_1stsem_subs = @fourthyr1stsemsubs");
                            command.Parameters.AddWithValue("@fourthyr1stsemsubs", prof4thYr1stSemSubs.Texts.Trim());
                        }
                        ++appends;
                    }
                    if (!string.IsNullOrWhiteSpace(prof4thYr2ndSemSubs.Texts))
                    {
                        if (appends >= 1) { sb.Append(", "); }
                        if (prof4thYr2ndSemSubs.Texts.ToLower() == "clear") { sb.Append("prof_4thyr_2ndsem_subs = 'N/A'"); }
                        else
                        {
                            if (FormatChecker(prof4thYr2ndSemSubs.Texts) == false)
                            {
                                DisplayWrongMessage("4th year 2nd semester subject");
                                return;
                            }
                            if (SubjectsEval(prof4thYr2ndSemSubs.Texts) == false)
                            {
                                MessageBox.Show("Please ensure that the subjects in 4th Year 2nd Semester are valid.", "Invalid subjects", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                                return;
                            }
                            sb.Append("prof_4thyr_2ndsem_subs = @fourthyr2ndsemsubs");
                            command.Parameters.AddWithValue("@fourthyr2ndsemsubs", prof4thYr2ndSemSubs.Texts.Trim());
                        }
                        ++appends;
                    }
                    if (appends > 0)
                    {
                        sb.Append(" WHERE prof_name = @cur_prof_name");
                        command.CommandText = sb.ToString();
                        command.Parameters.AddWithValue("@cur_prof_name", professorName.Texts);
                        command.ExecuteNonQuery();
                        MessageBox.Show("The details of the professor has been updated with the specified changes.", "Update professor successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        MySqlCommand command2 = new MySqlCommand($"");
                        LoadProfessors(command2);
                    }
                }
            }
        }

        private bool ValidName(string inputStr)
        {
            if (inputStr.Length != 0)
            {
                int last_index = inputStr.Length - 1;
                for (int i = 0; i < last_index; ++i)
                {
                    char current_char = inputStr[i];
                    char next_char = inputStr[i + 1];
                    if (current_char == '.' && next_char != ' ') { return false; }
                    else if (current_char == ' ' && !char.IsLetterOrDigit(next_char)) { return false; }
                    if (!char.IsLetterOrDigit(current_char) && current_char != '.' && current_char != ' ')
                    { return false; }
                }
                char last_char = inputStr[last_index];
                if (!char.IsLetterOrDigit(last_char)) { return false; }
                return true;
            }
            return false;
        }

        private bool FormatChecker(string inputStr)
        {
            if (inputStr == "N/A") { return true; }
            if (inputStr.Length != 0)
            {
                int last_index = inputStr.Length - 1;
                for (int i = 0; i < last_index; ++i)
                {
                    char current_char = inputStr[i];
                    char next_char = inputStr[i + 1];
                    if (current_char == ',' && next_char != ' ') { return false; }
                    else if (current_char == ' ' && char.IsLetterOrDigit(next_char) == false && next_char != '&') { return false; }
                    else if ((current_char == ':' || current_char == '&') && next_char != ' ') { return false; }
                    if (char.IsLetterOrDigit(current_char) == false && current_char != ',' && current_char != ' ' && current_char != '-' && current_char != '&' && current_char != ':')
                    { return false; }
                }
                char last_char = inputStr[last_index];
                if (!char.IsLetterOrDigit(last_char)) { return false; }
                return true;
            }
            return false;
        }

        private bool CoursesEval(string courses)
        {
            string[] coursesArray = courses.Split(new[] { ", " }, StringSplitOptions.RemoveEmptyEntries);
            using (var connect = new MySqlConnection(cs))
            {
                connect.Open();
                using (MySqlCommand check = new MySqlCommand($"SELECT COUNT(*) from courses WHERE course_abbre = @c_abbre", connect))
                {
                    for (int i = 0; i < coursesArray.Length; ++i)
                    {
                        check.Parameters.Clear();
                        check.Parameters.AddWithValue("@c_abbre", coursesArray[i]);
                        int result = Convert.ToInt32(check.ExecuteScalar());
                        if (result == 0) { return false; }
                    }
                }
            }
            return true;
        }

        private bool SubjectsEval(string subjects)
        {
            string[] subsArray = subjects.Split(new[] { ", " }, StringSplitOptions.RemoveEmptyEntries);
            using (var connect = new MySqlConnection(cs))
            {
                connect.Open();
                using (MySqlCommand check = new MySqlCommand($"SELECT COUNT(*) from subjects WHERE subject_name = @sub_name", connect))
                {
                    for (int i = 0; i < subsArray.Length; ++i)
                    {
                        check.Parameters.Clear();
                        check.Parameters.AddWithValue("@sub_name", subsArray[i]);
                        int result = Convert.ToInt32(check.ExecuteScalar());
                        if (result == 0) { return false; }
                    }
                }
            }
            return true;
        }

        private void RemoveProfessorButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(professorName.Texts))
            {
                MessageBox.Show("Please ensure that the professor name is not blank.", "Remove professor unsuccessful", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            using (var connect = new MySqlConnection(cs))
            {
                connect.Open();
                using (MySqlCommand command = new MySqlCommand($"SELECT COUNT(*) from professors WHERE prof_name = @professor_name", connect))
                {
                    command.Parameters.AddWithValue("@professor_name", professorName.Texts);
                    int result = Convert.ToInt32(command.ExecuteScalar());
                    if (result == 0)
                    {
                        string title1 = "Remove professor unsuccessful";
                        string message1 = "The specified professor does not exist in the database.";
                        MessageBoxButtons button1 = MessageBoxButtons.OK;
                        MessageBox.Show(message1, title1, button1, MessageBoxIcon.Error);
                        return;
                    }
                    string title = "Remove professor confirmation";
                    string message = "Are you sure you want to remove this professor?";
                    MessageBoxButtons button = MessageBoxButtons.YesNo;
                    DialogResult answer = MessageBox.Show(message, title, button, MessageBoxIcon.Question);
                    if (answer == DialogResult.Yes)
                    {
                        command.CommandText = $"DELETE FROM professors WHERE prof_name = @professor_name";
                        command.ExecuteNonQuery();
                        MessageBox.Show("The professor has been removed from the database.", "Remove professor successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        MySqlCommand command2 = new MySqlCommand($"");
                        LoadProfessors(command2);
                    }
                }
            }
        }

        private void SearchModeButton_Click(object sender, EventArgs e)
        {
            SearchProfessor(searchName.Texts, searchSubject.Texts, searchDepartment.Texts, searchCourse.Texts, searchProfSection.Texts);
        }

        private void SearchProfessor(string name, string sub, string dep, string course, string section)
        {
            if (string.IsNullOrWhiteSpace(name) || name.Contains("\\")) { name = "%"; }
            if (string.IsNullOrWhiteSpace(sub) || sub.Contains("\\")) { sub = "%"; }
            if (string.IsNullOrWhiteSpace(dep) || dep.Contains("\\")) { dep = "%"; }
            if (string.IsNullOrWhiteSpace(course) || course.Contains("\\")) { course = "%"; }
            StringBuilder queryBuilder = new StringBuilder();
            queryBuilder.Append("SELECT prof_name as 'Professor Name', ");
            queryBuilder.Append("prof_1styear_1stsem_courses as '1st Year 1st Semester Courses', ");
            queryBuilder.Append("prof_1styear_2ndsem_courses as '1st Year 2nd Semester Courses', ");
            queryBuilder.Append("prof_1styear_1stsem_sections as '1st Year 1st Semester Sections', ");
            queryBuilder.Append("prof_1styear_2ndsem_sections as '1st Year 2nd Semester Sections', ");
            queryBuilder.Append("prof_2ndyear_1stsem_courses as '2nd Year 1st Semester Courses', ");
            queryBuilder.Append("prof_2ndyear_2ndsem_courses as '2nd Year 2nd Semester Courses', ");
            queryBuilder.Append("prof_2ndyear_1stsem_sections as '2nd Year 1st Semester Sections', ");
            queryBuilder.Append("prof_2ndyear_2ndsem_sections as '2nd Year 2nd Semester Sections', ");
            queryBuilder.Append("prof_3rdyear_1stsem_courses as '3rd Year 1st Semester Courses', ");
            queryBuilder.Append("prof_3rdyear_2ndsem_courses as '3rd Year 2nd Semester Courses', ");
            queryBuilder.Append("prof_3rdyear_1stsem_sections as '3rd Year 1st Semester Sections', ");
            queryBuilder.Append("prof_3rdyear_2ndsem_sections as '3rd Year 2nd Semester Sections', ");
            queryBuilder.Append("prof_4thyear_1stsem_courses as '4th Year 1st Semester Courses', ");
            queryBuilder.Append("prof_4thyear_2ndsem_courses as '4th Year 2nd Semester Courses', ");
            queryBuilder.Append("prof_4thyear_1stsem_sections as '4th Year 1st Semester Sections', ");
            queryBuilder.Append("prof_4thyear_2ndsem_sections as '4th Year 2nd Semester Sections', ");
            queryBuilder.Append("prof_dep as 'Professor Department', ");
            queryBuilder.Append("prof_1styr_1stsem_subs as '1st Year 1st Semester Subjects', ");
            queryBuilder.Append("prof_1styr_2ndsem_subs as '1st Year 2nd Semester Subjects', ");
            queryBuilder.Append("prof_2ndyr_1stsem_subs as '2nd Year 1st Semester Subjects', ");
            queryBuilder.Append("prof_2ndyr_2ndsem_subs as '2nd Year 2ne Semester Subjects', ");
            queryBuilder.Append("prof_3rdyr_1stsem_subs as '3rd Year 1st Semester Subjects', ");
            queryBuilder.Append("prof_3rdyr_2ndsem_subs as '3rd Year 2nd Semester Subjects', ");
            queryBuilder.Append("prof_4thyr_1stsem_subs as '4th Year 1st Semester Subjects', ");
            queryBuilder.Append("prof_4thyr_2ndsem_subs as '4th Year 2nd Semester Subjects' ");
            queryBuilder.Append("FROM professors ");
            queryBuilder.Append("WHERE prof_name LIKE CONCAT('%', @p_name, '%') AND ");
            queryBuilder.Append("prof_1styear_1stsem_courses LIKE CONCAT('%', @prof_courses, '%') AND ");
            queryBuilder.Append("prof_1styear_2ndsem_courses LIKE CONCAT('%', @prof_courses, '%') AND ");
            queryBuilder.Append("prof_2ndyear_1stsem_courses LIKE CONCAT('%', @prof_courses, '%') AND ");
            queryBuilder.Append("prof_2ndyear_2ndsem_courses LIKE CONCAT('%', @prof_courses, '%') AND ");
            queryBuilder.Append("prof_3rdyear_1stsem_courses LIKE CONCAT('%', @prof_courses, '%') AND ");
            queryBuilder.Append("prof_3rdyear_2ndsem_courses LIKE CONCAT('%', @prof_courses, '%') AND ");
            queryBuilder.Append("prof_4thyear_1stsem_courses LIKE CONCAT('%', @prof_courses, '%') AND ");
            queryBuilder.Append("prof_4thyear_2ndsem_courses LIKE CONCAT('%', @prof_courses, '%') AND ");
            queryBuilder.Append("prof_dep LIKE CONCAT('%', @prof_department, '%') AND ");
            queryBuilder.Append("prof_1styear_1stsem_sections LIKE CONCAT('%', @prof_sect, '%') AND ");
            queryBuilder.Append("prof_1styear_2ndsem_sections LIKE CONCAT('%', @prof_sect, '%') AND ");
            queryBuilder.Append("prof_2ndyear_1stsem_sections LIKE CONCAT('%', @prof_sect, '%') AND ");
            queryBuilder.Append("prof_2ndyear_2ndsem_sections LIKE CONCAT('%', @prof_sect, '%') AND ");
            queryBuilder.Append("prof_3rdyear_1stsem_sections LIKE CONCAT('%', @prof_sect, '%') AND ");
            queryBuilder.Append("prof_3rdyear_2ndsem_sections LIKE CONCAT('%', @prof_sect, '%') AND ");
            queryBuilder.Append("prof_4thyear_1stsem_sections LIKE CONCAT('%', @prof_sect, '%') AND ");
            queryBuilder.Append("prof_4thyear_2ndsem_sections LIKE CONCAT('%', @prof_sect, '%') AND ");
            queryBuilder.Append("prof_1styr_1stsem_subs LIKE CONCAT('%', @prof_sub, '%') AND ");
            queryBuilder.Append("prof_1styr_2ndsem_subs LIKE CONCAT('%', @prof_sub, '%') AND ");
            queryBuilder.Append("prof_2ndyr_1stsem_subs LIKE CONCAT('%', @prof_sub, '%') AND ");
            queryBuilder.Append("prof_2ndyr_2ndsem_subs LIKE CONCAT('%', @prof_sub, '%') AND ");
            queryBuilder.Append("prof_3rdyr_1stsem_subs LIKE CONCAT('%', @prof_sub, '%') AND ");
            queryBuilder.Append("prof_3rdyr_2ndsem_subs LIKE CONCAT('%', @prof_sub, '%') AND ");
            queryBuilder.Append("prof_4thyr_1stsem_subs LIKE CONCAT('%', @prof_sub, '%') AND ");
            queryBuilder.Append("prof_4thyr_2ndsem_subs LIKE CONCAT('%', @prof_sub, '%');");
            MySqlCommand command = new MySqlCommand(queryBuilder.ToString());
            command.Parameters.AddWithValue("@p_name", name);
            command.Parameters.AddWithValue("@prof_courses", course);
            command.Parameters.AddWithValue("@prof_department", dep);
            command.Parameters.AddWithValue("@prof_sub", sub);
            command.Parameters.AddWithValue("@prof_sect", section);
            LoadProfessors(command);
        }

        private void LoadProfessors(MySqlCommand query)
        {
            if (string.IsNullOrWhiteSpace(query.CommandText))
            {
                query.CommandText = "SELECT prof_name as 'Professor Name', prof_1styear_1stsem_courses as '1st Year 1st Semester Courses', prof_1styear_2ndsem_courses as '1st Year 2nd Semester Courses', prof_1styear_1stsem_sections as '1st Year 1st Semester Sections', prof_1styear_2ndsem_sections as '1st Year 2nd Semester Sections', prof_2ndyear_1stsem_courses as '2nd Year 1st Semester Courses', prof_2ndyear_2ndsem_courses as '2nd Year 2nd Semester Courses', prof_2ndyear_1stsem_sections as '2nd Year 1st Semester Sections', prof_2ndyear_2ndsem_sections as '2nd Year 2nd Semester Sections', prof_3rdyear_1stsem_courses as '3rd Year 1st Semester Courses', prof_3rdyear_2ndsem_courses as '3rd Year 2nd Semester Courses', prof_3rdyear_1stsem_sections as '3rd Year 1st Semester Sections', prof_3rdyear_2ndsem_sections as '3rd Year 2nd Semester Sections', prof_4thyear_1stsem_courses as '4th Year 1st Semester Courses', prof_4thyear_2ndsem_courses as '4th Year 2nd Semester Courses', prof_4thyear_1stsem_sections as '4th Year 1st Semester Sections', prof_4thyear_2ndsem_sections as '4th Year 2nd Semester Sections', prof_dep as 'Professor Department', prof_1styr_1stsem_subs as '1st Year 1st Semester Subjects', prof_1styr_2ndsem_subs as '1st Year 2nd Semester Subjects', prof_2ndyr_1stsem_subs as '2nd Year 1st Semester Subjects', prof_2ndyr_2ndsem_subs as '2nd Year 2nd Semester Subjects', prof_3rdyr_1stsem_subs as '3rd Year 1st Semester Subjects', prof_3rdyr_2ndsem_subs as '3rd Year 2nd Semester Subjects', prof_4thyr_1stsem_subs as '4th Year 1st Semester Subjects', prof_4thyr_2ndsem_subs as '4th Year 2nd Semester Subjects' from professors";
            }
            using (var connect = new MySqlConnection(cs))
            {
                using (query)
                {
                    query.Connection = connect;
                    connect.Open();
                    DataTable table = new DataTable();
                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(query))
                    {
                        adapter.Fill(table);
                    }                   
                    professorTable.DataSource = table;
                    professorTable.AllowUserToAddRows = false;
                    query.CommandText = "";
                }
            }
        }

        private void ProfessorTable_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                string val = professorTable.Rows[e.RowIndex].Cells[0].Value as string;
                professorName.Texts = val;
                statsProfName = val;
            }
        }

        private void SearchFeedbackButton_Click(object sender, EventArgs e)
        {
            MySqlCommand command = new MySqlCommand($"");
            if (viewStudentFeedback == true)
            {
                string course = string.IsNullOrWhiteSpace(studentCourseTarget.Texts) || studentCourseTarget.Texts.Contains("//") ? "%" : studentCourseTarget.Texts;
                string section = string.IsNullOrWhiteSpace(studentSectTarget.Texts) || studentSectTarget.Texts.Contains("//") ? "%" : studentSectTarget.Texts;
                string yrlevel = currentYearLevel.Text.Length == 0 ? "%" : currentYearLevel.Text;
                string schoolyr = string.IsNullOrWhiteSpace(studentSYTarget.Texts) || studentSYTarget.Texts.Contains("//") ? "%" : studentSYTarget.Texts;
                string semester = currentSemester.Text.Length == 0 ? "%" : currentSemester.Text;
                string profname = string.IsNullOrWhiteSpace(studentProfNameTarget.Texts) || studentProfNameTarget.Texts.Contains("//") ? "%" : studentProfNameTarget.Texts;
                StringBuilder sb = new StringBuilder($"SELECT stud_course as 'Student Course', stud_section as 'Student Section', stud_year as 'Student Year Level', stud_school_yr as 'Student School Year', stud_semester as 'Student Semester', prof_name as 'Professor Name', prof_subject as 'Professor Subject', feedback_score as 'Rating', feedback_question1, feedback_question2, responses as 'Responses'");
                if (viewCurrentFeedback == true) { sb.Append(" FROM students_feedback "); }
                else if (viewCurrentFeedback == false) { sb.Append(" FROM archived_students_feedback "); }
                sb.Append("WHERE stud_course LIKE CONCAT('%', @s_course, '%') AND stud_section LIKE CONCAT('%', @s_section, '%') AND stud_school_yr LIKE CONCAT('%', @s_schoolyr, '%')");
                if (currentYearLevel.Text != "All Year")
                {
                    sb.Append(" AND stud_year LIKE CONCAT('%', @s_yearlevel, '%')");
                    command.Parameters.AddWithValue("@s_yearlevel", yrlevel);
                }
                if (currentSemester.Text != "All Semester") 
                { 
                    sb.Append(" AND stud_semester LIKE CONCAT('%', @s_semester, '%')");
                    command.Parameters.AddWithValue("@s_semester", semester);
                }
                sb.Append(" AND prof_name LIKE CONCAT('%', @s_p_name, '%')");
                command.Parameters.AddWithValue("@s_course", course);
                command.Parameters.AddWithValue("@s_section", section);
                command.Parameters.AddWithValue("@s_schoolyr", schoolyr);
                command.Parameters.AddWithValue("@s_p_name", profname);
                command.CommandText = sb.ToString();
            }
            else if (viewStudentFeedback == false)
            {
                string schoolyr = string.IsNullOrWhiteSpace(profSYTarget.Texts) || profSYTarget.Texts.Contains("//") ? "%" : profSYTarget.Texts;
                string profname = string.IsNullOrWhiteSpace(profNameTarget.Texts) || profNameTarget.Texts.Contains("//") ? "%" : profNameTarget.Texts;
                string semester = string.IsNullOrWhiteSpace(semesterTarget.Text) ? "%" : semesterTarget.Text;
                string sub = string.IsNullOrWhiteSpace(profSubTarget.Texts) || profSubTarget.Texts.Contains("//") ? "%" : profSubTarget.Texts;
                StringBuilder sb = new StringBuilder($"SELECT prof_name as 'Professor Name', prof_subject as 'Professor Subject', prof_semester as 'Feedback Semester', prof_school_yr as 'Feedback School Year', prof_score as 'Rating', prof_feedbackamount as 'Feedback Amount', prof_q1_amount as 'Question 1 Response Amount', prof_q2_amount as 'Question 2 Response Amount'");
                if (viewCurrentFeedback == true) { sb.Append(" FROM professors_feedback "); }
                else if (viewCurrentFeedback == false) { sb.Append(" FROM archived_professors_feedback "); }
                sb.Append("WHERE prof_name LIKE CONCAT('%', @p_name, '%') ");
                if (semesterTarget.Text != "All Semester")
                {
                    sb.Append("AND prof_semester LIKE CONCAT('%', @p_sem, '%') ");
                    command.Parameters.AddWithValue("@p_sem", semester);
                }
                sb.Append("AND prof_school_yr LIKE CONCAT('%', @p_sy, '%') AND prof_subject LIKE CONCAT('%', @p_sub, '%')");
                command.Parameters.AddWithValue("@p_name", profname);
                
                command.Parameters.AddWithValue("@p_sy", schoolyr);
                command.Parameters.AddWithValue("@p_sub", sub);
                command.CommandText = sb.ToString();
            }
            LoadFeedback(command);
        }

        private void LoadFeedback(MySqlCommand query)
        {
            if (string.IsNullOrWhiteSpace(query.CommandText))
            {
                query.CommandText = $"SELECT stud_course as 'Student Course', stud_section as 'Student Section', stud_year as 'Student Year Level', stud_school_yr as 'Student School Year', stud_semester as 'Student Semester', prof_name as 'Professor Name', prof_subject as 'Professor Subject', feedback_score as 'Rating', feedback_question1, feedback_question2, responses as 'Responses' FROM students_feedback";
            }
            using (var connect = new MySqlConnection(cs))
            {
                using (query)
                {
                    query.Connection = connect;
                    connect.Open();
                    DataTable table = new DataTable();
                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(query))
                    {
                        adapter.Fill(table);
                    }
                    feedbackTable.DataSource = table;
                    feedbackTable.AllowUserToAddRows = false;
                    query.CommandText = "";
                }
            }
            // Set the header text to simulate the 'AS' keyword behavior
            if (feedbackTable.Columns.Contains("feedback_question1"))
            {
                feedbackTable.Columns["feedback_question1"].HeaderText = $"Question 1 Answer ({comment1Label.Text})";
            }
            if (feedbackTable.Columns.Contains("feedback_question2"))
            {
                feedbackTable.Columns["feedback_question2"].HeaderText = $"Question 2 Answer ({comment2Label.Text})";
            }         
        }

        private void FillProfInformationButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(professorName.Texts))
            {
                MessageBox.Show("Please ensure that the professor name is not blank.", "Fill information unsuccessful", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            using (var connect = new MySqlConnection(cs))
            {
                connect.Open();
                using (MySqlCommand command = new MySqlCommand($"SELECT * FROM professors WHERE prof_name = @professor_name", connect))
                {
                    command.Parameters.AddWithValue("@professor_name", professorName.Texts);
                    DataTable table = new DataTable();
                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(command))
                    {
                        adapter.Fill(table);
                    }  
                    if (table.Rows.Count <= 0)
                    {
                        string title1 = "No data found";
                        string message1 = "The professor does not exist in the database.";
                        MessageBoxButtons button = MessageBoxButtons.OK;
                        DialogResult result1 = MessageBox.Show(message1, title1, button);
                        return;
                    }
                    else
                    {
                        professorName.Texts = table.Rows[0][0].ToString();
                        prof1stYear1stSemCourses.Texts = table.Rows[0][1].ToString();
                        prof1stYear2ndSemCourses.Texts = table.Rows[0][2].ToString();
                        prof1stYear1stSemSections.Texts = table.Rows[0][3].ToString();
                        prof1stYear2ndSemSections.Texts = table.Rows[0][4].ToString();
                        prof2ndYear1stSemCourses.Texts = table.Rows[0][5].ToString();
                        prof2ndYear2ndSemCourses.Texts = table.Rows[0][6].ToString();
                        prof2ndYear1stSemSections.Texts = table.Rows[0][7].ToString();
                        prof2ndYear2ndSemSections.Texts = table.Rows[0][8].ToString();
                        prof3rdYear1stSemCourses.Texts = table.Rows[0][9].ToString();
                        prof3rdYear2ndSemCourses.Texts = table.Rows[0][10].ToString();
                        prof3rdYear1stSemSections.Texts = table.Rows[0][11].ToString();
                        prof3rdYear2ndSemSections.Texts = table.Rows[0][12].ToString();
                        prof4thYear1stSemCourses.Texts = table.Rows[0][13].ToString();
                        prof4thYear2ndSemCourses.Texts = table.Rows[0][14].ToString();
                        prof4thYear1stSemSections.Texts = table.Rows[0][15].ToString();
                        prof4thYear2ndSemSections.Texts = table.Rows[0][16].ToString();
                        newProfDepartment.Texts = table.Rows[0][17].ToString();
                        prof1stYr1stSemSubs.Texts = table.Rows[0][18].ToString();
                        prof1stYr2ndSemSubs.Texts = table.Rows[0][19].ToString();
                        prof2ndYr1stSemSubs.Texts = table.Rows[0][20].ToString();
                        prof2ndYr2ndSemSubs.Texts = table.Rows[0][21].ToString();
                        prof3rdYr1stSemSubs.Texts = table.Rows[0][22].ToString();
                        prof3rdYr2ndSemSubs.Texts = table.Rows[0][23].ToString();
                        prof4thYr1stSemSubs.Texts = table.Rows[0][24].ToString();
                        prof4thYr2ndSemSubs.Texts = table.Rows[0][25].ToString();
                    }
                }
            }
        }

        private void ClearProfInputButton_Click(object sender, EventArgs e)
        {
            professorName.Texts = "";
            newProfessorName.Texts = "";
            prof1stYear1stSemCourses.Texts = "";
            prof1stYear2ndSemCourses.Texts = "";
            prof1stYear1stSemSections.Texts = "";
            prof1stYear2ndSemSections.Texts = "";
            prof2ndYear1stSemCourses.Texts = "";
            prof2ndYear2ndSemCourses.Texts = "";
            prof2ndYear1stSemSections.Texts = "";
            prof2ndYear2ndSemSections.Texts = "";
            prof3rdYear1stSemCourses.Texts = "";
            prof3rdYear2ndSemCourses.Texts = "";
            prof3rdYear1stSemSections.Texts = "";
            prof3rdYear2ndSemSections.Texts = "";
            prof4thYear1stSemCourses.Texts = "";
            prof4thYear2ndSemCourses.Texts = "";
            prof4thYear1stSemSections.Texts = "";
            prof4thYear2ndSemSections.Texts = "";
            newProfDepartment.Texts = "";
            prof1stYr1stSemSubs.Texts = "";
            prof1stYr2ndSemSubs.Texts = "";
            prof2ndYr1stSemSubs.Texts = "";
            prof2ndYr2ndSemSubs.Texts = "";
            prof3rdYr1stSemSubs.Texts = "";
            prof3rdYr2ndSemSubs.Texts = "";
            prof4thYr1stSemSubs.Texts = "";
            prof4thYr2ndSemSubs.Texts = "";
            searchName.Texts = "";
            searchCourse.Texts = "";
            searchSubject.Texts = "";
            searchDepartment.Texts = "";
            searchProfSection.Texts = "";
        }

        private void ShowStepsCheckbox_CheckedChanged(object sender, EventArgs e)
        {
            if (showStepsCheckbox.Checked)
            {
                step1Label.Visible = true;
                step2Label.Visible = true;
                step3Label.Visible = true;
                step4Label.Visible = true;
                step5Label.Visible = true;
                step6Label.Visible = true;
                step7Label.Visible = true;
            }
            else
            {
                step1Label.Visible = false;
                step2Label.Visible = false;
                step3Label.Visible = false;
                step4Label.Visible = false;
                step5Label.Visible = false;
                step6Label.Visible = false;
                step7Label.Visible = false;
            }
        }

        private void SelectedProfessorTextbox_Enter(object sender, EventArgs e)
        {
            ActiveControl = step1Label;
        }

        private void SectionMenu_TextChanged(object sender, EventArgs e)
        {
            if (sectionMenu.Text.Length > 0) { sectionSelected = true; }
            if (semesterMenu.Text.Length > 0)
            {
                int sem = semesterMenu.Text == "2nd Semester" ? 2 : 1;
                int year = 1;
                switch (yearMenu.Text)
                {
                    case "2nd Year": { year = 2; break; }
                    case "3rd Year": { year = 3; break; }
                    case "4th Year": { year = 4; break; }
                }
                subjectMenu.Items.Clear();
                LoadVoteProfessors(coursesMenu.Text, year, sectionMenu.Text, sem);
                selectedProfessorTextbox.Text = "Selected professor";
                selectedProfessorTextbox.ForeColor = Color.Gray;
            }
        }

        private void ProfessorCoursesLabel_Click(object sender, EventArgs e)
        {
            if (professorsPanel.Controls.Contains(profCoursesPanel))
            {
                professorsPanel.Controls.Remove(profCoursesPanel);
                profCoursesLabel.Text = "Professor Courses Input (Expand)";
            }
            else
            {
                professorsPanel.Controls.Add(profCoursesPanel);
                professorsPanel.Controls.SetChildIndex(profCoursesPanel, professorsPanel.Controls.IndexOf(profCoursesLabel) + 1);
                profCoursesLabel.Text = "Professor Courses Input (Collapse)";
            }
        }

        private void ProfSubjectsLabel_Click(object sender, EventArgs e)
        {
            if (professorsPanel.Controls.Contains(profSubjectsPanel))
            {
                professorsPanel.Controls.Remove(profSubjectsPanel);
                profSubjectsLabel.Text = "Professor Subjects Input (Expand)";
            }
            else
            {
                professorsPanel.Controls.Add(profSubjectsPanel);
                professorsPanel.Controls.SetChildIndex(profSubjectsPanel, professorsPanel.Controls.IndexOf(profSubjectsLabel) + 1);
                profSubjectsLabel.Text = "Professor Subjects Input (Collapse)";
            }
        }

        private void ProfessorSectionsLabel_Click(object sender, EventArgs e)
        {
            if (professorsPanel.Controls.Contains(profSectionsPanel))
            {
                professorsPanel.Controls.Remove(profSectionsPanel);
                profSectionsLabel.Text = "Professor Sections Input (Expand)";
            }
            else
            {
                professorsPanel.Controls.Add(profSectionsPanel);
                professorsPanel.Controls.SetChildIndex(profSectionsPanel, professorsPanel.Controls.IndexOf(profSectionsLabel) + 1);
                profSectionsLabel.Text = "Professor Sections Input (Collapse)";
            }
        }

        private void ProfessorCoursesLabel_MouseEnter(object sender, EventArgs e) 
        { 
            isHovering = true;
            Label target = sender as Label;
            target.Cursor = Cursors.Hand;
        }

        private void ProfessorCoursesLabel_MouseMove(object sender, MouseEventArgs e)
        {
            if (!isHovering) 
            { 
                isHovering = true;
                Label target = sender as Label;
                target.Cursor = Cursors.Hand;
            }
        }

        private void ProfessorCoursesLabel_MouseLeave(object sender, EventArgs e) 
        { 
            isHovering = false;
            Label target = sender as Label;
            target.Cursor = Cursors.Default;
        }

        private void ProfessorCoursesLabel_MouseDown(object sender, MouseEventArgs e)
        {
            isHovering = false;
            Label target = sender as Label;
            target.Cursor = Cursors.Default;
        }

        private void CourseSectionsLabel_MouseDown(object sender, MouseEventArgs e)
        {
            if (coursesPanel.Controls.Contains(courseSectionsPanel))
            {
                coursesPanel.Controls.Remove(courseSectionsPanel);
                courseSectionsLabel.Text = "Course Sections Input (Expand)";
            }
            else
            {
                coursesPanel.Controls.Add(courseSectionsPanel);
                coursesPanel.Controls.SetChildIndex(courseSectionsPanel, coursesPanel.Controls.IndexOf(courseSectionsLabel) + 1);
                courseSectionsLabel.Text = "Course Sections Input (Collapse)";
            }
        }

        private void CoursesMenu_TextChanged(object sender, EventArgs e)
        {
            sectionSelected = false;
            subjectSelected = false;
            sectionMenu.Items.Clear();
            subjectMenu.Items.Clear();
            if (yearMenu.Text.Length > 0 && semesterMenu.Text.Length > 0)
            {
                LoadSectionsToBox();
            }
        }

        private void YearMenu_TextChanged(object sender, EventArgs e)
        {
            sectionMenu.Items.Clear();
            subjectMenu.Items.Clear();
            sectionSelected = false;
            subjectSelected = false;
            if (semesterMenu.Text.Length > 0) { LoadSectionsToBox(); }
        }

        private void LoadSectionsToBox()
        {
            int yearLevel = 1;
            if (yearMenu.Text.Length == 0 || coursesMenu.Text.Length == 0) { return; }
            switch (yearMenu.Text)
            {
                case "1st Year": { yearLevel = 1; break; }
                case "2nd Year": { yearLevel = 2; break; }
                case "3rd Year": { yearLevel = 3; break; }
                case "4th Year": { yearLevel = 4; break; }
            }
            int sem = semesterMenu.Text == "2nd Semester" ? 2 : 1;
            using (var connect = new MySqlConnection(cs))
            {
                connect.Open();
                StringBuilder sb = new StringBuilder($"SELECT ");
                switch (yearLevel)
                {
                    case 1: 
                        switch (sem)
                        {
                            case 1:
                                sb.Append("course_1styr_1stsem_section ");
                                break;
                            case 2:
                                sb.Append("course_1styr_2ndsem_section ");
                                break;
                        }
                        break;
                    case 2: 
                        switch (sem)
                        {
                            case 1:
                                sb.Append("course_2ndyr_1stsem_section ");
                                break;
                            case 2:
                                sb.Append("course_2ndyr_2ndsem_section ");
                                break;
                        }
                        break; 
                    case 3: 
                        switch (sem)
                        {
                            case 1:
                                sb.Append("course_3rdyr_1stsem_section ");
                                break;
                            case 2:
                                sb.Append("course_3rdyr_2ndsem_section ");
                                break;
                        }
                        break;
                    case 4: 
                        switch (sem)
                        {
                            case 1:
                                sb.Append("course_4thyr_1stsem_section ");
                                break;
                            case 2:
                                sb.Append("course_4thyr_1stsem_section ");
                                break;
                        }
                        break;
                }
                sb.Append("FROM courses where course_abbre = @c_abbre");
                using (MySqlCommand command = new MySqlCommand(sb.ToString(), connect))
                {
                    command.Parameters.AddWithValue("@c_abbre", coursesMenu.Text);
                    sectionMenu.Items.Clear();

                    DataTable table = new DataTable();
                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(command))
                    {
                        adapter.Fill(table);
                    }

                    string section = table.Rows[0][0].ToString();
                    string[] sectionsArray = section.Split(new[] { ", " }, StringSplitOptions.RemoveEmptyEntries);
                    List<string> sectionsList = sectionsArray.ToList();

                    int size = sectionsList.Count;
                    int i = 0;
                    while (i < size)
                    {
                        if (sectionsList[i] == "N/A")
                        {
                            int last_index = size - 1;
                            if (i != last_index)
                            {
                                string temp = sectionsList[last_index];
                                sectionsList[last_index] = sectionsList[i];
                                sectionsList[i] = temp;
                            }
                            sectionsList.RemoveAt(last_index);
                            --size;
                            continue;
                        }
                        ++i;
                    }
                    selectedProfessorTextbox.Text = "Selected professor";
                    selectedProfessorTextbox.ForeColor = Color.Gray;
                    subjectMenu.Items.Clear();
                    if (sectionsList.Count == 0)
                    {
                        sectionSelected = true;
                        LoadVoteProfessors(coursesMenu.Text, yearLevel, "", sem); 
                        return;
                    }
                    for (i = 0; i < sectionsList.Count; ++i)
                    {
                        sectionMenu.Items.Add(sectionsList[i]);
                    }
                    sectionMenu.SelectedIndex = 0;
                }
            }
        }

        private void SelectProfessorButton_Click(object sender, EventArgs e)
        {
            if (coursesMenu.Text.Length == 0 || subjectSelected == false || sectionSelected == false || 
                yearMenu.Text.Length == 0 || semesterMenu.Text.Length == 0 || selectedProfessorTextbox.Text.Length == 0)
            {
                MessageBox.Show("Please ensure that a professor has been selected, and all necessary details are provided.", "Incomplete details", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            CleanFeedbackForm();
            studentDashboardPanel.Visible = false;
            FlowLayoutPanel formPanel = questionFormPanel;
            this.Controls.Add(formPanel);
            formPanel.Visible = true;
            formPanel.Location = new Point(320, 30);
            formPanel.Size = new Size(824, 580);
            Panel panel = formPanel.Controls["questionFormButtonsPanel"] as Panel;
            if (panel != null)
            {
                foreach (Button button in panel.Controls)
                {
                    button.Enabled = true;
                }
            }
            loginMenuButton.Enabled = false;
            dashboardButton.Enabled = false;
            professorButton.Enabled = false;
            manageFeedbacksButton.Enabled = false;
            manageCoursesButton.Enabled = false;
            manageSubjectsButton.Enabled = false;
            manageFormButton.Enabled = false;
            formHelpButton.Enabled = false;
        }

        private void LoadCoursesToBox()
        {
            using (var connect = new MySqlConnection(cs))
            {
                connect.Open();
                using (MySqlCommand command = new MySqlCommand($"SELECT course_abbre FROM courses", connect))
                {
                    DataTable table = new DataTable();
                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(command))
                    {
                        adapter.Fill(table);
                    }                       
                    coursesMenu.Items.Clear();
                    foreach (DataRow row in table.Rows)
                    {
                        coursesMenu.Items.Add(row[0].ToString());
                    }
                }
            }
        }

        private void LoadSubjectsToBox(string prof_name, int year, int sem, string course)
        {
            string str_sem = semesterMenu.Text == "2nd Semester" ? "2" : "1";
            string str_year = "1";
            using (var connect = new MySqlConnection(cs))
            {
                connect.Open();
                StringBuilder sb = new StringBuilder($"SELECT ");
                using (MySqlCommand command = new MySqlCommand($"", connect))
                {
                    command.Parameters.AddWithValue("@professor_name", prof_name);
                    switch (year)
                    {
                        case 1:
                            {
                                switch (sem)
                                {
                                    case 1: { sb.Append("prof_1styr_1stsem_subs "); break; }
                                    case 2: { sb.Append("prof_1styr_2ndsem_subs "); break; }
                                }
                                str_year = "1";
                                break;
                            }
                        case 2:
                            {
                                switch (sem)
                                {
                                    case 1: { sb.Append("prof_2ndyr_1stsem_subs "); break; }
                                    case 2: { sb.Append("prof_2ndyr_2ndsem_subs "); break; }
                                }
                                str_year = "2";
                                break;
                            }
                        case 3:
                            {
                                switch (sem)
                                {
                                    case 1: { sb.Append("prof_3rdyr_1stsem_subs "); break; }
                                    case 2: { sb.Append("prof_3rdyr_2ndsem_subs "); break; }
                                }
                                str_year = "3";
                                break;
                            }
                        case 4:
                            {
                                switch (sem)
                                {
                                    case 1: { sb.Append("prof_4thyr_1stsem_subs "); break; }
                                    case 2: { sb.Append("prof_4thyr_2ndsem_subs "); break; }
                                }
                                str_year = "4";
                                break;
                            }
                    }
                    sb.Append("FROM professors WHERE prof_name = @professor_name");
                    command.CommandText = sb.ToString();
                    DataTable table = new DataTable();
                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(command))
                    {
                        adapter.Fill(table);
                    }
                    if (table.Rows.Count == 0)
                    {
                        MessageBox.Show("The professor does not have subjects under the specified course, year, and section.", "No subjects", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                    string subs = table.Rows[0][0].ToString();
                    string[] subsArray = subs.Split(new[] { ", " }, StringSplitOptions.RemoveEmptyEntries);
                    List<string> listArr = subsArray.ToList();
                    int i = 0, size = listArr.Count;
                    while (i < size)
                    {
                        if (listArr[i] == "N/A")
                        {
                            string temp = listArr[size - 1];
                            listArr[size - 1] = listArr[i];
                            listArr[i] = temp;
                            listArr.RemoveAt(size - 1);
                            --size;
                            continue;
                        }
                        ++i;
                    }
                    if (listArr.Count == 1)
                    {
                        subjectMenu.Items.Add(subsArray[0]);
                        subjectMenu.Text = subsArray[0];
                        subjectSelected = true;
                    }
                    else
                    {
                        StringBuilder temp = new StringBuilder();
                        temp.Append("SELECT subject_yearlevel, subject_semester, subject_courses FROM subjects WHERE subject_name = @sub_name");
                        command.CommandText = temp.ToString();
                        for (i = 0; i < subsArray.Length; i++)
                        {
                            string target = subsArray[i];
                            command.Parameters.Clear();
                            command.Parameters.AddWithValue("@sub_name", target);

                            using (MySqlDataReader reader = command.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    string yr = reader[0]?.ToString();
                                    string cur_sem = reader[1]?.ToString();
                                    string courses = reader[2]?.ToString();

                                    if (yr.Contains(str_year) && cur_sem.Contains(str_sem) && courses.Contains(course))
                                    {
                                        subjectMenu.Items.Add(target);
                                    }
                                }
                            }
                        }
                        if (subjectMenu.Items.Count == 1)
                        {
                            subjectMenu.SelectedIndex = 0;
                            subjectSelected = true;
                        }
                    }
                }
            }
        }

        private void ProfessorsData_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            string name = "";
            if (e.RowIndex >= 0) { name = professorsData.Rows[e.RowIndex].Cells[0].Value as string; }
            else { return; }
            if (string.IsNullOrWhiteSpace(yearMenu.Text))
            {
                MessageBox.Show("Please ensure that the year level is not blank.", "Blank year level", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(semesterMenu.Text))
            {
                MessageBox.Show("Please ensure that the semester is not blank.", "Blank semester", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(coursesMenu.Text))
            {
                MessageBox.Show("Please ensure that the courses is not blank.", "Blank courses", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            selectedProfName = name;
            selectedProfessorTextbox.Text = "Selected Professor: " + name;
            selectedProfessorTextbox.ForeColor = Color.Black;
            int yearlvl = 0, sem = 0;
            switch (yearMenu.Text)
            {
                case "1st Year": { yearlvl = 1; break; }
                case "2nd Year": { yearlvl = 2; break; }
                case "3rd Year": { yearlvl = 3; break; }
                case "4th Year": { yearlvl = 4; break; }
            }
            switch (semesterMenu.Text)
            {
                case "1st Semester": { sem = 1; break; }
                case "2nd Semester": { sem = 2; break; }
            }
            subjectMenu.Items.Clear();
            LoadSubjectsToBox(name, yearlvl, sem, coursesMenu.Text);
        }

        private double CustomRound(double value)
        {
            double roundedValue = Math.Round(value, 1, MidpointRounding.ToEven);
            return roundedValue;
        }

        private void SubmitFormButton_Click(object sender, EventArgs e)
        {
            double score = 0, min_original = 0.0, max_original = 0.0, cur_score = 0.0;

            foreach (Control control in questionFormPanel.Controls)
            {
                if (control is FlowLayoutPanel flowpanel)
                {
                    StarRating rating = flowpanel.Controls[1] as StarRating;
                    if (rating != null)
                    {
                        if (rating.SelectedStar == 0)
                        {
                            MessageBox.Show("Please ensure that all questions have an answer", "Blank answer", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                            return;
                        }
                        max_original += 5.0;
                        cur_score += rating.SelectedStar;
                        min_original += 1.0;
                    }
                    
                }
            }
            score = 1.0 + ((cur_score - min_original) / (max_original - min_original)) * (5.0 - 1.0);
            double final_score = CustomRound(score);  // Needs confirmation

            int currentYear = DateTime.Now.Year;
            int nextYear = currentYear + 1;
            int previousYear = currentYear - 1;

            string currentYearStr = currentYear.ToString();
            string nextYearString = nextYear.ToString();
            string previousYearString = previousYear.ToString();
            StringBuilder sb = new StringBuilder();

            int sem = semesterMenu.Text == "2nd Semester" ? 2 : 1;

            switch (semesterMenu.Text)
            {
                case "1st Semester": 
                {
                    sb.Append(currentYearStr);
                    sb.Append(" - ");
                    sb.Append(nextYearString);
                    break; 
                }
                case "2nd Semester": 
                { 
                    sb.Append(previousYearString);
                    sb.Append(" - ");
                    sb.Append(currentYearStr);
                    break; 
                }
            }
            
            string final_year = sb.ToString();
            string section = !string.IsNullOrWhiteSpace(sectionMenu.Text) ? sectionMenu.Text : "N/A";
            string mostlikedcomment = !string.IsNullOrWhiteSpace(comment1Box.Texts) ? comment1Box.Texts : "N/A";
            string additionalcomment = !string.IsNullOrWhiteSpace(comment2Box.Texts) ? comment2Box.Texts : "N/A";
            int mostlikedCommentAmount = !string.IsNullOrWhiteSpace(comment1Box.Texts) ? 1 : 0;
            int additionalCommentAmount = !string.IsNullOrWhiteSpace(comment2Box.Texts) ? 1 : 0;

            using (var connect = new MySqlConnection(cs))
            {
                connect.Open();
                using (var command = new MySqlCommand($"INSERT INTO students_feedback VALUES(@s_course, @s_section, @s_year, @s_school_yr, @s_sem, @p_name, @p_sub, @fb_score, @mostliked_txt, @additional_txt, @response);", connect))
                {
                    command.Parameters.AddWithValue("@s_course", coursesMenu.Text);
                    command.Parameters.AddWithValue("@s_section", section);
                    command.Parameters.AddWithValue("@s_year", yearMenu.Text);
                    command.Parameters.AddWithValue("@s_school_yr", final_year);
                    command.Parameters.AddWithValue("@s_sem", sem);
                    command.Parameters.AddWithValue("@p_name", selectedProfName);
                    command.Parameters.AddWithValue("@p_sub", subjectMenu.Text);
                    command.Parameters.AddWithValue("@fb_score", final_score);
                    command.Parameters.AddWithValue("@mostliked_txt", mostlikedcomment);
                    command.Parameters.AddWithValue("@additional_txt", additionalcomment);
                    command.Parameters.AddWithValue("@response", FeedbackResponses());
                    command.ExecuteNonQuery();
                }
                using (var command = new MySqlCommand($"SELECT EXISTS (SELECT 1 from professors_feedback WHERE prof_name = @p_name AND prof_semester = @p_sem AND prof_school_yr = @p_sy AND prof_subject = @p_sub LIMIT 1)", connect))
                {
                    command.Parameters.AddWithValue("@p_name", selectedProfName);
                    command.Parameters.AddWithValue("@p_sem", sem);
                    command.Parameters.AddWithValue("@p_sy", final_year);
                    command.Parameters.AddWithValue("@p_sub", subjectMenu.Text);
                    int result = Convert.ToInt32(command.ExecuteScalar());
                    if (result == 0)
                    {
                        command.CommandText = $"INSERT INTO professors_feedback VALUES(@p_name, @p_sem, @p_sy, @p_sub, @p_score, @p_count, @p_most, @p_add)";
                        command.Parameters.AddWithValue("@p_score", final_score);
                        command.Parameters.AddWithValue("@p_count", 1);
                        command.Parameters.AddWithValue("@p_most", mostlikedCommentAmount);
                        command.Parameters.AddWithValue("@p_add", additionalCommentAmount);
                        command.ExecuteNonQuery();
                    }
                    else
                    {
                        command.CommandText = $"SELECT prof_score, prof_feedbackamount, prof_q1_amount, prof_q2_amount FROM professors_feedback WHERE prof_name = @p_name AND prof_semester = @p_sem AND prof_school_yr = @p_sy AND prof_subject = @p_sub LIMIT 1";
                        DataTable table = new DataTable();
                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(command))
                        {
                            adapter.Fill(table);
                        }
                        double current_score = Convert.ToInt32(table.Rows[0][0]);
                        int cur_feedback_count = Convert.ToInt32(table.Rows[0][1]);
                        int cur_q1_count = Convert.ToInt32(table.Rows[0][2]);
                        int cur_q2_count = Convert.ToInt32(table.Rows[0][3]);
                        current_score += final_score;
                        cur_feedback_count += 1;
                        cur_q1_count += mostlikedCommentAmount;
                        cur_q2_count += additionalCommentAmount;
                        command.CommandText = $"UPDATE professors_feedback SET prof_score = @p_score, prof_feedbackamount = @p_count, prof_q1_amount = @p_q1, prof_q2_amount = @p_q2 WHERE prof_name = @p_name AND prof_semester = @p_sem AND prof_school_yr = @p_sy AND prof_subject = @p_sub LIMIT 1";
                        command.Parameters.AddWithValue("@p_score", current_score);
                        command.Parameters.AddWithValue("@p_count", cur_feedback_count);
                        command.Parameters.AddWithValue("@p_q1", cur_q1_count);
                        command.Parameters.AddWithValue("@p_q2", cur_q2_count);
                        command.ExecuteNonQuery();
                    }
                }
            }
            MessageBox.Show("Your feedback has been submitted, thank you for your time.", "Feedback received", MessageBoxButtons.OK, MessageBoxIcon.Information);
            subjectSelected = false;
            subjectMenu.SelectedIndex = -1;
            CloseForm();
            return;
        }

        private void CleanFeedbackForm()
        {
            questionFormPanel.AutoScrollPosition = new Point(0, 0);
            foreach (Control control in questionFormPanel.Controls)
            {
                if (control is Panel panel)
                {
                    foreach (Control item in panel.Controls)
                    {
                        ModernTextBox textbox = item as ModernTextBox;
                        if (textbox != null)
                        {
                            textbox.Texts = "";
                        }
                    }
                }
                if (control is FlowLayoutPanel flowpanel)
                {
                    StarRating rating = flowpanel.Controls[1] as StarRating;
                    if (rating != null)
                    {
                        rating.SelectedStar = 0;
                    }
                }
            }
        }

        private void CloseForm()
        {
            loginMenuButton.Enabled = true;
            dashboardButton.Enabled = true;
            professorButton.Enabled = true;
            if (loginMode == 2)
            {
                manageFeedbacksButton.Enabled = true;
                manageCoursesButton.Enabled = true;
                manageFormButton.Enabled = true;
                manageSubjectsButton.Enabled = true;
            }
            submitFormButton.Enabled = false;
            closeFormButton.Enabled = false;
            this.Controls.Remove(questionFormPanel);
            editQuestionPanel.Controls.Add(questionFormPanel);
            questionFormPanel.Size = new Size(848, 372);
            questionFormPanel.Location = new Point(4, 239);
            studentDashboardPanel.Visible = true;
            CleanFeedbackForm();
        }

        private string FeedbackResponses()
        {
            StringBuilder response = new StringBuilder();
            StringBuilder file_name = new StringBuilder();
            response.Append("Course: ");
            response.Append(coursesMenu.Text);
            file_name.Append(coursesMenu.Text);
            file_name.Append("-");
            if (!string.IsNullOrWhiteSpace(sectionMenu.Text))
            {
                file_name.Append(sectionMenu.Text);
                file_name.Append("-");
            }
            file_name.Append(yearMenu.Text);
            response.Append("\nSection: ");
            response.Append(sectionMenu.Text);
            response.Append("\nYear: ");
            response.Append(yearMenu.Text);
            response.Append("\nSemester: ");
            response.Append(semesterMenu.Text);
            response.Append("\nStudent Responses\n");
            foreach (Control control in questionFormPanel.Controls)
            {
                if (control is FlowLayoutPanel panel)
                {
                    Label question = panel.Controls[0] as Label;
                    string questionText = question.Text;
                    int score = 0;
                    StarRating rating = panel.Controls[1] as StarRating;
                    if (rating != null)
                    {
                        score = rating.SelectedStar;
                    }
                    response.Append(questionText);
                    response.Append(": ");
                    response.Append(score.ToString());
                    string word = score > 1 ? " stars" : " star";
                    response.Append(word);
                    response.Append("\n");
                }
            }
            SaveFeedbackForPrinting(response.ToString(), file_name.ToString());
            return response.ToString();
        }

        private void CloseFormButton_Click(object sender, EventArgs e)
        {
            string title2 = "Close form confirmation";
            string message2 = "Are you sure you want to close this form? You will lose all your feedback answers.";
            MessageBoxButtons button2 = MessageBoxButtons.YesNo;
            DialogResult answer = MessageBox.Show(message2, title2, button2, MessageBoxIcon.Question);
            if (answer == DialogResult.Yes)
            {
                CloseForm();
            }
        }

        private void SemesterMenu_TextChanged(object sender, EventArgs e)
        {
            sectionSelected = false;
            subjectSelected = false;
            subjectMenu.Items.Clear();
            sectionMenu.Items.Clear();
            if (yearMenu.Text.Length > 0) { LoadSectionsToBox(); }
        }

        private void LoadVoteProfessors(string course, int year, string section, int sem)
        {
            if (section.Length == 0 || section.Contains("\\")) { section = "%"; }
            using (var connect = new MySqlConnection(cs))
            {
                connect.Open();
                StringBuilder sb = new StringBuilder();
                sb.Append($"SELECT prof_name as 'Professor Name' FROM professors WHERE ");
                switch (year)
                {
                    case 1:
                        {
                            switch (sem)
                            {
                                case 1:
                                {
                                    sb.Append("prof_1styear_1stsem_courses LIKE CONCAT('%', @prof_course, '%') AND prof_1styear_1stsem_sections LIKE CONCAT('%', @prof_section, '%')");
                                    break;
                                }
                                case 2:
                                {
                                    sb.Append("prof_1styear_2ndsem_courses LIKE CONCAT('%', @prof_course, '%') AND prof_1styear_2ndsem_sections LIKE CONCAT('%', @prof_section, '%')");
                                    break;
                                }
                            }
                            break;
                        }
                    case 2:
                        {
                            switch (sem)
                            {
                                case 1:
                                {
                                    sb.Append("prof_2ndyear_1stsem_courses LIKE CONCAT('%', @prof_course, '%') AND prof_2ndyear_1stsem_sections LIKE CONCAT('%', @prof_section, '%')");
                                    break;
                                }
                                case 2:
                                {
                                    sb.Append("prof_2ndyear_2ndsem_courses LIKE CONCAT('%', @prof_course, '%') AND prof_2ndyear_2ndsem_sections LIKE CONCAT('%', @prof_section, '%')");
                                    break;
                                }
                            }
                            break;
                        }
                    case 3:
                        {
                            switch (sem)
                            {
                                case 1:
                                {
                                    sb.Append("prof_3rdyear_1stsem_courses LIKE CONCAT('%', @prof_course, '%') AND prof_3rdyear_1stsem_sections LIKE CONCAT('%', @prof_section, '%')");
                                    break;
                                }
                                case 2:
                                {
                                    sb.Append("prof_3rdyear_2ndsem_courses LIKE CONCAT('%', @prof_course, '%') AND prof_3rdyear_2ndsem_sections LIKE CONCAT('%', @prof_section, '%')");
                                    break;
                                }
                            }
                            break;
                        }
                    case 4:
                        {
                            switch (sem)
                            {
                                case 1:
                                {
                                    sb.Append("prof_4thyear_1stsem_courses LIKE CONCAT('%', @prof_course, '%') AND prof_4thyear_1stsem_sections LIKE CONCAT('%', @prof_section, '%')");
                                    break;
                                }
                                case 2:
                                {
                                    sb.Append("prof_4thyear_2ndsem_courses LIKE CONCAT('%', @prof_course, '%') AND prof_4thyear_2ndsem_sections LIKE CONCAT('%', @prof_section, '%')");
                                    break;
                                }
                            }
                            break;
                        }
                }
                using (var command = new MySqlCommand(sb.ToString(), connect))
                {
                    command.Parameters.AddWithValue("@prof_course", course);
                    command.Parameters.AddWithValue("@prof_section", section);
                    DataTable table = new DataTable();
                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(command))
                    {
                        adapter.Fill(table);
                    }
                    professorsData.DataSource = table;
                    professorsData.AllowUserToAddRows = false;
                }
            }
        }

        private void StatsYearMenu_TextChanged(object sender, EventArgs e)
        {
            if (statsSemesterMenu.Text.Length > 0) 
            { 
                LoadStatistics();
                LoadComments();
                LoadProfSubjectsToBox();
            }
        }

        private void StatsSemesterMenu_TextChanged(object sender, EventArgs e)
        {
            statsYearMenu.Items.Clear();
            LoadSchoolYear();
            statsProfSubjectMenu.Items.Clear();
        }

        private void ViewArchiveStatsData_CheckedChanged(object sender, EventArgs e)
        {
            viewCurrentStatsData.CheckedChanged -= ViewCurrentStatsData_CheckedChanged;
            viewCurrentStats = false;
            viewCurrentStatsData.Checked = !viewArchivedStatsData.Checked;
            LoadSchoolYear();
            viewCurrentStatsData.CheckedChanged += ViewCurrentStatsData_CheckedChanged;
        }

        private void ChangeQuestionButton_Click(object sender, EventArgs e)
        {
            string question = "";
            if (questionNum == 1)
            {   
                foreach (Control control in firstCommentPanel.Controls)
                {
                    if (control is Label label)
                    {
                        question = label.Text;
                        break;
                    }
                }
                commentQuestionLabel.Text = question;
                ++questionNum;
            }
            else if (questionNum == 2)
            {
                foreach (Control control in secondCommentPanel.Controls)
                {
                    if (control is Label label)
                    {
                        question = label.Text;
                        break;
                    }
                }
                commentQuestionLabel.Text = question;
                questionNum = 1;
            }
            else { questionNum = 1; }
            LoadComments();
        }

        private void ReturnToProfPanel_Click(object sender, EventArgs e)
        {
            professorStatisticsPanel.Visible = false;
            if (openedFromMenu) { adminDashboardPanel.Visible = true; }
            else { professorsPanel.Visible = true; }
        }

        private void SaveFeedbackForPrinting(string feedback, string stud_detail)
        {
            StringBuilder fileName = new StringBuilder();
            fileName.Append(stud_detail);
            fileName.Append($"_Feedback_{DateTime.Now:yyyyMMdd_HHmmss_fff}.txt");
            File.WriteAllText(fileName.ToString(), feedback);
        }

        private void FormHelpButton_Click(object sender, EventArgs e)
        {
            professorStatisticsPanel.Visible = false;
            studentDashboardPanel.Visible = false;
            professorsPanel.Visible = false;
            coursesPanel.Visible = false;
            editQuestionPanel.Visible = false;
            studentsFeedbackPanel.Visible = false;
            loginAdminPanel.Visible = false;
            adminDashboardPanel.Visible = false;
            openedFromMenu = false;
            manageSubjectPanel.Visible = false;
        }

        private void SubjectMenu_TextChanged(object sender, EventArgs e)
        {
            if (subjectMenu.Text.Length > 0) { subjectSelected = true; }
        }

        private void ProfCategoryMenu_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (topTenYearMenu.Text.Length > 0 && topTenSemesterMenu.Text.Length > 0) { LoadTopProfessors(); }
        }

        private void TopTenSemesterMenu_TextChanged(object sender, EventArgs e) { LoadYearToBox(); }

        private void TopTenProfessorsTable_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) 
            {
                statsProfName = topTenProfessorsTable.Rows[e.RowIndex].Cells[0].Value as string;
                professorStatisticsPanel.Visible = true;
                adminDashboardPanel.Visible = false;
                openedFromMenu = true;
                LoadComments();
                LoadProfPieChart();
            }
        }

        private void TopTenYearMenu_TextChanged(object sender, EventArgs e)
        {
            if (topTenSemesterMenu.Text.Length > 0) { LoadTopProfessors(); }
        }

        private void LoadTopProfessors()
        {
            if (profCategoryMenu.Text.Length == 0)  { return; }
            MySqlCommand query = new MySqlCommand();
            StringBuilder sb = new StringBuilder();
            DataTable table = new DataTable();
            sb.Append($"SELECT prof_name AS 'Professor Name', prof_subject AS 'Professor Subject'");
            int sem = topTenSemesterMenu.Text == "2nd Semester" ? 2 : 1;
            bool scoreData = false;
            switch (profCategoryMenu.SelectedIndex)
            {
                case 0:
                case 1:
                    sb.Append(", prof_score AS 'Professor Score', prof_feedbackamount as 'Professor Feedback Received' FROM ");
                    scoreData = true;
                    break;
                case 2:
                case 3:
                    sb.Append(", prof_feedbackamount AS 'Professor Feedback Received' FROM ");
                    break;
                case 4:
                    sb.Append(", prof_q1_amount FROM ");
                    break;
                case 5:
                    sb.Append(", prof_q2_amount FROM ");
                    break;
            }

            if (viewCurrentTop == true) { sb.Append("professors_feedback "); }
            else { sb.Append("archived_professors_feedback "); }
            if (topTenYearMenu.Text.Length > 0 || topTenSemesterMenu.Text.Length > 0)
            {
                bool append = false, whereAppended = false;
                if (topTenYearMenu.Text != "All Year")
                {
                    if (!whereAppended) { sb.Append("WHERE "); whereAppended = true; }
                    sb.Append("prof_school_yr = @sy ");
                    query.Parameters.AddWithValue("@sy", topTenYearMenu.Text);
                    append = true;
                }
                if (topTenSemesterMenu.Text != "All Semester")
                {
                    if (!whereAppended) { sb.Append("WHERE "); whereAppended = true; }
                    if (append) { sb.Append("AND "); }
                    sb.Append("prof_semester = @sem ");
                    query.Parameters.AddWithValue("@sem", sem);
                }
            }
            sb.Append("ORDER BY ");
            switch (profCategoryMenu.SelectedIndex)
            {
                case 0:
                    sb.Append("prof_score DESC");
                    break;
                case 1:
                    sb.Append("prof_score");
                    break;
                case 2:
                    sb.Append("prof_feedbackamount DESC");
                    break;
                case 3:
                    sb.Append("prof_feedbackamount");
                    break;
                case 4:
                    sb.Append("prof_q1_amount DESC");
                    break;
                case 5:
                    sb.Append("prof_q2_amount DESC");
                    break;
            }
            sb.Append(" LIMIT @num");
            query.CommandText = sb.ToString();
            query.Parameters.AddWithValue("@num", Convert.ToInt32(topNMenu.Text));
            using (var connect = new MySqlConnection(cs))
            {
                connect.Open();
                using (query)
                {
                    query.Connection = connect;
                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(query))
                    {
                        adapter.Fill(table);
                    }
                    topTenProfessorsTable.DataSource = table;
                }
            }

            if (scoreData)
            {
                foreach (DataRow row in table.Rows)
                {
                    double cur_score = Convert.ToDouble(row[2]), cur_feedback_amount = Convert.ToDouble(row[3]);
                    double max_score_possible = cur_feedback_amount * 5.0;
                    row[2] = CustomRound(1.0 + ((cur_score) / max_score_possible) * (5.0 - 1.0));
                }
            }

            topTenChart.Series.Clear();
            Series feedbackSeries = new Series("TopNProfessor")
            {
                ChartType = SeriesChartType.Bar,
                XValueType = ChartValueType.String,
                YValueType = ChartValueType.Double
            };

            foreach (DataRow row in table.Rows)
            {
                sb = new StringBuilder();
                sb.Append(row[0]);
                sb.Append("\n(");
                sb.Append(row[1]);
                sb.Append(')');
                feedbackSeries.Points.AddXY(sb.ToString(), row[2]);
            }
            topTenChart.Series.Add(feedbackSeries);
            topTenChart.Legends.Clear();

            foreach (var point in feedbackSeries.Points)
            {
                point.Color = ColorCode(point.YValues[0]);
            }
            string title = $"Top {topNMenu.Text} (Professor and Subject) by {profCategoryMenu.Text}";
            topTenChart.Titles[0].Text = title;

            if (topTenProfessorsTable.Columns.Contains("prof_q1_amount"))
            {
                topTenProfessorsTable.Columns["prof_q1_amount"].HeaderText = $"Question 1 Answer Amount ({comment1Label.Text})";
            }
            if (topTenProfessorsTable.Columns.Contains("prof_q2_amount"))
            {
                topTenProfessorsTable.Columns["prof_q2_amount"].HeaderText = $"Question 2 Answer Amount ({comment2Label.Text})";
            }
        }

        private void CurrentTopTen_CheckedChanged(object sender, EventArgs e)
        {
            archiveTopTen.CheckedChanged -= ArchiveTopTen_CheckedChanged;
            viewCurrentTop = true;
            LoadYearToBox();
            archiveTopTen.Checked = !currentTopTen.Checked;
            archiveTopTen.CheckedChanged += ArchiveTopTen_CheckedChanged;
        }

        private void ArchiveTopTen_CheckedChanged(object sender, EventArgs e)
        {
            currentTopTen.CheckedChanged -= CurrentTopTen_CheckedChanged;
            viewCurrentTop = false;
            LoadYearToBox();
            currentTopTen.Checked = !archiveTopTen.Checked;
            currentTopTen.CheckedChanged += CurrentTopTen_CheckedChanged;
        }

        private void TopNMenu_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (topTenSemesterMenu.Text.Length > 0 && topTenYearMenu.Text.Length > 0) { LoadTopProfessors(); }
        }

        private void TopTenChart_Paint(object sender, PaintEventArgs e)
        {
            // Create a rounded rectangle path with the chart's bounds
            Chart target = sender as Chart;
            Rectangle chartRect = target.ClientRectangle;
            int cornerRadius = 20; // Adjust the radius of the corners
            using (GraphicsPath path = GetRoundPath(chartRect, cornerRadius))
            {
                // Set the region to this path to clip the chart's drawing area
                target.Region = new Region(path);

                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                // Fill the background with a color
                using (Brush brush = new SolidBrush(Color.Transparent)) // You can change the color here
                {
                    e.Graphics.FillPath(brush, path);
                }

                // Optional: Draw the border around the rounded chart
                using (Pen pen = new Pen(Color.White, 5)) // Adjust border color and width as needed
                {
                    e.Graphics.DrawPath(pen, path);
                }
            }
        }

        private void UpdateOverallChart()
        {
            overallChart.Series["overallChartSeries"].Points.Clear();
            var command = new MySqlCommand("");
            double excel = 0.0, good = 0.0, average = 0.0, poor = 0.0;
            int sem = overStudSemester.Text == "2nd Semester" ? 2 : 1;
            StringBuilder sb = new StringBuilder();
            sb.Append($"SELECT feedback_score FROM ");
            if (viewCurrentOverall) { sb.Append("students_feedback "); }
            else { sb.Append("archived_students_feedback "); }
            bool append = false;
            if (overallStudSchoolYear.Text != "All School Year")
            {
                if (append == false)
                {
                    sb.Append("WHERE ");
                    append = true;
                }
                sb.Append("stud_school_yr = @year");
                command.Parameters.AddWithValue("@year", overallStudSchoolYear.Text);
            }
            if (overStudSemester.Text != "All Semester")
            {
                sb.Append(" ");
                if (append == true) { sb.Append("AND "); }
                else { sb.Append("WHERE "); }
                sb.Append(" stud_semester = @sem");
                command.Parameters.AddWithValue("@sem", sem);
            }
            using (var connect = new MySqlConnection(cs))
            {
                connect.Open();
                using (command)
                {
                    command.CommandText = sb.ToString();
                    command.Connection = connect;
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            double cur_val = Convert.ToDouble(reader[0]);
                            if (cur_val >= 4.0) { ++excel; }
                            else if (cur_val >= 3.0) { ++good; }
                            else if (cur_val >= 2.0) { ++average; }
                            else if (cur_val >= 1.0) { ++poor; }
                        }
                    }
                }
            }
                                          
            if (excel > 0.0)
            {
                int pointIndex = overallChart.Series["overallChartSeries"].Points.AddXY("Excellent", excel);
                overallChart.Series["overallChartSeries"].Points[pointIndex].Color = System.Drawing.Color.Gold;
            }
            if (good > 0.0)
            {
                int pointIndex = overallChart.Series["overallChartSeries"].Points.AddXY("Good", good);
                overallChart.Series["overallChartSeries"].Points[pointIndex].Color = System.Drawing.Color.Blue;
            }
            if (average > 0.0)
            {
                int pointIndex = overallChart.Series["overallChartSeries"].Points.AddXY("Average", average);
                overallChart.Series["overallChartSeries"].Points[pointIndex].Color = System.Drawing.Color.Green;
            }
            if (poor > 0.0)
            {
                int pointIndex = overallChart.Series["overallChartSeries"].Points.AddXY("Poor", poor);
                overallChart.Series["overallChartSeries"].Points[pointIndex].Color = System.Drawing.Color.Gray;
            }

            overallChart.Series["overallChartSeries"].IsValueShownAsLabel = true;
            overallChart.Series["overallChartSeries"].Label = "#PERCENT{P0}";                                      
            foreach (var point in overallChart.Series["overallChartSeries"].Points)
            {
                point.LegendText = point.AxisLabel;
            }
        }

        private void CurrentOverallStudent_CheckedChanged(object sender, EventArgs e)
        {
            archiveOverallStudent.CheckedChanged -= ArchiveOverallStudent_CheckedChanged;
            viewCurrentOverall = true;
            LoadOverallYearToBox();
            archiveOverallStudent.Checked = !currentOverallStudent.Checked;
            archiveOverallStudent.CheckedChanged += ArchiveOverallStudent_CheckedChanged;
        }

        private void ArchiveOverallStudent_CheckedChanged(object sender, EventArgs e)
        {
            currentOverallStudent.CheckedChanged -= CurrentOverallStudent_CheckedChanged;
            viewCurrentOverall = false;
            LoadOverallYearToBox();
            currentOverallStudent.Checked = !archiveOverallStudent.Checked;
            currentOverallStudent.CheckedChanged += CurrentOverallStudent_CheckedChanged;
        }

        private void OverStudSemester_TextChanged(object sender, EventArgs e)
        {
            LoadOverallYearToBox();
        }

        private void OverallStudSchoolYear_TextChanged(object sender, EventArgs e)
        {
            UpdateOverallChart();
        }

        private void NextSemesterButton_Click(object sender, EventArgs e)
        {
            string title2 = "Move to next semester/year confirmation";
            string message2 = "This operation will move all data from the current table to the archive table.\nDo you wish to proceed with this operation?";
            MessageBoxButtons button2 = MessageBoxButtons.YesNo;
            DialogResult answer = MessageBox.Show(message2, title2, button2, MessageBoxIcon.Question);
            if (answer == DialogResult.Yes)
            {
                title2 = "Move to next semester/year confirmation";
                message2 = "This action cannot be undone! Click 'Yes' to proceed with the operation.";
                answer = MessageBox.Show(message2, title2, button2, MessageBoxIcon.Question);
                if (answer == DialogResult.Yes) 
                {
                    using (var connect = new MySqlConnection(cs))
                    {
                        connect.Open();
                        using (var command = new MySqlCommand("INSERT INTO archived_students_feedback SELECT * FROM students_feedback", connect))
                        {
                            command.ExecuteNonQuery();
                            command.CommandText = "INSERT INTO archived_professors_feedback SELECT * FROM professors_feedback";
                            command.ExecuteNonQuery();
                            command.CommandText = "DELETE FROM professors_feedback";
                            command.ExecuteNonQuery();
                            command.CommandText = "DELETE FROM students_feedback";
                            command.ExecuteNonQuery();
                        }
                        MessageBox.Show("All current data has been successfully archived.\nThe system is now ready to accomodate data for the nest semester/year.", "Data archive successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }

        private void StatsProfSubjectMenu_TextChanged(object sender, EventArgs e)
        {
            LoadProfPieChart();
        }

        private void LoadYearToBox()
        {
            StringBuilder sb = new StringBuilder();
            bool yearAdded = false;
            sb.Append($"SELECT DISTINCT prof_school_yr FROM ");
            if (viewCurrentTop == true) { sb.Append("professors_feedback "); }
            else { sb.Append("archived_professors_feedback "); }

            bool semIncluded = false;
            int sem = topTenSemesterMenu.Text == "2nd Semester" ? 2 : 1;
            if (topTenSemesterMenu.Text != "All Semester") 
            { 
                sb.Append("WHERE prof_semester = @sem ");
                semIncluded = true;
            }

            sb.Append("ORDER BY prof_school_yr");
            topTenYearMenu.Items.Clear();
            using (var connect = new MySqlConnection(cs))
            {
                connect.Open();
                using (var command = new MySqlCommand(sb.ToString(), connect))
                {
                    if (semIncluded) { command.Parameters.AddWithValue("@sem", sem); }
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string cur_yr = reader[0] as string;
                            if (!string.IsNullOrEmpty(cur_yr) && cur_yr != "0000 - 0000")
                            {
                                topTenYearMenu.Items.Add(cur_yr);
                                yearAdded = true;
                            }
                        }
                    }
                }
            }
            if (yearAdded) { topTenYearMenu.Items.Add("All Year"); }
        }

        private void HideFirstBox_CheckedChanged(object sender, EventArgs e)
        {
            if (hideFirstBox.Checked) { firstCommentPanel.Visible = false; }
            else { firstCommentPanel.Visible = true; }
        }

        private void HideSecondBox_CheckedChanged(object sender, EventArgs e)
        {
            if (hideSecondBox.Checked) { secondCommentPanel.Visible = false; }
            else { secondCommentPanel.Visible = true; }
        }

        private void CommentPanel_DoubleClick(object sender, EventArgs e)
        {
            TableLayoutPanel target = sender as TableLayoutPanel;
            if (target != null)
            {
                editTextBox.Texts = target.GetControlFromPosition(0, 0).Text;
                int pos = questionFormPanel.Controls.IndexOf(target) + 1;
                removeQuestionBox.Texts = pos.ToString();
            }
        }

        private void ProfessorButton_MouseEnter(object sender, EventArgs e)
        {
            Button target = sender as Button;
            target.BackColor = Color.LightGray;
            target.Cursor = Cursors.Hand;
        }

        private void ProfessorButton_MouseLeave(object sender, EventArgs e)
        {
            Button target = sender as Button;
            target.BackColor = Color.FromArgb(235, 239, 240);
            target.Cursor = Cursors.Default;
        }

        private void ProfessorButton_MouseDown(object sender, MouseEventArgs e)
        {
            Button target = sender as Button;
            target.Cursor = Cursors.Default;
        }

        private void ProfessorButton_MouseMove(object sender, MouseEventArgs e)
        {
            Button target = sender as Button;
            target.Cursor = Cursors.Hand;
        }

        private void LoginMenuButton_MouseEnter(object sender, EventArgs e)
        {
            Button target = sender as Button;
            target.BackColor = Color.LightSkyBlue;
        }

        private void LoginMenuButton_MouseLeave(object sender, EventArgs e)
        {
            Button target = sender as Button;
            target.BackColor = Color.FromArgb(235, 239, 240);
        }

        private void LoginMenuButton_MouseMove(object sender, MouseEventArgs e)
        {
            Button target = sender as Button;
            target.Cursor = Cursors.Hand;
        }

        private void DashboardButton_MouseDown(object sender, MouseEventArgs e)
        {
            Button target = sender as Button;
            target.Cursor = Cursors.Default;
        }

        private void AddSubjectButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(newSubName.Texts) || newSubName.Texts.Length <= 3)
            {
                MessageBox.Show("Please provide a valid subject name", "Invalid subject name", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (string.IsNullOrWhiteSpace(subCourses.Texts) || subCourses.Texts.Length <= 2)
            {
                MessageBox.Show("Please provide a valid subject course", "Invalid subject course", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!string.IsNullOrWhiteSpace(subCode.Texts) && ValidSubCode(subCode.Texts) == false)
            {
                MessageBox.Show("Please provide a valid subject code", "Invalid subject code", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {
                if (ValidSubCourse(subCourses.Texts) == false)
                {
                    MessageBox.Show("Please ensure that the subject courses are correctly written", "Wrong subject course format", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (CoursesEval(subCourses.Texts) == false)
                {
                    MessageBox.Show("Please provide an existing college course", "Non-existent subject course", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            StringBuilder year = new StringBuilder(), sem = new StringBuilder();
            int append = 0;
            if (firstYearBox.Checked == false && secondYearBox.Checked == false && thirdYearBox.Checked == false && fourthYearBox.Checked == false)
            {
                MessageBox.Show("Please provide a year level for this subject", "No specified year level", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (firstSemesterBox.Checked == false && secondSemesterBox.Checked == false)
            {
                MessageBox.Show("Please provide a semester for this subject", "No specified semester", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (firstYearBox.Checked == true)
            {
                year.Append("1");
                ++append;
            }
            if (secondYearBox.Checked == true)
            {
                if (append > 0) { year.Append(", "); }
                year.Append("2");
                ++append;
            }
            if (thirdYearBox.Checked == true)
            {
                if (append > 0) { year.Append(", "); }
                year.Append("3");
                ++append;
            }
            if (fourthYearBox.Checked == true)
            {
                if (append > 0) { year.Append(", "); }
                year.Append("4");
            }
            append = 0;
            if (firstSemesterBox.Checked == true)
            {
                sem.Append("1");
                ++append;
            }
            if (secondSemesterBox.Checked == true)
            {
                if (append > 0) { sem.Append(", "); }
                sem.Append("2");
            }
            using (var connect = new MySqlConnection(cs))
            {
                connect.Open();
                using (var command = new MySqlCommand($"SELECT EXISTS(SELECT 1 from subjects WHERE subject_name = @sub_name LIMIT 1)", connect))
                {
                    command.Parameters.AddWithValue("@sub_name", newSubName.Texts);
                    int result = Convert.ToInt32(command.ExecuteScalar());
                    if (result != 0)
                    {
                        string title2 = "Add subject unsuccessful";
                        string message2 = "This subject already exists in the database.";
                        MessageBoxButtons button2 = MessageBoxButtons.OK;
                        MessageBox.Show(message2, title2, button2, MessageBoxIcon.Error);
                        return;
                    }
                    command.CommandText = $"INSERT into subjects VALUES(@sub_name, @sub_code, @sub_desc, @sub_yr, @sub_sem, @sub_courses)";
                    command.Parameters.AddWithValue("@sub_code", string.IsNullOrWhiteSpace(subCode.Texts) ? "N/A" : subCode.Texts);
                    command.Parameters.AddWithValue("@sub_desc", string.IsNullOrWhiteSpace(subDesc.Texts) ? "N/A" : subDesc.Texts);
                    command.Parameters.AddWithValue("@sub_yr", year.ToString());
                    command.Parameters.AddWithValue("@sub_sem", sem.ToString());
                    command.Parameters.AddWithValue("@sub_courses", subCourses.Texts);
                    command.ExecuteNonQuery();
                    string title1 = "Add subject successful";
                    string message1 = "The subject has been added into the database.";
                    MessageBoxButtons button = MessageBoxButtons.OK;
                    MessageBox.Show(message1, title1, button, MessageBoxIcon.Information);
                    MySqlCommand command2 = new MySqlCommand($"");
                    LoadSubjectsTable(command2);
                }
            }
        }

        private void SearchSubjectButton_Click(object sender, EventArgs e)
        {
            string subCourse = !string.IsNullOrWhiteSpace(searchSubCourse.Texts) && !searchSubCourse.Texts.Contains("\\") ? searchSubCourse.Texts : "%";
            MySqlCommand command = new MySqlCommand($"SELECT subject_name AS 'Subject Name', subject_code AS 'Subject Code', subject_desc AS 'Subject Description', subject_courses AS 'Subject Courses', subject_yearlevel AS 'Subject Year Level', subject_semester AS 'Subject Semester' from subjects WHERE subject_yearlevel LIKE CONCAT('%', @sub_yr, '%') AND subject_semester LIKE CONCAT('%', @sub_sem, '%') AND subject_courses LIKE CONCAT('%', @sub_courses, '%')");
            string yr = "1";
            switch (searchSubYear.Text)
            {
                case "2nd Year":
                    yr = "2";
                    break;
                case "3rd Year":
                    yr = "3";
                    break;
                case "4th Year":
                    yr = "4";
                    break;
                default:
                    yr = "1";
                    break;
            }
            string sem = searchSubSem.Text == "2nd Semester" ? "2" : "1";
            command.Parameters.AddWithValue("@sub_yr", searchSubYear.Text.Length > 0 ? yr : "%");
            command.Parameters.AddWithValue("@sub_sem", searchSubSem.Text.Length > 0 ? sem: "%");
            command.Parameters.AddWithValue("@sub_courses", subCourse);
            LoadSubjectsTable(command);
        }

        private void LoadSubjectsTable(MySqlCommand query)
        {
            if (string.IsNullOrWhiteSpace(query.CommandText))
            {
                query.CommandText = $"SELECT subject_name AS 'Subject Name', subject_code AS 'Subject Code', subject_desc AS 'Subject Description', subject_courses AS 'Subject Courses', subject_yearlevel AS 'Subject Year Level', subject_semester AS 'Subject Semester' from subjects";
            }
            using (var connect = new MySqlConnection(cs))
            {
                using (query)
                {
                    query.Connection = connect;
                    connect.Open();
                    DataTable table = new DataTable();
                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(query))
                    {
                        adapter.Fill(table);
                    }
                    subjectsTable.DataSource = table;
                    subjectsTable.AllowUserToAddRows = false;
                    query.CommandText = "";
                }
            }
        }

        private void ClearSubjectInputButton_Click(object sender, EventArgs e)
        {
            subName.Texts = "";
            subCode.Texts = "";
            subDesc.Texts = "";
            subCourses.Texts = "";
            firstSemesterBox.Checked = false;
            secondSemesterBox.Checked = false;
            firstYearBox.Checked = false;
            secondYearBox.Checked = false;
            thirdYearBox.Checked = false;
            fourthYearBox.Checked = false;
            searchSubCourse.Texts = "";
            searchSubYear.SelectedIndex = -1;
            searchSubSem.SelectedIndex = -1;
        }

        private void LoadSubjectInfoButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(subName.Texts))
            {
                MessageBox.Show("Please ensure that the subject name is not blank.", "Load information unsuccessful", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            using (var connect = new MySqlConnection(cs))
            {
                connect.Open();
                using (MySqlCommand command = new MySqlCommand($"SELECT * FROM subjects WHERE subject_name = @sub_name", connect))
                {
                    command.Parameters.AddWithValue("@sub_name", subName.Texts);
                    DataTable table = new DataTable();
                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(command))
                    {
                        adapter.Fill(table);
                    }
                    if (table.Rows.Count <= 0)
                    {
                        string title1 = "No data found";
                        string message1 = "The subject does not exist in the database.";
                        MessageBoxButtons button = MessageBoxButtons.OK;
                        DialogResult result1 = MessageBox.Show(message1, title1, button);
                        return;
                    }
                    else
                    {
                        subCode.Texts = table.Rows[0][1].ToString();
                        subDesc.Texts = table.Rows[0][2].ToString();
                        subCourses.Texts = table.Rows[0][5].ToString();
                        string year = table.Rows[0][3].ToString();
                        string sem = table.Rows[0][4].ToString();
                        for (int i = 0; i < year.Length; ++i)
                        {
                            if (year[i] == '1') { firstYearBox.Checked = true; }
                            if (year[i] == '2') { secondYearBox.Checked = true; }
                            if (year[i] == '3') { thirdYearBox.Checked = true; }
                            if (year[i] == '4') { fourthYearBox.Checked = true; }
                        }
                        for (int i = 0; i < sem.Length; ++i)
                        {
                            if (sem[i] == '1') { firstSemesterBox.Checked = true; }
                            if (sem[i] == '2') { secondSemesterBox.Checked = true; }
                        }
                    }
                }
            }
        }

        private void SubjectsTable_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                subName.Texts = subjectsTable.Rows[e.RowIndex].Cells[0].Value as string;
            }
        }

        private void RemoveSubjectButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(subName.Texts))
            {
                MessageBox.Show("Please ensure that the subject name is not blank.", "Remove subject unsuccessful", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            using (var connect = new MySqlConnection(cs))
            {
                connect.Open();
                using (MySqlCommand command = new MySqlCommand($"SELECT COUNT(*) from subjects WHERE subject_name = @sub_name", connect))
                {
                    command.Parameters.AddWithValue("@sub_name", subName.Texts);
                    int result = Convert.ToInt32(command.ExecuteScalar());
                    if (result == 0)
                    {
                        string title1 = "Remove subject unsuccessful";
                        string message1 = "The specified subject does not exist in the database.";
                        MessageBoxButtons button1 = MessageBoxButtons.OK;
                        MessageBox.Show(message1, title1, button1, MessageBoxIcon.Error);
                        return;
                    }
                    string title = "Remove subject confirmation";
                    string message = "Are you sure you want to remove this subject?";
                    MessageBoxButtons button = MessageBoxButtons.YesNo;
                    DialogResult answer = MessageBox.Show(message, title, button, MessageBoxIcon.Question);
                    if (answer == DialogResult.Yes)
                    {
                        command.CommandText = $"DELETE FROM subjects WHERE subject_name = @sub_name";
                        command.ExecuteNonQuery();
                        MessageBox.Show("The subject has been removed from the database.", "Remove subject successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        MySqlCommand command2 = new MySqlCommand($"");
                        LoadSubjectsTable(command2);
                    }
                }
            }
        }

        private void UpdateSubjectButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(subName.Texts))
            {
                MessageBox.Show("Please ensure that the subject name is not blank.", "Blank subject name", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using (var connect = new MySqlConnection(cs))
            {
                connect.Open();
                using (var command = new MySqlCommand($"SELECT COUNT(*) from subjects WHERE subject_name = @sub_name", connect))
                {
                    command.Parameters.AddWithValue("@sub_name", subName.Texts);
                    int result = Convert.ToInt32(command.ExecuteScalar());
                    if (result == 0)
                    {
                        string title1 = "Update subject unsuccessful";
                        string message1 = "The specified subject does not exist in the database.";
                        MessageBoxButtons button1 = MessageBoxButtons.OK;
                        MessageBox.Show(message1, title1, button1, MessageBoxIcon.Error);
                        return;
                    }
                    StringBuilder sb = new StringBuilder();
                    sb.Append("UPDATE subjects SET ");
                    int appends = 0;
                    if (!string.IsNullOrWhiteSpace(newSubName.Texts))
                    {
                        if (ValidCourseName(newSubName.Texts, false) == false)
                        {
                            MessageBox.Show("Please provide a valid subject name", "Invalid subject name", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                        sb.Append("subject_name = @new_sub_name");
                        command.Parameters.AddWithValue("@new_sub_name", newSubName.Texts);
                        ++appends;
                    }
                    if (!string.IsNullOrWhiteSpace(subCourses.Texts))
                    {
                        if (ValidSubCourse(subCourses.Texts) == false)
                        {
                            MessageBox.Show("Please ensure that the subject courses are correctly written", "Wrong subject course format", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                        if (CoursesEval(subCourses.Texts) == false)
                        {
                            MessageBox.Show("Please provide an existing college course", "Non-existent subject course", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                        if (appends > 0) { sb.Append(", "); }
                        sb.Append("subject_courses = @new_course");
                        command.Parameters.AddWithValue("@new_course", subCourses.Texts);
                        ++appends;
                    }
                    if (!string.IsNullOrWhiteSpace(subDesc.Texts))
                    {
                        if (appends > 0) { sb.Append(", "); }
                        if (subDesc.Texts.ToLower() == "clear") { sb.Append("subject_desc = 'N/A'"); }
                        else
                        {
                            sb.Append("subject_desc = @new_desc");
                            command.Parameters.AddWithValue("@new_desc", subDesc.Texts);                          
                        }
                        ++appends;
                    }
                    if (!string.IsNullOrWhiteSpace(subCode.Texts))
                    {
                        if (ValidSubCode(subCode.Texts) == false)
                        {
                            MessageBox.Show("Please provide a valid subject code", "Invalid subject code", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                        if (appends > 0) { sb.Append(", "); }
                        if (subCode.Texts.ToLower() == "clear") { sb.Append("subject_code = 'N/A'"); }
                        else
                        {
                            sb.Append("subject_code = @new_sub_code");
                            command.Parameters.AddWithValue("@new_sub_code", subCode.Texts);
                        }
                        ++appends;
                    }
                    if (allowYearUpdate.Checked)
                    {
                        StringBuilder new_year = new StringBuilder();
                        int append = 0;
                        if (firstYearBox.Checked == true)
                        {
                            new_year.Append("1");
                            ++append;
                        }
                        if (secondYearBox.Checked == true)
                        {
                            if (append > 0) { new_year.Append(", "); }
                            new_year.Append("2");
                            ++append;
                        }
                        if (thirdYearBox.Checked == true)
                        {
                            if (append > 0) { new_year.Append(", "); }
                            new_year.Append("3");
                            ++append;
                        }
                        if (fourthYearBox.Checked == true)
                        {
                            if (append > 0) { new_year.Append(", "); }
                            new_year.Append("4");
                        }
                        if (new_year.Length > 0)
                        {
                            if (appends > 0) { sb.Append(", "); }
                            sb.Append("subject_yearlevel = @new_sub_year");
                            command.Parameters.AddWithValue("@new_sub_year", new_year.ToString());
                            ++appends;
                        }
                    }
                    if (allowSemUpdate.Checked)
                    {
                        int append = 0;
                        StringBuilder sem = new StringBuilder();
                        if (firstSemesterBox.Checked == true)
                        {
                            sem.Append("1");
                            ++append;
                        }
                        if (secondSemesterBox.Checked == true)
                        {
                            if (append > 0) { sem.Append(", "); }
                            sem.Append("2");
                        }
                        if (sem.Length > 0)
                        {
                            if (appends > 0) { sb.Append(", "); }
                            sb.Append("subject_semester = @new_sub_sem");
                            command.Parameters.AddWithValue("@new_sub_sem", sem.ToString());
                            ++appends;
                        }
                    }
                    if (appends > 0)
                    {
                        sb.Append(" WHERE subject_name = @sub_name");
                        command.CommandText = sb.ToString();
                        command.ExecuteNonQuery();
                        MessageBox.Show("Subject details has been updated with the specified changes.", "Update subject successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        MySqlCommand command2 = new MySqlCommand($"");
                        LoadSubjectsTable(command2);
                    }
                }
            }
        }

        private void ManageSubjectsButton_Click(object sender, EventArgs e)
        {
            manageSubjectPanel.Visible = true;
            professorStatisticsPanel.Visible = false;
            coursesPanel.Visible = false;
            studentDashboardPanel.Visible = false;
            professorsPanel.Visible = false;
            editQuestionPanel.Visible = false;
            studentsFeedbackPanel.Visible = false;
            loginAdminPanel.Visible = false;
            adminDashboardPanel.Visible = false;
            openedFromMenu = false;
        }

        private void starRating1_OnStarSelected(object sender, StarSelectedEventArgs e)
        {
            MessageBox.Show($"Star Selected: {e.SelectedStar}");
        }

        private void LoadOverallYearToBox()
        {
            StringBuilder sb = new StringBuilder();
            bool yearAdded = false;
            sb.Append($"SELECT DISTINCT stud_school_yr FROM ");
            if (viewCurrentOverall == true) { sb.Append("students_feedback "); }
            else { sb.Append("archived_students_feedback "); }

            bool semIncluded = false;
            int sem = overStudSemester.Text == "2nd Semester" ? 2 : 1;
            if (overStudSemester.Text != "All Semester")
            {
                sb.Append("WHERE stud_semester = @sem ");
                semIncluded = true;
            }
            sb.Append("ORDER BY stud_school_yr");
            overallStudSchoolYear.Items.Clear();
            using (var connect = new MySqlConnection(cs))
            {
                connect.Open();
                using (var command = new MySqlCommand(sb.ToString(), connect))
                {
                    if (semIncluded) { command.Parameters.AddWithValue("@sem", sem); }
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string cur_yr = reader[0] as string;
                            if (!string.IsNullOrEmpty(cur_yr) && cur_yr != "0000 - 0000")
                            {
                                overallStudSchoolYear.Items.Add(cur_yr);
                                yearAdded = true;
                            }
                        }
                    }
                }
            }
            if (yearAdded) { overallStudSchoolYear.Items.Add("All School Year"); }
        }

        private void ViewCurrentStatsData_CheckedChanged(object sender, EventArgs e)
        {
            viewArchivedStatsData.CheckedChanged -= ViewArchiveStatsData_CheckedChanged;
            viewCurrentStats = true;
            viewArchivedStatsData.Checked = !viewCurrentStatsData.Checked;
            LoadSchoolYear();
            viewArchivedStatsData.CheckedChanged += ViewArchiveStatsData_CheckedChanged;
        }

        private void LoadSchoolYear()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append($"SELECT DISTINCT prof_school_yr FROM ");
            if (viewCurrentStats) { sb.Append(" professors_feedback"); }
            else { sb.Append(" archived_professors_feedback"); }
            sb.Append(" WHERE prof_name = @name and prof_semester = @sem");
            sb.Append(" ORDER BY prof_school_yr");
            int sem = statsSemesterMenu.Text == "2nd Semester" ? 2 : 1;
            bool yearAdded = false;
            using (var connect = new MySqlConnection(cs))
            {
                connect.Open();
                using (MySqlCommand command = new MySqlCommand(sb.ToString(), connect))
                {
                    command.Parameters.AddWithValue("@name", professorName.Texts);
                    command.Parameters.AddWithValue("@sem", sem);
                    statsYearMenu.Items.Clear();
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string year = reader[0]?.ToString();
                            if (!string.IsNullOrEmpty(year) && year != "0000 - 0000")
                            {
                                statsYearMenu.Items.Add(year.ToString());
                                yearAdded = true;
                            }
                        }
                    }
                }
            }
            if (yearAdded) { statsYearMenu.Items.Add("All School Year"); }
        }

        private void ViewProfStatsButton_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(statsProfName))
            {
                using (var connect = new MySqlConnection(cs))
                {
                    connect.Open();
                    using (var command = new MySqlCommand($"SELECT EXISTS(SELECT 1 FROM professors WHERE prof_name = @name LIMIT 1)", connect))
                    {
                        command.Parameters.AddWithValue("@name", statsProfName);
                        bool exists = Convert.ToBoolean(command.ExecuteScalar());

                        if (!exists)
                        {
                            MessageBox.Show("The specified professor does not exist in the database.", "Non-existent professor", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                        else
                        {
                            LoadSchoolYear();
                            LoadComments();
                            LoadProfPieChart();
                            professorStatisticsPanel.Visible = true;
                            professorsPanel.Visible = false;
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Please ensure that the professor name is not blank.", "Blank professor name", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
        }

        private void LoadStatistics()
        {
            if (statsYearMenu.Text == "All School Year") { return; }
            DataTable table = new DataTable();
            string[] subNames = new string[5];
            double[] subValues = new double[5];

            int sem = statsSemesterMenu.Text == "2nd Semester" ? 2 : 1;

            using (var connect = new MySqlConnection(cs))
            {
                connect.Open();
                StringBuilder sb = new StringBuilder();
                bool specificsem = false;
                sb.Append($"SELECT prof_subject, prof_score, prof_feedbackamount ");
                if (viewCurrentStats) { sb.Append("FROM professors_feedback "); }
                else { sb.Append("FROM archived_professors_feedback "); }
                sb.Append("WHERE prof_name = @name AND");
                if (statsSemesterMenu.Text != "All Semester")
                {
                    sb.Append(" prof_semester = @sem AND");
                    specificsem = true;
                }
                sb.Append(" prof_school_yr = @year");
                using (var command = new MySqlCommand(sb.ToString(), connect))
                {
                    command.Parameters.AddWithValue("@name", statsProfName);
                    if (specificsem) { command.Parameters.AddWithValue("@sem", sem); }
                    command.Parameters.AddWithValue("@year", statsYearMenu.Text);
                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(command))
                    {
                        adapter.Fill(table);
                    }
                    if (table.Rows.Count == 0)
                    {
                        MessageBox.Show("The professor has no metric data under the provided details.", "No data", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                    else
                    {
                        subNames = new string[table.Rows.Count];
                        subValues = new double[table.Rows.Count];
                    }
                }
            }

            int i = 0;
            foreach (DataRow row in table.Rows)
            {
                double cur_score = Convert.ToDouble(row[1]), cur_feedback_amount = Convert.ToDouble(row[2]);
                subNames[i] = row[0].ToString();
                double max_score_possible = cur_feedback_amount * 5.0;
                subValues[i] = 1.0 + ((cur_score) / max_score_possible) * (5.0 - 1.0);
                ++i;
            }

            // Insertion Sort
            for (i = 1; i < subValues.Length; ++i)
            {
                double key = subValues[i];
                string second_key = subNames[i];
                int j = i;
                while (j > 0 && subValues[j - 1] > key)
                {
                    subValues[j] = subValues[j - 1];
                    subNames[j] = subNames[j - 1];
                    --j;
                }
                subValues[j] = key;
                subNames[j] = second_key;
            }

            professorStatistics.Series["profStatsSeries"].Points.Clear();

            double overall = 0;            
            for (i = 0; i < subValues.Length; ++i)
            {
                professorStatistics.Series["profStatsSeries"].Points.AddXY(subNames[i], subValues[i]);
                overall += subValues[i];
            }
            professorStatistics.Series["profStatsSeries"].Points.AddXY("Overall", overall / subValues.Length);
            professorStatistics.Legends.Clear();

            foreach (var point in professorStatistics.Series["profStatsSeries"].Points)
            {
                point.Color = ColorCode(point.YValues[0]);
            }
            professorStatistics.Titles[0].Text = $"{statsProfName} Statistics on S.Y {statsYearMenu.Text}, {statsSemesterMenu.Text}";
        }

        private void LoadProfPieChart()
        {
            profChart.Series["profChartSeries"].Points.Clear();

            double excel = 0.0, good = 0.0, average = 0.0, poor = 0.0;
            int sem = statsSemesterMenu.Text == "2nd Semester" ? 2 : 1;
            StringBuilder sb = new StringBuilder();
            var command = new MySqlCommand("");
            sb.Append($"SELECT feedback_score FROM ");
            if (viewCurrentStats) { sb.Append("students_feedback "); }
            else { sb.Append("archived_students_feedback "); }
            bool append = false, hasSub = false;
            if (statsYearMenu.Text != "All School Year")
            {
                sb.Append("WHERE ");
                append = true;
                sb.Append("stud_school_yr = @year");
                command.Parameters.AddWithValue("@year", statsYearMenu.Text);
            }
            if (statsSemesterMenu.Text != "All Semester")
            {
                if (append == true) { sb.Append(" AND "); }
                else { sb.Append("WHERE "); }
                append = true;
                sb.Append("stud_semester = @sem");
                command.Parameters.AddWithValue("@sem", sem);
            }
            if (append == true) { sb.Append(" AND prof_name = @name"); }
            else { sb.Append(" WHERE prof_name = @name"); }
            if (statsProfSubjectMenu.Text != "All Subjects")
            {
                sb.Append(" AND prof_subject = @sub");
                hasSub = true;
                command.Parameters.AddWithValue("@sub", statsProfSubjectMenu.Text);
            }
            bool pointAdded = false;
            using (var connect = new MySqlConnection(cs))
            {
                connect.Open();
                using (command)
                {
                    command.CommandText = sb.ToString();
                    command.Connection = connect;
                    command.Parameters.AddWithValue("@name", statsProfName);
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            double cur_val = Convert.ToDouble(reader[0]);
                            if (cur_val >= 4.0) { ++excel; }
                            else if (cur_val >= 3.0) { ++good; }
                            else if (cur_val >= 2.0) { ++average; }
                            else if (cur_val >= 1.0) { ++poor; }
                            pointAdded = true;
                        }
                    }
                }
            }

            if (excel > 0.0)
            {
                int pointIndex = profChart.Series["profChartSeries"].Points.AddXY("Excellent", excel);
                profChart.Series["profChartSeries"].Points[pointIndex].Color = System.Drawing.Color.Gold;
            }
            if (good > 0.0)
            {
                int pointIndex = profChart.Series["profChartSeries"].Points.AddXY("Good", good);
                profChart.Series["profChartSeries"].Points[pointIndex].Color = System.Drawing.Color.Blue;
            }
            if (average > 0.0)
            {
                int pointIndex = profChart.Series["profChartSeries"].Points.AddXY("Average", average);
                profChart.Series["profChartSeries"].Points[pointIndex].Color = System.Drawing.Color.Green;
            }
            if (poor > 0.0)
            {
                int pointIndex = profChart.Series["profChartSeries"].Points.AddXY("Poor", poor);
                profChart.Series["profChartSeries"].Points[pointIndex].Color = System.Drawing.Color.Gray;
            }

            profChart.Series["profChartSeries"].IsValueShownAsLabel = true;
            profChart.Series["profChartSeries"].Label = "#PERCENT{P0}";
                           
            foreach (var point in profChart.Series["profChartSeries"].Points)
            {
                point.LegendText = point.AxisLabel;
            }
            if (pointAdded)
            {
                string val = $"Student Feedback Statistics of {statsProfName} on S.Y {statsYearMenu.Text}, {statsSemesterMenu.Text}";
                if (hasSub) { val += $" for {statsProfSubjectMenu.Text}"; }
                profChart.Titles[0].Text = val;
            }
        }

        private void LoadComments()
        {
            MySqlCommand command = new MySqlCommand();
            StringBuilder query = new StringBuilder();
            int sem = statsSemesterMenu.Text == "2nd Semester" ? 2 : 1;
            if (questionNum == 1)
            {
                query.Append($"SELECT feedback_question1 FROM students_feedback WHERE prof_name = @name");
                if (statsYearMenu.Text != "All School Year") 
                { 
                    query.Append(" AND stud_school_yr = @sy");
                    command.Parameters.AddWithValue("@sy", statsYearMenu.Text);
                }
                if (statsSemesterMenu.Text != "All Semester") 
                { 
                    query.Append(" AND stud_semester = @sem");
                    command.Parameters.AddWithValue("@sem", sem);
                }
            }
            else if (questionNum == 2)
            {
                query.Append($"SELECT feedback_question2 FROM students_feedback WHERE prof_name = @name ");
                if (statsYearMenu.Text != "All School Year")
                {
                    query.Append(" AND stud_school_yr = @sy");
                    command.Parameters.AddWithValue("@sy", statsYearMenu.Text);
                }
                if (statsSemesterMenu.Text != "All Semester")
                {
                    query.Append(" AND stud_semester = @sem");
                    command.Parameters.AddWithValue("@sem", sem);
                }
            }
            commentsPanel.Controls.Clear();
            using (MySqlConnection connection = new MySqlConnection(cs))
            {
                connection.Open();
                using (command)
                {
                    command.CommandText = query.ToString();
                    command.Connection = connection;                   
                    command.Parameters.AddWithValue("@name", professorName.Texts);                                      
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        bool hasValidComments = false;
                        while (reader.Read())
                        {
                            string comment = reader[0].ToString();
                            if (!string.IsNullOrEmpty(comment) && comment != "N/A")
                            {
                                hasValidComments = true;
                                Label lblComment = new Label
                                {
                                    Text = comment,
                                    AutoSize = true,
                                    Padding = new Padding(5),
                                    Margin = new Padding(5),
                                    Font = new Font("Segoe UI", 11, FontStyle.Regular),
                                    BackColor = Color.LightGray
                                };
                                commentsPanel.Controls.Add(lblComment);
                            }
                        }

                        if (!hasValidComments)
                        {
                            Label lblNoComments = new Label
                            {
                                Text = "No comments available.",
                                AutoSize = true,
                                Padding = new Padding(5),
                                Margin = new Padding(5),
                                Font = new Font("Segoe UI", 11, FontStyle.Italic),
                                ForeColor = Color.Gray
                            };
                            commentsPanel.Controls.Add(lblNoComments);
                        }
                    }
                }
            }
        }

        private void LoadProfSubjectsToBox()
        {
            StringBuilder sb = new StringBuilder();
            var command = new MySqlCommand("");
            int sem = statsSemesterMenu.Text == "2nd Semester" ? 2 : 1;
            sb.Append($"SELECT prof_subject ");
            if (viewCurrentStats) { sb.Append("FROM professors_feedback "); }
            else { sb.Append("FROM archived_professors_feedback "); }
            bool append = false;
            if (statsYearMenu.Text != "All School Year")
            {
                sb.Append("WHERE ");
                append = true;
                sb.Append("prof_school_yr = @year");
                command.Parameters.AddWithValue("@year", statsYearMenu.Text);
            }
            if (statsSemesterMenu.Text != "All Semester")
            {
                if (append == true) { sb.Append(" AND "); }
                else { sb.Append(" WHERE "); }
                append = true;
                sb.Append("prof_semester = @sem");
                command.Parameters.AddWithValue("@sem", sem);
            }
            if (append == true) { sb.Append(" AND prof_name = @name"); }
            else { sb.Append("WHERE prof_name = @name"); }
            statsProfSubjectMenu.Items.Clear();
            bool addedSub = false;
            using (var connect = new MySqlConnection(cs))
            {
                connect.Open();
                using (command)
                {
                    command.CommandText = sb.ToString();
                    command.Connection = connect;                                  
                    command.Parameters.AddWithValue("@name", statsProfName);
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string sub = reader[0]?.ToString();
                            if (!string.IsNullOrEmpty(sub))
                            {
                                statsProfSubjectMenu.Items.Add(sub);
                                addedSub = true;
                            }
                        }
                    }
                }
            }
            if (addedSub) { statsProfSubjectMenu.Items.Add("All Subjects"); }
        }
    }
}
