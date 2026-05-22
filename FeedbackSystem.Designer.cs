using System.Linq.Expressions;

namespace FeedbackSystem
{
    partial class FeedbackAppForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FeedbackAppForm));
            this.loginMenuButton = new System.Windows.Forms.Button();
            this.dashboardButton = new System.Windows.Forms.Button();
            this.professorButton = new System.Windows.Forms.Button();
            this.nextSemesterButton = new System.Windows.Forms.Button();
            this.manageFormButton = new System.Windows.Forms.Button();
            this.createAdminButton = new System.Windows.Forms.Button();
            this.removeAdminButton = new System.Windows.Forms.Button();
            this.editAdminButton = new System.Windows.Forms.Button();
            this.logoutButton = new System.Windows.Forms.Button();
            this.addProfessorButton = new System.Windows.Forms.Button();
            this.removeProfessorButton = new System.Windows.Forms.Button();
            this.editProfessorButton = new System.Windows.Forms.Button();
            this.loginAdminPanel = new System.Windows.Forms.Panel();
            this.mainAdminInput = new System.Windows.Forms.Panel();
            this.adminPassword = new CustomControls.RJControls.RJTextBox();
            this.adminUsername = new CustomControls.RJControls.RJTextBox();
            this.usernameAdminLabel = new System.Windows.Forms.Label();
            this.showAdminPassword = new System.Windows.Forms.CheckBox();
            this.passAdminLabel = new System.Windows.Forms.Label();
            this.extraAdminInput = new System.Windows.Forms.Panel();
            this.newAdminPassword = new CustomControls.RJControls.RJTextBox();
            this.newAdminUsername = new CustomControls.RJControls.RJTextBox();
            this.newPassAdminLabel = new System.Windows.Forms.Label();
            this.newUserAdminLabel = new System.Windows.Forms.Label();
            this.showNewAdminPassword = new System.Windows.Forms.CheckBox();
            this.showAdminUpdateForm = new System.Windows.Forms.CheckBox();
            this.loginAdminButton = new System.Windows.Forms.Button();
            this.studentDashboardPanel = new System.Windows.Forms.Panel();
            this.semesterLabel = new System.Windows.Forms.Label();
            this.semesterMenu = new System.Windows.Forms.ComboBox();
            this.selectSubjectLabel = new System.Windows.Forms.Label();
            this.selectSectionLabel = new System.Windows.Forms.Label();
            this.selectYearLevel = new System.Windows.Forms.Label();
            this.selectCourseLabel = new System.Windows.Forms.Label();
            this.selectProfessorButton = new System.Windows.Forms.Button();
            this.professorsData = new System.Windows.Forms.DataGridView();
            this.subjectMenu = new System.Windows.Forms.ComboBox();
            this.sectionMenu = new System.Windows.Forms.ComboBox();
            this.yearMenu = new System.Windows.Forms.ComboBox();
            this.coursesMenu = new System.Windows.Forms.ComboBox();
            this.viewProfStatsButton = new System.Windows.Forms.Button();
            this.professorName = new System.Windows.Forms.TextBox();
            this.newProfessorName = new System.Windows.Forms.TextBox();
            this.newProfDepartment = new System.Windows.Forms.TextBox();
            this.profNameLabel = new System.Windows.Forms.Label();
            this.newProfNameLabel = new System.Windows.Forms.Label();
            this.professorDepLabel = new System.Windows.Forms.Label();
            this.searchDepartment = new System.Windows.Forms.TextBox();
            this.searchSubject = new System.Windows.Forms.TextBox();
            this.searchName = new System.Windows.Forms.TextBox();
            this.searchByName = new System.Windows.Forms.CheckBox();
            this.searchBySub = new System.Windows.Forms.CheckBox();
            this.searchByDep = new System.Windows.Forms.CheckBox();
            this.searchModeButton = new System.Windows.Forms.Button();
            this.professorTable = new System.Windows.Forms.DataGridView();
            this.profToolTip = new System.Windows.Forms.ToolTip(this.components);
            this.removeQuestionButton = new System.Windows.Forms.Button();
            this.prof1stYr1stSemSubs = new System.Windows.Forms.TextBox();
            this.profCourses = new System.Windows.Forms.TextBox();
            this.prof2ndYr1stSemSubs = new System.Windows.Forms.TextBox();
            this.prof3rdYr1stSemSubs = new System.Windows.Forms.TextBox();
            this.prof4thYr1stSemSubjects = new System.Windows.Forms.TextBox();
            this.saveChangesButton = new System.Windows.Forms.Button();
            this.removeQuestionBox = new System.Windows.Forms.TextBox();
            this.newCourseAbbre = new System.Windows.Forms.TextBox();
            this.newCourseName = new System.Windows.Forms.TextBox();
            this.fourthYr2ndSemSubjects = new System.Windows.Forms.TextBox();
            this.thirdYr2ndSemSubjects = new System.Windows.Forms.TextBox();
            this.secondYr2ndSemSubjects = new System.Windows.Forms.TextBox();
            this.firstYr2ndSemSubjects = new System.Windows.Forms.TextBox();
            this.fourthYearSections = new System.Windows.Forms.TextBox();
            this.fourthYr1stSemSubjects = new System.Windows.Forms.TextBox();
            this.firstYr1stSemSubjects = new System.Windows.Forms.TextBox();
            this.firstYearSections = new System.Windows.Forms.TextBox();
            this.thirdYearSections = new System.Windows.Forms.TextBox();
            this.thirdYr1stSemSubjects = new System.Windows.Forms.TextBox();
            this.secondYearSections = new System.Windows.Forms.TextBox();
            this.secondYr1stSemSubjects = new System.Windows.Forms.TextBox();
            this.courseAbbre = new System.Windows.Forms.TextBox();
            this.courseName = new System.Windows.Forms.TextBox();
            this.prof1stYr2ndSemSubs = new System.Windows.Forms.TextBox();
            this.prof2ndYr2ndSemSubs = new System.Windows.Forms.TextBox();
            this.prof3rdYr2ndSemSubs = new System.Windows.Forms.TextBox();
            this.prof4thYr2ndSemSubjects = new System.Windows.Forms.TextBox();
            this.professorsPanel = new System.Windows.Forms.Panel();
            this.extraProfessorPanel = new System.Windows.Forms.Panel();
            this.adminProfessorPanel = new System.Windows.Forms.Panel();
            this.fourthYear2ndSemLabel = new System.Windows.Forms.Label();
            this.thirdYear1stSemLabel = new System.Windows.Forms.Label();
            this.thirdYear2ndSemLabel = new System.Windows.Forms.Label();
            this.secondYear2ndSemLabel = new System.Windows.Forms.Label();
            this.firstYear2ndSemLabel = new System.Windows.Forms.Label();
            this.professor4thSubLabel = new System.Windows.Forms.Label();
            this.professor2ndSubLabel = new System.Windows.Forms.Label();
            this.profCourseLabel = new System.Windows.Forms.Label();
            this.professorSubLabel = new System.Windows.Forms.Label();
            this.questionFormPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.mostLikedPanel = new System.Windows.Forms.Panel();
            this.mostLikedTraitBox = new System.Windows.Forms.TextBox();
            this.mostLikedLabel = new System.Windows.Forms.Label();
            this.additionalCommentPanel = new System.Windows.Forms.Panel();
            this.closeFormButton = new System.Windows.Forms.Button();
            this.submitFormButton = new System.Windows.Forms.Button();
            this.additionalCommentLbl = new System.Windows.Forms.Label();
            this.additionalCommentsBox = new System.Windows.Forms.TextBox();
            this.manageFeedbacksButton = new System.Windows.Forms.Button();
            this.professorFeedbackButton = new System.Windows.Forms.Button();
            this.studentFeedbackButton = new System.Windows.Forms.Button();
            this.exitProgramButton = new System.Windows.Forms.Button();
            this.studentsFeedbackPanel = new System.Windows.Forms.Panel();
            this.professorsFeedbackSearch = new System.Windows.Forms.Panel();
            this.profSYMode = new System.Windows.Forms.CheckBox();
            this.profYearLevelMode = new System.Windows.Forms.CheckBox();
            this.profSemesterMode = new System.Windows.Forms.CheckBox();
            this.profNameMode = new System.Windows.Forms.CheckBox();
            this.byYRTarget = new System.Windows.Forms.ComboBox();
            this.semesterTarget = new System.Windows.Forms.ComboBox();
            this.profNameTarget = new System.Windows.Forms.TextBox();
            this.profSYTarget = new System.Windows.Forms.TextBox();
            this.studentsFeedbackSearch = new System.Windows.Forms.Panel();
            this.currentYearLevel = new System.Windows.Forms.ComboBox();
            this.currentSemester = new System.Windows.Forms.ComboBox();
            this.studentProfNameMode = new System.Windows.Forms.CheckBox();
            this.studentSemMode = new System.Windows.Forms.CheckBox();
            this.studentSYMode = new System.Windows.Forms.CheckBox();
            this.studentSectMode = new System.Windows.Forms.CheckBox();
            this.studentYearMode = new System.Windows.Forms.CheckBox();
            this.studentCourseMode = new System.Windows.Forms.CheckBox();
            this.studentSYTarget = new System.Windows.Forms.TextBox();
            this.studentProfNameTarget = new System.Windows.Forms.TextBox();
            this.studentSectTarget = new System.Windows.Forms.TextBox();
            this.studentCourseTarget = new System.Windows.Forms.TextBox();
            this.viewDataLabel = new System.Windows.Forms.Label();
            this.searchFeedbackButton = new System.Windows.Forms.Button();
            this.viewArchivedData = new System.Windows.Forms.CheckBox();
            this.viewCurrentData = new System.Windows.Forms.CheckBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.addQuestionButton = new System.Windows.Forms.Button();
            this.questionBox = new System.Windows.Forms.TextBox();
            this.newQuesLabel = new System.Windows.Forms.Label();
            this.positionLabel = new System.Windows.Forms.Label();
            this.addLabelButton = new System.Windows.Forms.Button();
            this.addLabelLbl = new System.Windows.Forms.Label();
            this.labelBox = new System.Windows.Forms.TextBox();
            this.editQuestionPanel = new System.Windows.Forms.Panel();
            this.manageCoursesButton = new System.Windows.Forms.Button();
            this.manageCoursesPanel = new System.Windows.Forms.Panel();
            this.coursesTable = new System.Windows.Forms.DataGridView();
            this.courseSubjectTarget = new System.Windows.Forms.TextBox();
            this.searchByCourseSub = new System.Windows.Forms.CheckBox();
            this.searchByCourseName = new System.Windows.Forms.CheckBox();
            this.searchCourseButton = new System.Windows.Forms.Button();
            this.fillCourseButton = new System.Windows.Forms.Button();
            this.updateCourseButton = new System.Windows.Forms.Button();
            this.removeCourseButton = new System.Windows.Forms.Button();
            this.addCourseButton = new System.Windows.Forms.Button();
            this.newCourseAbbreLabel = new System.Windows.Forms.Label();
            this.newCourseLabel = new System.Windows.Forms.Label();
            this.subjectLabel4 = new System.Windows.Forms.Label();
            this.subjectLabel3 = new System.Windows.Forms.Label();
            this.subjectLabel1 = new System.Windows.Forms.Label();
            this.subjectLabel2 = new System.Windows.Forms.Label();
            this.course1stYrSectLabel = new System.Windows.Forms.Label();
            this.course2ndYrSectLabel = new System.Windows.Forms.Label();
            this.course3rdYrSectLabel = new System.Windows.Forms.Label();
            this.course4thYrSectLabel = new System.Windows.Forms.Label();
            this.courser4thYr1stSemSubLabel = new System.Windows.Forms.Label();
            this.course4thYr2ndSemSubLabel = new System.Windows.Forms.Label();
            this.course3rdYr2ndSemSubLabel = new System.Windows.Forms.Label();
            this.course3rdYr1stSemSubLabel = new System.Windows.Forms.Label();
            this.course2ndYr2ndSemSubLabel = new System.Windows.Forms.Label();
            this.course2ndYr1stSemSubLabel = new System.Windows.Forms.Label();
            this.course1stYr2ndSemSubLabel = new System.Windows.Forms.Label();
            this.course1stYr1stSemSubLabel = new System.Windows.Forms.Label();
            this.course4thYrLabel = new System.Windows.Forms.Label();
            this.course3rdYrLabel = new System.Windows.Forms.Label();
            this.course2ndYrLabel = new System.Windows.Forms.Label();
            this.course1stYrLabel = new System.Windows.Forms.Label();
            this.courseAbbreLabel = new System.Windows.Forms.Label();
            this.courseNameLabel = new System.Windows.Forms.Label();
            this.loginAdminPanel.SuspendLayout();
            this.mainAdminInput.SuspendLayout();
            this.extraAdminInput.SuspendLayout();
            this.studentDashboardPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.professorsData)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.professorTable)).BeginInit();
            this.professorsPanel.SuspendLayout();
            this.extraProfessorPanel.SuspendLayout();
            this.adminProfessorPanel.SuspendLayout();
            this.questionFormPanel.SuspendLayout();
            this.mostLikedPanel.SuspendLayout();
            this.additionalCommentPanel.SuspendLayout();
            this.studentsFeedbackPanel.SuspendLayout();
            this.professorsFeedbackSearch.SuspendLayout();
            this.studentsFeedbackSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.editQuestionPanel.SuspendLayout();
            this.manageCoursesPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.coursesTable)).BeginInit();
            this.SuspendLayout();
            // 
            // loginMenuButton
            // 
            this.loginMenuButton.Font = new System.Drawing.Font("Segoe UI", 10.25F);
            this.loginMenuButton.Image = ((System.Drawing.Image)(resources.GetObject("loginMenuButton.Image")));
            this.loginMenuButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.loginMenuButton.Location = new System.Drawing.Point(14, 54);
            this.loginMenuButton.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.loginMenuButton.Name = "loginMenuButton";
            this.loginMenuButton.Size = new System.Drawing.Size(179, 58);
            this.loginMenuButton.TabIndex = 0;
            this.loginMenuButton.Text = "Login Menu";
            this.loginMenuButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.loginMenuButton.UseVisualStyleBackColor = true;
            this.loginMenuButton.Click += new System.EventHandler(this.LoginMenuButton_Click);
            // 
            // dashboardButton
            // 
            this.dashboardButton.Font = new System.Drawing.Font("Segoe UI", 10.25F);
            this.dashboardButton.Image = ((System.Drawing.Image)(resources.GetObject("dashboardButton.Image")));
            this.dashboardButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.dashboardButton.Location = new System.Drawing.Point(14, 123);
            this.dashboardButton.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.dashboardButton.Name = "dashboardButton";
            this.dashboardButton.Size = new System.Drawing.Size(179, 54);
            this.dashboardButton.TabIndex = 1;
            this.dashboardButton.Text = "Dashboard";
            this.dashboardButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.dashboardButton.UseVisualStyleBackColor = true;
            this.dashboardButton.Click += new System.EventHandler(this.DashboardButton_Click);
            // 
            // professorButton
            // 
            this.professorButton.Font = new System.Drawing.Font("Segoe UI", 10.25F);
            this.professorButton.Image = ((System.Drawing.Image)(resources.GetObject("professorButton.Image")));
            this.professorButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.professorButton.Location = new System.Drawing.Point(14, 189);
            this.professorButton.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.professorButton.Name = "professorButton";
            this.professorButton.Size = new System.Drawing.Size(179, 59);
            this.professorButton.TabIndex = 2;
            this.professorButton.Text = "Professors";
            this.professorButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.professorButton.UseVisualStyleBackColor = true;
            this.professorButton.Click += new System.EventHandler(this.ProfessorButton_Click);
            // 
            // nextSemesterButton
            // 
            this.nextSemesterButton.Image = ((System.Drawing.Image)(resources.GetObject("nextSemesterButton.Image")));
            this.nextSemesterButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.nextSemesterButton.Location = new System.Drawing.Point(14, 513);
            this.nextSemesterButton.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.nextSemesterButton.Name = "nextSemesterButton";
            this.nextSemesterButton.Size = new System.Drawing.Size(155, 68);
            this.nextSemesterButton.TabIndex = 3;
            this.nextSemesterButton.Text = "Move to next semester/year";
            this.nextSemesterButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.nextSemesterButton.UseVisualStyleBackColor = true;
            // 
            // manageFormButton
            // 
            this.manageFormButton.Font = new System.Drawing.Font("Segoe UI", 10.25F);
            this.manageFormButton.Image = ((System.Drawing.Image)(resources.GetObject("manageFormButton.Image")));
            this.manageFormButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.manageFormButton.Location = new System.Drawing.Point(14, 390);
            this.manageFormButton.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.manageFormButton.Name = "manageFormButton";
            this.manageFormButton.Size = new System.Drawing.Size(179, 57);
            this.manageFormButton.TabIndex = 5;
            this.manageFormButton.Text = "Manage form";
            this.manageFormButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.manageFormButton.UseVisualStyleBackColor = true;
            this.manageFormButton.Click += new System.EventHandler(this.ManageFormButton_Click);
            // 
            // createAdminButton
            // 
            this.createAdminButton.Image = ((System.Drawing.Image)(resources.GetObject("createAdminButton.Image")));
            this.createAdminButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.createAdminButton.Location = new System.Drawing.Point(398, 317);
            this.createAdminButton.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.createAdminButton.Name = "createAdminButton";
            this.createAdminButton.Size = new System.Drawing.Size(202, 66);
            this.createAdminButton.TabIndex = 7;
            this.createAdminButton.Text = "Create admin account";
            this.createAdminButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.createAdminButton.UseVisualStyleBackColor = true;
            this.createAdminButton.Click += new System.EventHandler(this.CreateAdminButton_Click);
            // 
            // removeAdminButton
            // 
            this.removeAdminButton.Image = ((System.Drawing.Image)(resources.GetObject("removeAdminButton.Image")));
            this.removeAdminButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.removeAdminButton.Location = new System.Drawing.Point(166, 317);
            this.removeAdminButton.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.removeAdminButton.Name = "removeAdminButton";
            this.removeAdminButton.Size = new System.Drawing.Size(208, 66);
            this.removeAdminButton.TabIndex = 9;
            this.removeAdminButton.Text = "Remove admin account";
            this.removeAdminButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.removeAdminButton.UseVisualStyleBackColor = true;
            this.removeAdminButton.Click += new System.EventHandler(this.RemoveAdminButton_Click);
            // 
            // editAdminButton
            // 
            this.editAdminButton.Image = ((System.Drawing.Image)(resources.GetObject("editAdminButton.Image")));
            this.editAdminButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.editAdminButton.Location = new System.Drawing.Point(622, 317);
            this.editAdminButton.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.editAdminButton.Name = "editAdminButton";
            this.editAdminButton.Size = new System.Drawing.Size(176, 66);
            this.editAdminButton.TabIndex = 11;
            this.editAdminButton.Text = "Edit admin details";
            this.editAdminButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.editAdminButton.UseVisualStyleBackColor = true;
            this.editAdminButton.Click += new System.EventHandler(this.EditAdminButton_Click);
            // 
            // logoutButton
            // 
            this.logoutButton.Image = ((System.Drawing.Image)(resources.GetObject("logoutButton.Image")));
            this.logoutButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.logoutButton.Location = new System.Drawing.Point(821, 317);
            this.logoutButton.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.logoutButton.Name = "logoutButton";
            this.logoutButton.Size = new System.Drawing.Size(113, 66);
            this.logoutButton.TabIndex = 12;
            this.logoutButton.Text = "Logout";
            this.logoutButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.logoutButton.UseVisualStyleBackColor = true;
            this.logoutButton.Click += new System.EventHandler(this.BackAdminButton_Click);
            // 
            // addProfessorButton
            // 
            this.addProfessorButton.Image = ((System.Drawing.Image)(resources.GetObject("addProfessorButton.Image")));
            this.addProfessorButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.addProfessorButton.Location = new System.Drawing.Point(6, 356);
            this.addProfessorButton.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.addProfessorButton.Name = "addProfessorButton";
            this.addProfessorButton.Size = new System.Drawing.Size(195, 63);
            this.addProfessorButton.TabIndex = 13;
            this.addProfessorButton.Text = "Add professor";
            this.addProfessorButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.addProfessorButton.UseVisualStyleBackColor = true;
            // 
            // removeProfessorButton
            // 
            this.removeProfessorButton.Image = ((System.Drawing.Image)(resources.GetObject("removeProfessorButton.Image")));
            this.removeProfessorButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.removeProfessorButton.Location = new System.Drawing.Point(221, 356);
            this.removeProfessorButton.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.removeProfessorButton.Name = "removeProfessorButton";
            this.removeProfessorButton.Size = new System.Drawing.Size(196, 63);
            this.removeProfessorButton.TabIndex = 14;
            this.removeProfessorButton.Text = "Remove professor";
            this.removeProfessorButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.removeProfessorButton.UseVisualStyleBackColor = true;
            // 
            // editProfessorButton
            // 
            this.editProfessorButton.Image = ((System.Drawing.Image)(resources.GetObject("editProfessorButton.Image")));
            this.editProfessorButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.editProfessorButton.Location = new System.Drawing.Point(433, 356);
            this.editProfessorButton.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.editProfessorButton.Name = "editProfessorButton";
            this.editProfessorButton.Size = new System.Drawing.Size(195, 63);
            this.editProfessorButton.TabIndex = 15;
            this.editProfessorButton.Text = "Edit professor details";
            this.editProfessorButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.editProfessorButton.UseVisualStyleBackColor = true;
            // 
            // loginAdminPanel
            // 
            this.loginAdminPanel.Controls.Add(this.mainAdminInput);
            this.loginAdminPanel.Controls.Add(this.extraAdminInput);
            this.loginAdminPanel.Controls.Add(this.showAdminUpdateForm);
            this.loginAdminPanel.Controls.Add(this.loginAdminButton);
            this.loginAdminPanel.Controls.Add(this.logoutButton);
            this.loginAdminPanel.Controls.Add(this.editAdminButton);
            this.loginAdminPanel.Controls.Add(this.removeAdminButton);
            this.loginAdminPanel.Controls.Add(this.createAdminButton);
            this.loginAdminPanel.Location = new System.Drawing.Point(0, 12);
            this.loginAdminPanel.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.loginAdminPanel.Name = "loginAdminPanel";
            this.loginAdminPanel.Size = new System.Drawing.Size(12, 12);
            this.loginAdminPanel.TabIndex = 16;
            // 
            // mainAdminInput
            // 
            this.mainAdminInput.Controls.Add(this.adminPassword);
            this.mainAdminInput.Controls.Add(this.adminUsername);
            this.mainAdminInput.Controls.Add(this.usernameAdminLabel);
            this.mainAdminInput.Controls.Add(this.showAdminPassword);
            this.mainAdminInput.Controls.Add(this.passAdminLabel);
            this.mainAdminInput.Location = new System.Drawing.Point(142, 54);
            this.mainAdminInput.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.mainAdminInput.Name = "mainAdminInput";
            this.mainAdminInput.Size = new System.Drawing.Size(624, 102);
            this.mainAdminInput.TabIndex = 21;
            // 
            // adminPassword
            // 
            this.adminPassword.BackColor = System.Drawing.SystemColors.Window;
            this.adminPassword.BorderColor = System.Drawing.Color.Gray;
            this.adminPassword.BorderFocusColor = System.Drawing.Color.CornflowerBlue;
            this.adminPassword.BorderRadius = 10;
            this.adminPassword.BorderSize = 2;
            this.adminPassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5F);
            this.adminPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.adminPassword.Location = new System.Drawing.Point(242, 47);
            this.adminPassword.Margin = new System.Windows.Forms.Padding(4);
            this.adminPassword.Multiline = false;
            this.adminPassword.Name = "adminPassword";
            this.adminPassword.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.adminPassword.PasswordChar = true;
            this.adminPassword.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.adminPassword.PlaceholderText = "Enter password";
            this.adminPassword.Size = new System.Drawing.Size(192, 32);
            this.adminPassword.TabIndex = 23;
            this.adminPassword.Texts = "";
            this.adminPassword.UnderlinedStyle = false;
            // 
            // adminUsername
            // 
            this.adminUsername.BackColor = System.Drawing.SystemColors.Window;
            this.adminUsername.BorderColor = System.Drawing.Color.Gray;
            this.adminUsername.BorderFocusColor = System.Drawing.Color.CornflowerBlue;
            this.adminUsername.BorderRadius = 10;
            this.adminUsername.BorderSize = 2;
            this.adminUsername.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5F);
            this.adminUsername.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.adminUsername.Location = new System.Drawing.Point(15, 47);
            this.adminUsername.Margin = new System.Windows.Forms.Padding(4);
            this.adminUsername.Multiline = false;
            this.adminUsername.Name = "adminUsername";
            this.adminUsername.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.adminUsername.PasswordChar = false;
            this.adminUsername.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.adminUsername.PlaceholderText = "Enter username";
            this.adminUsername.Size = new System.Drawing.Size(192, 32);
            this.adminUsername.TabIndex = 22;
            this.adminUsername.Texts = "";
            this.adminUsername.UnderlinedStyle = false;
            // 
            // usernameAdminLabel
            // 
            this.usernameAdminLabel.AutoSize = true;
            this.usernameAdminLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.25F);
            this.usernameAdminLabel.Location = new System.Drawing.Point(17, 25);
            this.usernameAdminLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.usernameAdminLabel.Name = "usernameAdminLabel";
            this.usernameAdminLabel.Size = new System.Drawing.Size(141, 16);
            this.usernameAdminLabel.TabIndex = 0;
            this.usernameAdminLabel.Text = "Enter admin username";
            // 
            // showAdminPassword
            // 
            this.showAdminPassword.AutoSize = true;
            this.showAdminPassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.25F);
            this.showAdminPassword.Location = new System.Drawing.Point(469, 52);
            this.showAdminPassword.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.showAdminPassword.Name = "showAdminPassword";
            this.showAdminPassword.Size = new System.Drawing.Size(121, 20);
            this.showAdminPassword.TabIndex = 6;
            this.showAdminPassword.Text = "Show password";
            this.showAdminPassword.UseVisualStyleBackColor = true;
            this.showAdminPassword.CheckedChanged += new System.EventHandler(this.ShowAdminPassword_CheckedChanged);
            // 
            // passAdminLabel
            // 
            this.passAdminLabel.AutoSize = true;
            this.passAdminLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.25F);
            this.passAdminLabel.Location = new System.Drawing.Point(243, 26);
            this.passAdminLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.passAdminLabel.Name = "passAdminLabel";
            this.passAdminLabel.Size = new System.Drawing.Size(140, 16);
            this.passAdminLabel.TabIndex = 4;
            this.passAdminLabel.Text = "Enter admin password";
            // 
            // extraAdminInput
            // 
            this.extraAdminInput.Controls.Add(this.newAdminPassword);
            this.extraAdminInput.Controls.Add(this.newAdminUsername);
            this.extraAdminInput.Controls.Add(this.newPassAdminLabel);
            this.extraAdminInput.Controls.Add(this.newUserAdminLabel);
            this.extraAdminInput.Controls.Add(this.showNewAdminPassword);
            this.extraAdminInput.Location = new System.Drawing.Point(142, 173);
            this.extraAdminInput.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.extraAdminInput.Name = "extraAdminInput";
            this.extraAdminInput.Size = new System.Drawing.Size(624, 91);
            this.extraAdminInput.TabIndex = 21;
            // 
            // newAdminPassword
            // 
            this.newAdminPassword.BackColor = System.Drawing.SystemColors.Window;
            this.newAdminPassword.BorderColor = System.Drawing.Color.Gray;
            this.newAdminPassword.BorderFocusColor = System.Drawing.Color.CornflowerBlue;
            this.newAdminPassword.BorderRadius = 10;
            this.newAdminPassword.BorderSize = 2;
            this.newAdminPassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5F);
            this.newAdminPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.newAdminPassword.Location = new System.Drawing.Point(242, 44);
            this.newAdminPassword.Margin = new System.Windows.Forms.Padding(4);
            this.newAdminPassword.Multiline = false;
            this.newAdminPassword.Name = "newAdminPassword";
            this.newAdminPassword.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.newAdminPassword.PasswordChar = true;
            this.newAdminPassword.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.newAdminPassword.PlaceholderText = "Enter new password";
            this.newAdminPassword.Size = new System.Drawing.Size(192, 32);
            this.newAdminPassword.TabIndex = 24;
            this.newAdminPassword.Texts = "";
            this.newAdminPassword.UnderlinedStyle = false;
            // 
            // newAdminUsername
            // 
            this.newAdminUsername.BackColor = System.Drawing.SystemColors.Window;
            this.newAdminUsername.BorderColor = System.Drawing.Color.Gray;
            this.newAdminUsername.BorderFocusColor = System.Drawing.Color.CornflowerBlue;
            this.newAdminUsername.BorderRadius = 10;
            this.newAdminUsername.BorderSize = 2;
            this.newAdminUsername.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5F);
            this.newAdminUsername.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.newAdminUsername.Location = new System.Drawing.Point(16, 44);
            this.newAdminUsername.Margin = new System.Windows.Forms.Padding(4);
            this.newAdminUsername.Multiline = false;
            this.newAdminUsername.Name = "newAdminUsername";
            this.newAdminUsername.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.newAdminUsername.PasswordChar = false;
            this.newAdminUsername.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.newAdminUsername.PlaceholderText = "Enter new username";
            this.newAdminUsername.Size = new System.Drawing.Size(192, 32);
            this.newAdminUsername.TabIndex = 23;
            this.newAdminUsername.Texts = "";
            this.newAdminUsername.UnderlinedStyle = false;
            // 
            // newPassAdminLabel
            // 
            this.newPassAdminLabel.AutoSize = true;
            this.newPassAdminLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.25F);
            this.newPassAdminLabel.Location = new System.Drawing.Point(242, 22);
            this.newPassAdminLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.newPassAdminLabel.Name = "newPassAdminLabel";
            this.newPassAdminLabel.Size = new System.Drawing.Size(167, 16);
            this.newPassAdminLabel.TabIndex = 19;
            this.newPassAdminLabel.Text = "Enter new admin password";
            // 
            // newUserAdminLabel
            // 
            this.newUserAdminLabel.AutoSize = true;
            this.newUserAdminLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.25F);
            this.newUserAdminLabel.Location = new System.Drawing.Point(17, 23);
            this.newUserAdminLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.newUserAdminLabel.Name = "newUserAdminLabel";
            this.newUserAdminLabel.Size = new System.Drawing.Size(168, 16);
            this.newUserAdminLabel.TabIndex = 16;
            this.newUserAdminLabel.Text = "Enter new admin username";
            // 
            // showNewAdminPassword
            // 
            this.showNewAdminPassword.AutoSize = true;
            this.showNewAdminPassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.25F);
            this.showNewAdminPassword.Location = new System.Drawing.Point(469, 50);
            this.showNewAdminPassword.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.showNewAdminPassword.Name = "showNewAdminPassword";
            this.showNewAdminPassword.Size = new System.Drawing.Size(148, 20);
            this.showNewAdminPassword.TabIndex = 15;
            this.showNewAdminPassword.Text = "Show new password";
            this.showNewAdminPassword.UseVisualStyleBackColor = true;
            this.showNewAdminPassword.CheckedChanged += new System.EventHandler(this.ShowNewAdminPassword_CheckedChanged);
            // 
            // showAdminUpdateForm
            // 
            this.showAdminUpdateForm.AutoSize = true;
            this.showAdminUpdateForm.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.25F);
            this.showAdminUpdateForm.Location = new System.Drawing.Point(400, 414);
            this.showAdminUpdateForm.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.showAdminUpdateForm.Name = "showAdminUpdateForm";
            this.showAdminUpdateForm.Size = new System.Drawing.Size(185, 20);
            this.showAdminUpdateForm.TabIndex = 14;
            this.showAdminUpdateForm.Text = "Show creation/update form";
            this.showAdminUpdateForm.UseVisualStyleBackColor = true;
            this.showAdminUpdateForm.CheckedChanged += new System.EventHandler(this.ShowAdminUpdateForm_CheckedChanged);
            // 
            // loginAdminButton
            // 
            this.loginAdminButton.Image = ((System.Drawing.Image)(resources.GetObject("loginAdminButton.Image")));
            this.loginAdminButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.loginAdminButton.Location = new System.Drawing.Point(27, 317);
            this.loginAdminButton.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.loginAdminButton.Name = "loginAdminButton";
            this.loginAdminButton.Size = new System.Drawing.Size(113, 66);
            this.loginAdminButton.TabIndex = 13;
            this.loginAdminButton.Text = "Login";
            this.loginAdminButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.loginAdminButton.UseVisualStyleBackColor = true;
            this.loginAdminButton.Click += new System.EventHandler(this.LoginAdminButton_Click);
            // 
            // studentDashboardPanel
            // 
            this.studentDashboardPanel.Controls.Add(this.semesterLabel);
            this.studentDashboardPanel.Controls.Add(this.semesterMenu);
            this.studentDashboardPanel.Controls.Add(this.selectSubjectLabel);
            this.studentDashboardPanel.Controls.Add(this.selectSectionLabel);
            this.studentDashboardPanel.Controls.Add(this.selectYearLevel);
            this.studentDashboardPanel.Controls.Add(this.selectCourseLabel);
            this.studentDashboardPanel.Controls.Add(this.selectProfessorButton);
            this.studentDashboardPanel.Controls.Add(this.professorsData);
            this.studentDashboardPanel.Controls.Add(this.subjectMenu);
            this.studentDashboardPanel.Controls.Add(this.sectionMenu);
            this.studentDashboardPanel.Controls.Add(this.yearMenu);
            this.studentDashboardPanel.Controls.Add(this.coursesMenu);
            this.studentDashboardPanel.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.studentDashboardPanel.Location = new System.Drawing.Point(0, 0);
            this.studentDashboardPanel.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.studentDashboardPanel.Name = "studentDashboardPanel";
            this.studentDashboardPanel.Size = new System.Drawing.Size(12, 12);
            this.studentDashboardPanel.TabIndex = 20;
            this.studentDashboardPanel.Visible = false;
            // 
            // semesterLabel
            // 
            this.semesterLabel.AutoSize = true;
            this.semesterLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.semesterLabel.Location = new System.Drawing.Point(490, 48);
            this.semesterLabel.Name = "semesterLabel";
            this.semesterLabel.Size = new System.Drawing.Size(112, 20);
            this.semesterLabel.TabIndex = 11;
            this.semesterLabel.Text = "Select semester";
            // 
            // semesterMenu
            // 
            this.semesterMenu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.semesterMenu.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.semesterMenu.FormattingEnabled = true;
            this.semesterMenu.Items.AddRange(new object[] {
            "1",
            "2"});
            this.semesterMenu.Location = new System.Drawing.Point(529, 75);
            this.semesterMenu.Name = "semesterMenu";
            this.semesterMenu.Size = new System.Drawing.Size(37, 26);
            this.semesterMenu.TabIndex = 10;
            // 
            // selectSubjectLabel
            // 
            this.selectSubjectLabel.AutoSize = true;
            this.selectSubjectLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.selectSubjectLabel.Location = new System.Drawing.Point(665, 48);
            this.selectSubjectLabel.Name = "selectSubjectLabel";
            this.selectSubjectLabel.Size = new System.Drawing.Size(100, 20);
            this.selectSubjectLabel.TabIndex = 9;
            this.selectSubjectLabel.Text = "Select subject";
            // 
            // selectSectionLabel
            // 
            this.selectSectionLabel.AutoSize = true;
            this.selectSectionLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.selectSectionLabel.Location = new System.Drawing.Point(355, 48);
            this.selectSectionLabel.Name = "selectSectionLabel";
            this.selectSectionLabel.Size = new System.Drawing.Size(100, 20);
            this.selectSectionLabel.TabIndex = 8;
            this.selectSectionLabel.Text = "Select section";
            // 
            // selectYearLevel
            // 
            this.selectYearLevel.AutoSize = true;
            this.selectYearLevel.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.selectYearLevel.Location = new System.Drawing.Point(213, 47);
            this.selectYearLevel.Name = "selectYearLevel";
            this.selectYearLevel.Size = new System.Drawing.Size(81, 20);
            this.selectYearLevel.TabIndex = 7;
            this.selectYearLevel.Text = "Select year";
            // 
            // selectCourseLabel
            // 
            this.selectCourseLabel.AutoSize = true;
            this.selectCourseLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.selectCourseLabel.Location = new System.Drawing.Point(57, 48);
            this.selectCourseLabel.Name = "selectCourseLabel";
            this.selectCourseLabel.Size = new System.Drawing.Size(96, 20);
            this.selectCourseLabel.TabIndex = 6;
            this.selectCourseLabel.Text = "Select course";
            // 
            // selectProfessorButton
            // 
            this.selectProfessorButton.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.selectProfessorButton.Image = ((System.Drawing.Image)(resources.GetObject("selectProfessorButton.Image")));
            this.selectProfessorButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.selectProfessorButton.Location = new System.Drawing.Point(243, 440);
            this.selectProfessorButton.Name = "selectProfessorButton";
            this.selectProfessorButton.Size = new System.Drawing.Size(341, 53);
            this.selectProfessorButton.TabIndex = 5;
            this.selectProfessorButton.Text = "Provide feedback on selected professor";
            this.selectProfessorButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.selectProfessorButton.UseVisualStyleBackColor = true;
            // 
            // professorsData
            // 
            this.professorsData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.professorsData.Location = new System.Drawing.Point(52, 133);
            this.professorsData.Name = "professorsData";
            this.professorsData.Size = new System.Drawing.Size(742, 287);
            this.professorsData.TabIndex = 4;
            // 
            // subjectMenu
            // 
            this.subjectMenu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.subjectMenu.Enabled = false;
            this.subjectMenu.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.subjectMenu.FormattingEnabled = true;
            this.subjectMenu.Location = new System.Drawing.Point(634, 75);
            this.subjectMenu.Name = "subjectMenu";
            this.subjectMenu.Size = new System.Drawing.Size(160, 26);
            this.subjectMenu.TabIndex = 3;
            // 
            // sectionMenu
            // 
            this.sectionMenu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.sectionMenu.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.sectionMenu.FormattingEnabled = true;
            this.sectionMenu.Location = new System.Drawing.Point(353, 75);
            this.sectionMenu.Name = "sectionMenu";
            this.sectionMenu.Size = new System.Drawing.Size(100, 26);
            this.sectionMenu.TabIndex = 2;
            // 
            // yearMenu
            // 
            this.yearMenu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.yearMenu.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.yearMenu.FormattingEnabled = true;
            this.yearMenu.Location = new System.Drawing.Point(203, 75);
            this.yearMenu.Name = "yearMenu";
            this.yearMenu.Size = new System.Drawing.Size(100, 26);
            this.yearMenu.TabIndex = 1;
            // 
            // coursesMenu
            // 
            this.coursesMenu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.coursesMenu.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.coursesMenu.FormattingEnabled = true;
            this.coursesMenu.Location = new System.Drawing.Point(54, 75);
            this.coursesMenu.Name = "coursesMenu";
            this.coursesMenu.Size = new System.Drawing.Size(100, 26);
            this.coursesMenu.TabIndex = 0;
            // 
            // viewProfStatsButton
            // 
            this.viewProfStatsButton.Image = ((System.Drawing.Image)(resources.GetObject("viewProfStatsButton.Image")));
            this.viewProfStatsButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.viewProfStatsButton.Location = new System.Drawing.Point(652, 356);
            this.viewProfStatsButton.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.viewProfStatsButton.Name = "viewProfStatsButton";
            this.viewProfStatsButton.Size = new System.Drawing.Size(196, 63);
            this.viewProfStatsButton.TabIndex = 25;
            this.viewProfStatsButton.Text = "Professor statistics";
            this.viewProfStatsButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.viewProfStatsButton.UseVisualStyleBackColor = true;
            // 
            // professorName
            // 
            this.professorName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.professorName.Location = new System.Drawing.Point(5, 36);
            this.professorName.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.professorName.Name = "professorName";
            this.professorName.Size = new System.Drawing.Size(196, 23);
            this.professorName.TabIndex = 27;
            this.profToolTip.SetToolTip(this.professorName, "This field is only used for removing a professor \r\nor updating professor informat" +
        "ion in the system");
            // 
            // newProfessorName
            // 
            this.newProfessorName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.newProfessorName.Location = new System.Drawing.Point(219, 36);
            this.newProfessorName.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.newProfessorName.Name = "newProfessorName";
            this.newProfessorName.Size = new System.Drawing.Size(196, 23);
            this.newProfessorName.TabIndex = 28;
            this.profToolTip.SetToolTip(this.newProfessorName, "Use this field when adding a new professor");
            // 
            // newProfDepartment
            // 
            this.newProfDepartment.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.newProfDepartment.Location = new System.Drawing.Point(652, 34);
            this.newProfDepartment.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.newProfDepartment.Name = "newProfDepartment";
            this.newProfDepartment.Size = new System.Drawing.Size(196, 23);
            this.newProfDepartment.TabIndex = 29;
            this.profToolTip.SetToolTip(this.newProfDepartment, "Separate multiple entries with semicolon\r\n(e.g., IT Department;Values Department)" +
        "");
            // 
            // profNameLabel
            // 
            this.profNameLabel.AutoSize = true;
            this.profNameLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.25F);
            this.profNameLabel.Location = new System.Drawing.Point(38, 15);
            this.profNameLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.profNameLabel.Name = "profNameLabel";
            this.profNameLabel.Size = new System.Drawing.Size(135, 16);
            this.profNameLabel.TabIndex = 31;
            this.profNameLabel.Text = "Enter professor name";
            // 
            // newProfNameLabel
            // 
            this.newProfNameLabel.AutoSize = true;
            this.newProfNameLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.25F);
            this.newProfNameLabel.Location = new System.Drawing.Point(237, 15);
            this.newProfNameLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.newProfNameLabel.Name = "newProfNameLabel";
            this.newProfNameLabel.Size = new System.Drawing.Size(162, 16);
            this.newProfNameLabel.TabIndex = 32;
            this.newProfNameLabel.Text = "Enter new professor name";
            // 
            // professorDepLabel
            // 
            this.professorDepLabel.AutoSize = true;
            this.professorDepLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.25F);
            this.professorDepLabel.Location = new System.Drawing.Point(694, 13);
            this.professorDepLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.professorDepLabel.Name = "professorDepLabel";
            this.professorDepLabel.Size = new System.Drawing.Size(109, 16);
            this.professorDepLabel.TabIndex = 34;
            this.professorDepLabel.Text = "Enter department";
            // 
            // searchDepartment
            // 
            this.searchDepartment.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.searchDepartment.Location = new System.Drawing.Point(654, 33);
            this.searchDepartment.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.searchDepartment.Name = "searchDepartment";
            this.searchDepartment.Size = new System.Drawing.Size(196, 23);
            this.searchDepartment.TabIndex = 39;
            this.profToolTip.SetToolTip(this.searchDepartment, "Separate multiple entries with colon and space\r\n    (e.g., IT Department, Values " +
        "Department)\r\n");
            // 
            // searchSubject
            // 
            this.searchSubject.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.searchSubject.Location = new System.Drawing.Point(436, 33);
            this.searchSubject.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.searchSubject.Name = "searchSubject";
            this.searchSubject.Size = new System.Drawing.Size(194, 23);
            this.searchSubject.TabIndex = 38;
            this.profToolTip.SetToolTip(this.searchSubject, "Separate multiple entries with colon and space\r\n         (e.g., Scripture 3, Ethi" +
        "cs, Statistics)\r\n");
            // 
            // searchName
            // 
            this.searchName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.searchName.Location = new System.Drawing.Point(225, 33);
            this.searchName.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.searchName.Name = "searchName";
            this.searchName.Size = new System.Drawing.Size(194, 23);
            this.searchName.TabIndex = 37;
            // 
            // searchByName
            // 
            this.searchByName.AutoSize = true;
            this.searchByName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.25F);
            this.searchByName.Location = new System.Drawing.Point(285, 9);
            this.searchByName.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.searchByName.Name = "searchByName";
            this.searchByName.Size = new System.Drawing.Size(82, 20);
            this.searchByName.TabIndex = 43;
            this.searchByName.Text = "By Name";
            this.searchByName.UseVisualStyleBackColor = true;
            // 
            // searchBySub
            // 
            this.searchBySub.AutoSize = true;
            this.searchBySub.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.25F);
            this.searchBySub.Location = new System.Drawing.Point(489, 9);
            this.searchBySub.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.searchBySub.Name = "searchBySub";
            this.searchBySub.Size = new System.Drawing.Size(90, 20);
            this.searchBySub.TabIndex = 44;
            this.searchBySub.Text = "By Subject";
            this.searchBySub.UseVisualStyleBackColor = true;
            // 
            // searchByDep
            // 
            this.searchByDep.AutoSize = true;
            this.searchByDep.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.25F);
            this.searchByDep.Location = new System.Drawing.Point(691, 9);
            this.searchByDep.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.searchByDep.Name = "searchByDep";
            this.searchByDep.Size = new System.Drawing.Size(115, 20);
            this.searchByDep.TabIndex = 45;
            this.searchByDep.Text = "By Department";
            this.searchByDep.UseVisualStyleBackColor = true;
            // 
            // searchModeButton
            // 
            this.searchModeButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.25F);
            this.searchModeButton.Image = ((System.Drawing.Image)(resources.GetObject("searchModeButton.Image")));
            this.searchModeButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.searchModeButton.Location = new System.Drawing.Point(9, 4);
            this.searchModeButton.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.searchModeButton.Name = "searchModeButton";
            this.searchModeButton.Size = new System.Drawing.Size(193, 54);
            this.searchModeButton.TabIndex = 47;
            this.searchModeButton.Text = "Search professor";
            this.searchModeButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.searchModeButton.UseVisualStyleBackColor = true;
            // 
            // professorTable
            // 
            this.professorTable.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.professorTable.Location = new System.Drawing.Point(10, 73);
            this.professorTable.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.professorTable.Name = "professorTable";
            this.professorTable.Size = new System.Drawing.Size(840, 265);
            this.professorTable.TabIndex = 48;
            // 
            // profToolTip
            // 
            this.profToolTip.AutomaticDelay = 0;
            this.profToolTip.AutoPopDelay = 15000;
            this.profToolTip.InitialDelay = 10;
            this.profToolTip.ReshowDelay = 10;
            // 
            // removeQuestionButton
            // 
            this.removeQuestionButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.25F);
            this.removeQuestionButton.Image = ((System.Drawing.Image)(resources.GetObject("removeQuestionButton.Image")));
            this.removeQuestionButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.removeQuestionButton.Location = new System.Drawing.Point(677, 8);
            this.removeQuestionButton.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.removeQuestionButton.Name = "removeQuestionButton";
            this.removeQuestionButton.Size = new System.Drawing.Size(180, 52);
            this.removeQuestionButton.TabIndex = 59;
            this.removeQuestionButton.Text = "Remove item";
            this.removeQuestionButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.profToolTip.SetToolTip(this.removeQuestionButton, "Enter question number to remove specific question\r\nIf no number is entered, the l" +
        "ast question is removed");
            this.removeQuestionButton.UseVisualStyleBackColor = true;
            this.removeQuestionButton.Click += new System.EventHandler(this.RemoveQuestionButton_Click);
            // 
            // prof1stYr1stSemSubs
            // 
            this.prof1stYr1stSemSubs.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.prof1stYr1stSemSubs.Location = new System.Drawing.Point(5, 99);
            this.prof1stYr1stSemSubs.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.prof1stYr1stSemSubs.Multiline = true;
            this.prof1stYr1stSemSubs.Name = "prof1stYr1stSemSubs";
            this.prof1stYr1stSemSubs.Size = new System.Drawing.Size(195, 100);
            this.prof1stYr1stSemSubs.TabIndex = 35;
            this.profToolTip.SetToolTip(this.prof1stYr1stSemSubs, "This field is used for adding and \r\nupdating a professor in the system\r\nSeparate " +
        "entries with comma and space (, ) ");
            // 
            // profCourses
            // 
            this.profCourses.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.profCourses.Location = new System.Drawing.Point(435, 35);
            this.profCourses.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.profCourses.Name = "profCourses";
            this.profCourses.Size = new System.Drawing.Size(196, 23);
            this.profCourses.TabIndex = 37;
            this.profToolTip.SetToolTip(this.profCourses, "Use this field when adding a new professor");
            // 
            // prof2ndYr1stSemSubs
            // 
            this.prof2ndYr1stSemSubs.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.prof2ndYr1stSemSubs.Location = new System.Drawing.Point(220, 99);
            this.prof2ndYr1stSemSubs.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.prof2ndYr1stSemSubs.Multiline = true;
            this.prof2ndYr1stSemSubs.Name = "prof2ndYr1stSemSubs";
            this.prof2ndYr1stSemSubs.Size = new System.Drawing.Size(195, 100);
            this.prof2ndYr1stSemSubs.TabIndex = 39;
            this.profToolTip.SetToolTip(this.prof2ndYr1stSemSubs, "This field is used for adding and \r\nupdating a professor in the system\r\nSeparate " +
        "entries with comma and space (, ) ");
            // 
            // prof3rdYr1stSemSubs
            // 
            this.prof3rdYr1stSemSubs.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.prof3rdYr1stSemSubs.Location = new System.Drawing.Point(436, 99);
            this.prof3rdYr1stSemSubs.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.prof3rdYr1stSemSubs.Multiline = true;
            this.prof3rdYr1stSemSubs.Name = "prof3rdYr1stSemSubs";
            this.prof3rdYr1stSemSubs.Size = new System.Drawing.Size(195, 100);
            this.prof3rdYr1stSemSubs.TabIndex = 41;
            this.profToolTip.SetToolTip(this.prof3rdYr1stSemSubs, "This field is used for adding and \r\nupdating a professor in the system\r\nSeparate " +
        "entries with comma and space (, ) ");
            // 
            // prof4thYr1stSemSubjects
            // 
            this.prof4thYr1stSemSubjects.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.prof4thYr1stSemSubjects.Location = new System.Drawing.Point(653, 99);
            this.prof4thYr1stSemSubjects.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.prof4thYr1stSemSubjects.Multiline = true;
            this.prof4thYr1stSemSubjects.Name = "prof4thYr1stSemSubjects";
            this.prof4thYr1stSemSubjects.Size = new System.Drawing.Size(195, 100);
            this.prof4thYr1stSemSubjects.TabIndex = 43;
            this.profToolTip.SetToolTip(this.prof4thYr1stSemSubjects, "This field is used for adding and \r\nupdating a professor in the system\r\nSeparate " +
        "entries with comma and space (, ) ");
            // 
            // saveChangesButton
            // 
            this.saveChangesButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.25F);
            this.saveChangesButton.Image = ((System.Drawing.Image)(resources.GetObject("saveChangesButton.Image")));
            this.saveChangesButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.saveChangesButton.Location = new System.Drawing.Point(677, 66);
            this.saveChangesButton.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.saveChangesButton.Name = "saveChangesButton";
            this.saveChangesButton.Size = new System.Drawing.Size(180, 55);
            this.saveChangesButton.TabIndex = 67;
            this.saveChangesButton.Text = "Save form changes";
            this.saveChangesButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.profToolTip.SetToolTip(this.saveChangesButton, "Enter question number to remove specific question\r\nIf no number is entered, the l" +
        "ast question is removed");
            this.saveChangesButton.UseVisualStyleBackColor = true;
            this.saveChangesButton.Click += new System.EventHandler(this.SaveChangesButton_Click);
            // 
            // removeQuestionBox
            // 
            this.removeQuestionBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.removeQuestionBox.Location = new System.Drawing.Point(592, 22);
            this.removeQuestionBox.Name = "removeQuestionBox";
            this.removeQuestionBox.Size = new System.Drawing.Size(66, 23);
            this.removeQuestionBox.TabIndex = 61;
            this.profToolTip.SetToolTip(this.removeQuestionBox, "Enter column number to remove a question or label");
            // 
            // newCourseAbbre
            // 
            this.newCourseAbbre.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.newCourseAbbre.Location = new System.Drawing.Point(831, 49);
            this.newCourseAbbre.Multiline = true;
            this.newCourseAbbre.Name = "newCourseAbbre";
            this.newCourseAbbre.Size = new System.Drawing.Size(140, 23);
            this.newCourseAbbre.TabIndex = 38;
            this.profToolTip.SetToolTip(this.newCourseAbbre, "Use this field when adding or updating a course");
            // 
            // newCourseName
            // 
            this.newCourseName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.newCourseName.Location = new System.Drawing.Point(241, 49);
            this.newCourseName.Name = "newCourseName";
            this.newCourseName.Size = new System.Drawing.Size(347, 23);
            this.newCourseName.TabIndex = 37;
            this.profToolTip.SetToolTip(this.newCourseName, "Use this field when adding or updating a new course");
            // 
            // fourthYr2ndSemSubjects
            // 
            this.fourthYr2ndSemSubjects.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.fourthYr2ndSemSubjects.Location = new System.Drawing.Point(831, 356);
            this.fourthYr2ndSemSubjects.Multiline = true;
            this.fourthYr2ndSemSubjects.Name = "fourthYr2ndSemSubjects";
            this.fourthYr2ndSemSubjects.Size = new System.Drawing.Size(140, 100);
            this.fourthYr2ndSemSubjects.TabIndex = 14;
            this.profToolTip.SetToolTip(this.fourthYr2ndSemSubjects, "Use this field when adding or updating a new course\r\nSeparate multiple entries wi" +
        "th comma and space (, )\r\n");
            // 
            // thirdYr2ndSemSubjects
            // 
            this.thirdYr2ndSemSubjects.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.thirdYr2ndSemSubjects.Location = new System.Drawing.Point(587, 356);
            this.thirdYr2ndSemSubjects.Multiline = true;
            this.thirdYr2ndSemSubjects.Name = "thirdYr2ndSemSubjects";
            this.thirdYr2ndSemSubjects.Size = new System.Drawing.Size(140, 100);
            this.thirdYr2ndSemSubjects.TabIndex = 13;
            this.profToolTip.SetToolTip(this.thirdYr2ndSemSubjects, "Use this field when adding or updating a new course\r\nSeparate multiple entries wi" +
        "th comma and space (, )\r\n");
            // 
            // secondYr2ndSemSubjects
            // 
            this.secondYr2ndSemSubjects.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.secondYr2ndSemSubjects.Location = new System.Drawing.Point(344, 356);
            this.secondYr2ndSemSubjects.Multiline = true;
            this.secondYr2ndSemSubjects.Name = "secondYr2ndSemSubjects";
            this.secondYr2ndSemSubjects.Size = new System.Drawing.Size(140, 100);
            this.secondYr2ndSemSubjects.TabIndex = 12;
            this.profToolTip.SetToolTip(this.secondYr2ndSemSubjects, "Use this field when adding or updating a new course\r\nSeparate multiple entries wi" +
        "th comma and space (, )\r\n");
            // 
            // firstYr2ndSemSubjects
            // 
            this.firstYr2ndSemSubjects.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.firstYr2ndSemSubjects.Location = new System.Drawing.Point(101, 355);
            this.firstYr2ndSemSubjects.Multiline = true;
            this.firstYr2ndSemSubjects.Name = "firstYr2ndSemSubjects";
            this.firstYr2ndSemSubjects.Size = new System.Drawing.Size(140, 100);
            this.firstYr2ndSemSubjects.TabIndex = 11;
            this.profToolTip.SetToolTip(this.firstYr2ndSemSubjects, "Use this field when adding or updating a new course\r\nSeparate multiple entries wi" +
        "th comma and space (, )\r\n");
            // 
            // fourthYearSections
            // 
            this.fourthYearSections.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.fourthYearSections.Location = new System.Drawing.Point(831, 113);
            this.fourthYearSections.Multiline = true;
            this.fourthYearSections.Name = "fourthYearSections";
            this.fourthYearSections.Size = new System.Drawing.Size(140, 80);
            this.fourthYearSections.TabIndex = 10;
            this.profToolTip.SetToolTip(this.fourthYearSections, "Use this field when adding or updating a new course\r\nSeparate multiple entries wi" +
        "th comma and space (, )\r\n");
            // 
            // fourthYr1stSemSubjects
            // 
            this.fourthYr1stSemSubjects.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.fourthYr1stSemSubjects.Location = new System.Drawing.Point(831, 235);
            this.fourthYr1stSemSubjects.Multiline = true;
            this.fourthYr1stSemSubjects.Name = "fourthYr1stSemSubjects";
            this.fourthYr1stSemSubjects.Size = new System.Drawing.Size(140, 100);
            this.fourthYr1stSemSubjects.TabIndex = 9;
            this.profToolTip.SetToolTip(this.fourthYr1stSemSubjects, "Use this field when adding or updating a new course\r\nSeparate multiple entries wi" +
        "th comma and space (, )\r\n");
            // 
            // firstYr1stSemSubjects
            // 
            this.firstYr1stSemSubjects.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.firstYr1stSemSubjects.Location = new System.Drawing.Point(102, 235);
            this.firstYr1stSemSubjects.Multiline = true;
            this.firstYr1stSemSubjects.Name = "firstYr1stSemSubjects";
            this.firstYr1stSemSubjects.Size = new System.Drawing.Size(140, 100);
            this.firstYr1stSemSubjects.TabIndex = 8;
            this.profToolTip.SetToolTip(this.firstYr1stSemSubjects, "Use this field when adding or updating a new course\r\nSeparate multiple entries wi" +
        "th comma and space (, )\r\n");
            // 
            // firstYearSections
            // 
            this.firstYearSections.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.firstYearSections.Location = new System.Drawing.Point(101, 116);
            this.firstYearSections.Multiline = true;
            this.firstYearSections.Name = "firstYearSections";
            this.firstYearSections.Size = new System.Drawing.Size(140, 80);
            this.firstYearSections.TabIndex = 7;
            this.profToolTip.SetToolTip(this.firstYearSections, "Use this field when adding or updating a new course\r\nSeparate multiple entries wi" +
        "th comma and space (, )\r\n");
            // 
            // thirdYearSections
            // 
            this.thirdYearSections.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.thirdYearSections.Location = new System.Drawing.Point(587, 114);
            this.thirdYearSections.Multiline = true;
            this.thirdYearSections.Name = "thirdYearSections";
            this.thirdYearSections.Size = new System.Drawing.Size(140, 80);
            this.thirdYearSections.TabIndex = 6;
            this.profToolTip.SetToolTip(this.thirdYearSections, "Use this field when adding or updating a new course\r\nSeparate multiple entries wi" +
        "th comma and space (, )\r\n");
            // 
            // thirdYr1stSemSubjects
            // 
            this.thirdYr1stSemSubjects.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.thirdYr1stSemSubjects.Location = new System.Drawing.Point(587, 235);
            this.thirdYr1stSemSubjects.Multiline = true;
            this.thirdYr1stSemSubjects.Name = "thirdYr1stSemSubjects";
            this.thirdYr1stSemSubjects.Size = new System.Drawing.Size(140, 100);
            this.thirdYr1stSemSubjects.TabIndex = 5;
            this.profToolTip.SetToolTip(this.thirdYr1stSemSubjects, "Use this field when adding or updating a new course\r\nSeparate multiple entries wi" +
        "th comma and space (, )\r\n");
            // 
            // secondYearSections
            // 
            this.secondYearSections.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.secondYearSections.Location = new System.Drawing.Point(346, 116);
            this.secondYearSections.Multiline = true;
            this.secondYearSections.Name = "secondYearSections";
            this.secondYearSections.Size = new System.Drawing.Size(140, 80);
            this.secondYearSections.TabIndex = 4;
            this.profToolTip.SetToolTip(this.secondYearSections, "Use this field when adding or updating a new course\r\nSeparate multiple entries wi" +
        "th comma and space (, )\r\n");
            // 
            // secondYr1stSemSubjects
            // 
            this.secondYr1stSemSubjects.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.secondYr1stSemSubjects.Location = new System.Drawing.Point(344, 235);
            this.secondYr1stSemSubjects.Multiline = true;
            this.secondYr1stSemSubjects.Name = "secondYr1stSemSubjects";
            this.secondYr1stSemSubjects.Size = new System.Drawing.Size(140, 100);
            this.secondYr1stSemSubjects.TabIndex = 3;
            this.profToolTip.SetToolTip(this.secondYr1stSemSubjects, "Use this field when adding or updating a new course\r\nSeparate multiple entries wi" +
        "th comma and space (, )\r\n");
            // 
            // courseAbbre
            // 
            this.courseAbbre.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.courseAbbre.Location = new System.Drawing.Point(831, 13);
            this.courseAbbre.Multiline = true;
            this.courseAbbre.Name = "courseAbbre";
            this.courseAbbre.Size = new System.Drawing.Size(140, 23);
            this.courseAbbre.TabIndex = 2;
            this.profToolTip.SetToolTip(this.courseAbbre, "Use this field only to remove or update ");
            // 
            // courseName
            // 
            this.courseName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.courseName.Location = new System.Drawing.Point(241, 13);
            this.courseName.Name = "courseName";
            this.courseName.Size = new System.Drawing.Size(347, 23);
            this.courseName.TabIndex = 1;
            this.profToolTip.SetToolTip(this.courseName, "Use this field only to remove or update \r\nan existing course in the database");
            // 
            // prof1stYr2ndSemSubs
            // 
            this.prof1stYr2ndSemSubs.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.prof1stYr2ndSemSubs.Location = new System.Drawing.Point(5, 239);
            this.prof1stYr2ndSemSubs.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.prof1stYr2ndSemSubs.Multiline = true;
            this.prof1stYr2ndSemSubs.Name = "prof1stYr2ndSemSubs";
            this.prof1stYr2ndSemSubs.Size = new System.Drawing.Size(195, 100);
            this.prof1stYr2ndSemSubs.TabIndex = 45;
            this.profToolTip.SetToolTip(this.prof1stYr2ndSemSubs, "This field is used for adding and \r\nupdating a professor in the system\r\nSeparate " +
        "entries with comma and space (, ) ");
            // 
            // prof2ndYr2ndSemSubs
            // 
            this.prof2ndYr2ndSemSubs.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.prof2ndYr2ndSemSubs.Location = new System.Drawing.Point(220, 237);
            this.prof2ndYr2ndSemSubs.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.prof2ndYr2ndSemSubs.Multiline = true;
            this.prof2ndYr2ndSemSubs.Name = "prof2ndYr2ndSemSubs";
            this.prof2ndYr2ndSemSubs.Size = new System.Drawing.Size(195, 100);
            this.prof2ndYr2ndSemSubs.TabIndex = 46;
            this.profToolTip.SetToolTip(this.prof2ndYr2ndSemSubs, "This field is used for adding and \r\nupdating a professor in the system\r\nSeparate " +
        "entries with comma and space (, ) ");
            // 
            // prof3rdYr2ndSemSubs
            // 
            this.prof3rdYr2ndSemSubs.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.prof3rdYr2ndSemSubs.Location = new System.Drawing.Point(436, 237);
            this.prof3rdYr2ndSemSubs.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.prof3rdYr2ndSemSubs.Multiline = true;
            this.prof3rdYr2ndSemSubs.Name = "prof3rdYr2ndSemSubs";
            this.prof3rdYr2ndSemSubs.Size = new System.Drawing.Size(195, 100);
            this.prof3rdYr2ndSemSubs.TabIndex = 47;
            this.profToolTip.SetToolTip(this.prof3rdYr2ndSemSubs, "This field is used for adding and \r\nupdating a professor in the system\r\nSeparate " +
        "entries with comma and space (, ) ");
            // 
            // prof4thYr2ndSemSubjects
            // 
            this.prof4thYr2ndSemSubjects.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.prof4thYr2ndSemSubjects.Location = new System.Drawing.Point(653, 237);
            this.prof4thYr2ndSemSubjects.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.prof4thYr2ndSemSubjects.Multiline = true;
            this.prof4thYr2ndSemSubjects.Name = "prof4thYr2ndSemSubjects";
            this.prof4thYr2ndSemSubjects.Size = new System.Drawing.Size(195, 100);
            this.prof4thYr2ndSemSubjects.TabIndex = 48;
            this.profToolTip.SetToolTip(this.prof4thYr2ndSemSubjects, "This field is used for adding and \r\nupdating a professor in the system\r\nSeparate " +
        "entries with comma and space (, ) ");
            // 
            // professorsPanel
            // 
            this.professorsPanel.AutoScroll = true;
            this.professorsPanel.Controls.Add(this.extraProfessorPanel);
            this.professorsPanel.Controls.Add(this.adminProfessorPanel);
            this.professorsPanel.Location = new System.Drawing.Point(12, 12);
            this.professorsPanel.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.professorsPanel.Name = "professorsPanel";
            this.professorsPanel.Size = new System.Drawing.Size(12, 12);
            this.professorsPanel.TabIndex = 49;
            // 
            // extraProfessorPanel
            // 
            this.extraProfessorPanel.Controls.Add(this.searchModeButton);
            this.extraProfessorPanel.Controls.Add(this.searchName);
            this.extraProfessorPanel.Controls.Add(this.searchSubject);
            this.extraProfessorPanel.Controls.Add(this.professorTable);
            this.extraProfessorPanel.Controls.Add(this.searchDepartment);
            this.extraProfessorPanel.Controls.Add(this.searchByName);
            this.extraProfessorPanel.Controls.Add(this.searchByDep);
            this.extraProfessorPanel.Controls.Add(this.searchBySub);
            this.extraProfessorPanel.Location = new System.Drawing.Point(26, 431);
            this.extraProfessorPanel.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.extraProfessorPanel.Name = "extraProfessorPanel";
            this.extraProfessorPanel.Size = new System.Drawing.Size(855, 345);
            this.extraProfessorPanel.TabIndex = 51;
            // 
            // adminProfessorPanel
            // 
            this.adminProfessorPanel.Controls.Add(this.fourthYear2ndSemLabel);
            this.adminProfessorPanel.Controls.Add(this.thirdYear1stSemLabel);
            this.adminProfessorPanel.Controls.Add(this.thirdYear2ndSemLabel);
            this.adminProfessorPanel.Controls.Add(this.secondYear2ndSemLabel);
            this.adminProfessorPanel.Controls.Add(this.firstYear2ndSemLabel);
            this.adminProfessorPanel.Controls.Add(this.prof4thYr2ndSemSubjects);
            this.adminProfessorPanel.Controls.Add(this.prof3rdYr2ndSemSubs);
            this.adminProfessorPanel.Controls.Add(this.prof2ndYr2ndSemSubs);
            this.adminProfessorPanel.Controls.Add(this.prof1stYr2ndSemSubs);
            this.adminProfessorPanel.Controls.Add(this.professor4thSubLabel);
            this.adminProfessorPanel.Controls.Add(this.prof4thYr1stSemSubjects);
            this.adminProfessorPanel.Controls.Add(this.prof3rdYr1stSemSubs);
            this.adminProfessorPanel.Controls.Add(this.professor2ndSubLabel);
            this.adminProfessorPanel.Controls.Add(this.prof2ndYr1stSemSubs);
            this.adminProfessorPanel.Controls.Add(this.profCourseLabel);
            this.adminProfessorPanel.Controls.Add(this.profCourses);
            this.adminProfessorPanel.Controls.Add(this.professorSubLabel);
            this.adminProfessorPanel.Controls.Add(this.prof1stYr1stSemSubs);
            this.adminProfessorPanel.Controls.Add(this.newProfDepartment);
            this.adminProfessorPanel.Controls.Add(this.newProfNameLabel);
            this.adminProfessorPanel.Controls.Add(this.addProfessorButton);
            this.adminProfessorPanel.Controls.Add(this.professorDepLabel);
            this.adminProfessorPanel.Controls.Add(this.profNameLabel);
            this.adminProfessorPanel.Controls.Add(this.removeProfessorButton);
            this.adminProfessorPanel.Controls.Add(this.newProfessorName);
            this.adminProfessorPanel.Controls.Add(this.editProfessorButton);
            this.adminProfessorPanel.Controls.Add(this.professorName);
            this.adminProfessorPanel.Controls.Add(this.viewProfStatsButton);
            this.adminProfessorPanel.Location = new System.Drawing.Point(29, 5);
            this.adminProfessorPanel.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.adminProfessorPanel.Name = "adminProfessorPanel";
            this.adminProfessorPanel.Size = new System.Drawing.Size(856, 429);
            this.adminProfessorPanel.TabIndex = 49;
            // 
            // fourthYear2ndSemLabel
            // 
            this.fourthYear2ndSemLabel.AutoSize = true;
            this.fourthYear2ndSemLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.25F);
            this.fourthYear2ndSemLabel.Location = new System.Drawing.Point(653, 215);
            this.fourthYear2ndSemLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.fourthYear2ndSemLabel.Name = "fourthYear2ndSemLabel";
            this.fourthYear2ndSemLabel.Size = new System.Drawing.Size(195, 16);
            this.fourthYear2ndSemLabel.TabIndex = 53;
            this.fourthYear2ndSemLabel.Text = "4th Year 2nd Semester subjects";
            // 
            // thirdYear1stSemLabel
            // 
            this.thirdYear1stSemLabel.AutoSize = true;
            this.thirdYear1stSemLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.25F);
            this.thirdYear1stSemLabel.Location = new System.Drawing.Point(438, 77);
            this.thirdYear1stSemLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.thirdYear1stSemLabel.Name = "thirdYear1stSemLabel";
            this.thirdYear1stSemLabel.Size = new System.Drawing.Size(192, 16);
            this.thirdYear1stSemLabel.TabIndex = 52;
            this.thirdYear1stSemLabel.Text = "3rd Year 1st Semester subjects";
            // 
            // thirdYear2ndSemLabel
            // 
            this.thirdYear2ndSemLabel.AutoSize = true;
            this.thirdYear2ndSemLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.25F);
            this.thirdYear2ndSemLabel.Location = new System.Drawing.Point(435, 215);
            this.thirdYear2ndSemLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.thirdYear2ndSemLabel.Name = "thirdYear2ndSemLabel";
            this.thirdYear2ndSemLabel.Size = new System.Drawing.Size(197, 16);
            this.thirdYear2ndSemLabel.TabIndex = 51;
            this.thirdYear2ndSemLabel.Text = "3rd Year 2nd Semester subjects";
            // 
            // secondYear2ndSemLabel
            // 
            this.secondYear2ndSemLabel.AutoSize = true;
            this.secondYear2ndSemLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.25F);
            this.secondYear2ndSemLabel.Location = new System.Drawing.Point(218, 215);
            this.secondYear2ndSemLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.secondYear2ndSemLabel.Name = "secondYear2ndSemLabel";
            this.secondYear2ndSemLabel.Size = new System.Drawing.Size(200, 16);
            this.secondYear2ndSemLabel.TabIndex = 50;
            this.secondYear2ndSemLabel.Text = "2nd Year 2nd Semester subjects";
            // 
            // firstYear2ndSemLabel
            // 
            this.firstYear2ndSemLabel.AutoSize = true;
            this.firstYear2ndSemLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.25F);
            this.firstYear2ndSemLabel.Location = new System.Drawing.Point(6, 215);
            this.firstYear2ndSemLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.firstYear2ndSemLabel.Name = "firstYear2ndSemLabel";
            this.firstYear2ndSemLabel.Size = new System.Drawing.Size(195, 16);
            this.firstYear2ndSemLabel.TabIndex = 49;
            this.firstYear2ndSemLabel.Text = "1st Year 2nd Semester subjects";
            // 
            // professor4thSubLabel
            // 
            this.professor4thSubLabel.AutoSize = true;
            this.professor4thSubLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.25F);
            this.professor4thSubLabel.Location = new System.Drawing.Point(655, 76);
            this.professor4thSubLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.professor4thSubLabel.Name = "professor4thSubLabel";
            this.professor4thSubLabel.Size = new System.Drawing.Size(190, 16);
            this.professor4thSubLabel.TabIndex = 44;
            this.professor4thSubLabel.Text = "4th Year 1st Semester subjects";
            // 
            // professor2ndSubLabel
            // 
            this.professor2ndSubLabel.AutoSize = true;
            this.professor2ndSubLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.25F);
            this.professor2ndSubLabel.Location = new System.Drawing.Point(221, 77);
            this.professor2ndSubLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.professor2ndSubLabel.Name = "professor2ndSubLabel";
            this.professor2ndSubLabel.Size = new System.Drawing.Size(195, 16);
            this.professor2ndSubLabel.TabIndex = 40;
            this.professor2ndSubLabel.Text = "2nd Year 1st Semester subjects";
            // 
            // profCourseLabel
            // 
            this.profCourseLabel.AutoSize = true;
            this.profCourseLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.25F);
            this.profCourseLabel.Location = new System.Drawing.Point(460, 14);
            this.profCourseLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.profCourseLabel.Name = "profCourseLabel";
            this.profCourseLabel.Size = new System.Drawing.Size(149, 16);
            this.profCourseLabel.TabIndex = 38;
            this.profCourseLabel.Text = "Enter professor courses";
            // 
            // professorSubLabel
            // 
            this.professorSubLabel.AutoSize = true;
            this.professorSubLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.25F);
            this.professorSubLabel.Location = new System.Drawing.Point(10, 76);
            this.professorSubLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.professorSubLabel.Name = "professorSubLabel";
            this.professorSubLabel.Size = new System.Drawing.Size(190, 16);
            this.professorSubLabel.TabIndex = 36;
            this.professorSubLabel.Text = "1st Year 1st Semester subjects";
            // 
            // questionFormPanel
            // 
            this.questionFormPanel.AutoScroll = true;
            this.questionFormPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.questionFormPanel.Controls.Add(this.mostLikedPanel);
            this.questionFormPanel.Controls.Add(this.additionalCommentPanel);
            this.questionFormPanel.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.questionFormPanel.Location = new System.Drawing.Point(33, 135);
            this.questionFormPanel.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.questionFormPanel.Name = "questionFormPanel";
            this.questionFormPanel.Size = new System.Drawing.Size(824, 478);
            this.questionFormPanel.TabIndex = 50;
            this.questionFormPanel.WrapContents = false;
            // 
            // mostLikedPanel
            // 
            this.mostLikedPanel.Controls.Add(this.mostLikedTraitBox);
            this.mostLikedPanel.Controls.Add(this.mostLikedLabel);
            this.mostLikedPanel.Location = new System.Drawing.Point(200, 3);
            this.mostLikedPanel.Margin = new System.Windows.Forms.Padding(200, 3, 3, 3);
            this.mostLikedPanel.Name = "mostLikedPanel";
            this.mostLikedPanel.Size = new System.Drawing.Size(400, 290);
            this.mostLikedPanel.TabIndex = 3;
            // 
            // mostLikedTraitBox
            // 
            this.mostLikedTraitBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.mostLikedTraitBox.Location = new System.Drawing.Point(13, 29);
            this.mostLikedTraitBox.Margin = new System.Windows.Forms.Padding(10, 5, 5, 2);
            this.mostLikedTraitBox.Multiline = true;
            this.mostLikedTraitBox.Name = "mostLikedTraitBox";
            this.mostLikedTraitBox.Size = new System.Drawing.Size(374, 249);
            this.mostLikedTraitBox.TabIndex = 1;
            // 
            // mostLikedLabel
            // 
            this.mostLikedLabel.AutoSize = true;
            this.mostLikedLabel.Location = new System.Drawing.Point(56, 6);
            this.mostLikedLabel.Name = "mostLikedLabel";
            this.mostLikedLabel.Size = new System.Drawing.Size(292, 16);
            this.mostLikedLabel.TabIndex = 2;
            this.mostLikedLabel.Text = "What do you like the most about your professor?";
            // 
            // additionalCommentPanel
            // 
            this.additionalCommentPanel.Controls.Add(this.closeFormButton);
            this.additionalCommentPanel.Controls.Add(this.submitFormButton);
            this.additionalCommentPanel.Controls.Add(this.additionalCommentLbl);
            this.additionalCommentPanel.Controls.Add(this.additionalCommentsBox);
            this.additionalCommentPanel.Location = new System.Drawing.Point(200, 299);
            this.additionalCommentPanel.Margin = new System.Windows.Forms.Padding(200, 3, 3, 3);
            this.additionalCommentPanel.Name = "additionalCommentPanel";
            this.additionalCommentPanel.Size = new System.Drawing.Size(400, 361);
            this.additionalCommentPanel.TabIndex = 2;
            // 
            // closeFormButton
            // 
            this.closeFormButton.Image = ((System.Drawing.Image)(resources.GetObject("closeFormButton.Image")));
            this.closeFormButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.closeFormButton.Location = new System.Drawing.Point(249, 289);
            this.closeFormButton.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.closeFormButton.Name = "closeFormButton";
            this.closeFormButton.Size = new System.Drawing.Size(137, 58);
            this.closeFormButton.TabIndex = 57;
            this.closeFormButton.Text = "Close form";
            this.closeFormButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.closeFormButton.UseVisualStyleBackColor = true;
            // 
            // submitFormButton
            // 
            this.submitFormButton.Image = ((System.Drawing.Image)(resources.GetObject("submitFormButton.Image")));
            this.submitFormButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.submitFormButton.Location = new System.Drawing.Point(13, 289);
            this.submitFormButton.Name = "submitFormButton";
            this.submitFormButton.Size = new System.Drawing.Size(179, 58);
            this.submitFormButton.TabIndex = 4;
            this.submitFormButton.Text = "Submit Feedback";
            this.submitFormButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.submitFormButton.UseVisualStyleBackColor = true;
            // 
            // additionalCommentLbl
            // 
            this.additionalCommentLbl.AutoSize = true;
            this.additionalCommentLbl.Location = new System.Drawing.Point(71, 6);
            this.additionalCommentLbl.Name = "additionalCommentLbl";
            this.additionalCommentLbl.Size = new System.Drawing.Size(263, 16);
            this.additionalCommentLbl.TabIndex = 2;
            this.additionalCommentLbl.Text = "Any additional comments for the professor?";
            // 
            // additionalCommentsBox
            // 
            this.additionalCommentsBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.additionalCommentsBox.Location = new System.Drawing.Point(13, 29);
            this.additionalCommentsBox.Margin = new System.Windows.Forms.Padding(10, 5, 5, 2);
            this.additionalCommentsBox.Multiline = true;
            this.additionalCommentsBox.Name = "additionalCommentsBox";
            this.additionalCommentsBox.Size = new System.Drawing.Size(374, 249);
            this.additionalCommentsBox.TabIndex = 1;
            // 
            // manageFeedbacksButton
            // 
            this.manageFeedbacksButton.Font = new System.Drawing.Font("Segoe UI", 10.25F);
            this.manageFeedbacksButton.Image = ((System.Drawing.Image)(resources.GetObject("manageFeedbacksButton.Image")));
            this.manageFeedbacksButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.manageFeedbacksButton.Location = new System.Drawing.Point(14, 258);
            this.manageFeedbacksButton.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.manageFeedbacksButton.Name = "manageFeedbacksButton";
            this.manageFeedbacksButton.Size = new System.Drawing.Size(179, 57);
            this.manageFeedbacksButton.TabIndex = 51;
            this.manageFeedbacksButton.Text = "Feedback Data";
            this.manageFeedbacksButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.manageFeedbacksButton.UseVisualStyleBackColor = true;
            this.manageFeedbacksButton.Click += new System.EventHandler(this.ManageFeedbacksButton_Click);
            // 
            // professorFeedbackButton
            // 
            this.professorFeedbackButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.25F);
            this.professorFeedbackButton.Image = ((System.Drawing.Image)(resources.GetObject("professorFeedbackButton.Image")));
            this.professorFeedbackButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.professorFeedbackButton.Location = new System.Drawing.Point(546, 546);
            this.professorFeedbackButton.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.professorFeedbackButton.Name = "professorFeedbackButton";
            this.professorFeedbackButton.Size = new System.Drawing.Size(222, 52);
            this.professorFeedbackButton.TabIndex = 54;
            this.professorFeedbackButton.Text = "Professor Feedback";
            this.professorFeedbackButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.professorFeedbackButton.UseVisualStyleBackColor = true;
            this.professorFeedbackButton.Click += new System.EventHandler(this.ProfessorFeedbackButton_Click);
            // 
            // studentFeedbackButton
            // 
            this.studentFeedbackButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.25F);
            this.studentFeedbackButton.Image = ((System.Drawing.Image)(resources.GetObject("studentFeedbackButton.Image")));
            this.studentFeedbackButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.studentFeedbackButton.Location = new System.Drawing.Point(179, 546);
            this.studentFeedbackButton.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.studentFeedbackButton.Name = "studentFeedbackButton";
            this.studentFeedbackButton.Size = new System.Drawing.Size(222, 52);
            this.studentFeedbackButton.TabIndex = 53;
            this.studentFeedbackButton.Text = "Student Feedback";
            this.studentFeedbackButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.studentFeedbackButton.UseVisualStyleBackColor = true;
            this.studentFeedbackButton.Click += new System.EventHandler(this.StudentFeedbackButton_Click);
            // 
            // exitProgramButton
            // 
            this.exitProgramButton.Font = new System.Drawing.Font("Segoe UI", 10.25F);
            this.exitProgramButton.Image = ((System.Drawing.Image)(resources.GetObject("exitProgramButton.Image")));
            this.exitProgramButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.exitProgramButton.Location = new System.Drawing.Point(14, 454);
            this.exitProgramButton.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.exitProgramButton.Name = "exitProgramButton";
            this.exitProgramButton.Size = new System.Drawing.Size(179, 57);
            this.exitProgramButton.TabIndex = 56;
            this.exitProgramButton.Text = "Exit program";
            this.exitProgramButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.exitProgramButton.UseVisualStyleBackColor = true;
            this.exitProgramButton.Click += new System.EventHandler(this.ExitProgramButton_Click);
            // 
            // studentsFeedbackPanel
            // 
            this.studentsFeedbackPanel.Controls.Add(this.professorsFeedbackSearch);
            this.studentsFeedbackPanel.Controls.Add(this.studentsFeedbackSearch);
            this.studentsFeedbackPanel.Controls.Add(this.viewDataLabel);
            this.studentsFeedbackPanel.Controls.Add(this.searchFeedbackButton);
            this.studentsFeedbackPanel.Controls.Add(this.viewArchivedData);
            this.studentsFeedbackPanel.Controls.Add(this.viewCurrentData);
            this.studentsFeedbackPanel.Controls.Add(this.dataGridView1);
            this.studentsFeedbackPanel.Controls.Add(this.professorFeedbackButton);
            this.studentsFeedbackPanel.Controls.Add(this.studentFeedbackButton);
            this.studentsFeedbackPanel.Font = new System.Drawing.Font("Segoe UI", 10.25F);
            this.studentsFeedbackPanel.Location = new System.Drawing.Point(0, 36);
            this.studentsFeedbackPanel.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.studentsFeedbackPanel.Name = "studentsFeedbackPanel";
            this.studentsFeedbackPanel.Size = new System.Drawing.Size(12, 12);
            this.studentsFeedbackPanel.TabIndex = 57;
            // 
            // professorsFeedbackSearch
            // 
            this.professorsFeedbackSearch.Controls.Add(this.profSYMode);
            this.professorsFeedbackSearch.Controls.Add(this.profYearLevelMode);
            this.professorsFeedbackSearch.Controls.Add(this.profSemesterMode);
            this.professorsFeedbackSearch.Controls.Add(this.profNameMode);
            this.professorsFeedbackSearch.Controls.Add(this.byYRTarget);
            this.professorsFeedbackSearch.Controls.Add(this.semesterTarget);
            this.professorsFeedbackSearch.Controls.Add(this.profNameTarget);
            this.professorsFeedbackSearch.Controls.Add(this.profSYTarget);
            this.professorsFeedbackSearch.Location = new System.Drawing.Point(289, 56);
            this.professorsFeedbackSearch.Name = "professorsFeedbackSearch";
            this.professorsFeedbackSearch.Size = new System.Drawing.Size(596, 105);
            this.professorsFeedbackSearch.TabIndex = 61;
            this.professorsFeedbackSearch.Visible = false;
            // 
            // profSYMode
            // 
            this.profSYMode.AutoSize = true;
            this.profSYMode.Location = new System.Drawing.Point(344, 14);
            this.profSYMode.Name = "profSYMode";
            this.profSYMode.Size = new System.Drawing.Size(116, 23);
            this.profSYMode.TabIndex = 74;
            this.profSYMode.Text = "By school year";
            this.profSYMode.UseVisualStyleBackColor = true;
            // 
            // profYearLevelMode
            // 
            this.profYearLevelMode.AutoSize = true;
            this.profYearLevelMode.Location = new System.Drawing.Point(356, 67);
            this.profYearLevelMode.Name = "profYearLevelMode";
            this.profYearLevelMode.Size = new System.Drawing.Size(104, 23);
            this.profYearLevelMode.TabIndex = 73;
            this.profYearLevelMode.Text = "By year level";
            this.profYearLevelMode.UseVisualStyleBackColor = true;
            // 
            // profSemesterMode
            // 
            this.profSemesterMode.AutoSize = true;
            this.profSemesterMode.Location = new System.Drawing.Point(52, 66);
            this.profSemesterMode.Name = "profSemesterMode";
            this.profSemesterMode.Size = new System.Drawing.Size(102, 23);
            this.profSemesterMode.TabIndex = 72;
            this.profSemesterMode.Text = "By semester";
            this.profSemesterMode.UseVisualStyleBackColor = true;
            // 
            // profNameMode
            // 
            this.profNameMode.AutoSize = true;
            this.profNameMode.Location = new System.Drawing.Point(12, 13);
            this.profNameMode.Name = "profNameMode";
            this.profNameMode.Size = new System.Drawing.Size(142, 23);
            this.profNameMode.TabIndex = 71;
            this.profNameMode.Text = "By professor name";
            this.profNameMode.UseVisualStyleBackColor = true;
            // 
            // byYRTarget
            // 
            this.byYRTarget.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.byYRTarget.FormattingEnabled = true;
            this.byYRTarget.Items.AddRange(new object[] {
            "1st Year",
            "2nd Year",
            "3rd Year",
            "4th Year"});
            this.byYRTarget.Location = new System.Drawing.Point(462, 65);
            this.byYRTarget.Name = "byYRTarget";
            this.byYRTarget.Size = new System.Drawing.Size(121, 27);
            this.byYRTarget.TabIndex = 70;
            // 
            // semesterTarget
            // 
            this.semesterTarget.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.semesterTarget.FormattingEnabled = true;
            this.semesterTarget.Items.AddRange(new object[] {
            "1st Semester",
            "2nd Semester"});
            this.semesterTarget.Location = new System.Drawing.Point(156, 64);
            this.semesterTarget.Name = "semesterTarget";
            this.semesterTarget.Size = new System.Drawing.Size(121, 27);
            this.semesterTarget.TabIndex = 69;
            // 
            // profNameTarget
            // 
            this.profNameTarget.Location = new System.Drawing.Point(156, 12);
            this.profNameTarget.Name = "profNameTarget";
            this.profNameTarget.Size = new System.Drawing.Size(169, 26);
            this.profNameTarget.TabIndex = 61;
            // 
            // profSYTarget
            // 
            this.profSYTarget.Location = new System.Drawing.Point(462, 12);
            this.profSYTarget.Name = "profSYTarget";
            this.profSYTarget.Size = new System.Drawing.Size(121, 26);
            this.profSYTarget.TabIndex = 63;
            // 
            // studentsFeedbackSearch
            // 
            this.studentsFeedbackSearch.Controls.Add(this.currentYearLevel);
            this.studentsFeedbackSearch.Controls.Add(this.currentSemester);
            this.studentsFeedbackSearch.Controls.Add(this.studentProfNameMode);
            this.studentsFeedbackSearch.Controls.Add(this.studentSemMode);
            this.studentsFeedbackSearch.Controls.Add(this.studentSYMode);
            this.studentsFeedbackSearch.Controls.Add(this.studentSectMode);
            this.studentsFeedbackSearch.Controls.Add(this.studentYearMode);
            this.studentsFeedbackSearch.Controls.Add(this.studentCourseMode);
            this.studentsFeedbackSearch.Controls.Add(this.studentSYTarget);
            this.studentsFeedbackSearch.Controls.Add(this.studentProfNameTarget);
            this.studentsFeedbackSearch.Controls.Add(this.studentSectTarget);
            this.studentsFeedbackSearch.Controls.Add(this.studentCourseTarget);
            this.studentsFeedbackSearch.Location = new System.Drawing.Point(286, 24);
            this.studentsFeedbackSearch.Name = "studentsFeedbackSearch";
            this.studentsFeedbackSearch.Size = new System.Drawing.Size(603, 160);
            this.studentsFeedbackSearch.TabIndex = 60;
            // 
            // currentYearLevel
            // 
            this.currentYearLevel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.currentYearLevel.FormattingEnabled = true;
            this.currentYearLevel.Items.AddRange(new object[] {
            "1st Year",
            "2nd Year",
            "3rd Year",
            "4th Year"});
            this.currentYearLevel.Location = new System.Drawing.Point(189, 40);
            this.currentYearLevel.Name = "currentYearLevel";
            this.currentYearLevel.Size = new System.Drawing.Size(111, 27);
            this.currentYearLevel.TabIndex = 13;
            // 
            // currentSemester
            // 
            this.currentSemester.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.currentSemester.FormattingEnabled = true;
            this.currentSemester.Items.AddRange(new object[] {
            "1st Semester",
            "2nd Semester"});
            this.currentSemester.Location = new System.Drawing.Point(189, 121);
            this.currentSemester.Name = "currentSemester";
            this.currentSemester.Size = new System.Drawing.Size(111, 27);
            this.currentSemester.TabIndex = 12;
            // 
            // studentProfNameMode
            // 
            this.studentProfNameMode.AutoSize = true;
            this.studentProfNameMode.Location = new System.Drawing.Point(349, 92);
            this.studentProfNameMode.Name = "studentProfNameMode";
            this.studentProfNameMode.Size = new System.Drawing.Size(142, 23);
            this.studentProfNameMode.TabIndex = 11;
            this.studentProfNameMode.Text = "By professor name";
            this.studentProfNameMode.UseVisualStyleBackColor = true;
            // 
            // studentSemMode
            // 
            this.studentSemMode.AutoSize = true;
            this.studentSemMode.Location = new System.Drawing.Point(192, 93);
            this.studentSemMode.Name = "studentSemMode";
            this.studentSemMode.Size = new System.Drawing.Size(102, 23);
            this.studentSemMode.TabIndex = 10;
            this.studentSemMode.Text = "By semester";
            this.studentSemMode.UseVisualStyleBackColor = true;
            // 
            // studentSYMode
            // 
            this.studentSYMode.AutoSize = true;
            this.studentSYMode.Location = new System.Drawing.Point(15, 95);
            this.studentSYMode.Name = "studentSYMode";
            this.studentSYMode.Size = new System.Drawing.Size(116, 23);
            this.studentSYMode.TabIndex = 9;
            this.studentSYMode.Text = "By school year";
            this.studentSYMode.UseVisualStyleBackColor = true;
            // 
            // studentSectMode
            // 
            this.studentSectMode.AutoSize = true;
            this.studentSectMode.Location = new System.Drawing.Point(346, 12);
            this.studentSectMode.Name = "studentSectMode";
            this.studentSectMode.Size = new System.Drawing.Size(90, 23);
            this.studentSectMode.TabIndex = 8;
            this.studentSectMode.Text = "By section";
            this.studentSectMode.UseVisualStyleBackColor = true;
            // 
            // studentYearMode
            // 
            this.studentYearMode.AutoSize = true;
            this.studentYearMode.Location = new System.Drawing.Point(192, 12);
            this.studentYearMode.Name = "studentYearMode";
            this.studentYearMode.Size = new System.Drawing.Size(104, 23);
            this.studentYearMode.TabIndex = 7;
            this.studentYearMode.Text = "By year level";
            this.studentYearMode.UseVisualStyleBackColor = true;
            // 
            // studentCourseMode
            // 
            this.studentCourseMode.AutoSize = true;
            this.studentCourseMode.Location = new System.Drawing.Point(15, 12);
            this.studentCourseMode.Name = "studentCourseMode";
            this.studentCourseMode.Size = new System.Drawing.Size(87, 23);
            this.studentCourseMode.TabIndex = 6;
            this.studentCourseMode.Text = "By course";
            this.studentCourseMode.UseVisualStyleBackColor = true;
            // 
            // studentSYTarget
            // 
            this.studentSYTarget.Location = new System.Drawing.Point(12, 121);
            this.studentSYTarget.Name = "studentSYTarget";
            this.studentSYTarget.Size = new System.Drawing.Size(116, 26);
            this.studentSYTarget.TabIndex = 5;
            // 
            // studentProfNameTarget
            // 
            this.studentProfNameTarget.Location = new System.Drawing.Point(346, 121);
            this.studentProfNameTarget.Name = "studentProfNameTarget";
            this.studentProfNameTarget.Size = new System.Drawing.Size(253, 26);
            this.studentProfNameTarget.TabIndex = 2;
            // 
            // studentSectTarget
            // 
            this.studentSectTarget.Location = new System.Drawing.Point(343, 41);
            this.studentSectTarget.Name = "studentSectTarget";
            this.studentSectTarget.Size = new System.Drawing.Size(105, 26);
            this.studentSectTarget.TabIndex = 1;
            // 
            // studentCourseTarget
            // 
            this.studentCourseTarget.Location = new System.Drawing.Point(12, 41);
            this.studentCourseTarget.Name = "studentCourseTarget";
            this.studentCourseTarget.Size = new System.Drawing.Size(116, 26);
            this.studentCourseTarget.TabIndex = 0;
            // 
            // viewDataLabel
            // 
            this.viewDataLabel.AutoSize = true;
            this.viewDataLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.viewDataLabel.Location = new System.Drawing.Point(310, 215);
            this.viewDataLabel.Name = "viewDataLabel";
            this.viewDataLabel.Size = new System.Drawing.Size(101, 17);
            this.viewDataLabel.TabIndex = 59;
            this.viewDataLabel.Text = "View data from";
            // 
            // searchFeedbackButton
            // 
            this.searchFeedbackButton.Image = ((System.Drawing.Image)(resources.GetObject("searchFeedbackButton.Image")));
            this.searchFeedbackButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.searchFeedbackButton.Location = new System.Drawing.Point(48, 71);
            this.searchFeedbackButton.Name = "searchFeedbackButton";
            this.searchFeedbackButton.Size = new System.Drawing.Size(172, 78);
            this.searchFeedbackButton.TabIndex = 58;
            this.searchFeedbackButton.Text = "Search feedback";
            this.searchFeedbackButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.searchFeedbackButton.UseVisualStyleBackColor = true;
            // 
            // viewArchivedData
            // 
            this.viewArchivedData.AutoSize = true;
            this.viewArchivedData.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.viewArchivedData.Location = new System.Drawing.Point(523, 214);
            this.viewArchivedData.Name = "viewArchivedData";
            this.viewArchivedData.Size = new System.Drawing.Size(74, 21);
            this.viewArchivedData.TabIndex = 57;
            this.viewArchivedData.Text = "Archive";
            this.viewArchivedData.UseVisualStyleBackColor = true;
            this.viewArchivedData.CheckedChanged += new System.EventHandler(this.ViewArchivedData_CheckedChanged);
            // 
            // viewCurrentData
            // 
            this.viewCurrentData.AutoSize = true;
            this.viewCurrentData.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.viewCurrentData.Location = new System.Drawing.Point(430, 214);
            this.viewCurrentData.Name = "viewCurrentData";
            this.viewCurrentData.Size = new System.Drawing.Size(74, 21);
            this.viewCurrentData.TabIndex = 56;
            this.viewCurrentData.Text = "Current";
            this.viewCurrentData.UseVisualStyleBackColor = true;
            this.viewCurrentData.CheckedChanged += new System.EventHandler(this.ViewCurrentData_CheckedChanged);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(48, 247);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(837, 284);
            this.dataGridView1.TabIndex = 55;
            // 
            // addQuestionButton
            // 
            this.addQuestionButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.25F);
            this.addQuestionButton.Image = ((System.Drawing.Image)(resources.GetObject("addQuestionButton.Image")));
            this.addQuestionButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.addQuestionButton.Location = new System.Drawing.Point(33, 7);
            this.addQuestionButton.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.addQuestionButton.Name = "addQuestionButton";
            this.addQuestionButton.Size = new System.Drawing.Size(150, 53);
            this.addQuestionButton.TabIndex = 58;
            this.addQuestionButton.Text = "Add question";
            this.addQuestionButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.addQuestionButton.UseVisualStyleBackColor = true;
            this.addQuestionButton.Click += new System.EventHandler(this.AddQuestionButton_Click);
            // 
            // questionBox
            // 
            this.questionBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.questionBox.Location = new System.Drawing.Point(330, 22);
            this.questionBox.Name = "questionBox";
            this.questionBox.Size = new System.Drawing.Size(170, 23);
            this.questionBox.TabIndex = 60;
            // 
            // newQuesLabel
            // 
            this.newQuesLabel.AutoSize = true;
            this.newQuesLabel.Location = new System.Drawing.Point(199, 25);
            this.newQuesLabel.Name = "newQuesLabel";
            this.newQuesLabel.Size = new System.Drawing.Size(119, 16);
            this.newQuesLabel.TabIndex = 62;
            this.newQuesLabel.Text = "Enter new question";
            // 
            // positionLabel
            // 
            this.positionLabel.AutoSize = true;
            this.positionLabel.Location = new System.Drawing.Point(517, 25);
            this.positionLabel.Name = "positionLabel";
            this.positionLabel.Size = new System.Drawing.Size(69, 16);
            this.positionLabel.TabIndex = 63;
            this.positionLabel.Text = "At position";
            // 
            // addLabelButton
            // 
            this.addLabelButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.25F);
            this.addLabelButton.Image = ((System.Drawing.Image)(resources.GetObject("addLabelButton.Image")));
            this.addLabelButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.addLabelButton.Location = new System.Drawing.Point(33, 66);
            this.addLabelButton.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.addLabelButton.Name = "addLabelButton";
            this.addLabelButton.Size = new System.Drawing.Size(150, 55);
            this.addLabelButton.TabIndex = 64;
            this.addLabelButton.Text = "Add label";
            this.addLabelButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.addLabelButton.UseVisualStyleBackColor = true;
            this.addLabelButton.Click += new System.EventHandler(this.AddLabelButton_Click);
            // 
            // addLabelLbl
            // 
            this.addLabelLbl.AutoSize = true;
            this.addLabelLbl.Location = new System.Drawing.Point(223, 81);
            this.addLabelLbl.Name = "addLabelLbl";
            this.addLabelLbl.Size = new System.Drawing.Size(98, 16);
            this.addLabelLbl.TabIndex = 66;
            this.addLabelLbl.Text = "Enter new label";
            // 
            // labelBox
            // 
            this.labelBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.labelBox.Location = new System.Drawing.Point(330, 78);
            this.labelBox.Name = "labelBox";
            this.labelBox.Size = new System.Drawing.Size(170, 23);
            this.labelBox.TabIndex = 65;
            // 
            // editQuestionPanel
            // 
            this.editQuestionPanel.Controls.Add(this.saveChangesButton);
            this.editQuestionPanel.Controls.Add(this.addQuestionButton);
            this.editQuestionPanel.Controls.Add(this.addLabelLbl);
            this.editQuestionPanel.Controls.Add(this.questionFormPanel);
            this.editQuestionPanel.Controls.Add(this.labelBox);
            this.editQuestionPanel.Controls.Add(this.removeQuestionButton);
            this.editQuestionPanel.Controls.Add(this.addLabelButton);
            this.editQuestionPanel.Controls.Add(this.questionBox);
            this.editQuestionPanel.Controls.Add(this.positionLabel);
            this.editQuestionPanel.Controls.Add(this.removeQuestionBox);
            this.editQuestionPanel.Controls.Add(this.newQuesLabel);
            this.editQuestionPanel.Location = new System.Drawing.Point(0, 24);
            this.editQuestionPanel.Name = "editQuestionPanel";
            this.editQuestionPanel.Size = new System.Drawing.Size(12, 12);
            this.editQuestionPanel.TabIndex = 67;
            this.editQuestionPanel.Visible = false;
            // 
            // manageCoursesButton
            // 
            this.manageCoursesButton.Font = new System.Drawing.Font("Segoe UI", 10.25F);
            this.manageCoursesButton.Image = ((System.Drawing.Image)(resources.GetObject("manageCoursesButton.Image")));
            this.manageCoursesButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.manageCoursesButton.Location = new System.Drawing.Point(14, 324);
            this.manageCoursesButton.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.manageCoursesButton.Name = "manageCoursesButton";
            this.manageCoursesButton.Size = new System.Drawing.Size(179, 57);
            this.manageCoursesButton.TabIndex = 68;
            this.manageCoursesButton.Text = "Manage courses";
            this.manageCoursesButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.manageCoursesButton.UseVisualStyleBackColor = true;
            this.manageCoursesButton.Click += new System.EventHandler(this.ManageCoursesButton_Click);
            // 
            // manageCoursesPanel
            // 
            this.manageCoursesPanel.AutoScroll = true;
            this.manageCoursesPanel.Controls.Add(this.coursesTable);
            this.manageCoursesPanel.Controls.Add(this.courseSubjectTarget);
            this.manageCoursesPanel.Controls.Add(this.searchByCourseSub);
            this.manageCoursesPanel.Controls.Add(this.searchByCourseName);
            this.manageCoursesPanel.Controls.Add(this.searchCourseButton);
            this.manageCoursesPanel.Controls.Add(this.fillCourseButton);
            this.manageCoursesPanel.Controls.Add(this.updateCourseButton);
            this.manageCoursesPanel.Controls.Add(this.removeCourseButton);
            this.manageCoursesPanel.Controls.Add(this.addCourseButton);
            this.manageCoursesPanel.Controls.Add(this.newCourseAbbreLabel);
            this.manageCoursesPanel.Controls.Add(this.newCourseLabel);
            this.manageCoursesPanel.Controls.Add(this.newCourseAbbre);
            this.manageCoursesPanel.Controls.Add(this.newCourseName);
            this.manageCoursesPanel.Controls.Add(this.subjectLabel4);
            this.manageCoursesPanel.Controls.Add(this.subjectLabel3);
            this.manageCoursesPanel.Controls.Add(this.subjectLabel1);
            this.manageCoursesPanel.Controls.Add(this.subjectLabel2);
            this.manageCoursesPanel.Controls.Add(this.course1stYrSectLabel);
            this.manageCoursesPanel.Controls.Add(this.course2ndYrSectLabel);
            this.manageCoursesPanel.Controls.Add(this.course3rdYrSectLabel);
            this.manageCoursesPanel.Controls.Add(this.course4thYrSectLabel);
            this.manageCoursesPanel.Controls.Add(this.courser4thYr1stSemSubLabel);
            this.manageCoursesPanel.Controls.Add(this.course4thYr2ndSemSubLabel);
            this.manageCoursesPanel.Controls.Add(this.course3rdYr2ndSemSubLabel);
            this.manageCoursesPanel.Controls.Add(this.course3rdYr1stSemSubLabel);
            this.manageCoursesPanel.Controls.Add(this.course2ndYr2ndSemSubLabel);
            this.manageCoursesPanel.Controls.Add(this.course2ndYr1stSemSubLabel);
            this.manageCoursesPanel.Controls.Add(this.course1stYr2ndSemSubLabel);
            this.manageCoursesPanel.Controls.Add(this.course1stYr1stSemSubLabel);
            this.manageCoursesPanel.Controls.Add(this.course4thYrLabel);
            this.manageCoursesPanel.Controls.Add(this.course3rdYrLabel);
            this.manageCoursesPanel.Controls.Add(this.course2ndYrLabel);
            this.manageCoursesPanel.Controls.Add(this.course1stYrLabel);
            this.manageCoursesPanel.Controls.Add(this.courseAbbreLabel);
            this.manageCoursesPanel.Controls.Add(this.courseNameLabel);
            this.manageCoursesPanel.Controls.Add(this.fourthYr2ndSemSubjects);
            this.manageCoursesPanel.Controls.Add(this.thirdYr2ndSemSubjects);
            this.manageCoursesPanel.Controls.Add(this.secondYr2ndSemSubjects);
            this.manageCoursesPanel.Controls.Add(this.firstYr2ndSemSubjects);
            this.manageCoursesPanel.Controls.Add(this.fourthYearSections);
            this.manageCoursesPanel.Controls.Add(this.fourthYr1stSemSubjects);
            this.manageCoursesPanel.Controls.Add(this.firstYr1stSemSubjects);
            this.manageCoursesPanel.Controls.Add(this.firstYearSections);
            this.manageCoursesPanel.Controls.Add(this.thirdYearSections);
            this.manageCoursesPanel.Controls.Add(this.thirdYr1stSemSubjects);
            this.manageCoursesPanel.Controls.Add(this.secondYearSections);
            this.manageCoursesPanel.Controls.Add(this.secondYr1stSemSubjects);
            this.manageCoursesPanel.Controls.Add(this.courseAbbre);
            this.manageCoursesPanel.Controls.Add(this.courseName);
            this.manageCoursesPanel.Location = new System.Drawing.Point(12, 0);
            this.manageCoursesPanel.Name = "manageCoursesPanel";
            this.manageCoursesPanel.Size = new System.Drawing.Size(12, 12);
            this.manageCoursesPanel.TabIndex = 69;
            // 
            // coursesTable
            // 
            this.coursesTable.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.coursesTable.Location = new System.Drawing.Point(100, 627);
            this.coursesTable.Name = "coursesTable";
            this.coursesTable.Size = new System.Drawing.Size(869, 300);
            this.coursesTable.TabIndex = 49;
            // 
            // courseSubjectTarget
            // 
            this.courseSubjectTarget.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.courseSubjectTarget.Location = new System.Drawing.Point(695, 567);
            this.courseSubjectTarget.Name = "courseSubjectTarget";
            this.courseSubjectTarget.Size = new System.Drawing.Size(274, 23);
            this.courseSubjectTarget.TabIndex = 48;
            // 
            // searchByCourseSub
            // 
            this.searchByCourseSub.AutoSize = true;
            this.searchByCourseSub.Location = new System.Drawing.Point(557, 569);
            this.searchByCourseSub.Name = "searchByCourseSub";
            this.searchByCourseSub.Size = new System.Drawing.Size(132, 20);
            this.searchByCourseSub.TabIndex = 47;
            this.searchByCourseSub.Text = "By course subject";
            this.searchByCourseSub.UseVisualStyleBackColor = true;
            // 
            // searchByCourseName
            // 
            this.searchByCourseName.AutoSize = true;
            this.searchByCourseName.Location = new System.Drawing.Point(344, 569);
            this.searchByCourseName.Name = "searchByCourseName";
            this.searchByCourseName.Size = new System.Drawing.Size(172, 20);
            this.searchByCourseName.TabIndex = 46;
            this.searchByCourseName.Text = "By name or abbreviation";
            this.searchByCourseName.UseVisualStyleBackColor = true;
            // 
            // searchCourseButton
            // 
            this.searchCourseButton.Image = ((System.Drawing.Image)(resources.GetObject("searchCourseButton.Image")));
            this.searchCourseButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.searchCourseButton.Location = new System.Drawing.Point(100, 550);
            this.searchCourseButton.Name = "searchCourseButton";
            this.searchCourseButton.Size = new System.Drawing.Size(161, 57);
            this.searchCourseButton.TabIndex = 45;
            this.searchCourseButton.Text = "Search course";
            this.searchCourseButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.searchCourseButton.UseVisualStyleBackColor = true;
            this.searchCourseButton.Click += new System.EventHandler(this.SearchCourseButton_Click);
            // 
            // fillCourseButton
            // 
            this.fillCourseButton.Image = ((System.Drawing.Image)(resources.GetObject("fillCourseButton.Image")));
            this.fillCourseButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.fillCourseButton.Location = new System.Drawing.Point(773, 473);
            this.fillCourseButton.Name = "fillCourseButton";
            this.fillCourseButton.Size = new System.Drawing.Size(198, 57);
            this.fillCourseButton.TabIndex = 44;
            this.fillCourseButton.Text = "Fill course information";
            this.fillCourseButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.fillCourseButton.UseVisualStyleBackColor = true;
            // 
            // updateCourseButton
            // 
            this.updateCourseButton.Image = ((System.Drawing.Image)(resources.GetObject("updateCourseButton.Image")));
            this.updateCourseButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.updateCourseButton.Location = new System.Drawing.Point(557, 473);
            this.updateCourseButton.Name = "updateCourseButton";
            this.updateCourseButton.Size = new System.Drawing.Size(170, 57);
            this.updateCourseButton.TabIndex = 43;
            this.updateCourseButton.Text = "Update course";
            this.updateCourseButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.updateCourseButton.UseVisualStyleBackColor = true;
            this.updateCourseButton.Click += new System.EventHandler(this.UpdateCourseButton_Click);
            // 
            // removeCourseButton
            // 
            this.removeCourseButton.Image = ((System.Drawing.Image)(resources.GetObject("removeCourseButton.Image")));
            this.removeCourseButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.removeCourseButton.Location = new System.Drawing.Point(343, 473);
            this.removeCourseButton.Name = "removeCourseButton";
            this.removeCourseButton.Size = new System.Drawing.Size(178, 57);
            this.removeCourseButton.TabIndex = 42;
            this.removeCourseButton.Text = "Remove course";
            this.removeCourseButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.removeCourseButton.UseVisualStyleBackColor = true;
            // 
            // addCourseButton
            // 
            this.addCourseButton.Image = ((System.Drawing.Image)(resources.GetObject("addCourseButton.Image")));
            this.addCourseButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.addCourseButton.Location = new System.Drawing.Point(100, 473);
            this.addCourseButton.Name = "addCourseButton";
            this.addCourseButton.Size = new System.Drawing.Size(161, 57);
            this.addCourseButton.TabIndex = 41;
            this.addCourseButton.Text = "Add course";
            this.addCourseButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.addCourseButton.UseVisualStyleBackColor = true;
            // 
            // newCourseAbbreLabel
            // 
            this.newCourseAbbreLabel.AutoSize = true;
            this.newCourseAbbreLabel.Location = new System.Drawing.Point(672, 51);
            this.newCourseAbbreLabel.Name = "newCourseAbbreLabel";
            this.newCourseAbbreLabel.Size = new System.Drawing.Size(156, 16);
            this.newCourseAbbreLabel.TabIndex = 40;
            this.newCourseAbbreLabel.Text = "New course abbreviation";
            // 
            // newCourseLabel
            // 
            this.newCourseLabel.AutoSize = true;
            this.newCourseLabel.Location = new System.Drawing.Point(122, 52);
            this.newCourseLabel.Name = "newCourseLabel";
            this.newCourseLabel.Size = new System.Drawing.Size(115, 16);
            this.newCourseLabel.TabIndex = 39;
            this.newCourseLabel.Text = "New course name";
            // 
            // subjectLabel4
            // 
            this.subjectLabel4.AutoSize = true;
            this.subjectLabel4.Location = new System.Drawing.Point(871, 210);
            this.subjectLabel4.Name = "subjectLabel4";
            this.subjectLabel4.Size = new System.Drawing.Size(59, 16);
            this.subjectLabel4.TabIndex = 36;
            this.subjectLabel4.Text = "Subjects";
            // 
            // subjectLabel3
            // 
            this.subjectLabel3.AutoSize = true;
            this.subjectLabel3.Location = new System.Drawing.Point(628, 210);
            this.subjectLabel3.Name = "subjectLabel3";
            this.subjectLabel3.Size = new System.Drawing.Size(59, 16);
            this.subjectLabel3.TabIndex = 35;
            this.subjectLabel3.Text = "Subjects";
            // 
            // subjectLabel1
            // 
            this.subjectLabel1.AutoSize = true;
            this.subjectLabel1.Location = new System.Drawing.Point(142, 210);
            this.subjectLabel1.Name = "subjectLabel1";
            this.subjectLabel1.Size = new System.Drawing.Size(59, 16);
            this.subjectLabel1.TabIndex = 34;
            this.subjectLabel1.Text = "Subjects";
            // 
            // subjectLabel2
            // 
            this.subjectLabel2.AutoSize = true;
            this.subjectLabel2.Location = new System.Drawing.Point(385, 210);
            this.subjectLabel2.Name = "subjectLabel2";
            this.subjectLabel2.Size = new System.Drawing.Size(59, 16);
            this.subjectLabel2.TabIndex = 33;
            this.subjectLabel2.Text = "Subjects";
            // 
            // course1stYrSectLabel
            // 
            this.course1stYrSectLabel.AutoSize = true;
            this.course1stYrSectLabel.Location = new System.Drawing.Point(39, 119);
            this.course1stYrSectLabel.Name = "course1stYrSectLabel";
            this.course1stYrSectLabel.Size = new System.Drawing.Size(59, 16);
            this.course1stYrSectLabel.TabIndex = 32;
            this.course1stYrSectLabel.Text = "Sections";
            // 
            // course2ndYrSectLabel
            // 
            this.course2ndYrSectLabel.AutoSize = true;
            this.course2ndYrSectLabel.Location = new System.Drawing.Point(284, 119);
            this.course2ndYrSectLabel.Name = "course2ndYrSectLabel";
            this.course2ndYrSectLabel.Size = new System.Drawing.Size(59, 16);
            this.course2ndYrSectLabel.TabIndex = 31;
            this.course2ndYrSectLabel.Text = "Sections";
            // 
            // course3rdYrSectLabel
            // 
            this.course3rdYrSectLabel.AutoSize = true;
            this.course3rdYrSectLabel.Location = new System.Drawing.Point(525, 117);
            this.course3rdYrSectLabel.Name = "course3rdYrSectLabel";
            this.course3rdYrSectLabel.Size = new System.Drawing.Size(59, 16);
            this.course3rdYrSectLabel.TabIndex = 30;
            this.course3rdYrSectLabel.Text = "Sections";
            // 
            // course4thYrSectLabel
            // 
            this.course4thYrSectLabel.AutoSize = true;
            this.course4thYrSectLabel.Location = new System.Drawing.Point(767, 115);
            this.course4thYrSectLabel.Name = "course4thYrSectLabel";
            this.course4thYrSectLabel.Size = new System.Drawing.Size(59, 16);
            this.course4thYrSectLabel.TabIndex = 29;
            this.course4thYrSectLabel.Text = "Sections";
            // 
            // courser4thYr1stSemSubLabel
            // 
            this.courser4thYr1stSemSubLabel.AutoSize = true;
            this.courser4thYr1stSemSubLabel.Location = new System.Drawing.Point(743, 237);
            this.courser4thYr1stSemSubLabel.Name = "courser4thYr1stSemSubLabel";
            this.courser4thYr1stSemSubLabel.Size = new System.Drawing.Size(85, 16);
            this.courser4thYr1stSemSubLabel.TabIndex = 28;
            this.courser4thYr1stSemSubLabel.Text = "1st Semester";
            // 
            // course4thYr2ndSemSubLabel
            // 
            this.course4thYr2ndSemSubLabel.AutoSize = true;
            this.course4thYr2ndSemSubLabel.Location = new System.Drawing.Point(738, 358);
            this.course4thYr2ndSemSubLabel.Name = "course4thYr2ndSemSubLabel";
            this.course4thYr2ndSemSubLabel.Size = new System.Drawing.Size(90, 16);
            this.course4thYr2ndSemSubLabel.TabIndex = 27;
            this.course4thYr2ndSemSubLabel.Text = "2nd Semester";
            // 
            // course3rdYr2ndSemSubLabel
            // 
            this.course3rdYr2ndSemSubLabel.AutoSize = true;
            this.course3rdYr2ndSemSubLabel.Location = new System.Drawing.Point(494, 358);
            this.course3rdYr2ndSemSubLabel.Name = "course3rdYr2ndSemSubLabel";
            this.course3rdYr2ndSemSubLabel.Size = new System.Drawing.Size(90, 16);
            this.course3rdYr2ndSemSubLabel.TabIndex = 26;
            this.course3rdYr2ndSemSubLabel.Text = "2nd Semester";
            // 
            // course3rdYr1stSemSubLabel
            // 
            this.course3rdYr1stSemSubLabel.AutoSize = true;
            this.course3rdYr1stSemSubLabel.Location = new System.Drawing.Point(499, 237);
            this.course3rdYr1stSemSubLabel.Name = "course3rdYr1stSemSubLabel";
            this.course3rdYr1stSemSubLabel.Size = new System.Drawing.Size(85, 16);
            this.course3rdYr1stSemSubLabel.TabIndex = 25;
            this.course3rdYr1stSemSubLabel.Text = "1st Semester";
            // 
            // course2ndYr2ndSemSubLabel
            // 
            this.course2ndYr2ndSemSubLabel.AutoSize = true;
            this.course2ndYr2ndSemSubLabel.Location = new System.Drawing.Point(251, 358);
            this.course2ndYr2ndSemSubLabel.Name = "course2ndYr2ndSemSubLabel";
            this.course2ndYr2ndSemSubLabel.Size = new System.Drawing.Size(90, 16);
            this.course2ndYr2ndSemSubLabel.TabIndex = 24;
            this.course2ndYr2ndSemSubLabel.Text = "2nd Semester";
            // 
            // course2ndYr1stSemSubLabel
            // 
            this.course2ndYr1stSemSubLabel.AutoSize = true;
            this.course2ndYr1stSemSubLabel.Location = new System.Drawing.Point(256, 237);
            this.course2ndYr1stSemSubLabel.Name = "course2ndYr1stSemSubLabel";
            this.course2ndYr1stSemSubLabel.Size = new System.Drawing.Size(85, 16);
            this.course2ndYr1stSemSubLabel.TabIndex = 23;
            this.course2ndYr1stSemSubLabel.Text = "1st Semester";
            // 
            // course1stYr2ndSemSubLabel
            // 
            this.course1stYr2ndSemSubLabel.AutoSize = true;
            this.course1stYr2ndSemSubLabel.Location = new System.Drawing.Point(8, 353);
            this.course1stYr2ndSemSubLabel.Name = "course1stYr2ndSemSubLabel";
            this.course1stYr2ndSemSubLabel.Size = new System.Drawing.Size(90, 16);
            this.course1stYr2ndSemSubLabel.TabIndex = 22;
            this.course1stYr2ndSemSubLabel.Text = "2nd Semester";
            // 
            // course1stYr1stSemSubLabel
            // 
            this.course1stYr1stSemSubLabel.AutoSize = true;
            this.course1stYr1stSemSubLabel.Location = new System.Drawing.Point(14, 233);
            this.course1stYr1stSemSubLabel.Name = "course1stYr1stSemSubLabel";
            this.course1stYr1stSemSubLabel.Size = new System.Drawing.Size(85, 16);
            this.course1stYr1stSemSubLabel.TabIndex = 21;
            this.course1stYr1stSemSubLabel.Text = "1st Semester";
            // 
            // course4thYrLabel
            // 
            this.course4thYrLabel.AutoSize = true;
            this.course4thYrLabel.Location = new System.Drawing.Point(873, 91);
            this.course4thYrLabel.Name = "course4thYrLabel";
            this.course4thYrLabel.Size = new System.Drawing.Size(56, 16);
            this.course4thYrLabel.TabIndex = 20;
            this.course4thYrLabel.Text = "4th Year";
            // 
            // course3rdYrLabel
            // 
            this.course3rdYrLabel.AutoSize = true;
            this.course3rdYrLabel.Location = new System.Drawing.Point(630, 89);
            this.course3rdYrLabel.Name = "course3rdYrLabel";
            this.course3rdYrLabel.Size = new System.Drawing.Size(58, 16);
            this.course3rdYrLabel.TabIndex = 19;
            this.course3rdYrLabel.Text = "3rd Year";
            // 
            // course2ndYrLabel
            // 
            this.course2ndYrLabel.AutoSize = true;
            this.course2ndYrLabel.Location = new System.Drawing.Point(387, 94);
            this.course2ndYrLabel.Name = "course2ndYrLabel";
            this.course2ndYrLabel.Size = new System.Drawing.Size(61, 16);
            this.course2ndYrLabel.TabIndex = 18;
            this.course2ndYrLabel.Text = "2nd Year";
            // 
            // course1stYrLabel
            // 
            this.course1stYrLabel.AutoSize = true;
            this.course1stYrLabel.Location = new System.Drawing.Point(144, 94);
            this.course1stYrLabel.Name = "course1stYrLabel";
            this.course1stYrLabel.Size = new System.Drawing.Size(56, 16);
            this.course1stYrLabel.TabIndex = 17;
            this.course1stYrLabel.Text = "1st Year";
            // 
            // courseAbbreLabel
            // 
            this.courseAbbreLabel.AutoSize = true;
            this.courseAbbreLabel.Location = new System.Drawing.Point(700, 15);
            this.courseAbbreLabel.Name = "courseAbbreLabel";
            this.courseAbbreLabel.Size = new System.Drawing.Size(128, 16);
            this.courseAbbreLabel.TabIndex = 16;
            this.courseAbbreLabel.Text = "Course abbreviation";
            // 
            // courseNameLabel
            // 
            this.courseNameLabel.AutoSize = true;
            this.courseNameLabel.Location = new System.Drawing.Point(150, 16);
            this.courseNameLabel.Name = "courseNameLabel";
            this.courseNameLabel.Size = new System.Drawing.Size(87, 16);
            this.courseNameLabel.TabIndex = 15;
            this.courseNameLabel.Text = "Course name";
            // 
            // FeedbackAppForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1254, 641);
            this.Controls.Add(this.manageCoursesPanel);
            this.Controls.Add(this.manageCoursesButton);
            this.Controls.Add(this.editQuestionPanel);
            this.Controls.Add(this.studentsFeedbackPanel);
            this.Controls.Add(this.exitProgramButton);
            this.Controls.Add(this.manageFeedbacksButton);
            this.Controls.Add(this.professorsPanel);
            this.Controls.Add(this.studentDashboardPanel);
            this.Controls.Add(this.loginAdminPanel);
            this.Controls.Add(this.manageFormButton);
            this.Controls.Add(this.nextSemesterButton);
            this.Controls.Add(this.professorButton);
            this.Controls.Add(this.dashboardButton);
            this.Controls.Add(this.loginMenuButton);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.25F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.MaximizeBox = false;
            this.Name = "FeedbackAppForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Feedback Evaluation System";
            this.Load += new System.EventHandler(this.FeedbackAppForm_Load);
            this.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.FeedbackAppForm_MouseDoubleClick);
            this.loginAdminPanel.ResumeLayout(false);
            this.loginAdminPanel.PerformLayout();
            this.mainAdminInput.ResumeLayout(false);
            this.mainAdminInput.PerformLayout();
            this.extraAdminInput.ResumeLayout(false);
            this.extraAdminInput.PerformLayout();
            this.studentDashboardPanel.ResumeLayout(false);
            this.studentDashboardPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.professorsData)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.professorTable)).EndInit();
            this.professorsPanel.ResumeLayout(false);
            this.extraProfessorPanel.ResumeLayout(false);
            this.extraProfessorPanel.PerformLayout();
            this.adminProfessorPanel.ResumeLayout(false);
            this.adminProfessorPanel.PerformLayout();
            this.questionFormPanel.ResumeLayout(false);
            this.mostLikedPanel.ResumeLayout(false);
            this.mostLikedPanel.PerformLayout();
            this.additionalCommentPanel.ResumeLayout(false);
            this.additionalCommentPanel.PerformLayout();
            this.studentsFeedbackPanel.ResumeLayout(false);
            this.studentsFeedbackPanel.PerformLayout();
            this.professorsFeedbackSearch.ResumeLayout(false);
            this.professorsFeedbackSearch.PerformLayout();
            this.studentsFeedbackSearch.ResumeLayout(false);
            this.studentsFeedbackSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.editQuestionPanel.ResumeLayout(false);
            this.editQuestionPanel.PerformLayout();
            this.manageCoursesPanel.ResumeLayout(false);
            this.manageCoursesPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.coursesTable)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button loginMenuButton;
        private System.Windows.Forms.Button dashboardButton;
        private System.Windows.Forms.Button professorButton;
        private System.Windows.Forms.Button nextSemesterButton;
        private System.Windows.Forms.Button manageFormButton;
        private System.Windows.Forms.Button createAdminButton;
        private System.Windows.Forms.Button removeAdminButton;
        private System.Windows.Forms.Button editAdminButton;
        private System.Windows.Forms.Button logoutButton;
        private System.Windows.Forms.Button addProfessorButton;
        private System.Windows.Forms.Button removeProfessorButton;
        private System.Windows.Forms.Button editProfessorButton;
        private System.Windows.Forms.Panel loginAdminPanel;
        private System.Windows.Forms.Label usernameAdminLabel;
        private System.Windows.Forms.CheckBox showAdminPassword;
        private System.Windows.Forms.Label passAdminLabel;
        private System.Windows.Forms.Button loginAdminButton;
        private System.Windows.Forms.Label newPassAdminLabel;
        private System.Windows.Forms.Label newUserAdminLabel;
        private System.Windows.Forms.CheckBox showNewAdminPassword;
        private System.Windows.Forms.CheckBox showAdminUpdateForm;
        private System.Windows.Forms.Panel studentDashboardPanel;
        private System.Windows.Forms.Panel extraAdminInput;
        private System.Windows.Forms.Panel mainAdminInput;
        private System.Windows.Forms.Button viewProfStatsButton;
        private System.Windows.Forms.TextBox professorName;
        private System.Windows.Forms.TextBox newProfessorName;
        private System.Windows.Forms.TextBox newProfDepartment;
        private System.Windows.Forms.Label profNameLabel;
        private System.Windows.Forms.Label newProfNameLabel;
        private System.Windows.Forms.Label professorDepLabel;
        private System.Windows.Forms.TextBox searchDepartment;
        private System.Windows.Forms.TextBox searchSubject;
        private System.Windows.Forms.TextBox searchName;
        private System.Windows.Forms.CheckBox searchByName;
        private System.Windows.Forms.CheckBox searchBySub;
        private System.Windows.Forms.CheckBox searchByDep;
        private System.Windows.Forms.Button searchModeButton;
        private System.Windows.Forms.DataGridView professorTable;
        private System.Windows.Forms.ToolTip profToolTip;
        private System.Windows.Forms.Panel professorsPanel;
        private System.Windows.Forms.Panel adminProfessorPanel;
        private System.Windows.Forms.Panel extraProfessorPanel;
        private System.Windows.Forms.FlowLayoutPanel questionFormPanel;
        private System.Windows.Forms.Button manageFeedbacksButton;
        private System.Windows.Forms.Button professorFeedbackButton;
        private System.Windows.Forms.Button studentFeedbackButton;
        private System.Windows.Forms.Button exitProgramButton;
        private System.Windows.Forms.Panel studentsFeedbackPanel;
        private System.Windows.Forms.Button addQuestionButton;
        private System.Windows.Forms.Button removeQuestionButton;
        private System.Windows.Forms.TextBox questionBox;
        private System.Windows.Forms.TextBox removeQuestionBox;
        private System.Windows.Forms.Label newQuesLabel;
        private System.Windows.Forms.Label positionLabel;
        private System.Windows.Forms.TextBox additionalCommentsBox;
        private System.Windows.Forms.Panel additionalCommentPanel;
        private System.Windows.Forms.Label additionalCommentLbl;
        private System.Windows.Forms.Button submitFormButton;
        private System.Windows.Forms.Button closeFormButton;
        private System.Windows.Forms.Button addLabelButton;
        private System.Windows.Forms.Label addLabelLbl;
        private System.Windows.Forms.TextBox labelBox;
        private System.Windows.Forms.Panel editQuestionPanel;
        private System.Windows.Forms.Label profCourseLabel;
        private System.Windows.Forms.TextBox profCourses;
        private System.Windows.Forms.Label professorSubLabel;
        private System.Windows.Forms.TextBox prof1stYr1stSemSubs;
        private System.Windows.Forms.Label professor4thSubLabel;
        private System.Windows.Forms.TextBox prof4thYr1stSemSubjects;
        private System.Windows.Forms.TextBox prof3rdYr1stSemSubs;
        private System.Windows.Forms.Label professor2ndSubLabel;
        private System.Windows.Forms.TextBox prof2ndYr1stSemSubs;
        private System.Windows.Forms.Button saveChangesButton;
        private System.Windows.Forms.Button manageCoursesButton;
        private System.Windows.Forms.ComboBox subjectMenu;
        private System.Windows.Forms.ComboBox sectionMenu;
        private System.Windows.Forms.ComboBox yearMenu;
        private System.Windows.Forms.ComboBox coursesMenu;
        private System.Windows.Forms.Button selectProfessorButton;
        private System.Windows.Forms.DataGridView professorsData;
        private System.Windows.Forms.Label selectSubjectLabel;
        private System.Windows.Forms.Label selectSectionLabel;
        private System.Windows.Forms.Label selectYearLevel;
        private System.Windows.Forms.Label selectCourseLabel;
        private System.Windows.Forms.Panel manageCoursesPanel;
        private System.Windows.Forms.TextBox fourthYearSections;
        private System.Windows.Forms.TextBox fourthYr1stSemSubjects;
        private System.Windows.Forms.TextBox firstYr1stSemSubjects;
        private System.Windows.Forms.TextBox firstYearSections;
        private System.Windows.Forms.TextBox thirdYearSections;
        private System.Windows.Forms.TextBox thirdYr1stSemSubjects;
        private System.Windows.Forms.TextBox secondYearSections;
        private System.Windows.Forms.TextBox secondYr1stSemSubjects;
        private System.Windows.Forms.TextBox courseAbbre;
        private System.Windows.Forms.TextBox courseName;
        private System.Windows.Forms.Label course2ndYr2ndSemSubLabel;
        private System.Windows.Forms.Label course2ndYr1stSemSubLabel;
        private System.Windows.Forms.Label course1stYr2ndSemSubLabel;
        private System.Windows.Forms.Label course1stYr1stSemSubLabel;
        private System.Windows.Forms.Label course4thYrLabel;
        private System.Windows.Forms.Label course3rdYrLabel;
        private System.Windows.Forms.Label course2ndYrLabel;
        private System.Windows.Forms.Label course1stYrLabel;
        private System.Windows.Forms.Label courseAbbreLabel;
        private System.Windows.Forms.Label courseNameLabel;
        private System.Windows.Forms.TextBox fourthYr2ndSemSubjects;
        private System.Windows.Forms.TextBox thirdYr2ndSemSubjects;
        private System.Windows.Forms.TextBox secondYr2ndSemSubjects;
        private System.Windows.Forms.TextBox firstYr2ndSemSubjects;
        private System.Windows.Forms.Label course1stYrSectLabel;
        private System.Windows.Forms.Label course2ndYrSectLabel;
        private System.Windows.Forms.Label course3rdYrSectLabel;
        private System.Windows.Forms.Label course4thYrSectLabel;
        private System.Windows.Forms.Label courser4thYr1stSemSubLabel;
        private System.Windows.Forms.Label course4thYr2ndSemSubLabel;
        private System.Windows.Forms.Label course3rdYr2ndSemSubLabel;
        private System.Windows.Forms.Label course3rdYr1stSemSubLabel;
        private System.Windows.Forms.Label subjectLabel4;
        private System.Windows.Forms.Label subjectLabel3;
        private System.Windows.Forms.Label subjectLabel1;
        private System.Windows.Forms.Label subjectLabel2;
        private System.Windows.Forms.Label newCourseAbbreLabel;
        private System.Windows.Forms.Label newCourseLabel;
        private System.Windows.Forms.TextBox newCourseAbbre;
        private System.Windows.Forms.TextBox newCourseName;
        private System.Windows.Forms.TextBox courseSubjectTarget;
        private System.Windows.Forms.CheckBox searchByCourseSub;
        private System.Windows.Forms.CheckBox searchByCourseName;
        private System.Windows.Forms.Button searchCourseButton;
        private System.Windows.Forms.Button fillCourseButton;
        private System.Windows.Forms.Button updateCourseButton;
        private System.Windows.Forms.Button removeCourseButton;
        private System.Windows.Forms.Button addCourseButton;
        private System.Windows.Forms.DataGridView coursesTable;
        private System.Windows.Forms.Button searchFeedbackButton;
        private System.Windows.Forms.CheckBox viewArchivedData;
        private System.Windows.Forms.CheckBox viewCurrentData;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label viewDataLabel;
        private System.Windows.Forms.Label semesterLabel;
        private System.Windows.Forms.ComboBox semesterMenu;
        private System.Windows.Forms.Panel studentsFeedbackSearch;
        private System.Windows.Forms.TextBox studentSYTarget;
        private System.Windows.Forms.TextBox studentProfNameTarget;
        private System.Windows.Forms.TextBox studentSectTarget;
        private System.Windows.Forms.TextBox studentCourseTarget;
        private System.Windows.Forms.CheckBox studentProfNameMode;
        private System.Windows.Forms.CheckBox studentSemMode;
        private System.Windows.Forms.CheckBox studentSYMode;
        private System.Windows.Forms.CheckBox studentSectMode;
        private System.Windows.Forms.CheckBox studentYearMode;
        private System.Windows.Forms.CheckBox studentCourseMode;
        private System.Windows.Forms.ComboBox currentYearLevel;
        private System.Windows.Forms.ComboBox currentSemester;
        private System.Windows.Forms.Panel professorsFeedbackSearch;
        private System.Windows.Forms.CheckBox profSYMode;
        private System.Windows.Forms.CheckBox profYearLevelMode;
        private System.Windows.Forms.CheckBox profSemesterMode;
        private System.Windows.Forms.CheckBox profNameMode;
        private System.Windows.Forms.ComboBox byYRTarget;
        private System.Windows.Forms.ComboBox semesterTarget;
        private System.Windows.Forms.TextBox profNameTarget;
        private System.Windows.Forms.TextBox profSYTarget;
        private System.Windows.Forms.TextBox prof3rdYr2ndSemSubs;
        private System.Windows.Forms.TextBox prof2ndYr2ndSemSubs;
        private System.Windows.Forms.TextBox prof1stYr2ndSemSubs;
        private System.Windows.Forms.Label fourthYear2ndSemLabel;
        private System.Windows.Forms.Label thirdYear1stSemLabel;
        private System.Windows.Forms.Label thirdYear2ndSemLabel;
        private System.Windows.Forms.Label secondYear2ndSemLabel;
        private System.Windows.Forms.Label firstYear2ndSemLabel;
        private System.Windows.Forms.TextBox prof4thYr2ndSemSubjects;
        private System.Windows.Forms.Panel mostLikedPanel;
        private System.Windows.Forms.Label mostLikedLabel;
        private System.Windows.Forms.TextBox mostLikedTraitBox;
        private CustomControls.RJControls.RJTextBox adminUsername;
        private CustomControls.RJControls.RJTextBox adminPassword;
        private CustomControls.RJControls.RJTextBox newAdminUsername;
        private CustomControls.RJControls.RJTextBox newAdminPassword;
    }
}

