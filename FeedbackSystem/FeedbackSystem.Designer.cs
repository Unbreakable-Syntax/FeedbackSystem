using System.Drawing;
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Title title1 = new System.Windows.Forms.DataVisualization.Charting.Title();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Title title2 = new System.Windows.Forms.DataVisualization.Charting.Title();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea3 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Title title3 = new System.Windows.Forms.DataVisualization.Charting.Title();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea4 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend3 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series3 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Title title4 = new System.Windows.Forms.DataVisualization.Charting.Title();
            this.loginMenuButton = new System.Windows.Forms.Button();
            this.dashboardButton = new System.Windows.Forms.Button();
            this.professorButton = new System.Windows.Forms.Button();
            this.nextSemesterButton = new System.Windows.Forms.Button();
            this.manageFormButton = new System.Windows.Forms.Button();
            this.createAdminButton = new System.Windows.Forms.Button();
            this.removeAdminButton = new System.Windows.Forms.Button();
            this.editAdminButton = new System.Windows.Forms.Button();
            this.logoutButton = new System.Windows.Forms.Button();
            this.loginAdminPanel = new System.Windows.Forms.Panel();
            this.mainAdminInput = new System.Windows.Forms.Panel();
            this.adminPassword = new CustomControls.ModernControls.ModernTextBox();
            this.adminUsername = new CustomControls.ModernControls.ModernTextBox();
            this.usernameAdminLabel = new System.Windows.Forms.Label();
            this.showAdminPassword = new System.Windows.Forms.CheckBox();
            this.passAdminLabel = new System.Windows.Forms.Label();
            this.extraAdminInput = new System.Windows.Forms.Panel();
            this.newAdminPassword = new CustomControls.ModernControls.ModernTextBox();
            this.newAdminUsername = new CustomControls.ModernControls.ModernTextBox();
            this.newPassAdminLabel = new System.Windows.Forms.Label();
            this.newUserAdminLabel = new System.Windows.Forms.Label();
            this.showNewAdminPassword = new System.Windows.Forms.CheckBox();
            this.showAdminUpdateForm = new System.Windows.Forms.CheckBox();
            this.loginAdminButton = new System.Windows.Forms.Button();
            this.studentDashboardPanel = new System.Windows.Forms.Panel();
            this.selectedProfessorTextbox = new System.Windows.Forms.TextBox();
            this.step7Label = new System.Windows.Forms.Label();
            this.step6Label = new System.Windows.Forms.Label();
            this.step5Label = new System.Windows.Forms.Label();
            this.step4Label = new System.Windows.Forms.Label();
            this.step3Label = new System.Windows.Forms.Label();
            this.step2Label = new System.Windows.Forms.Label();
            this.step1Label = new System.Windows.Forms.Label();
            this.showStepsCheckbox = new System.Windows.Forms.CheckBox();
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
            this.removeQuestionButton = new System.Windows.Forms.Button();
            this.saveChangesButton = new System.Windows.Forms.Button();
            this.topTenProfessorsTable = new System.Windows.Forms.DataGridView();
            this.professorsPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.topProfPanel = new System.Windows.Forms.Panel();
            this.newProfDepartment = new CustomControls.ModernControls.ModernTextBox();
            this.newProfNameLabel = new System.Windows.Forms.Label();
            this.professorDepLabel = new System.Windows.Forms.Label();
            this.profNameLabel = new System.Windows.Forms.Label();
            this.newProfessorName = new CustomControls.ModernControls.ModernTextBox();
            this.professorName = new CustomControls.ModernControls.ModernTextBox();
            this.profCoursesLabel = new System.Windows.Forms.Label();
            this.profCoursesPanel = new System.Windows.Forms.Panel();
            this.prof4thYear2ndSemCoursesLabel = new System.Windows.Forms.Label();
            this.prof4thYear2ndSemCourses = new CustomControls.ModernControls.ModernTextBox();
            this.prof3rdYear2ndSemCoursesLabel = new System.Windows.Forms.Label();
            this.prof3rdYear2ndSemCourses = new CustomControls.ModernControls.ModernTextBox();
            this.prof2ndYear2ndSemCoursesLabel = new System.Windows.Forms.Label();
            this.prof2ndYear2ndSemCourses = new CustomControls.ModernControls.ModernTextBox();
            this.prof1stYear2ndSemCoursesLabel = new System.Windows.Forms.Label();
            this.prof1stYear2ndSemCourses = new CustomControls.ModernControls.ModernTextBox();
            this.prof4thYrCoursesLabel = new System.Windows.Forms.Label();
            this.prof4thYear1stSemCourses = new CustomControls.ModernControls.ModernTextBox();
            this.prof3rdYrCoursesLabel = new System.Windows.Forms.Label();
            this.prof3rdYear1stSemCourses = new CustomControls.ModernControls.ModernTextBox();
            this.prof2ndYrCoursesLabel = new System.Windows.Forms.Label();
            this.prof2ndYear1stSemCourses = new CustomControls.ModernControls.ModernTextBox();
            this.profCourseLabel = new System.Windows.Forms.Label();
            this.prof1stYear1stSemCourses = new CustomControls.ModernControls.ModernTextBox();
            this.profSectionsLabel = new System.Windows.Forms.Label();
            this.profSectionsPanel = new System.Windows.Forms.Panel();
            this.prof4thYear2ndSemSectionLabel = new System.Windows.Forms.Label();
            this.prof4thYear2ndSemSections = new CustomControls.ModernControls.ModernTextBox();
            this.prof3rdYear2ndSemSectionLabel = new System.Windows.Forms.Label();
            this.prof3rdYear2ndSemSections = new CustomControls.ModernControls.ModernTextBox();
            this.prof2ndYear2ndSemSectionLabel = new System.Windows.Forms.Label();
            this.prof2ndYear2ndSemSections = new CustomControls.ModernControls.ModernTextBox();
            this.prof1stYear2ndSemSectionLabel = new System.Windows.Forms.Label();
            this.prof1stYear2ndSemSections = new CustomControls.ModernControls.ModernTextBox();
            this.prof4thYearSectionLabel = new System.Windows.Forms.Label();
            this.prof4thYear1stSemSections = new CustomControls.ModernControls.ModernTextBox();
            this.prof3rdYearSectionLabel = new System.Windows.Forms.Label();
            this.prof3rdYear1stSemSections = new CustomControls.ModernControls.ModernTextBox();
            this.prof2ndYearSectionLabel = new System.Windows.Forms.Label();
            this.prof2ndYear1stSemSections = new CustomControls.ModernControls.ModernTextBox();
            this.prof1stYearSectionLabel = new System.Windows.Forms.Label();
            this.prof1stYear1stSemSections = new CustomControls.ModernControls.ModernTextBox();
            this.profSubjectsLabel = new System.Windows.Forms.Label();
            this.profSubjectsPanel = new System.Windows.Forms.Panel();
            this.fourthYear2ndSemLabel = new System.Windows.Forms.Label();
            this.thirdYear2ndSemLabel = new System.Windows.Forms.Label();
            this.secondYear2ndSemLabel = new System.Windows.Forms.Label();
            this.firstYear2ndSemLabel = new System.Windows.Forms.Label();
            this.prof4thYr2ndSemSubs = new CustomControls.ModernControls.ModernTextBox();
            this.prof3rdYr2ndSemSubs = new CustomControls.ModernControls.ModernTextBox();
            this.prof2ndYr2ndSemSubs = new CustomControls.ModernControls.ModernTextBox();
            this.prof1stYr2ndSemSubs = new CustomControls.ModernControls.ModernTextBox();
            this.thirdYear1stSemLabel = new System.Windows.Forms.Label();
            this.professor4thSubLabel = new System.Windows.Forms.Label();
            this.prof4thYr1stSemSubs = new CustomControls.ModernControls.ModernTextBox();
            this.prof3rdYr1stSemSubs = new CustomControls.ModernControls.ModernTextBox();
            this.professor2ndSubLabel = new System.Windows.Forms.Label();
            this.prof2ndYr1stSemSubs = new CustomControls.ModernControls.ModernTextBox();
            this.professorSubLabel = new System.Windows.Forms.Label();
            this.prof1stYr1stSemSubs = new CustomControls.ModernControls.ModernTextBox();
            this.buttonProfessorPanel = new System.Windows.Forms.Panel();
            this.fillProfInformationButton = new System.Windows.Forms.Button();
            this.addProfessorButton = new System.Windows.Forms.Button();
            this.removeProfessorButton = new System.Windows.Forms.Button();
            this.editProfessorButton = new System.Windows.Forms.Button();
            this.extraProfessorPanel = new System.Windows.Forms.Panel();
            this.clearProfInputButton = new System.Windows.Forms.Button();
            this.searchSubjectProfLabel = new System.Windows.Forms.Label();
            this.searchProfSection = new CustomControls.ModernControls.ModernTextBox();
            this.profCourseSearchLabel = new System.Windows.Forms.Label();
            this.searchCourse = new CustomControls.ModernControls.ModernTextBox();
            this.byProfDepLabel = new System.Windows.Forms.Label();
            this.byProfSubLabel = new System.Windows.Forms.Label();
            this.byNameLabel = new System.Windows.Forms.Label();
            this.searchModeButton = new System.Windows.Forms.Button();
            this.searchName = new CustomControls.ModernControls.ModernTextBox();
            this.searchSubject = new CustomControls.ModernControls.ModernTextBox();
            this.professorTable = new System.Windows.Forms.DataGridView();
            this.searchDepartment = new CustomControls.ModernControls.ModernTextBox();
            this.viewProfStatsButton = new System.Windows.Forms.Button();
            this.questionFormPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.firstCommentPanel = new System.Windows.Forms.TableLayoutPanel();
            this.comment1Box = new CustomControls.ModernControls.ModernTextBox();
            this.comment1Label = new System.Windows.Forms.Label();
            this.secondCommentPanel = new System.Windows.Forms.TableLayoutPanel();
            this.comment2Box = new CustomControls.ModernControls.ModernTextBox();
            this.comment2Label = new System.Windows.Forms.Label();
            this.questionFormButtonsPanel = new System.Windows.Forms.Panel();
            this.closeFormButton = new System.Windows.Forms.Button();
            this.submitFormButton = new System.Windows.Forms.Button();
            this.manageFeedbacksButton = new System.Windows.Forms.Button();
            this.professorFeedbackButton = new System.Windows.Forms.Button();
            this.studentFeedbackButton = new System.Windows.Forms.Button();
            this.exitProgramButton = new System.Windows.Forms.Button();
            this.studentsFeedbackPanel = new System.Windows.Forms.Panel();
            this.professorsFeedbackSearch = new System.Windows.Forms.Panel();
            this.profSubTarget = new CustomControls.ModernControls.ModernTextBox();
            this.feedbackSubLabel = new System.Windows.Forms.Label();
            this.feedbackSchoolYearLabel = new System.Windows.Forms.Label();
            this.feedbackSemLabel = new System.Windows.Forms.Label();
            this.feedbackProfessorNameLabel = new System.Windows.Forms.Label();
            this.semesterTarget = new System.Windows.Forms.ComboBox();
            this.profNameTarget = new CustomControls.ModernControls.ModernTextBox();
            this.profSYTarget = new CustomControls.ModernControls.ModernTextBox();
            this.studentsFeedbackSearch = new System.Windows.Forms.Panel();
            this.feedbackProfNameLabel = new System.Windows.Forms.Label();
            this.feedbackSectionLabel = new System.Windows.Forms.Label();
            this.feedbackSemesterLabel = new System.Windows.Forms.Label();
            this.feedbackYearLabel = new System.Windows.Forms.Label();
            this.feedbackSchoolYrLabel = new System.Windows.Forms.Label();
            this.feedbackCourseLabel = new System.Windows.Forms.Label();
            this.currentYearLevel = new System.Windows.Forms.ComboBox();
            this.currentSemester = new System.Windows.Forms.ComboBox();
            this.studentSYTarget = new CustomControls.ModernControls.ModernTextBox();
            this.studentProfNameTarget = new CustomControls.ModernControls.ModernTextBox();
            this.studentSectTarget = new CustomControls.ModernControls.ModernTextBox();
            this.studentCourseTarget = new CustomControls.ModernControls.ModernTextBox();
            this.viewDataLabel = new System.Windows.Forms.Label();
            this.searchFeedbackButton = new System.Windows.Forms.Button();
            this.viewArchivedData = new System.Windows.Forms.CheckBox();
            this.viewCurrentData = new System.Windows.Forms.CheckBox();
            this.feedbackTable = new System.Windows.Forms.DataGridView();
            this.addQuestionButton = new System.Windows.Forms.Button();
            this.newQuesLabel = new System.Windows.Forms.Label();
            this.positionLabel = new System.Windows.Forms.Label();
            this.addLabelButton = new System.Windows.Forms.Button();
            this.addLabelLbl = new System.Windows.Forms.Label();
            this.editQuestionPanel = new System.Windows.Forms.Panel();
            this.fontSizeMenu = new System.Windows.Forms.ComboBox();
            this.fontSizeLabel = new System.Windows.Forms.Label();
            this.hideFirstBox = new System.Windows.Forms.CheckBox();
            this.hideSecondBox = new System.Windows.Forms.CheckBox();
            this.fontStyleLabel = new System.Windows.Forms.Label();
            this.newTxtLbl = new System.Windows.Forms.Label();
            this.fontStyleMenu = new System.Windows.Forms.ComboBox();
            this.editTextBox = new CustomControls.ModernControls.ModernTextBox();
            this.editTextButton = new System.Windows.Forms.Button();
            this.labelBox = new CustomControls.ModernControls.ModernTextBox();
            this.questionBox = new CustomControls.ModernControls.ModernTextBox();
            this.removeQuestionBox = new CustomControls.ModernControls.ModernTextBox();
            this.manageCoursesButton = new System.Windows.Forms.Button();
            this.formHelpButton = new System.Windows.Forms.Button();
            this.courseSectionsPanel = new System.Windows.Forms.Panel();
            this.yearSectionLabel8 = new System.Windows.Forms.Label();
            this.yearSectionLabel7 = new System.Windows.Forms.Label();
            this.yearSectionLabel6 = new System.Windows.Forms.Label();
            this.yearSectionLabel5 = new System.Windows.Forms.Label();
            this.fourthYear2ndSemSections = new CustomControls.ModernControls.ModernTextBox();
            this.firstYear2ndSemSections = new CustomControls.ModernControls.ModernTextBox();
            this.thirdYear2ndSemSections = new CustomControls.ModernControls.ModernTextBox();
            this.secondYear2ndSemSections = new CustomControls.ModernControls.ModernTextBox();
            this.yearSectionLabel1 = new System.Windows.Forms.Label();
            this.yearSectionLabel2 = new System.Windows.Forms.Label();
            this.yearSectionLabel3 = new System.Windows.Forms.Label();
            this.yearSectionLabel4 = new System.Windows.Forms.Label();
            this.course4thYrLabel = new System.Windows.Forms.Label();
            this.course3rdYrLabel = new System.Windows.Forms.Label();
            this.course2ndYrLabel = new System.Windows.Forms.Label();
            this.course1stYrLabel = new System.Windows.Forms.Label();
            this.fourthYear1stSemSections = new CustomControls.ModernControls.ModernTextBox();
            this.firstYear1stSemSections = new CustomControls.ModernControls.ModernTextBox();
            this.thirdYear1stSemSections = new CustomControls.ModernControls.ModernTextBox();
            this.secondYear1stSemSections = new CustomControls.ModernControls.ModernTextBox();
            this.courseSectionsLabel = new System.Windows.Forms.Label();
            this.topManageCoursesPanel = new System.Windows.Forms.Panel();
            this.newCourseLabel = new System.Windows.Forms.Label();
            this.courseName = new CustomControls.ModernControls.ModernTextBox();
            this.courseAbbre = new CustomControls.ModernControls.ModernTextBox();
            this.courseNameLabel = new System.Windows.Forms.Label();
            this.courseAbbreLabel = new System.Windows.Forms.Label();
            this.newCourseName = new CustomControls.ModernControls.ModernTextBox();
            this.newCourseAbbre = new CustomControls.ModernControls.ModernTextBox();
            this.newCourseAbbreLabel = new System.Windows.Forms.Label();
            this.coursesPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.courseButtonPanel = new System.Windows.Forms.Panel();
            this.fillCourseButton = new System.Windows.Forms.Button();
            this.addCourseButton = new System.Windows.Forms.Button();
            this.removeCourseButton = new System.Windows.Forms.Button();
            this.updateCourseButton = new System.Windows.Forms.Button();
            this.manageCoursesPanel = new System.Windows.Forms.Panel();
            this.courseClearInputButton = new System.Windows.Forms.Button();
            this.courseNameTarget = new CustomControls.ModernControls.ModernTextBox();
            this.searchByCourseNameLbl = new System.Windows.Forms.Label();
            this.searchBySubLbl = new System.Windows.Forms.Label();
            this.coursesTable = new System.Windows.Forms.DataGridView();
            this.courseSubjectTarget = new CustomControls.ModernControls.ModernTextBox();
            this.searchCourseButton = new System.Windows.Forms.Button();
            this.professorStatistics = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.returnToProfPanel = new System.Windows.Forms.Button();
            this.changeQuestionButton = new System.Windows.Forms.Button();
            this.commentQuestionLabel = new System.Windows.Forms.Label();
            this.commentsPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.syStatsLabel = new System.Windows.Forms.Label();
            this.semStatsLabel = new System.Windows.Forms.Label();
            this.statsYearMenu = new System.Windows.Forms.ComboBox();
            this.statsSemesterMenu = new System.Windows.Forms.ComboBox();
            this.viewCurrentStatsData = new System.Windows.Forms.CheckBox();
            this.viewArchivedStatsData = new System.Windows.Forms.CheckBox();
            this.topTenYearLabel = new System.Windows.Forms.Label();
            this.topTenSemLabel = new System.Windows.Forms.Label();
            this.topTenSemesterMenu = new System.Windows.Forms.ComboBox();
            this.topTenYearMenu = new System.Windows.Forms.ComboBox();
            this.archiveTopTen = new System.Windows.Forms.CheckBox();
            this.currentTopTen = new System.Windows.Forms.CheckBox();
            this.topTenLabel = new System.Windows.Forms.Label();
            this.profCategoryMenu = new System.Windows.Forms.ComboBox();
            this.topTenChart = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.adminDashboardPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.topAdminPanel = new System.Windows.Forms.Panel();
            this.guidelinesLabel = new System.Windows.Forms.Label();
            this.archiveStudLabel = new System.Windows.Forms.Label();
            this.currentStudLabel = new System.Windows.Forms.Label();
            this.overStudSemester = new System.Windows.Forms.ComboBox();
            this.overallStudSchoolYear = new System.Windows.Forms.ComboBox();
            this.archiveOverallStudent = new System.Windows.Forms.CheckBox();
            this.currentOverallStudent = new System.Windows.Forms.CheckBox();
            this.overallChart = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.adminTopPanel = new System.Windows.Forms.Panel();
            this.topNMenu = new System.Windows.Forms.ComboBox();
            this.topLabel = new System.Windows.Forms.Label();
            this.adminGraphPanel = new System.Windows.Forms.Panel();
            this.profToolTip = new System.Windows.Forms.ToolTip(this.components);
            this.statsProfSubjectMenu = new System.Windows.Forms.ComboBox();
            this.allowSemUpdate = new System.Windows.Forms.CheckBox();
            this.allowYearUpdate = new System.Windows.Forms.CheckBox();
            this.professorStatisticsPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.topProfStatPanel = new System.Windows.Forms.Panel();
            this.statSubLabel = new System.Windows.Forms.Label();
            this.bottomProfStatPanel = new System.Windows.Forms.Panel();
            this.profQuestionPanel = new System.Windows.Forms.Panel();
            this.profChart = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.manageSubjectsButton = new System.Windows.Forms.Button();
            this.manageSubjectPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.topSubjectPanel = new System.Windows.Forms.Panel();
            this.newSubNameLabel = new System.Windows.Forms.Label();
            this.newSubName = new CustomControls.ModernControls.ModernTextBox();
            this.subSemLabel = new System.Windows.Forms.Label();
            this.subYearLabel = new System.Windows.Forms.Label();
            this.subCourseLabel = new System.Windows.Forms.Label();
            this.subDescLabel = new System.Windows.Forms.Label();
            this.subCodeLabel = new System.Windows.Forms.Label();
            this.clearSubjectInputButton = new System.Windows.Forms.Button();
            this.subNameLabel = new System.Windows.Forms.Label();
            this.loadSubjectInfoButton = new System.Windows.Forms.Button();
            this.updateSubjectButton = new System.Windows.Forms.Button();
            this.removeSubjectButton = new System.Windows.Forms.Button();
            this.addSubjectButton = new System.Windows.Forms.Button();
            this.secondSemesterBox = new System.Windows.Forms.CheckBox();
            this.firstSemesterBox = new System.Windows.Forms.CheckBox();
            this.fourthYearBox = new System.Windows.Forms.CheckBox();
            this.thirdYearBox = new System.Windows.Forms.CheckBox();
            this.secondYearBox = new System.Windows.Forms.CheckBox();
            this.subCourses = new CustomControls.ModernControls.ModernTextBox();
            this.firstYearBox = new System.Windows.Forms.CheckBox();
            this.subDesc = new CustomControls.ModernControls.ModernTextBox();
            this.subCode = new CustomControls.ModernControls.ModernTextBox();
            this.subName = new CustomControls.ModernControls.ModernTextBox();
            this.bottomSubjectPanel = new System.Windows.Forms.Panel();
            this.searchSubSemLabel = new System.Windows.Forms.Label();
            this.searchSubYearLabel = new System.Windows.Forms.Label();
            this.searchSubCourseLabel = new System.Windows.Forms.Label();
            this.searchSubSem = new System.Windows.Forms.ComboBox();
            this.searchSubjectButton = new System.Windows.Forms.Button();
            this.subjectsTable = new System.Windows.Forms.DataGridView();
            this.searchSubCourse = new CustomControls.ModernControls.ModernTextBox();
            this.searchSubYear = new System.Windows.Forms.ComboBox();
            this.loginAdminPanel.SuspendLayout();
            this.mainAdminInput.SuspendLayout();
            this.extraAdminInput.SuspendLayout();
            this.studentDashboardPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.professorsData)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.topTenProfessorsTable)).BeginInit();
            this.professorsPanel.SuspendLayout();
            this.topProfPanel.SuspendLayout();
            this.profCoursesPanel.SuspendLayout();
            this.profSectionsPanel.SuspendLayout();
            this.profSubjectsPanel.SuspendLayout();
            this.buttonProfessorPanel.SuspendLayout();
            this.extraProfessorPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.professorTable)).BeginInit();
            this.questionFormPanel.SuspendLayout();
            this.firstCommentPanel.SuspendLayout();
            this.secondCommentPanel.SuspendLayout();
            this.questionFormButtonsPanel.SuspendLayout();
            this.studentsFeedbackPanel.SuspendLayout();
            this.professorsFeedbackSearch.SuspendLayout();
            this.studentsFeedbackSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.feedbackTable)).BeginInit();
            this.editQuestionPanel.SuspendLayout();
            this.courseSectionsPanel.SuspendLayout();
            this.topManageCoursesPanel.SuspendLayout();
            this.coursesPanel.SuspendLayout();
            this.courseButtonPanel.SuspendLayout();
            this.manageCoursesPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.coursesTable)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.professorStatistics)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.topTenChart)).BeginInit();
            this.adminDashboardPanel.SuspendLayout();
            this.topAdminPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.overallChart)).BeginInit();
            this.adminTopPanel.SuspendLayout();
            this.adminGraphPanel.SuspendLayout();
            this.professorStatisticsPanel.SuspendLayout();
            this.topProfStatPanel.SuspendLayout();
            this.bottomProfStatPanel.SuspendLayout();
            this.profQuestionPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.profChart)).BeginInit();
            this.manageSubjectPanel.SuspendLayout();
            this.topSubjectPanel.SuspendLayout();
            this.bottomSubjectPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.subjectsTable)).BeginInit();
            this.SuspendLayout();
            // 
            // loginMenuButton
            // 
            this.loginMenuButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(239)))), ((int)(((byte)(240)))));
            this.loginMenuButton.Font = new System.Drawing.Font("Segoe UI", 10.25F);
            this.loginMenuButton.Image = ((System.Drawing.Image)(resources.GetObject("loginMenuButton.Image")));
            this.loginMenuButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.loginMenuButton.Location = new System.Drawing.Point(14, 37);
            this.loginMenuButton.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.loginMenuButton.Name = "loginMenuButton";
            this.loginMenuButton.Size = new System.Drawing.Size(179, 58);
            this.loginMenuButton.TabIndex = 0;
            this.loginMenuButton.TabStop = false;
            this.loginMenuButton.Text = "Login Menu";
            this.loginMenuButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.loginMenuButton.UseVisualStyleBackColor = false;
            this.loginMenuButton.Click += new System.EventHandler(this.LoginMenuButton_Click);
            this.loginMenuButton.MouseDown += new System.Windows.Forms.MouseEventHandler(this.DashboardButton_MouseDown);
            this.loginMenuButton.MouseEnter += new System.EventHandler(this.LoginMenuButton_MouseEnter);
            this.loginMenuButton.MouseLeave += new System.EventHandler(this.LoginMenuButton_MouseLeave);
            this.loginMenuButton.MouseMove += new System.Windows.Forms.MouseEventHandler(this.LoginMenuButton_MouseMove);
            // 
            // dashboardButton
            // 
            this.dashboardButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(239)))), ((int)(((byte)(240)))));
            this.dashboardButton.Font = new System.Drawing.Font("Segoe UI", 10.25F);
            this.dashboardButton.Image = ((System.Drawing.Image)(resources.GetObject("dashboardButton.Image")));
            this.dashboardButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.dashboardButton.Location = new System.Drawing.Point(14, 101);
            this.dashboardButton.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.dashboardButton.Name = "dashboardButton";
            this.dashboardButton.Size = new System.Drawing.Size(179, 54);
            this.dashboardButton.TabIndex = 1;
            this.dashboardButton.TabStop = false;
            this.dashboardButton.Text = "Dashboard";
            this.dashboardButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.dashboardButton.UseVisualStyleBackColor = false;
            this.dashboardButton.Click += new System.EventHandler(this.DashboardButton_Click);
            this.dashboardButton.MouseDown += new System.Windows.Forms.MouseEventHandler(this.DashboardButton_MouseDown);
            this.dashboardButton.MouseEnter += new System.EventHandler(this.LoginMenuButton_MouseEnter);
            this.dashboardButton.MouseLeave += new System.EventHandler(this.LoginMenuButton_MouseLeave);
            this.dashboardButton.MouseMove += new System.Windows.Forms.MouseEventHandler(this.LoginMenuButton_MouseMove);
            // 
            // professorButton
            // 
            this.professorButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(239)))), ((int)(((byte)(240)))));
            this.professorButton.Font = new System.Drawing.Font("Segoe UI", 10.25F);
            this.professorButton.Image = ((System.Drawing.Image)(resources.GetObject("professorButton.Image")));
            this.professorButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.professorButton.Location = new System.Drawing.Point(14, 161);
            this.professorButton.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.professorButton.Name = "professorButton";
            this.professorButton.Size = new System.Drawing.Size(179, 59);
            this.professorButton.TabIndex = 2;
            this.professorButton.TabStop = false;
            this.professorButton.Text = "Professors";
            this.professorButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.professorButton.UseVisualStyleBackColor = false;
            this.professorButton.Click += new System.EventHandler(this.ProfessorButton_Click);
            this.professorButton.MouseDown += new System.Windows.Forms.MouseEventHandler(this.DashboardButton_MouseDown);
            this.professorButton.MouseEnter += new System.EventHandler(this.LoginMenuButton_MouseEnter);
            this.professorButton.MouseLeave += new System.EventHandler(this.LoginMenuButton_MouseLeave);
            this.professorButton.MouseMove += new System.Windows.Forms.MouseEventHandler(this.LoginMenuButton_MouseMove);
            // 
            // nextSemesterButton
            // 
            this.nextSemesterButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(239)))), ((int)(((byte)(240)))));
            this.nextSemesterButton.FlatAppearance.BorderSize = 0;
            this.nextSemesterButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.nextSemesterButton.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.nextSemesterButton.Image = ((System.Drawing.Image)(resources.GetObject("nextSemesterButton.Image")));
            this.nextSemesterButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.nextSemesterButton.Location = new System.Drawing.Point(803, 65);
            this.nextSemesterButton.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.nextSemesterButton.Name = "nextSemesterButton";
            this.nextSemesterButton.Size = new System.Drawing.Size(139, 68);
            this.nextSemesterButton.TabIndex = 3;
            this.nextSemesterButton.Text = "Move to \r\nnext term";
            this.nextSemesterButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.nextSemesterButton.UseVisualStyleBackColor = false;
            this.nextSemesterButton.Click += new System.EventHandler(this.NextSemesterButton_Click);
            this.nextSemesterButton.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseDown);
            this.nextSemesterButton.MouseEnter += new System.EventHandler(this.ProfessorButton_MouseEnter);
            this.nextSemesterButton.MouseLeave += new System.EventHandler(this.ProfessorButton_MouseLeave);
            this.nextSemesterButton.MouseMove += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseMove);
            // 
            // manageFormButton
            // 
            this.manageFormButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(239)))), ((int)(((byte)(240)))));
            this.manageFormButton.FlatAppearance.BorderSize = 0;
            this.manageFormButton.Font = new System.Drawing.Font("Segoe UI", 10.25F);
            this.manageFormButton.Image = ((System.Drawing.Image)(resources.GetObject("manageFormButton.Image")));
            this.manageFormButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.manageFormButton.Location = new System.Drawing.Point(13, 415);
            this.manageFormButton.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.manageFormButton.Name = "manageFormButton";
            this.manageFormButton.Size = new System.Drawing.Size(180, 57);
            this.manageFormButton.TabIndex = 5;
            this.manageFormButton.Text = "Manage form";
            this.manageFormButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.manageFormButton.UseVisualStyleBackColor = false;
            this.manageFormButton.Click += new System.EventHandler(this.ManageFormButton_Click);
            this.manageFormButton.Paint += new System.Windows.Forms.PaintEventHandler(this.RoundedButton_Convert);
            this.manageFormButton.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseDown);
            this.manageFormButton.MouseEnter += new System.EventHandler(this.ProfessorButton_MouseEnter);
            this.manageFormButton.MouseLeave += new System.EventHandler(this.ProfessorButton_MouseLeave);
            this.manageFormButton.MouseMove += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseMove);
            // 
            // createAdminButton
            // 
            this.createAdminButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(239)))), ((int)(((byte)(240)))));
            this.createAdminButton.FlatAppearance.BorderSize = 0;
            this.createAdminButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.createAdminButton.Image = ((System.Drawing.Image)(resources.GetObject("createAdminButton.Image")));
            this.createAdminButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.createAdminButton.Location = new System.Drawing.Point(373, 297);
            this.createAdminButton.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.createAdminButton.Name = "createAdminButton";
            this.createAdminButton.Size = new System.Drawing.Size(210, 66);
            this.createAdminButton.TabIndex = 7;
            this.createAdminButton.Text = "Create admin account";
            this.createAdminButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.createAdminButton.UseVisualStyleBackColor = false;
            this.createAdminButton.Click += new System.EventHandler(this.CreateAdminButton_Click);
            this.createAdminButton.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseDown);
            this.createAdminButton.MouseEnter += new System.EventHandler(this.ProfessorButton_MouseEnter);
            this.createAdminButton.MouseLeave += new System.EventHandler(this.ProfessorButton_MouseLeave);
            this.createAdminButton.MouseMove += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseMove);
            // 
            // removeAdminButton
            // 
            this.removeAdminButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(239)))), ((int)(((byte)(240)))));
            this.removeAdminButton.FlatAppearance.BorderSize = 0;
            this.removeAdminButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.removeAdminButton.Image = ((System.Drawing.Image)(resources.GetObject("removeAdminButton.Image")));
            this.removeAdminButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.removeAdminButton.Location = new System.Drawing.Point(148, 297);
            this.removeAdminButton.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.removeAdminButton.Name = "removeAdminButton";
            this.removeAdminButton.Size = new System.Drawing.Size(217, 66);
            this.removeAdminButton.TabIndex = 9;
            this.removeAdminButton.Text = "Remove admin account";
            this.removeAdminButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.removeAdminButton.UseVisualStyleBackColor = false;
            this.removeAdminButton.Click += new System.EventHandler(this.RemoveAdminButton_Click);
            this.removeAdminButton.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseDown);
            this.removeAdminButton.MouseEnter += new System.EventHandler(this.ProfessorButton_MouseEnter);
            this.removeAdminButton.MouseLeave += new System.EventHandler(this.ProfessorButton_MouseLeave);
            this.removeAdminButton.MouseMove += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseMove);
            // 
            // editAdminButton
            // 
            this.editAdminButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(239)))), ((int)(((byte)(240)))));
            this.editAdminButton.FlatAppearance.BorderSize = 0;
            this.editAdminButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.editAdminButton.Image = ((System.Drawing.Image)(resources.GetObject("editAdminButton.Image")));
            this.editAdminButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.editAdminButton.Location = new System.Drawing.Point(590, 297);
            this.editAdminButton.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.editAdminButton.Name = "editAdminButton";
            this.editAdminButton.Size = new System.Drawing.Size(185, 66);
            this.editAdminButton.TabIndex = 11;
            this.editAdminButton.Text = "Edit admin details";
            this.editAdminButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.editAdminButton.UseVisualStyleBackColor = false;
            this.editAdminButton.Click += new System.EventHandler(this.EditAdminButton_Click);
            this.editAdminButton.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseDown);
            this.editAdminButton.MouseEnter += new System.EventHandler(this.ProfessorButton_MouseEnter);
            this.editAdminButton.MouseLeave += new System.EventHandler(this.ProfessorButton_MouseLeave);
            this.editAdminButton.MouseMove += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseMove);
            // 
            // logoutButton
            // 
            this.logoutButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(239)))), ((int)(((byte)(240)))));
            this.logoutButton.FlatAppearance.BorderSize = 0;
            this.logoutButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.logoutButton.Image = ((System.Drawing.Image)(resources.GetObject("logoutButton.Image")));
            this.logoutButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.logoutButton.Location = new System.Drawing.Point(783, 297);
            this.logoutButton.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.logoutButton.Name = "logoutButton";
            this.logoutButton.Size = new System.Drawing.Size(123, 66);
            this.logoutButton.TabIndex = 12;
            this.logoutButton.Text = "Logout";
            this.logoutButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.logoutButton.UseVisualStyleBackColor = false;
            this.logoutButton.Click += new System.EventHandler(this.LogoutAdminButton_Click);
            this.logoutButton.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseDown);
            this.logoutButton.MouseEnter += new System.EventHandler(this.ProfessorButton_MouseEnter);
            this.logoutButton.MouseLeave += new System.EventHandler(this.ProfessorButton_MouseLeave);
            this.logoutButton.MouseMove += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseMove);
            // 
            // loginAdminPanel
            // 
            this.loginAdminPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(239)))), ((int)(((byte)(240)))));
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
            this.mainAdminInput.Location = new System.Drawing.Point(165, 155);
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
            this.adminPassword.RemoveNewline = false;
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
            this.adminUsername.RemoveNewline = false;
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
            this.extraAdminInput.Location = new System.Drawing.Point(142, 184);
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
            this.newAdminPassword.RemoveNewline = false;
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
            this.newAdminUsername.RemoveNewline = false;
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
            this.showAdminUpdateForm.Location = new System.Drawing.Point(375, 394);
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
            this.loginAdminButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(239)))), ((int)(((byte)(240)))));
            this.loginAdminButton.FlatAppearance.BorderSize = 0;
            this.loginAdminButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.loginAdminButton.Image = ((System.Drawing.Image)(resources.GetObject("loginAdminButton.Image")));
            this.loginAdminButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.loginAdminButton.Location = new System.Drawing.Point(19, 297);
            this.loginAdminButton.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.loginAdminButton.Name = "loginAdminButton";
            this.loginAdminButton.Size = new System.Drawing.Size(113, 66);
            this.loginAdminButton.TabIndex = 13;
            this.loginAdminButton.Text = "Login";
            this.loginAdminButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.loginAdminButton.UseVisualStyleBackColor = false;
            this.loginAdminButton.Click += new System.EventHandler(this.LoginAdminButton_Click);
            this.loginAdminButton.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseDown);
            this.loginAdminButton.MouseEnter += new System.EventHandler(this.ProfessorButton_MouseEnter);
            this.loginAdminButton.MouseLeave += new System.EventHandler(this.ProfessorButton_MouseLeave);
            this.loginAdminButton.MouseMove += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseMove);
            // 
            // studentDashboardPanel
            // 
            this.studentDashboardPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(239)))), ((int)(((byte)(240)))));
            this.studentDashboardPanel.Controls.Add(this.selectedProfessorTextbox);
            this.studentDashboardPanel.Controls.Add(this.step7Label);
            this.studentDashboardPanel.Controls.Add(this.step6Label);
            this.studentDashboardPanel.Controls.Add(this.step5Label);
            this.studentDashboardPanel.Controls.Add(this.step4Label);
            this.studentDashboardPanel.Controls.Add(this.step3Label);
            this.studentDashboardPanel.Controls.Add(this.step2Label);
            this.studentDashboardPanel.Controls.Add(this.step1Label);
            this.studentDashboardPanel.Controls.Add(this.showStepsCheckbox);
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
            this.studentDashboardPanel.Location = new System.Drawing.Point(0, 24);
            this.studentDashboardPanel.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.studentDashboardPanel.Name = "studentDashboardPanel";
            this.studentDashboardPanel.Size = new System.Drawing.Size(12, 12);
            this.studentDashboardPanel.TabIndex = 20;
            this.studentDashboardPanel.Visible = false;
            // 
            // selectedProfessorTextbox
            // 
            this.selectedProfessorTextbox.BackColor = System.Drawing.SystemColors.Control;
            this.selectedProfessorTextbox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.selectedProfessorTextbox.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.selectedProfessorTextbox.ForeColor = System.Drawing.Color.Gray;
            this.selectedProfessorTextbox.Location = new System.Drawing.Point(31, 445);
            this.selectedProfessorTextbox.Name = "selectedProfessorTextbox";
            this.selectedProfessorTextbox.ReadOnly = true;
            this.selectedProfessorTextbox.Size = new System.Drawing.Size(742, 20);
            this.selectedProfessorTextbox.TabIndex = 20;
            this.selectedProfessorTextbox.Text = "Selected professsor";
            this.selectedProfessorTextbox.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.selectedProfessorTextbox.Enter += new System.EventHandler(this.SelectedProfessorTextbox_Enter);
            // 
            // step7Label
            // 
            this.step7Label.AutoSize = true;
            this.step7Label.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.step7Label.Location = new System.Drawing.Point(165, 494);
            this.step7Label.Name = "step7Label";
            this.step7Label.Size = new System.Drawing.Size(51, 20);
            this.step7Label.TabIndex = 19;
            this.step7Label.Text = "Step 7";
            // 
            // step6Label
            // 
            this.step6Label.AutoSize = true;
            this.step6Label.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.step6Label.Location = new System.Drawing.Point(642, 15);
            this.step6Label.Name = "step6Label";
            this.step6Label.Size = new System.Drawing.Size(51, 20);
            this.step6Label.TabIndex = 18;
            this.step6Label.Text = "Step 6";
            // 
            // step5Label
            // 
            this.step5Label.AutoSize = true;
            this.step5Label.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.step5Label.Location = new System.Drawing.Point(323, 15);
            this.step5Label.Name = "step5Label";
            this.step5Label.Size = new System.Drawing.Size(51, 20);
            this.step5Label.TabIndex = 17;
            this.step5Label.Text = "Step 3";
            // 
            // step4Label
            // 
            this.step4Label.AutoSize = true;
            this.step4Label.Location = new System.Drawing.Point(274, 112);
            this.step4Label.Name = "step4Label";
            this.step4Label.Size = new System.Drawing.Size(274, 18);
            this.step4Label.TabIndex = 16;
            this.step4Label.Text = "Step 5: Click professor name in the table";
            // 
            // step3Label
            // 
            this.step3Label.AutoSize = true;
            this.step3Label.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.step3Label.Location = new System.Drawing.Point(457, 14);
            this.step3Label.Name = "step3Label";
            this.step3Label.Size = new System.Drawing.Size(51, 20);
            this.step3Label.TabIndex = 15;
            this.step3Label.Text = "Step 4";
            // 
            // step2Label
            // 
            this.step2Label.AutoSize = true;
            this.step2Label.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.step2Label.Location = new System.Drawing.Point(186, 14);
            this.step2Label.Name = "step2Label";
            this.step2Label.Size = new System.Drawing.Size(51, 20);
            this.step2Label.TabIndex = 14;
            this.step2Label.Text = "Step 2";
            // 
            // step1Label
            // 
            this.step1Label.AutoSize = true;
            this.step1Label.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.step1Label.Location = new System.Drawing.Point(57, 14);
            this.step1Label.Name = "step1Label";
            this.step1Label.Size = new System.Drawing.Size(51, 20);
            this.step1Label.TabIndex = 13;
            this.step1Label.Text = "Step 1";
            // 
            // showStepsCheckbox
            // 
            this.showStepsCheckbox.AutoSize = true;
            this.showStepsCheckbox.Location = new System.Drawing.Point(295, 544);
            this.showStepsCheckbox.Name = "showStepsCheckbox";
            this.showStepsCheckbox.Size = new System.Drawing.Size(208, 22);
            this.showStepsCheckbox.TabIndex = 12;
            this.showStepsCheckbox.Text = "Show step-by-step process";
            this.showStepsCheckbox.UseVisualStyleBackColor = true;
            this.showStepsCheckbox.CheckedChanged += new System.EventHandler(this.ShowStepsCheckbox_CheckedChanged);
            // 
            // semesterLabel
            // 
            this.semesterLabel.AutoSize = true;
            this.semesterLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.semesterLabel.Location = new System.Drawing.Point(293, 40);
            this.semesterLabel.Name = "semesterLabel";
            this.semesterLabel.Size = new System.Drawing.Size(112, 20);
            this.semesterLabel.TabIndex = 11;
            this.semesterLabel.Text = "Select semester";
            // 
            // semesterMenu
            // 
            this.semesterMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(239)))), ((int)(((byte)(240)))));
            this.semesterMenu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.semesterMenu.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.semesterMenu.FormattingEnabled = true;
            this.semesterMenu.Items.AddRange(new object[] {
            "1st Semester",
            "2nd Semester"});
            this.semesterMenu.Location = new System.Drawing.Point(290, 66);
            this.semesterMenu.Name = "semesterMenu";
            this.semesterMenu.Size = new System.Drawing.Size(117, 26);
            this.semesterMenu.TabIndex = 10;
            this.semesterMenu.TextChanged += new System.EventHandler(this.SemesterMenu_TextChanged);
            // 
            // selectSubjectLabel
            // 
            this.selectSubjectLabel.AutoSize = true;
            this.selectSubjectLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.selectSubjectLabel.Location = new System.Drawing.Point(616, 40);
            this.selectSubjectLabel.Name = "selectSubjectLabel";
            this.selectSubjectLabel.Size = new System.Drawing.Size(100, 20);
            this.selectSubjectLabel.TabIndex = 9;
            this.selectSubjectLabel.Text = "Select subject";
            // 
            // selectSectionLabel
            // 
            this.selectSectionLabel.AutoSize = true;
            this.selectSectionLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.selectSectionLabel.Location = new System.Drawing.Point(432, 39);
            this.selectSectionLabel.Name = "selectSectionLabel";
            this.selectSectionLabel.Size = new System.Drawing.Size(100, 20);
            this.selectSectionLabel.TabIndex = 8;
            this.selectSectionLabel.Text = "Select section";
            // 
            // selectYearLevel
            // 
            this.selectYearLevel.AutoSize = true;
            this.selectYearLevel.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.selectYearLevel.Location = new System.Drawing.Point(155, 39);
            this.selectYearLevel.Name = "selectYearLevel";
            this.selectYearLevel.Size = new System.Drawing.Size(116, 20);
            this.selectYearLevel.TabIndex = 7;
            this.selectYearLevel.Text = "Select year level";
            // 
            // selectCourseLabel
            // 
            this.selectCourseLabel.AutoSize = true;
            this.selectCourseLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.selectCourseLabel.Location = new System.Drawing.Point(35, 39);
            this.selectCourseLabel.Name = "selectCourseLabel";
            this.selectCourseLabel.Size = new System.Drawing.Size(96, 20);
            this.selectCourseLabel.TabIndex = 6;
            this.selectCourseLabel.Text = "Select course";
            // 
            // selectProfessorButton
            // 
            this.selectProfessorButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(239)))), ((int)(((byte)(240)))));
            this.selectProfessorButton.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.selectProfessorButton.Image = ((System.Drawing.Image)(resources.GetObject("selectProfessorButton.Image")));
            this.selectProfessorButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.selectProfessorButton.Location = new System.Drawing.Point(225, 477);
            this.selectProfessorButton.Name = "selectProfessorButton";
            this.selectProfessorButton.Size = new System.Drawing.Size(341, 53);
            this.selectProfessorButton.TabIndex = 5;
            this.selectProfessorButton.Text = "Provide feedback on selected professor";
            this.selectProfessorButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.selectProfessorButton.UseVisualStyleBackColor = false;
            this.selectProfessorButton.Click += new System.EventHandler(this.SelectProfessorButton_Click);
            this.selectProfessorButton.Paint += new System.Windows.Forms.PaintEventHandler(this.RoundedButton_Convert);
            this.selectProfessorButton.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseDown);
            this.selectProfessorButton.MouseEnter += new System.EventHandler(this.ProfessorButton_MouseEnter);
            this.selectProfessorButton.MouseLeave += new System.EventHandler(this.ProfessorButton_MouseLeave);
            this.selectProfessorButton.MouseMove += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseMove);
            // 
            // professorsData
            // 
            this.professorsData.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.professorsData.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCellsExceptHeaders;
            this.professorsData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.professorsData.Location = new System.Drawing.Point(31, 143);
            this.professorsData.Name = "professorsData";
            this.professorsData.Size = new System.Drawing.Size(742, 287);
            this.professorsData.TabIndex = 4;
            this.professorsData.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.ProfessorsData_CellContentClick);
            // 
            // subjectMenu
            // 
            this.subjectMenu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.subjectMenu.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.subjectMenu.FormattingEnabled = true;
            this.subjectMenu.Location = new System.Drawing.Point(555, 66);
            this.subjectMenu.Name = "subjectMenu";
            this.subjectMenu.Size = new System.Drawing.Size(218, 26);
            this.subjectMenu.TabIndex = 3;
            this.subjectMenu.TextChanged += new System.EventHandler(this.SubjectMenu_TextChanged);
            // 
            // sectionMenu
            // 
            this.sectionMenu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.sectionMenu.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.sectionMenu.FormattingEnabled = true;
            this.sectionMenu.Location = new System.Drawing.Point(431, 66);
            this.sectionMenu.Name = "sectionMenu";
            this.sectionMenu.Size = new System.Drawing.Size(100, 26);
            this.sectionMenu.TabIndex = 2;
            this.profToolTip.SetToolTip(this.sectionMenu, "If a course has no section, leave this field as blank.");
            this.sectionMenu.TextChanged += new System.EventHandler(this.SectionMenu_TextChanged);
            // 
            // yearMenu
            // 
            this.yearMenu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.yearMenu.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.yearMenu.FormattingEnabled = true;
            this.yearMenu.Items.AddRange(new object[] {
            "1st Year",
            "2nd Year",
            "3rd Year",
            "4th Year"});
            this.yearMenu.Location = new System.Drawing.Point(157, 66);
            this.yearMenu.Name = "yearMenu";
            this.yearMenu.Size = new System.Drawing.Size(109, 26);
            this.yearMenu.TabIndex = 1;
            this.yearMenu.TextChanged += new System.EventHandler(this.YearMenu_TextChanged);
            // 
            // coursesMenu
            // 
            this.coursesMenu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.coursesMenu.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.coursesMenu.FormattingEnabled = true;
            this.coursesMenu.Location = new System.Drawing.Point(33, 66);
            this.coursesMenu.Name = "coursesMenu";
            this.coursesMenu.Size = new System.Drawing.Size(100, 26);
            this.coursesMenu.TabIndex = 0;
            this.coursesMenu.TextChanged += new System.EventHandler(this.CoursesMenu_TextChanged);
            // 
            // removeQuestionButton
            // 
            this.removeQuestionButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(239)))), ((int)(((byte)(240)))));
            this.removeQuestionButton.FlatAppearance.BorderSize = 0;
            this.removeQuestionButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.removeQuestionButton.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            this.removeQuestionButton.Image = ((System.Drawing.Image)(resources.GetObject("removeQuestionButton.Image")));
            this.removeQuestionButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.removeQuestionButton.Location = new System.Drawing.Point(677, 47);
            this.removeQuestionButton.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.removeQuestionButton.Name = "removeQuestionButton";
            this.removeQuestionButton.Size = new System.Drawing.Size(155, 52);
            this.removeQuestionButton.TabIndex = 59;
            this.removeQuestionButton.Text = "Remove item";
            this.removeQuestionButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.removeQuestionButton.UseVisualStyleBackColor = false;
            this.removeQuestionButton.Click += new System.EventHandler(this.RemoveQuestionButton_Click);
            this.removeQuestionButton.Paint += new System.Windows.Forms.PaintEventHandler(this.RoundedButton_Convert);
            this.removeQuestionButton.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseDown);
            this.removeQuestionButton.MouseEnter += new System.EventHandler(this.ProfessorButton_MouseEnter);
            this.removeQuestionButton.MouseLeave += new System.EventHandler(this.ProfessorButton_MouseLeave);
            this.removeQuestionButton.MouseMove += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseMove);
            // 
            // saveChangesButton
            // 
            this.saveChangesButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(239)))), ((int)(((byte)(240)))));
            this.saveChangesButton.FlatAppearance.BorderSize = 0;
            this.saveChangesButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.saveChangesButton.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            this.saveChangesButton.Image = ((System.Drawing.Image)(resources.GetObject("saveChangesButton.Image")));
            this.saveChangesButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.saveChangesButton.Location = new System.Drawing.Point(661, 109);
            this.saveChangesButton.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.saveChangesButton.Name = "saveChangesButton";
            this.saveChangesButton.Size = new System.Drawing.Size(189, 55);
            this.saveChangesButton.TabIndex = 67;
            this.saveChangesButton.Text = "Save form changes";
            this.saveChangesButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.profToolTip.SetToolTip(this.saveChangesButton, "This will also save the current \r\nstates of the checkboxes below");
            this.saveChangesButton.UseVisualStyleBackColor = false;
            this.saveChangesButton.Click += new System.EventHandler(this.SaveChangesButton_Click);
            this.saveChangesButton.Paint += new System.Windows.Forms.PaintEventHandler(this.RoundedButton_Convert);
            this.saveChangesButton.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseDown);
            this.saveChangesButton.MouseEnter += new System.EventHandler(this.ProfessorButton_MouseEnter);
            this.saveChangesButton.MouseLeave += new System.EventHandler(this.ProfessorButton_MouseLeave);
            this.saveChangesButton.MouseMove += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseMove);
            // 
            // topTenProfessorsTable
            // 
            this.topTenProfessorsTable.AllowUserToAddRows = false;
            this.topTenProfessorsTable.AllowUserToDeleteRows = false;
            this.topTenProfessorsTable.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.topTenProfessorsTable.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCellsExceptHeaders;
            this.topTenProfessorsTable.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.topTenProfessorsTable.Location = new System.Drawing.Point(7, 61);
            this.topTenProfessorsTable.Name = "topTenProfessorsTable";
            this.topTenProfessorsTable.Size = new System.Drawing.Size(772, 355);
            this.topTenProfessorsTable.TabIndex = 1;
            this.topTenProfessorsTable.CellContentDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.TopTenProfessorsTable_CellContentDoubleClick);
            // 
            // professorsPanel
            // 
            this.professorsPanel.AutoScroll = true;
            this.professorsPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(239)))), ((int)(((byte)(240)))));
            this.professorsPanel.Controls.Add(this.topProfPanel);
            this.professorsPanel.Controls.Add(this.profCoursesLabel);
            this.professorsPanel.Controls.Add(this.profCoursesPanel);
            this.professorsPanel.Controls.Add(this.profSectionsLabel);
            this.professorsPanel.Controls.Add(this.profSectionsPanel);
            this.professorsPanel.Controls.Add(this.profSubjectsLabel);
            this.professorsPanel.Controls.Add(this.profSubjectsPanel);
            this.professorsPanel.Controls.Add(this.buttonProfessorPanel);
            this.professorsPanel.Controls.Add(this.extraProfessorPanel);
            this.professorsPanel.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.professorsPanel.Location = new System.Drawing.Point(0, 0);
            this.professorsPanel.Margin = new System.Windows.Forms.Padding(0);
            this.professorsPanel.Name = "professorsPanel";
            this.professorsPanel.Size = new System.Drawing.Size(12, 12);
            this.professorsPanel.TabIndex = 49;
            this.professorsPanel.WrapContents = false;
            // 
            // topProfPanel
            // 
            this.topProfPanel.Controls.Add(this.newProfDepartment);
            this.topProfPanel.Controls.Add(this.newProfNameLabel);
            this.topProfPanel.Controls.Add(this.professorDepLabel);
            this.topProfPanel.Controls.Add(this.profNameLabel);
            this.topProfPanel.Controls.Add(this.newProfessorName);
            this.topProfPanel.Controls.Add(this.professorName);
            this.topProfPanel.Location = new System.Drawing.Point(3, 3);
            this.topProfPanel.Name = "topProfPanel";
            this.topProfPanel.Size = new System.Drawing.Size(926, 178);
            this.topProfPanel.TabIndex = 58;
            // 
            // newProfDepartment
            // 
            this.newProfDepartment.BackColor = System.Drawing.SystemColors.Window;
            this.newProfDepartment.BorderColor = System.Drawing.Color.Gray;
            this.newProfDepartment.BorderFocusColor = System.Drawing.Color.CornflowerBlue;
            this.newProfDepartment.BorderRadius = 10;
            this.newProfDepartment.BorderSize = 2;
            this.newProfDepartment.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.newProfDepartment.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.newProfDepartment.Location = new System.Drawing.Point(477, 127);
            this.newProfDepartment.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.newProfDepartment.Multiline = false;
            this.newProfDepartment.Name = "newProfDepartment";
            this.newProfDepartment.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.newProfDepartment.PasswordChar = false;
            this.newProfDepartment.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.newProfDepartment.PlaceholderText = "";
            this.newProfDepartment.RemoveNewline = false;
            this.newProfDepartment.Size = new System.Drawing.Size(243, 32);
            this.newProfDepartment.TabIndex = 37;
            this.newProfDepartment.Texts = "";
            this.newProfDepartment.UnderlinedStyle = false;
            // 
            // newProfNameLabel
            // 
            this.newProfNameLabel.AutoSize = true;
            this.newProfNameLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.newProfNameLabel.Location = new System.Drawing.Point(235, 102);
            this.newProfNameLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.newProfNameLabel.Name = "newProfNameLabel";
            this.newProfNameLabel.Size = new System.Drawing.Size(181, 20);
            this.newProfNameLabel.TabIndex = 39;
            this.newProfNameLabel.Text = "Enter new professor name";
            // 
            // professorDepLabel
            // 
            this.professorDepLabel.AutoSize = true;
            this.professorDepLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.professorDepLabel.Location = new System.Drawing.Point(533, 102);
            this.professorDepLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.professorDepLabel.Name = "professorDepLabel";
            this.professorDepLabel.Size = new System.Drawing.Size(125, 20);
            this.professorDepLabel.TabIndex = 40;
            this.professorDepLabel.Text = "Enter department";
            // 
            // profNameLabel
            // 
            this.profNameLabel.AutoSize = true;
            this.profNameLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.profNameLabel.Location = new System.Drawing.Point(381, 9);
            this.profNameLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.profNameLabel.Name = "profNameLabel";
            this.profNameLabel.Size = new System.Drawing.Size(150, 20);
            this.profNameLabel.TabIndex = 38;
            this.profNameLabel.Text = "Enter professor name";
            // 
            // newProfessorName
            // 
            this.newProfessorName.BackColor = System.Drawing.SystemColors.Window;
            this.newProfessorName.BorderColor = System.Drawing.Color.Gray;
            this.newProfessorName.BorderFocusColor = System.Drawing.Color.CornflowerBlue;
            this.newProfessorName.BorderRadius = 10;
            this.newProfessorName.BorderSize = 2;
            this.newProfessorName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.newProfessorName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.newProfessorName.Location = new System.Drawing.Point(198, 127);
            this.newProfessorName.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.newProfessorName.Multiline = false;
            this.newProfessorName.Name = "newProfessorName";
            this.newProfessorName.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.newProfessorName.PasswordChar = false;
            this.newProfessorName.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.newProfessorName.PlaceholderText = "";
            this.newProfessorName.RemoveNewline = false;
            this.newProfessorName.Size = new System.Drawing.Size(246, 32);
            this.newProfessorName.TabIndex = 36;
            this.newProfessorName.Texts = "";
            this.newProfessorName.UnderlinedStyle = false;
            // 
            // professorName
            // 
            this.professorName.BackColor = System.Drawing.SystemColors.Window;
            this.professorName.BorderColor = System.Drawing.Color.Gray;
            this.professorName.BorderFocusColor = System.Drawing.Color.CornflowerBlue;
            this.professorName.BorderRadius = 10;
            this.professorName.BorderSize = 2;
            this.professorName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.professorName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.professorName.Location = new System.Drawing.Point(243, 34);
            this.professorName.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.professorName.Multiline = false;
            this.professorName.Name = "professorName";
            this.professorName.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.professorName.PasswordChar = false;
            this.professorName.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.professorName.PlaceholderText = "";
            this.professorName.RemoveNewline = false;
            this.professorName.Size = new System.Drawing.Size(432, 32);
            this.professorName.TabIndex = 35;
            this.professorName.Texts = "";
            this.professorName.UnderlinedStyle = false;
            // 
            // profCoursesLabel
            // 
            this.profCoursesLabel.AutoSize = true;
            this.profCoursesLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.profCoursesLabel.Location = new System.Drawing.Point(342, 191);
            this.profCoursesLabel.Margin = new System.Windows.Forms.Padding(342, 7, 3, 2);
            this.profCoursesLabel.Name = "profCoursesLabel";
            this.profCoursesLabel.Size = new System.Drawing.Size(252, 21);
            this.profCoursesLabel.TabIndex = 53;
            this.profCoursesLabel.Text = "Professor Courses Input (Expand)";
            this.profCoursesLabel.Click += new System.EventHandler(this.ProfessorCoursesLabel_Click);
            this.profCoursesLabel.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ProfessorCoursesLabel_MouseDown);
            this.profCoursesLabel.MouseEnter += new System.EventHandler(this.ProfessorCoursesLabel_MouseEnter);
            this.profCoursesLabel.MouseLeave += new System.EventHandler(this.ProfessorCoursesLabel_MouseLeave);
            this.profCoursesLabel.MouseMove += new System.Windows.Forms.MouseEventHandler(this.ProfessorCoursesLabel_MouseMove);
            // 
            // profCoursesPanel
            // 
            this.profCoursesPanel.Controls.Add(this.prof4thYear2ndSemCoursesLabel);
            this.profCoursesPanel.Controls.Add(this.prof4thYear2ndSemCourses);
            this.profCoursesPanel.Controls.Add(this.prof3rdYear2ndSemCoursesLabel);
            this.profCoursesPanel.Controls.Add(this.prof3rdYear2ndSemCourses);
            this.profCoursesPanel.Controls.Add(this.prof2ndYear2ndSemCoursesLabel);
            this.profCoursesPanel.Controls.Add(this.prof2ndYear2ndSemCourses);
            this.profCoursesPanel.Controls.Add(this.prof1stYear2ndSemCoursesLabel);
            this.profCoursesPanel.Controls.Add(this.prof1stYear2ndSemCourses);
            this.profCoursesPanel.Controls.Add(this.prof4thYrCoursesLabel);
            this.profCoursesPanel.Controls.Add(this.prof4thYear1stSemCourses);
            this.profCoursesPanel.Controls.Add(this.prof3rdYrCoursesLabel);
            this.profCoursesPanel.Controls.Add(this.prof3rdYear1stSemCourses);
            this.profCoursesPanel.Controls.Add(this.prof2ndYrCoursesLabel);
            this.profCoursesPanel.Controls.Add(this.prof2ndYear1stSemCourses);
            this.profCoursesPanel.Controls.Add(this.profCourseLabel);
            this.profCoursesPanel.Controls.Add(this.prof1stYear1stSemCourses);
            this.profCoursesPanel.Location = new System.Drawing.Point(3, 217);
            this.profCoursesPanel.Name = "profCoursesPanel";
            this.profCoursesPanel.Size = new System.Drawing.Size(926, 276);
            this.profCoursesPanel.TabIndex = 3;
            // 
            // prof4thYear2ndSemCoursesLabel
            // 
            this.prof4thYear2ndSemCoursesLabel.AutoSize = true;
            this.prof4thYear2ndSemCoursesLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.prof4thYear2ndSemCoursesLabel.Location = new System.Drawing.Point(711, 148);
            this.prof4thYear2ndSemCoursesLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.prof4thYear2ndSemCoursesLabel.Name = "prof4thYear2ndSemCoursesLabel";
            this.prof4thYear2ndSemCoursesLabel.Size = new System.Drawing.Size(209, 20);
            this.prof4thYear2ndSemCoursesLabel.TabIndex = 75;
            this.prof4thYear2ndSemCoursesLabel.Text = "4th Year 2nd Semester courses";
            // 
            // prof4thYear2ndSemCourses
            // 
            this.prof4thYear2ndSemCourses.BackColor = System.Drawing.SystemColors.Window;
            this.prof4thYear2ndSemCourses.BorderColor = System.Drawing.Color.Gray;
            this.prof4thYear2ndSemCourses.BorderFocusColor = System.Drawing.Color.CornflowerBlue;
            this.prof4thYear2ndSemCourses.BorderRadius = 10;
            this.prof4thYear2ndSemCourses.BorderSize = 2;
            this.prof4thYear2ndSemCourses.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.prof4thYear2ndSemCourses.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.prof4thYear2ndSemCourses.Location = new System.Drawing.Point(714, 177);
            this.prof4thYear2ndSemCourses.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.prof4thYear2ndSemCourses.Multiline = true;
            this.prof4thYear2ndSemCourses.Name = "prof4thYear2ndSemCourses";
            this.prof4thYear2ndSemCourses.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.prof4thYear2ndSemCourses.PasswordChar = false;
            this.prof4thYear2ndSemCourses.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.prof4thYear2ndSemCourses.PlaceholderText = "";
            this.prof4thYear2ndSemCourses.RemoveNewline = false;
            this.prof4thYear2ndSemCourses.Size = new System.Drawing.Size(200, 90);
            this.prof4thYear2ndSemCourses.TabIndex = 74;
            this.prof4thYear2ndSemCourses.Texts = "";
            this.prof4thYear2ndSemCourses.UnderlinedStyle = false;
            // 
            // prof3rdYear2ndSemCoursesLabel
            // 
            this.prof3rdYear2ndSemCoursesLabel.AutoSize = true;
            this.prof3rdYear2ndSemCoursesLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.prof3rdYear2ndSemCoursesLabel.Location = new System.Drawing.Point(475, 149);
            this.prof3rdYear2ndSemCoursesLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.prof3rdYear2ndSemCoursesLabel.Name = "prof3rdYear2ndSemCoursesLabel";
            this.prof3rdYear2ndSemCoursesLabel.Size = new System.Drawing.Size(210, 20);
            this.prof3rdYear2ndSemCoursesLabel.TabIndex = 73;
            this.prof3rdYear2ndSemCoursesLabel.Text = "3rd Year 2nd Semester courses";
            // 
            // prof3rdYear2ndSemCourses
            // 
            this.prof3rdYear2ndSemCourses.BackColor = System.Drawing.SystemColors.Window;
            this.prof3rdYear2ndSemCourses.BorderColor = System.Drawing.Color.Gray;
            this.prof3rdYear2ndSemCourses.BorderFocusColor = System.Drawing.Color.CornflowerBlue;
            this.prof3rdYear2ndSemCourses.BorderRadius = 10;
            this.prof3rdYear2ndSemCourses.BorderSize = 2;
            this.prof3rdYear2ndSemCourses.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.prof3rdYear2ndSemCourses.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.prof3rdYear2ndSemCourses.Location = new System.Drawing.Point(479, 178);
            this.prof3rdYear2ndSemCourses.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.prof3rdYear2ndSemCourses.Multiline = true;
            this.prof3rdYear2ndSemCourses.Name = "prof3rdYear2ndSemCourses";
            this.prof3rdYear2ndSemCourses.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.prof3rdYear2ndSemCourses.PasswordChar = false;
            this.prof3rdYear2ndSemCourses.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.prof3rdYear2ndSemCourses.PlaceholderText = "";
            this.prof3rdYear2ndSemCourses.RemoveNewline = false;
            this.prof3rdYear2ndSemCourses.Size = new System.Drawing.Size(200, 90);
            this.prof3rdYear2ndSemCourses.TabIndex = 72;
            this.prof3rdYear2ndSemCourses.Texts = "";
            this.prof3rdYear2ndSemCourses.UnderlinedStyle = false;
            // 
            // prof2ndYear2ndSemCoursesLabel
            // 
            this.prof2ndYear2ndSemCoursesLabel.AutoSize = true;
            this.prof2ndYear2ndSemCoursesLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.prof2ndYear2ndSemCoursesLabel.Location = new System.Drawing.Point(238, 149);
            this.prof2ndYear2ndSemCoursesLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.prof2ndYear2ndSemCoursesLabel.Name = "prof2ndYear2ndSemCoursesLabel";
            this.prof2ndYear2ndSemCoursesLabel.Size = new System.Drawing.Size(213, 20);
            this.prof2ndYear2ndSemCoursesLabel.TabIndex = 71;
            this.prof2ndYear2ndSemCoursesLabel.Text = "2nd Year 2nd Semester courses";
            // 
            // prof2ndYear2ndSemCourses
            // 
            this.prof2ndYear2ndSemCourses.BackColor = System.Drawing.SystemColors.Window;
            this.prof2ndYear2ndSemCourses.BorderColor = System.Drawing.Color.Gray;
            this.prof2ndYear2ndSemCourses.BorderFocusColor = System.Drawing.Color.CornflowerBlue;
            this.prof2ndYear2ndSemCourses.BorderRadius = 10;
            this.prof2ndYear2ndSemCourses.BorderSize = 2;
            this.prof2ndYear2ndSemCourses.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.prof2ndYear2ndSemCourses.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.prof2ndYear2ndSemCourses.Location = new System.Drawing.Point(243, 177);
            this.prof2ndYear2ndSemCourses.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.prof2ndYear2ndSemCourses.Multiline = true;
            this.prof2ndYear2ndSemCourses.Name = "prof2ndYear2ndSemCourses";
            this.prof2ndYear2ndSemCourses.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.prof2ndYear2ndSemCourses.PasswordChar = false;
            this.prof2ndYear2ndSemCourses.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.prof2ndYear2ndSemCourses.PlaceholderText = "";
            this.prof2ndYear2ndSemCourses.RemoveNewline = false;
            this.prof2ndYear2ndSemCourses.Size = new System.Drawing.Size(200, 90);
            this.prof2ndYear2ndSemCourses.TabIndex = 70;
            this.prof2ndYear2ndSemCourses.Texts = "";
            this.prof2ndYear2ndSemCourses.UnderlinedStyle = false;
            // 
            // prof1stYear2ndSemCoursesLabel
            // 
            this.prof1stYear2ndSemCoursesLabel.AutoSize = true;
            this.prof1stYear2ndSemCoursesLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.prof1stYear2ndSemCoursesLabel.Location = new System.Drawing.Point(6, 149);
            this.prof1stYear2ndSemCoursesLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.prof1stYear2ndSemCoursesLabel.Name = "prof1stYear2ndSemCoursesLabel";
            this.prof1stYear2ndSemCoursesLabel.Size = new System.Drawing.Size(207, 20);
            this.prof1stYear2ndSemCoursesLabel.TabIndex = 69;
            this.prof1stYear2ndSemCoursesLabel.Text = "1st Year 2nd Semester courses";
            // 
            // prof1stYear2ndSemCourses
            // 
            this.prof1stYear2ndSemCourses.BackColor = System.Drawing.SystemColors.Window;
            this.prof1stYear2ndSemCourses.BorderColor = System.Drawing.Color.Gray;
            this.prof1stYear2ndSemCourses.BorderFocusColor = System.Drawing.Color.CornflowerBlue;
            this.prof1stYear2ndSemCourses.BorderRadius = 10;
            this.prof1stYear2ndSemCourses.BorderSize = 2;
            this.prof1stYear2ndSemCourses.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.prof1stYear2ndSemCourses.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.prof1stYear2ndSemCourses.Location = new System.Drawing.Point(9, 178);
            this.prof1stYear2ndSemCourses.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.prof1stYear2ndSemCourses.Multiline = true;
            this.prof1stYear2ndSemCourses.Name = "prof1stYear2ndSemCourses";
            this.prof1stYear2ndSemCourses.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.prof1stYear2ndSemCourses.PasswordChar = false;
            this.prof1stYear2ndSemCourses.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.prof1stYear2ndSemCourses.PlaceholderText = "";
            this.prof1stYear2ndSemCourses.RemoveNewline = false;
            this.prof1stYear2ndSemCourses.Size = new System.Drawing.Size(200, 90);
            this.prof1stYear2ndSemCourses.TabIndex = 68;
            this.prof1stYear2ndSemCourses.Texts = "";
            this.prof1stYear2ndSemCourses.UnderlinedStyle = false;
            // 
            // prof4thYrCoursesLabel
            // 
            this.prof4thYrCoursesLabel.AutoSize = true;
            this.prof4thYrCoursesLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.prof4thYrCoursesLabel.Location = new System.Drawing.Point(713, 8);
            this.prof4thYrCoursesLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.prof4thYrCoursesLabel.Name = "prof4thYrCoursesLabel";
            this.prof4thYrCoursesLabel.Size = new System.Drawing.Size(203, 20);
            this.prof4thYrCoursesLabel.TabIndex = 67;
            this.prof4thYrCoursesLabel.Text = "4th Year 1st Semester courses";
            // 
            // prof4thYear1stSemCourses
            // 
            this.prof4thYear1stSemCourses.BackColor = System.Drawing.SystemColors.Window;
            this.prof4thYear1stSemCourses.BorderColor = System.Drawing.Color.Gray;
            this.prof4thYear1stSemCourses.BorderFocusColor = System.Drawing.Color.CornflowerBlue;
            this.prof4thYear1stSemCourses.BorderRadius = 10;
            this.prof4thYear1stSemCourses.BorderSize = 2;
            this.prof4thYear1stSemCourses.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.prof4thYear1stSemCourses.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.prof4thYear1stSemCourses.Location = new System.Drawing.Point(714, 37);
            this.prof4thYear1stSemCourses.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.prof4thYear1stSemCourses.Multiline = true;
            this.prof4thYear1stSemCourses.Name = "prof4thYear1stSemCourses";
            this.prof4thYear1stSemCourses.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.prof4thYear1stSemCourses.PasswordChar = false;
            this.prof4thYear1stSemCourses.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.prof4thYear1stSemCourses.PlaceholderText = "";
            this.prof4thYear1stSemCourses.RemoveNewline = false;
            this.prof4thYear1stSemCourses.Size = new System.Drawing.Size(200, 90);
            this.prof4thYear1stSemCourses.TabIndex = 66;
            this.prof4thYear1stSemCourses.Texts = "";
            this.prof4thYear1stSemCourses.UnderlinedStyle = false;
            // 
            // prof3rdYrCoursesLabel
            // 
            this.prof3rdYrCoursesLabel.AutoSize = true;
            this.prof3rdYrCoursesLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.prof3rdYrCoursesLabel.Location = new System.Drawing.Point(478, 9);
            this.prof3rdYrCoursesLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.prof3rdYrCoursesLabel.Name = "prof3rdYrCoursesLabel";
            this.prof3rdYrCoursesLabel.Size = new System.Drawing.Size(204, 20);
            this.prof3rdYrCoursesLabel.TabIndex = 65;
            this.prof3rdYrCoursesLabel.Text = "3rd Year 1st Semester courses";
            // 
            // prof3rdYear1stSemCourses
            // 
            this.prof3rdYear1stSemCourses.BackColor = System.Drawing.SystemColors.Window;
            this.prof3rdYear1stSemCourses.BorderColor = System.Drawing.Color.Gray;
            this.prof3rdYear1stSemCourses.BorderFocusColor = System.Drawing.Color.CornflowerBlue;
            this.prof3rdYear1stSemCourses.BorderRadius = 10;
            this.prof3rdYear1stSemCourses.BorderSize = 2;
            this.prof3rdYear1stSemCourses.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.prof3rdYear1stSemCourses.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.prof3rdYear1stSemCourses.Location = new System.Drawing.Point(479, 38);
            this.prof3rdYear1stSemCourses.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.prof3rdYear1stSemCourses.Multiline = true;
            this.prof3rdYear1stSemCourses.Name = "prof3rdYear1stSemCourses";
            this.prof3rdYear1stSemCourses.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.prof3rdYear1stSemCourses.PasswordChar = false;
            this.prof3rdYear1stSemCourses.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.prof3rdYear1stSemCourses.PlaceholderText = "";
            this.prof3rdYear1stSemCourses.RemoveNewline = false;
            this.prof3rdYear1stSemCourses.Size = new System.Drawing.Size(200, 90);
            this.prof3rdYear1stSemCourses.TabIndex = 64;
            this.prof3rdYear1stSemCourses.Texts = "";
            this.prof3rdYear1stSemCourses.UnderlinedStyle = false;
            // 
            // prof2ndYrCoursesLabel
            // 
            this.prof2ndYrCoursesLabel.AutoSize = true;
            this.prof2ndYrCoursesLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.prof2ndYrCoursesLabel.Location = new System.Drawing.Point(241, 8);
            this.prof2ndYrCoursesLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.prof2ndYrCoursesLabel.Name = "prof2ndYrCoursesLabel";
            this.prof2ndYrCoursesLabel.Size = new System.Drawing.Size(207, 20);
            this.prof2ndYrCoursesLabel.TabIndex = 63;
            this.prof2ndYrCoursesLabel.Text = "2nd Year 1st Semester courses";
            // 
            // prof2ndYear1stSemCourses
            // 
            this.prof2ndYear1stSemCourses.BackColor = System.Drawing.SystemColors.Window;
            this.prof2ndYear1stSemCourses.BorderColor = System.Drawing.Color.Gray;
            this.prof2ndYear1stSemCourses.BorderFocusColor = System.Drawing.Color.CornflowerBlue;
            this.prof2ndYear1stSemCourses.BorderRadius = 10;
            this.prof2ndYear1stSemCourses.BorderSize = 2;
            this.prof2ndYear1stSemCourses.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.prof2ndYear1stSemCourses.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.prof2ndYear1stSemCourses.Location = new System.Drawing.Point(243, 37);
            this.prof2ndYear1stSemCourses.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.prof2ndYear1stSemCourses.Multiline = true;
            this.prof2ndYear1stSemCourses.Name = "prof2ndYear1stSemCourses";
            this.prof2ndYear1stSemCourses.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.prof2ndYear1stSemCourses.PasswordChar = false;
            this.prof2ndYear1stSemCourses.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.prof2ndYear1stSemCourses.PlaceholderText = "";
            this.prof2ndYear1stSemCourses.RemoveNewline = false;
            this.prof2ndYear1stSemCourses.Size = new System.Drawing.Size(200, 90);
            this.prof2ndYear1stSemCourses.TabIndex = 62;
            this.prof2ndYear1stSemCourses.Texts = "";
            this.prof2ndYear1stSemCourses.UnderlinedStyle = false;
            // 
            // profCourseLabel
            // 
            this.profCourseLabel.AutoSize = true;
            this.profCourseLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.profCourseLabel.Location = new System.Drawing.Point(10, 9);
            this.profCourseLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.profCourseLabel.Name = "profCourseLabel";
            this.profCourseLabel.Size = new System.Drawing.Size(201, 20);
            this.profCourseLabel.TabIndex = 61;
            this.profCourseLabel.Text = "1st Year 1st Semester courses";
            // 
            // prof1stYear1stSemCourses
            // 
            this.prof1stYear1stSemCourses.BackColor = System.Drawing.SystemColors.Window;
            this.prof1stYear1stSemCourses.BorderColor = System.Drawing.Color.Gray;
            this.prof1stYear1stSemCourses.BorderFocusColor = System.Drawing.Color.CornflowerBlue;
            this.prof1stYear1stSemCourses.BorderRadius = 10;
            this.prof1stYear1stSemCourses.BorderSize = 2;
            this.prof1stYear1stSemCourses.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.prof1stYear1stSemCourses.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.prof1stYear1stSemCourses.Location = new System.Drawing.Point(9, 38);
            this.prof1stYear1stSemCourses.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.prof1stYear1stSemCourses.Multiline = true;
            this.prof1stYear1stSemCourses.Name = "prof1stYear1stSemCourses";
            this.prof1stYear1stSemCourses.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.prof1stYear1stSemCourses.PasswordChar = false;
            this.prof1stYear1stSemCourses.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.prof1stYear1stSemCourses.PlaceholderText = "BSIS, BSCRIM";
            this.prof1stYear1stSemCourses.RemoveNewline = false;
            this.prof1stYear1stSemCourses.Size = new System.Drawing.Size(200, 90);
            this.prof1stYear1stSemCourses.TabIndex = 60;
            this.prof1stYear1stSemCourses.Texts = "";
            this.prof1stYear1stSemCourses.UnderlinedStyle = false;
            // 
            // profSectionsLabel
            // 
            this.profSectionsLabel.AutoSize = true;
            this.profSectionsLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.profSectionsLabel.Location = new System.Drawing.Point(340, 503);
            this.profSectionsLabel.Margin = new System.Windows.Forms.Padding(340, 7, 3, 2);
            this.profSectionsLabel.Name = "profSectionsLabel";
            this.profSectionsLabel.Size = new System.Drawing.Size(256, 21);
            this.profSectionsLabel.TabIndex = 55;
            this.profSectionsLabel.Text = "Professor Sections Input (Expand)";
            this.profSectionsLabel.Click += new System.EventHandler(this.ProfessorSectionsLabel_Click);
            this.profSectionsLabel.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ProfessorCoursesLabel_MouseDown);
            this.profSectionsLabel.MouseEnter += new System.EventHandler(this.ProfessorCoursesLabel_MouseEnter);
            this.profSectionsLabel.MouseLeave += new System.EventHandler(this.ProfessorCoursesLabel_MouseLeave);
            this.profSectionsLabel.MouseMove += new System.Windows.Forms.MouseEventHandler(this.ProfessorCoursesLabel_MouseMove);
            // 
            // profSectionsPanel
            // 
            this.profSectionsPanel.Controls.Add(this.prof4thYear2ndSemSectionLabel);
            this.profSectionsPanel.Controls.Add(this.prof4thYear2ndSemSections);
            this.profSectionsPanel.Controls.Add(this.prof3rdYear2ndSemSectionLabel);
            this.profSectionsPanel.Controls.Add(this.prof3rdYear2ndSemSections);
            this.profSectionsPanel.Controls.Add(this.prof2ndYear2ndSemSectionLabel);
            this.profSectionsPanel.Controls.Add(this.prof2ndYear2ndSemSections);
            this.profSectionsPanel.Controls.Add(this.prof1stYear2ndSemSectionLabel);
            this.profSectionsPanel.Controls.Add(this.prof1stYear2ndSemSections);
            this.profSectionsPanel.Controls.Add(this.prof4thYearSectionLabel);
            this.profSectionsPanel.Controls.Add(this.prof4thYear1stSemSections);
            this.profSectionsPanel.Controls.Add(this.prof3rdYearSectionLabel);
            this.profSectionsPanel.Controls.Add(this.prof3rdYear1stSemSections);
            this.profSectionsPanel.Controls.Add(this.prof2ndYearSectionLabel);
            this.profSectionsPanel.Controls.Add(this.prof2ndYear1stSemSections);
            this.profSectionsPanel.Controls.Add(this.prof1stYearSectionLabel);
            this.profSectionsPanel.Controls.Add(this.prof1stYear1stSemSections);
            this.profSectionsPanel.Location = new System.Drawing.Point(3, 529);
            this.profSectionsPanel.Name = "profSectionsPanel";
            this.profSectionsPanel.Size = new System.Drawing.Size(926, 272);
            this.profSectionsPanel.TabIndex = 54;
            // 
            // prof4thYear2ndSemSectionLabel
            // 
            this.prof4thYear2ndSemSectionLabel.AutoSize = true;
            this.prof4thYear2ndSemSectionLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.prof4thYear2ndSemSectionLabel.Location = new System.Drawing.Point(708, 147);
            this.prof4thYear2ndSemSectionLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.prof4thYear2ndSemSectionLabel.Name = "prof4thYear2ndSemSectionLabel";
            this.prof4thYear2ndSemSectionLabel.Size = new System.Drawing.Size(213, 20);
            this.prof4thYear2ndSemSectionLabel.TabIndex = 83;
            this.prof4thYear2ndSemSectionLabel.Text = "4th Year 2nd Semester sections";
            // 
            // prof4thYear2ndSemSections
            // 
            this.prof4thYear2ndSemSections.BackColor = System.Drawing.SystemColors.Window;
            this.prof4thYear2ndSemSections.BorderColor = System.Drawing.Color.Gray;
            this.prof4thYear2ndSemSections.BorderFocusColor = System.Drawing.Color.CornflowerBlue;
            this.prof4thYear2ndSemSections.BorderRadius = 10;
            this.prof4thYear2ndSemSections.BorderSize = 2;
            this.prof4thYear2ndSemSections.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.prof4thYear2ndSemSections.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.prof4thYear2ndSemSections.Location = new System.Drawing.Point(714, 175);
            this.prof4thYear2ndSemSections.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.prof4thYear2ndSemSections.Multiline = true;
            this.prof4thYear2ndSemSections.Name = "prof4thYear2ndSemSections";
            this.prof4thYear2ndSemSections.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.prof4thYear2ndSemSections.PasswordChar = false;
            this.prof4thYear2ndSemSections.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.prof4thYear2ndSemSections.PlaceholderText = "";
            this.prof4thYear2ndSemSections.RemoveNewline = false;
            this.prof4thYear2ndSemSections.Size = new System.Drawing.Size(200, 90);
            this.prof4thYear2ndSemSections.TabIndex = 82;
            this.prof4thYear2ndSemSections.Texts = "";
            this.prof4thYear2ndSemSections.UnderlinedStyle = false;
            // 
            // prof3rdYear2ndSemSectionLabel
            // 
            this.prof3rdYear2ndSemSectionLabel.AutoSize = true;
            this.prof3rdYear2ndSemSectionLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.prof3rdYear2ndSemSectionLabel.Location = new System.Drawing.Point(474, 148);
            this.prof3rdYear2ndSemSectionLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.prof3rdYear2ndSemSectionLabel.Name = "prof3rdYear2ndSemSectionLabel";
            this.prof3rdYear2ndSemSectionLabel.Size = new System.Drawing.Size(214, 20);
            this.prof3rdYear2ndSemSectionLabel.TabIndex = 81;
            this.prof3rdYear2ndSemSectionLabel.Text = "3rd Year 2nd Semester sections";
            // 
            // prof3rdYear2ndSemSections
            // 
            this.prof3rdYear2ndSemSections.BackColor = System.Drawing.SystemColors.Window;
            this.prof3rdYear2ndSemSections.BorderColor = System.Drawing.Color.Gray;
            this.prof3rdYear2ndSemSections.BorderFocusColor = System.Drawing.Color.CornflowerBlue;
            this.prof3rdYear2ndSemSections.BorderRadius = 10;
            this.prof3rdYear2ndSemSections.BorderSize = 2;
            this.prof3rdYear2ndSemSections.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.prof3rdYear2ndSemSections.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.prof3rdYear2ndSemSections.Location = new System.Drawing.Point(479, 176);
            this.prof3rdYear2ndSemSections.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.prof3rdYear2ndSemSections.Multiline = true;
            this.prof3rdYear2ndSemSections.Name = "prof3rdYear2ndSemSections";
            this.prof3rdYear2ndSemSections.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.prof3rdYear2ndSemSections.PasswordChar = false;
            this.prof3rdYear2ndSemSections.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.prof3rdYear2ndSemSections.PlaceholderText = "";
            this.prof3rdYear2ndSemSections.RemoveNewline = false;
            this.prof3rdYear2ndSemSections.Size = new System.Drawing.Size(200, 90);
            this.prof3rdYear2ndSemSections.TabIndex = 80;
            this.prof3rdYear2ndSemSections.Texts = "";
            this.prof3rdYear2ndSemSections.UnderlinedStyle = false;
            // 
            // prof2ndYear2ndSemSectionLabel
            // 
            this.prof2ndYear2ndSemSectionLabel.AutoSize = true;
            this.prof2ndYear2ndSemSectionLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.prof2ndYear2ndSemSectionLabel.Location = new System.Drawing.Point(237, 148);
            this.prof2ndYear2ndSemSectionLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.prof2ndYear2ndSemSectionLabel.Name = "prof2ndYear2ndSemSectionLabel";
            this.prof2ndYear2ndSemSectionLabel.Size = new System.Drawing.Size(217, 20);
            this.prof2ndYear2ndSemSectionLabel.TabIndex = 79;
            this.prof2ndYear2ndSemSectionLabel.Text = "2nd Year 2nd Semester sections";
            // 
            // prof2ndYear2ndSemSections
            // 
            this.prof2ndYear2ndSemSections.BackColor = System.Drawing.SystemColors.Window;
            this.prof2ndYear2ndSemSections.BorderColor = System.Drawing.Color.Gray;
            this.prof2ndYear2ndSemSections.BorderFocusColor = System.Drawing.Color.CornflowerBlue;
            this.prof2ndYear2ndSemSections.BorderRadius = 10;
            this.prof2ndYear2ndSemSections.BorderSize = 2;
            this.prof2ndYear2ndSemSections.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.prof2ndYear2ndSemSections.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.prof2ndYear2ndSemSections.Location = new System.Drawing.Point(243, 175);
            this.prof2ndYear2ndSemSections.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.prof2ndYear2ndSemSections.Multiline = true;
            this.prof2ndYear2ndSemSections.Name = "prof2ndYear2ndSemSections";
            this.prof2ndYear2ndSemSections.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.prof2ndYear2ndSemSections.PasswordChar = false;
            this.prof2ndYear2ndSemSections.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.prof2ndYear2ndSemSections.PlaceholderText = "";
            this.prof2ndYear2ndSemSections.RemoveNewline = false;
            this.prof2ndYear2ndSemSections.Size = new System.Drawing.Size(200, 90);
            this.prof2ndYear2ndSemSections.TabIndex = 78;
            this.prof2ndYear2ndSemSections.Texts = "";
            this.prof2ndYear2ndSemSections.UnderlinedStyle = false;
            // 
            // prof1stYear2ndSemSectionLabel
            // 
            this.prof1stYear2ndSemSectionLabel.AutoSize = true;
            this.prof1stYear2ndSemSectionLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.prof1stYear2ndSemSectionLabel.Location = new System.Drawing.Point(4, 148);
            this.prof1stYear2ndSemSectionLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.prof1stYear2ndSemSectionLabel.Name = "prof1stYear2ndSemSectionLabel";
            this.prof1stYear2ndSemSectionLabel.Size = new System.Drawing.Size(211, 20);
            this.prof1stYear2ndSemSectionLabel.TabIndex = 77;
            this.prof1stYear2ndSemSectionLabel.Text = "1st Year 2nd Semester sections";
            // 
            // prof1stYear2ndSemSections
            // 
            this.prof1stYear2ndSemSections.BackColor = System.Drawing.SystemColors.Window;
            this.prof1stYear2ndSemSections.BorderColor = System.Drawing.Color.Gray;
            this.prof1stYear2ndSemSections.BorderFocusColor = System.Drawing.Color.CornflowerBlue;
            this.prof1stYear2ndSemSections.BorderRadius = 10;
            this.prof1stYear2ndSemSections.BorderSize = 2;
            this.prof1stYear2ndSemSections.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.prof1stYear2ndSemSections.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.prof1stYear2ndSemSections.Location = new System.Drawing.Point(9, 176);
            this.prof1stYear2ndSemSections.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.prof1stYear2ndSemSections.Multiline = true;
            this.prof1stYear2ndSemSections.Name = "prof1stYear2ndSemSections";
            this.prof1stYear2ndSemSections.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.prof1stYear2ndSemSections.PasswordChar = false;
            this.prof1stYear2ndSemSections.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.prof1stYear2ndSemSections.PlaceholderText = "";
            this.prof1stYear2ndSemSections.RemoveNewline = false;
            this.prof1stYear2ndSemSections.Size = new System.Drawing.Size(200, 90);
            this.prof1stYear2ndSemSections.TabIndex = 76;
            this.prof1stYear2ndSemSections.Texts = "";
            this.prof1stYear2ndSemSections.UnderlinedStyle = false;
            // 
            // prof4thYearSectionLabel
            // 
            this.prof4thYearSectionLabel.AutoSize = true;
            this.prof4thYearSectionLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.prof4thYearSectionLabel.Location = new System.Drawing.Point(712, 9);
            this.prof4thYearSectionLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.prof4thYearSectionLabel.Name = "prof4thYearSectionLabel";
            this.prof4thYearSectionLabel.Size = new System.Drawing.Size(207, 20);
            this.prof4thYearSectionLabel.TabIndex = 75;
            this.prof4thYearSectionLabel.Text = "4th Year 1st Semester sections";
            // 
            // prof4thYear1stSemSections
            // 
            this.prof4thYear1stSemSections.BackColor = System.Drawing.SystemColors.Window;
            this.prof4thYear1stSemSections.BorderColor = System.Drawing.Color.Gray;
            this.prof4thYear1stSemSections.BorderFocusColor = System.Drawing.Color.CornflowerBlue;
            this.prof4thYear1stSemSections.BorderRadius = 10;
            this.prof4thYear1stSemSections.BorderSize = 2;
            this.prof4thYear1stSemSections.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.prof4thYear1stSemSections.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.prof4thYear1stSemSections.Location = new System.Drawing.Point(714, 37);
            this.prof4thYear1stSemSections.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.prof4thYear1stSemSections.Multiline = true;
            this.prof4thYear1stSemSections.Name = "prof4thYear1stSemSections";
            this.prof4thYear1stSemSections.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.prof4thYear1stSemSections.PasswordChar = false;
            this.prof4thYear1stSemSections.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.prof4thYear1stSemSections.PlaceholderText = "";
            this.prof4thYear1stSemSections.RemoveNewline = false;
            this.prof4thYear1stSemSections.Size = new System.Drawing.Size(200, 90);
            this.prof4thYear1stSemSections.TabIndex = 74;
            this.prof4thYear1stSemSections.Texts = "";
            this.prof4thYear1stSemSections.UnderlinedStyle = false;
            // 
            // prof3rdYearSectionLabel
            // 
            this.prof3rdYearSectionLabel.AutoSize = true;
            this.prof3rdYearSectionLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.prof3rdYearSectionLabel.Location = new System.Drawing.Point(476, 10);
            this.prof3rdYearSectionLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.prof3rdYearSectionLabel.Name = "prof3rdYearSectionLabel";
            this.prof3rdYearSectionLabel.Size = new System.Drawing.Size(208, 20);
            this.prof3rdYearSectionLabel.TabIndex = 73;
            this.prof3rdYearSectionLabel.Text = "3rd Year 1st Semester sections";
            // 
            // prof3rdYear1stSemSections
            // 
            this.prof3rdYear1stSemSections.BackColor = System.Drawing.SystemColors.Window;
            this.prof3rdYear1stSemSections.BorderColor = System.Drawing.Color.Gray;
            this.prof3rdYear1stSemSections.BorderFocusColor = System.Drawing.Color.CornflowerBlue;
            this.prof3rdYear1stSemSections.BorderRadius = 10;
            this.prof3rdYear1stSemSections.BorderSize = 2;
            this.prof3rdYear1stSemSections.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.prof3rdYear1stSemSections.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.prof3rdYear1stSemSections.Location = new System.Drawing.Point(479, 38);
            this.prof3rdYear1stSemSections.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.prof3rdYear1stSemSections.Multiline = true;
            this.prof3rdYear1stSemSections.Name = "prof3rdYear1stSemSections";
            this.prof3rdYear1stSemSections.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.prof3rdYear1stSemSections.PasswordChar = false;
            this.prof3rdYear1stSemSections.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.prof3rdYear1stSemSections.PlaceholderText = "";
            this.prof3rdYear1stSemSections.RemoveNewline = false;
            this.prof3rdYear1stSemSections.Size = new System.Drawing.Size(200, 90);
            this.prof3rdYear1stSemSections.TabIndex = 72;
            this.prof3rdYear1stSemSections.Texts = "";
            this.prof3rdYear1stSemSections.UnderlinedStyle = false;
            // 
            // prof2ndYearSectionLabel
            // 
            this.prof2ndYearSectionLabel.AutoSize = true;
            this.prof2ndYearSectionLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.prof2ndYearSectionLabel.Location = new System.Drawing.Point(239, 10);
            this.prof2ndYearSectionLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.prof2ndYearSectionLabel.Name = "prof2ndYearSectionLabel";
            this.prof2ndYearSectionLabel.Size = new System.Drawing.Size(211, 20);
            this.prof2ndYearSectionLabel.TabIndex = 71;
            this.prof2ndYearSectionLabel.Text = "2nd Year 1st Semester sections";
            // 
            // prof2ndYear1stSemSections
            // 
            this.prof2ndYear1stSemSections.BackColor = System.Drawing.SystemColors.Window;
            this.prof2ndYear1stSemSections.BorderColor = System.Drawing.Color.Gray;
            this.prof2ndYear1stSemSections.BorderFocusColor = System.Drawing.Color.CornflowerBlue;
            this.prof2ndYear1stSemSections.BorderRadius = 10;
            this.prof2ndYear1stSemSections.BorderSize = 2;
            this.prof2ndYear1stSemSections.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.prof2ndYear1stSemSections.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.prof2ndYear1stSemSections.Location = new System.Drawing.Point(243, 37);
            this.prof2ndYear1stSemSections.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.prof2ndYear1stSemSections.Multiline = true;
            this.prof2ndYear1stSemSections.Name = "prof2ndYear1stSemSections";
            this.prof2ndYear1stSemSections.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.prof2ndYear1stSemSections.PasswordChar = false;
            this.prof2ndYear1stSemSections.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.prof2ndYear1stSemSections.PlaceholderText = "";
            this.prof2ndYear1stSemSections.RemoveNewline = false;
            this.prof2ndYear1stSemSections.Size = new System.Drawing.Size(200, 90);
            this.prof2ndYear1stSemSections.TabIndex = 70;
            this.prof2ndYear1stSemSections.Texts = "";
            this.prof2ndYear1stSemSections.UnderlinedStyle = false;
            // 
            // prof1stYearSectionLabel
            // 
            this.prof1stYearSectionLabel.AutoSize = true;
            this.prof1stYearSectionLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.prof1stYearSectionLabel.Location = new System.Drawing.Point(7, 10);
            this.prof1stYearSectionLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.prof1stYearSectionLabel.Name = "prof1stYearSectionLabel";
            this.prof1stYearSectionLabel.Size = new System.Drawing.Size(205, 20);
            this.prof1stYearSectionLabel.TabIndex = 69;
            this.prof1stYearSectionLabel.Text = "1st Year 1st Semester sections";
            // 
            // prof1stYear1stSemSections
            // 
            this.prof1stYear1stSemSections.BackColor = System.Drawing.SystemColors.Window;
            this.prof1stYear1stSemSections.BorderColor = System.Drawing.Color.Gray;
            this.prof1stYear1stSemSections.BorderFocusColor = System.Drawing.Color.CornflowerBlue;
            this.prof1stYear1stSemSections.BorderRadius = 10;
            this.prof1stYear1stSemSections.BorderSize = 2;
            this.prof1stYear1stSemSections.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.prof1stYear1stSemSections.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.prof1stYear1stSemSections.Location = new System.Drawing.Point(9, 38);
            this.prof1stYear1stSemSections.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.prof1stYear1stSemSections.Multiline = true;
            this.prof1stYear1stSemSections.Name = "prof1stYear1stSemSections";
            this.prof1stYear1stSemSections.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.prof1stYear1stSemSections.PasswordChar = false;
            this.prof1stYear1stSemSections.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.prof1stYear1stSemSections.PlaceholderText = "TM1, TM2";
            this.prof1stYear1stSemSections.RemoveNewline = false;
            this.prof1stYear1stSemSections.Size = new System.Drawing.Size(200, 90);
            this.prof1stYear1stSemSections.TabIndex = 68;
            this.prof1stYear1stSemSections.Texts = "";
            this.prof1stYear1stSemSections.UnderlinedStyle = false;
            // 
            // profSubjectsLabel
            // 
            this.profSubjectsLabel.AutoSize = true;
            this.profSubjectsLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.profSubjectsLabel.Location = new System.Drawing.Point(340, 811);
            this.profSubjectsLabel.Margin = new System.Windows.Forms.Padding(340, 7, 3, 11);
            this.profSubjectsLabel.Name = "profSubjectsLabel";
            this.profSubjectsLabel.Size = new System.Drawing.Size(256, 21);
            this.profSubjectsLabel.TabIndex = 56;
            this.profSubjectsLabel.Text = "Professor Subjects Input (Expand)";
            this.profSubjectsLabel.Click += new System.EventHandler(this.ProfSubjectsLabel_Click);
            this.profSubjectsLabel.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ProfessorCoursesLabel_MouseDown);
            this.profSubjectsLabel.MouseEnter += new System.EventHandler(this.ProfessorCoursesLabel_MouseEnter);
            this.profSubjectsLabel.MouseLeave += new System.EventHandler(this.ProfessorCoursesLabel_MouseLeave);
            this.profSubjectsLabel.MouseMove += new System.Windows.Forms.MouseEventHandler(this.ProfessorCoursesLabel_MouseMove);
            // 
            // profSubjectsPanel
            // 
            this.profSubjectsPanel.Controls.Add(this.fourthYear2ndSemLabel);
            this.profSubjectsPanel.Controls.Add(this.thirdYear2ndSemLabel);
            this.profSubjectsPanel.Controls.Add(this.secondYear2ndSemLabel);
            this.profSubjectsPanel.Controls.Add(this.firstYear2ndSemLabel);
            this.profSubjectsPanel.Controls.Add(this.prof4thYr2ndSemSubs);
            this.profSubjectsPanel.Controls.Add(this.prof3rdYr2ndSemSubs);
            this.profSubjectsPanel.Controls.Add(this.prof2ndYr2ndSemSubs);
            this.profSubjectsPanel.Controls.Add(this.prof1stYr2ndSemSubs);
            this.profSubjectsPanel.Controls.Add(this.thirdYear1stSemLabel);
            this.profSubjectsPanel.Controls.Add(this.professor4thSubLabel);
            this.profSubjectsPanel.Controls.Add(this.prof4thYr1stSemSubs);
            this.profSubjectsPanel.Controls.Add(this.prof3rdYr1stSemSubs);
            this.profSubjectsPanel.Controls.Add(this.professor2ndSubLabel);
            this.profSubjectsPanel.Controls.Add(this.prof2ndYr1stSemSubs);
            this.profSubjectsPanel.Controls.Add(this.professorSubLabel);
            this.profSubjectsPanel.Controls.Add(this.prof1stYr1stSemSubs);
            this.profSubjectsPanel.Location = new System.Drawing.Point(3, 846);
            this.profSubjectsPanel.Name = "profSubjectsPanel";
            this.profSubjectsPanel.Size = new System.Drawing.Size(927, 395);
            this.profSubjectsPanel.TabIndex = 57;
            // 
            // fourthYear2ndSemLabel
            // 
            this.fourthYear2ndSemLabel.AutoSize = true;
            this.fourthYear2ndSemLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.fourthYear2ndSemLabel.Location = new System.Drawing.Point(709, 208);
            this.fourthYear2ndSemLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.fourthYear2ndSemLabel.Name = "fourthYear2ndSemLabel";
            this.fourthYear2ndSemLabel.Size = new System.Drawing.Size(213, 20);
            this.fourthYear2ndSemLabel.TabIndex = 68;
            this.fourthYear2ndSemLabel.Text = "4th Year 2nd Semester subjects";
            // 
            // thirdYear2ndSemLabel
            // 
            this.thirdYear2ndSemLabel.AutoSize = true;
            this.thirdYear2ndSemLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.thirdYear2ndSemLabel.Location = new System.Drawing.Point(474, 208);
            this.thirdYear2ndSemLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.thirdYear2ndSemLabel.Name = "thirdYear2ndSemLabel";
            this.thirdYear2ndSemLabel.Size = new System.Drawing.Size(214, 20);
            this.thirdYear2ndSemLabel.TabIndex = 67;
            this.thirdYear2ndSemLabel.Text = "3rd Year 2nd Semester subjects";
            // 
            // secondYear2ndSemLabel
            // 
            this.secondYear2ndSemLabel.AutoSize = true;
            this.secondYear2ndSemLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.secondYear2ndSemLabel.Location = new System.Drawing.Point(238, 208);
            this.secondYear2ndSemLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.secondYear2ndSemLabel.Name = "secondYear2ndSemLabel";
            this.secondYear2ndSemLabel.Size = new System.Drawing.Size(217, 20);
            this.secondYear2ndSemLabel.TabIndex = 66;
            this.secondYear2ndSemLabel.Text = "2nd Year 2nd Semester subjects";
            // 
            // firstYear2ndSemLabel
            // 
            this.firstYear2ndSemLabel.AutoSize = true;
            this.firstYear2ndSemLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.firstYear2ndSemLabel.Location = new System.Drawing.Point(5, 208);
            this.firstYear2ndSemLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.firstYear2ndSemLabel.Name = "firstYear2ndSemLabel";
            this.firstYear2ndSemLabel.Size = new System.Drawing.Size(211, 20);
            this.firstYear2ndSemLabel.TabIndex = 65;
            this.firstYear2ndSemLabel.Text = "1st Year 2nd Semester subjects";
            // 
            // prof4thYr2ndSemSubs
            // 
            this.prof4thYr2ndSemSubs.BackColor = System.Drawing.SystemColors.Window;
            this.prof4thYr2ndSemSubs.BorderColor = System.Drawing.Color.Gray;
            this.prof4thYr2ndSemSubs.BorderFocusColor = System.Drawing.Color.CornflowerBlue;
            this.prof4thYr2ndSemSubs.BorderRadius = 10;
            this.prof4thYr2ndSemSubs.BorderSize = 2;
            this.prof4thYr2ndSemSubs.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.prof4thYr2ndSemSubs.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.prof4thYr2ndSemSubs.Location = new System.Drawing.Point(712, 237);
            this.prof4thYr2ndSemSubs.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.prof4thYr2ndSemSubs.Multiline = true;
            this.prof4thYr2ndSemSubs.Name = "prof4thYr2ndSemSubs";
            this.prof4thYr2ndSemSubs.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.prof4thYr2ndSemSubs.PasswordChar = false;
            this.prof4thYr2ndSemSubs.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.prof4thYr2ndSemSubs.PlaceholderText = "";
            this.prof4thYr2ndSemSubs.RemoveNewline = false;
            this.prof4thYr2ndSemSubs.Size = new System.Drawing.Size(205, 150);
            this.prof4thYr2ndSemSubs.TabIndex = 64;
            this.prof4thYr2ndSemSubs.Texts = "";
            this.prof4thYr2ndSemSubs.UnderlinedStyle = false;
            // 
            // prof3rdYr2ndSemSubs
            // 
            this.prof3rdYr2ndSemSubs.BackColor = System.Drawing.SystemColors.Window;
            this.prof3rdYr2ndSemSubs.BorderColor = System.Drawing.Color.Gray;
            this.prof3rdYr2ndSemSubs.BorderFocusColor = System.Drawing.Color.CornflowerBlue;
            this.prof3rdYr2ndSemSubs.BorderRadius = 10;
            this.prof3rdYr2ndSemSubs.BorderSize = 2;
            this.prof3rdYr2ndSemSubs.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.prof3rdYr2ndSemSubs.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.prof3rdYr2ndSemSubs.Location = new System.Drawing.Point(478, 237);
            this.prof3rdYr2ndSemSubs.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.prof3rdYr2ndSemSubs.Multiline = true;
            this.prof3rdYr2ndSemSubs.Name = "prof3rdYr2ndSemSubs";
            this.prof3rdYr2ndSemSubs.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.prof3rdYr2ndSemSubs.PasswordChar = false;
            this.prof3rdYr2ndSemSubs.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.prof3rdYr2ndSemSubs.PlaceholderText = "";
            this.prof3rdYr2ndSemSubs.RemoveNewline = false;
            this.prof3rdYr2ndSemSubs.Size = new System.Drawing.Size(205, 150);
            this.prof3rdYr2ndSemSubs.TabIndex = 63;
            this.prof3rdYr2ndSemSubs.Texts = "";
            this.prof3rdYr2ndSemSubs.UnderlinedStyle = false;
            // 
            // prof2ndYr2ndSemSubs
            // 
            this.prof2ndYr2ndSemSubs.BackColor = System.Drawing.SystemColors.Window;
            this.prof2ndYr2ndSemSubs.BorderColor = System.Drawing.Color.Gray;
            this.prof2ndYr2ndSemSubs.BorderFocusColor = System.Drawing.Color.CornflowerBlue;
            this.prof2ndYr2ndSemSubs.BorderRadius = 10;
            this.prof2ndYr2ndSemSubs.BorderSize = 2;
            this.prof2ndYr2ndSemSubs.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.prof2ndYr2ndSemSubs.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.prof2ndYr2ndSemSubs.Location = new System.Drawing.Point(243, 237);
            this.prof2ndYr2ndSemSubs.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.prof2ndYr2ndSemSubs.Multiline = true;
            this.prof2ndYr2ndSemSubs.Name = "prof2ndYr2ndSemSubs";
            this.prof2ndYr2ndSemSubs.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.prof2ndYr2ndSemSubs.PasswordChar = false;
            this.prof2ndYr2ndSemSubs.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.prof2ndYr2ndSemSubs.PlaceholderText = "";
            this.prof2ndYr2ndSemSubs.RemoveNewline = false;
            this.prof2ndYr2ndSemSubs.Size = new System.Drawing.Size(205, 150);
            this.prof2ndYr2ndSemSubs.TabIndex = 62;
            this.prof2ndYr2ndSemSubs.Texts = "";
            this.prof2ndYr2ndSemSubs.UnderlinedStyle = false;
            // 
            // prof1stYr2ndSemSubs
            // 
            this.prof1stYr2ndSemSubs.BackColor = System.Drawing.SystemColors.Window;
            this.prof1stYr2ndSemSubs.BorderColor = System.Drawing.Color.Gray;
            this.prof1stYr2ndSemSubs.BorderFocusColor = System.Drawing.Color.CornflowerBlue;
            this.prof1stYr2ndSemSubs.BorderRadius = 10;
            this.prof1stYr2ndSemSubs.BorderSize = 2;
            this.prof1stYr2ndSemSubs.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.prof1stYr2ndSemSubs.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.prof1stYr2ndSemSubs.Location = new System.Drawing.Point(8, 238);
            this.prof1stYr2ndSemSubs.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.prof1stYr2ndSemSubs.Multiline = true;
            this.prof1stYr2ndSemSubs.Name = "prof1stYr2ndSemSubs";
            this.prof1stYr2ndSemSubs.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.prof1stYr2ndSemSubs.PasswordChar = false;
            this.prof1stYr2ndSemSubs.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.prof1stYr2ndSemSubs.PlaceholderText = "";
            this.prof1stYr2ndSemSubs.RemoveNewline = false;
            this.prof1stYr2ndSemSubs.Size = new System.Drawing.Size(205, 150);
            this.prof1stYr2ndSemSubs.TabIndex = 61;
            this.prof1stYr2ndSemSubs.Texts = "";
            this.prof1stYr2ndSemSubs.UnderlinedStyle = false;
            // 
            // thirdYear1stSemLabel
            // 
            this.thirdYear1stSemLabel.AutoSize = true;
            this.thirdYear1stSemLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.thirdYear1stSemLabel.Location = new System.Drawing.Point(475, 7);
            this.thirdYear1stSemLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.thirdYear1stSemLabel.Name = "thirdYear1stSemLabel";
            this.thirdYear1stSemLabel.Size = new System.Drawing.Size(208, 20);
            this.thirdYear1stSemLabel.TabIndex = 60;
            this.thirdYear1stSemLabel.Text = "3rd Year 1st Semester subjects";
            // 
            // professor4thSubLabel
            // 
            this.professor4thSubLabel.AutoSize = true;
            this.professor4thSubLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.professor4thSubLabel.Location = new System.Drawing.Point(711, 7);
            this.professor4thSubLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.professor4thSubLabel.Name = "professor4thSubLabel";
            this.professor4thSubLabel.Size = new System.Drawing.Size(207, 20);
            this.professor4thSubLabel.TabIndex = 59;
            this.professor4thSubLabel.Text = "4th Year 1st Semester subjects";
            // 
            // prof4thYr1stSemSubs
            // 
            this.prof4thYr1stSemSubs.BackColor = System.Drawing.SystemColors.Window;
            this.prof4thYr1stSemSubs.BorderColor = System.Drawing.Color.Gray;
            this.prof4thYr1stSemSubs.BorderFocusColor = System.Drawing.Color.CornflowerBlue;
            this.prof4thYr1stSemSubs.BorderRadius = 10;
            this.prof4thYr1stSemSubs.BorderSize = 2;
            this.prof4thYr1stSemSubs.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.prof4thYr1stSemSubs.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.prof4thYr1stSemSubs.Location = new System.Drawing.Point(713, 36);
            this.prof4thYr1stSemSubs.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.prof4thYr1stSemSubs.Multiline = true;
            this.prof4thYr1stSemSubs.Name = "prof4thYr1stSemSubs";
            this.prof4thYr1stSemSubs.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.prof4thYr1stSemSubs.PasswordChar = false;
            this.prof4thYr1stSemSubs.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.prof4thYr1stSemSubs.PlaceholderText = "";
            this.prof4thYr1stSemSubs.RemoveNewline = false;
            this.prof4thYr1stSemSubs.Size = new System.Drawing.Size(200, 150);
            this.prof4thYr1stSemSubs.TabIndex = 58;
            this.prof4thYr1stSemSubs.Texts = "";
            this.prof4thYr1stSemSubs.UnderlinedStyle = false;
            // 
            // prof3rdYr1stSemSubs
            // 
            this.prof3rdYr1stSemSubs.BackColor = System.Drawing.SystemColors.Window;
            this.prof3rdYr1stSemSubs.BorderColor = System.Drawing.Color.Gray;
            this.prof3rdYr1stSemSubs.BorderFocusColor = System.Drawing.Color.CornflowerBlue;
            this.prof3rdYr1stSemSubs.BorderRadius = 10;
            this.prof3rdYr1stSemSubs.BorderSize = 2;
            this.prof3rdYr1stSemSubs.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.prof3rdYr1stSemSubs.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.prof3rdYr1stSemSubs.Location = new System.Drawing.Point(478, 36);
            this.prof3rdYr1stSemSubs.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.prof3rdYr1stSemSubs.Multiline = true;
            this.prof3rdYr1stSemSubs.Name = "prof3rdYr1stSemSubs";
            this.prof3rdYr1stSemSubs.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.prof3rdYr1stSemSubs.PasswordChar = false;
            this.prof3rdYr1stSemSubs.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.prof3rdYr1stSemSubs.PlaceholderText = "";
            this.prof3rdYr1stSemSubs.RemoveNewline = false;
            this.prof3rdYr1stSemSubs.Size = new System.Drawing.Size(200, 150);
            this.prof3rdYr1stSemSubs.TabIndex = 57;
            this.prof3rdYr1stSemSubs.Texts = "";
            this.prof3rdYr1stSemSubs.UnderlinedStyle = false;
            // 
            // professor2ndSubLabel
            // 
            this.professor2ndSubLabel.AutoSize = true;
            this.professor2ndSubLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.professor2ndSubLabel.Location = new System.Drawing.Point(239, 7);
            this.professor2ndSubLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.professor2ndSubLabel.Name = "professor2ndSubLabel";
            this.professor2ndSubLabel.Size = new System.Drawing.Size(211, 20);
            this.professor2ndSubLabel.TabIndex = 56;
            this.professor2ndSubLabel.Text = "2nd Year 1st Semester subjects";
            // 
            // prof2ndYr1stSemSubs
            // 
            this.prof2ndYr1stSemSubs.BackColor = System.Drawing.SystemColors.Window;
            this.prof2ndYr1stSemSubs.BorderColor = System.Drawing.Color.Gray;
            this.prof2ndYr1stSemSubs.BorderFocusColor = System.Drawing.Color.CornflowerBlue;
            this.prof2ndYr1stSemSubs.BorderRadius = 10;
            this.prof2ndYr1stSemSubs.BorderSize = 2;
            this.prof2ndYr1stSemSubs.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.prof2ndYr1stSemSubs.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.prof2ndYr1stSemSubs.Location = new System.Drawing.Point(243, 36);
            this.prof2ndYr1stSemSubs.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.prof2ndYr1stSemSubs.Multiline = true;
            this.prof2ndYr1stSemSubs.Name = "prof2ndYr1stSemSubs";
            this.prof2ndYr1stSemSubs.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.prof2ndYr1stSemSubs.PasswordChar = false;
            this.prof2ndYr1stSemSubs.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.prof2ndYr1stSemSubs.PlaceholderText = "";
            this.prof2ndYr1stSemSubs.RemoveNewline = false;
            this.prof2ndYr1stSemSubs.Size = new System.Drawing.Size(200, 150);
            this.prof2ndYr1stSemSubs.TabIndex = 55;
            this.prof2ndYr1stSemSubs.Texts = "";
            this.prof2ndYr1stSemSubs.UnderlinedStyle = false;
            // 
            // professorSubLabel
            // 
            this.professorSubLabel.AutoSize = true;
            this.professorSubLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.professorSubLabel.Location = new System.Drawing.Point(5, 9);
            this.professorSubLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.professorSubLabel.Name = "professorSubLabel";
            this.professorSubLabel.Size = new System.Drawing.Size(205, 20);
            this.professorSubLabel.TabIndex = 54;
            this.professorSubLabel.Text = "1st Year 1st Semester subjects";
            // 
            // prof1stYr1stSemSubs
            // 
            this.prof1stYr1stSemSubs.BackColor = System.Drawing.SystemColors.Window;
            this.prof1stYr1stSemSubs.BorderColor = System.Drawing.Color.Gray;
            this.prof1stYr1stSemSubs.BorderFocusColor = System.Drawing.Color.CornflowerBlue;
            this.prof1stYr1stSemSubs.BorderRadius = 10;
            this.prof1stYr1stSemSubs.BorderSize = 2;
            this.prof1stYr1stSemSubs.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.prof1stYr1stSemSubs.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.prof1stYr1stSemSubs.Location = new System.Drawing.Point(7, 37);
            this.prof1stYr1stSemSubs.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.prof1stYr1stSemSubs.Multiline = true;
            this.prof1stYr1stSemSubs.Name = "prof1stYr1stSemSubs";
            this.prof1stYr1stSemSubs.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.prof1stYr1stSemSubs.PasswordChar = false;
            this.prof1stYr1stSemSubs.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.prof1stYr1stSemSubs.PlaceholderText = "Ethics, Scripture 3";
            this.prof1stYr1stSemSubs.RemoveNewline = false;
            this.prof1stYr1stSemSubs.Size = new System.Drawing.Size(200, 150);
            this.prof1stYr1stSemSubs.TabIndex = 53;
            this.prof1stYr1stSemSubs.Texts = "";
            this.prof1stYr1stSemSubs.UnderlinedStyle = false;
            // 
            // buttonProfessorPanel
            // 
            this.buttonProfessorPanel.Controls.Add(this.fillProfInformationButton);
            this.buttonProfessorPanel.Controls.Add(this.addProfessorButton);
            this.buttonProfessorPanel.Controls.Add(this.removeProfessorButton);
            this.buttonProfessorPanel.Controls.Add(this.editProfessorButton);
            this.buttonProfessorPanel.Location = new System.Drawing.Point(0, 1244);
            this.buttonProfessorPanel.Margin = new System.Windows.Forms.Padding(0);
            this.buttonProfessorPanel.Name = "buttonProfessorPanel";
            this.buttonProfessorPanel.Size = new System.Drawing.Size(930, 78);
            this.buttonProfessorPanel.TabIndex = 52;
            // 
            // fillProfInformationButton
            // 
            this.fillProfInformationButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(239)))), ((int)(((byte)(240)))));
            this.fillProfInformationButton.FlatAppearance.BorderSize = 0;
            this.fillProfInformationButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.fillProfInformationButton.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            this.fillProfInformationButton.Image = ((System.Drawing.Image)(resources.GetObject("fillProfInformationButton.Image")));
            this.fillProfInformationButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.fillProfInformationButton.Location = new System.Drawing.Point(709, 5);
            this.fillProfInformationButton.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.fillProfInformationButton.Name = "fillProfInformationButton";
            this.fillProfInformationButton.Size = new System.Drawing.Size(213, 64);
            this.fillProfInformationButton.TabIndex = 52;
            this.fillProfInformationButton.Text = "Load professor details";
            this.fillProfInformationButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.fillProfInformationButton.UseVisualStyleBackColor = false;
            this.fillProfInformationButton.Click += new System.EventHandler(this.FillProfInformationButton_Click);
            this.fillProfInformationButton.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseDown);
            this.fillProfInformationButton.MouseEnter += new System.EventHandler(this.ProfessorButton_MouseEnter);
            this.fillProfInformationButton.MouseLeave += new System.EventHandler(this.ProfessorButton_MouseLeave);
            this.fillProfInformationButton.MouseMove += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseMove);
            // 
            // addProfessorButton
            // 
            this.addProfessorButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(239)))), ((int)(((byte)(240)))));
            this.addProfessorButton.FlatAppearance.BorderSize = 0;
            this.addProfessorButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.addProfessorButton.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            this.addProfessorButton.Image = ((System.Drawing.Image)(resources.GetObject("addProfessorButton.Image")));
            this.addProfessorButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.addProfessorButton.Location = new System.Drawing.Point(29, 6);
            this.addProfessorButton.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.addProfessorButton.Name = "addProfessorButton";
            this.addProfessorButton.Size = new System.Drawing.Size(165, 63);
            this.addProfessorButton.TabIndex = 13;
            this.addProfessorButton.Text = "Add professor";
            this.addProfessorButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.addProfessorButton.UseVisualStyleBackColor = false;
            this.addProfessorButton.Click += new System.EventHandler(this.AddProfessorButton_Click);
            this.addProfessorButton.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseDown);
            this.addProfessorButton.MouseEnter += new System.EventHandler(this.ProfessorButton_MouseEnter);
            this.addProfessorButton.MouseLeave += new System.EventHandler(this.ProfessorButton_MouseLeave);
            this.addProfessorButton.MouseMove += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseMove);
            // 
            // removeProfessorButton
            // 
            this.removeProfessorButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(239)))), ((int)(((byte)(240)))));
            this.removeProfessorButton.FlatAppearance.BorderSize = 0;
            this.removeProfessorButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.removeProfessorButton.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            this.removeProfessorButton.Image = ((System.Drawing.Image)(resources.GetObject("removeProfessorButton.Image")));
            this.removeProfessorButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.removeProfessorButton.Location = new System.Drawing.Point(255, 6);
            this.removeProfessorButton.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.removeProfessorButton.Name = "removeProfessorButton";
            this.removeProfessorButton.Size = new System.Drawing.Size(186, 63);
            this.removeProfessorButton.TabIndex = 14;
            this.removeProfessorButton.Text = "Remove professor";
            this.removeProfessorButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.removeProfessorButton.UseVisualStyleBackColor = false;
            this.removeProfessorButton.Click += new System.EventHandler(this.RemoveProfessorButton_Click);
            this.removeProfessorButton.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseDown);
            this.removeProfessorButton.MouseEnter += new System.EventHandler(this.ProfessorButton_MouseEnter);
            this.removeProfessorButton.MouseLeave += new System.EventHandler(this.ProfessorButton_MouseLeave);
            this.removeProfessorButton.MouseMove += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseMove);
            // 
            // editProfessorButton
            // 
            this.editProfessorButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(239)))), ((int)(((byte)(240)))));
            this.editProfessorButton.FlatAppearance.BorderSize = 0;
            this.editProfessorButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.editProfessorButton.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            this.editProfessorButton.Image = ((System.Drawing.Image)(resources.GetObject("editProfessorButton.Image")));
            this.editProfessorButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.editProfessorButton.Location = new System.Drawing.Point(482, 6);
            this.editProfessorButton.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.editProfessorButton.Name = "editProfessorButton";
            this.editProfessorButton.Size = new System.Drawing.Size(202, 63);
            this.editProfessorButton.TabIndex = 15;
            this.editProfessorButton.Text = "Edit professor details";
            this.editProfessorButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.editProfessorButton.UseVisualStyleBackColor = false;
            this.editProfessorButton.Click += new System.EventHandler(this.EditProfessorButton_Click);
            this.editProfessorButton.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseDown);
            this.editProfessorButton.MouseEnter += new System.EventHandler(this.ProfessorButton_MouseEnter);
            this.editProfessorButton.MouseLeave += new System.EventHandler(this.ProfessorButton_MouseLeave);
            this.editProfessorButton.MouseMove += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseMove);
            // 
            // extraProfessorPanel
            // 
            this.extraProfessorPanel.Controls.Add(this.clearProfInputButton);
            this.extraProfessorPanel.Controls.Add(this.searchSubjectProfLabel);
            this.extraProfessorPanel.Controls.Add(this.searchProfSection);
            this.extraProfessorPanel.Controls.Add(this.profCourseSearchLabel);
            this.extraProfessorPanel.Controls.Add(this.searchCourse);
            this.extraProfessorPanel.Controls.Add(this.byProfDepLabel);
            this.extraProfessorPanel.Controls.Add(this.byProfSubLabel);
            this.extraProfessorPanel.Controls.Add(this.byNameLabel);
            this.extraProfessorPanel.Controls.Add(this.searchModeButton);
            this.extraProfessorPanel.Controls.Add(this.searchName);
            this.extraProfessorPanel.Controls.Add(this.searchSubject);
            this.extraProfessorPanel.Controls.Add(this.professorTable);
            this.extraProfessorPanel.Controls.Add(this.searchDepartment);
            this.extraProfessorPanel.Controls.Add(this.viewProfStatsButton);
            this.extraProfessorPanel.Location = new System.Drawing.Point(0, 1322);
            this.extraProfessorPanel.Margin = new System.Windows.Forms.Padding(0);
            this.extraProfessorPanel.Name = "extraProfessorPanel";
            this.extraProfessorPanel.Size = new System.Drawing.Size(930, 623);
            this.extraProfessorPanel.TabIndex = 68;
            // 
            // clearProfInputButton
            // 
            this.clearProfInputButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(239)))), ((int)(((byte)(240)))));
            this.clearProfInputButton.FlatAppearance.BorderSize = 0;
            this.clearProfInputButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.clearProfInputButton.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            this.clearProfInputButton.Image = ((System.Drawing.Image)(resources.GetObject("clearProfInputButton.Image")));
            this.clearProfInputButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.clearProfInputButton.Location = new System.Drawing.Point(18, 20);
            this.clearProfInputButton.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.clearProfInputButton.Name = "clearProfInputButton";
            this.clearProfInputButton.Size = new System.Drawing.Size(199, 60);
            this.clearProfInputButton.TabIndex = 56;
            this.clearProfInputButton.Text = "Clear all input boxes";
            this.clearProfInputButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.clearProfInputButton.UseVisualStyleBackColor = false;
            this.clearProfInputButton.Click += new System.EventHandler(this.ClearProfInputButton_Click);
            this.clearProfInputButton.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseDown);
            this.clearProfInputButton.MouseEnter += new System.EventHandler(this.ProfessorButton_MouseEnter);
            this.clearProfInputButton.MouseLeave += new System.EventHandler(this.ProfessorButton_MouseLeave);
            this.clearProfInputButton.MouseMove += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseMove);
            // 
            // searchSubjectProfLabel
            // 
            this.searchSubjectProfLabel.AutoSize = true;
            this.searchSubjectProfLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.searchSubjectProfLabel.Location = new System.Drawing.Point(522, 166);
            this.searchSubjectProfLabel.Name = "searchSubjectProfLabel";
            this.searchSubjectProfLabel.Size = new System.Drawing.Size(143, 20);
            this.searchSubjectProfLabel.TabIndex = 55;
            this.searchSubjectProfLabel.Text = "By Professor Section";
            // 
            // searchProfSection
            // 
            this.searchProfSection.BackColor = System.Drawing.SystemColors.Window;
            this.searchProfSection.BorderColor = System.Drawing.Color.Gray;
            this.searchProfSection.BorderFocusColor = System.Drawing.Color.CornflowerBlue;
            this.searchProfSection.BorderRadius = 10;
            this.searchProfSection.BorderSize = 2;
            this.searchProfSection.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.searchProfSection.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.searchProfSection.Location = new System.Drawing.Point(427, 193);
            this.searchProfSection.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.searchProfSection.Multiline = false;
            this.searchProfSection.Name = "searchProfSection";
            this.searchProfSection.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.searchProfSection.PasswordChar = false;
            this.searchProfSection.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.searchProfSection.PlaceholderText = "";
            this.searchProfSection.RemoveNewline = false;
            this.searchProfSection.Size = new System.Drawing.Size(311, 32);
            this.searchProfSection.TabIndex = 54;
            this.searchProfSection.Texts = "";
            this.searchProfSection.UnderlinedStyle = false;
            // 
            // profCourseSearchLabel
            // 
            this.profCourseSearchLabel.AutoSize = true;
            this.profCourseSearchLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.profCourseSearchLabel.Location = new System.Drawing.Point(700, 90);
            this.profCourseSearchLabel.Name = "profCourseSearchLabel";
            this.profCourseSearchLabel.Size = new System.Drawing.Size(139, 20);
            this.profCourseSearchLabel.TabIndex = 53;
            this.profCourseSearchLabel.Text = "By Professor Course";
            // 
            // searchCourse
            // 
            this.searchCourse.BackColor = System.Drawing.SystemColors.Window;
            this.searchCourse.BorderColor = System.Drawing.Color.Gray;
            this.searchCourse.BorderFocusColor = System.Drawing.Color.CornflowerBlue;
            this.searchCourse.BorderRadius = 10;
            this.searchCourse.BorderSize = 2;
            this.searchCourse.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.searchCourse.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.searchCourse.Location = new System.Drawing.Point(610, 117);
            this.searchCourse.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.searchCourse.Multiline = false;
            this.searchCourse.Name = "searchCourse";
            this.searchCourse.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.searchCourse.PasswordChar = false;
            this.searchCourse.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.searchCourse.PlaceholderText = "";
            this.searchCourse.RemoveNewline = false;
            this.searchCourse.Size = new System.Drawing.Size(310, 32);
            this.searchCourse.TabIndex = 52;
            this.searchCourse.Texts = "";
            this.searchCourse.UnderlinedStyle = false;
            // 
            // byProfDepLabel
            // 
            this.byProfDepLabel.AutoSize = true;
            this.byProfDepLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.byProfDepLabel.Location = new System.Drawing.Point(328, 90);
            this.byProfDepLabel.Name = "byProfDepLabel";
            this.byProfDepLabel.Size = new System.Drawing.Size(174, 20);
            this.byProfDepLabel.TabIndex = 51;
            this.byProfDepLabel.Text = "By Professor Department";
            // 
            // byProfSubLabel
            // 
            this.byProfSubLabel.AutoSize = true;
            this.byProfSubLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.byProfSubLabel.Location = new System.Drawing.Point(697, 19);
            this.byProfSubLabel.Name = "byProfSubLabel";
            this.byProfSubLabel.Size = new System.Drawing.Size(149, 20);
            this.byProfSubLabel.TabIndex = 50;
            this.byProfSubLabel.Text = "By Professor Subjects";
            // 
            // byNameLabel
            // 
            this.byNameLabel.AutoSize = true;
            this.byNameLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.byNameLabel.Location = new System.Drawing.Point(352, 19);
            this.byNameLabel.Name = "byNameLabel";
            this.byNameLabel.Size = new System.Drawing.Size(134, 20);
            this.byNameLabel.TabIndex = 49;
            this.byNameLabel.Text = "By Professor Name";
            // 
            // searchModeButton
            // 
            this.searchModeButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(239)))), ((int)(((byte)(240)))));
            this.searchModeButton.FlatAppearance.BorderSize = 0;
            this.searchModeButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.searchModeButton.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            this.searchModeButton.Image = ((System.Drawing.Image)(resources.GetObject("searchModeButton.Image")));
            this.searchModeButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.searchModeButton.Location = new System.Drawing.Point(25, 94);
            this.searchModeButton.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.searchModeButton.Name = "searchModeButton";
            this.searchModeButton.Size = new System.Drawing.Size(186, 60);
            this.searchModeButton.TabIndex = 47;
            this.searchModeButton.Text = "Search professor";
            this.searchModeButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.searchModeButton.UseVisualStyleBackColor = false;
            this.searchModeButton.Click += new System.EventHandler(this.SearchModeButton_Click);
            this.searchModeButton.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseDown);
            this.searchModeButton.MouseEnter += new System.EventHandler(this.ProfessorButton_MouseEnter);
            this.searchModeButton.MouseLeave += new System.EventHandler(this.ProfessorButton_MouseLeave);
            this.searchModeButton.MouseMove += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseMove);
            // 
            // searchName
            // 
            this.searchName.BackColor = System.Drawing.SystemColors.Window;
            this.searchName.BorderColor = System.Drawing.Color.Gray;
            this.searchName.BorderFocusColor = System.Drawing.Color.CornflowerBlue;
            this.searchName.BorderRadius = 10;
            this.searchName.BorderSize = 2;
            this.searchName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.searchName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.searchName.Location = new System.Drawing.Point(253, 46);
            this.searchName.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.searchName.Multiline = false;
            this.searchName.Name = "searchName";
            this.searchName.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.searchName.PasswordChar = false;
            this.searchName.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.searchName.PlaceholderText = "";
            this.searchName.RemoveNewline = false;
            this.searchName.Size = new System.Drawing.Size(311, 32);
            this.searchName.TabIndex = 37;
            this.searchName.Texts = "";
            this.searchName.UnderlinedStyle = false;
            // 
            // searchSubject
            // 
            this.searchSubject.BackColor = System.Drawing.SystemColors.Window;
            this.searchSubject.BorderColor = System.Drawing.Color.Gray;
            this.searchSubject.BorderFocusColor = System.Drawing.Color.CornflowerBlue;
            this.searchSubject.BorderRadius = 10;
            this.searchSubject.BorderSize = 2;
            this.searchSubject.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.searchSubject.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.searchSubject.Location = new System.Drawing.Point(610, 46);
            this.searchSubject.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.searchSubject.Multiline = false;
            this.searchSubject.Name = "searchSubject";
            this.searchSubject.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.searchSubject.PasswordChar = false;
            this.searchSubject.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.searchSubject.PlaceholderText = "";
            this.searchSubject.RemoveNewline = false;
            this.searchSubject.Size = new System.Drawing.Size(310, 32);
            this.searchSubject.TabIndex = 38;
            this.searchSubject.Texts = "";
            this.searchSubject.UnderlinedStyle = false;
            // 
            // professorTable
            // 
            this.professorTable.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.professorTable.Location = new System.Drawing.Point(19, 243);
            this.professorTable.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.professorTable.Name = "professorTable";
            this.professorTable.Size = new System.Drawing.Size(902, 377);
            this.professorTable.TabIndex = 48;
            this.professorTable.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.ProfessorTable_CellContentClick);
            // 
            // searchDepartment
            // 
            this.searchDepartment.BackColor = System.Drawing.SystemColors.Window;
            this.searchDepartment.BorderColor = System.Drawing.Color.Gray;
            this.searchDepartment.BorderFocusColor = System.Drawing.Color.CornflowerBlue;
            this.searchDepartment.BorderRadius = 10;
            this.searchDepartment.BorderSize = 2;
            this.searchDepartment.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.searchDepartment.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.searchDepartment.Location = new System.Drawing.Point(253, 117);
            this.searchDepartment.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.searchDepartment.Multiline = false;
            this.searchDepartment.Name = "searchDepartment";
            this.searchDepartment.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.searchDepartment.PasswordChar = false;
            this.searchDepartment.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.searchDepartment.PlaceholderText = "";
            this.searchDepartment.RemoveNewline = false;
            this.searchDepartment.Size = new System.Drawing.Size(311, 32);
            this.searchDepartment.TabIndex = 39;
            this.searchDepartment.Texts = "";
            this.searchDepartment.UnderlinedStyle = false;
            // 
            // viewProfStatsButton
            // 
            this.viewProfStatsButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(239)))), ((int)(((byte)(240)))));
            this.viewProfStatsButton.FlatAppearance.BorderSize = 0;
            this.viewProfStatsButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.viewProfStatsButton.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            this.viewProfStatsButton.Image = ((System.Drawing.Image)(resources.GetObject("viewProfStatsButton.Image")));
            this.viewProfStatsButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.viewProfStatsButton.Location = new System.Drawing.Point(21, 166);
            this.viewProfStatsButton.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.viewProfStatsButton.Name = "viewProfStatsButton";
            this.viewProfStatsButton.Size = new System.Drawing.Size(195, 63);
            this.viewProfStatsButton.TabIndex = 25;
            this.viewProfStatsButton.Text = "Professor statistics";
            this.viewProfStatsButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.viewProfStatsButton.UseVisualStyleBackColor = false;
            this.viewProfStatsButton.Click += new System.EventHandler(this.ViewProfStatsButton_Click);
            this.viewProfStatsButton.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseDown);
            this.viewProfStatsButton.MouseEnter += new System.EventHandler(this.ProfessorButton_MouseEnter);
            this.viewProfStatsButton.MouseLeave += new System.EventHandler(this.ProfessorButton_MouseLeave);
            this.viewProfStatsButton.MouseMove += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseMove);
            // 
            // questionFormPanel
            // 
            this.questionFormPanel.AutoScroll = true;
            this.questionFormPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(239)))), ((int)(((byte)(240)))));
            this.questionFormPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.questionFormPanel.Controls.Add(this.firstCommentPanel);
            this.questionFormPanel.Controls.Add(this.secondCommentPanel);
            this.questionFormPanel.Controls.Add(this.questionFormButtonsPanel);
            this.questionFormPanel.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.questionFormPanel.Location = new System.Drawing.Point(4, 239);
            this.questionFormPanel.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.questionFormPanel.Name = "questionFormPanel";
            this.questionFormPanel.Size = new System.Drawing.Size(848, 372);
            this.questionFormPanel.TabIndex = 50;
            this.questionFormPanel.WrapContents = false;
            // 
            // firstCommentPanel
            // 
            this.firstCommentPanel.ColumnCount = 1;
            this.firstCommentPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.firstCommentPanel.Controls.Add(this.comment1Box, 0, 1);
            this.firstCommentPanel.Controls.Add(this.comment1Label, 0, 0);
            this.firstCommentPanel.Location = new System.Drawing.Point(160, 10);
            this.firstCommentPanel.Margin = new System.Windows.Forms.Padding(160, 10, 3, 3);
            this.firstCommentPanel.Name = "firstCommentPanel";
            this.firstCommentPanel.RowCount = 2;
            this.firstCommentPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.firstCommentPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.firstCommentPanel.Size = new System.Drawing.Size(495, 255);
            this.firstCommentPanel.TabIndex = 5;
            this.firstCommentPanel.DoubleClick += new System.EventHandler(this.CommentPanel_DoubleClick);
            // 
            // comment1Box
            // 
            this.comment1Box.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.comment1Box.BackColor = System.Drawing.SystemColors.Window;
            this.comment1Box.BorderColor = System.Drawing.Color.Gray;
            this.comment1Box.BorderFocusColor = System.Drawing.Color.CornflowerBlue;
            this.comment1Box.BorderRadius = 10;
            this.comment1Box.BorderSize = 2;
            this.comment1Box.Font = new System.Drawing.Font("Segoe UI", 10.25F);
            this.comment1Box.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.comment1Box.Location = new System.Drawing.Point(11, 24);
            this.comment1Box.Margin = new System.Windows.Forms.Padding(5, 5, 5, 2);
            this.comment1Box.Multiline = true;
            this.comment1Box.Name = "comment1Box";
            this.comment1Box.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.comment1Box.PasswordChar = false;
            this.comment1Box.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.comment1Box.PlaceholderText = "";
            this.comment1Box.RemoveNewline = false;
            this.comment1Box.Size = new System.Drawing.Size(473, 228);
            this.comment1Box.TabIndex = 4;
            this.comment1Box.Texts = "";
            this.comment1Box.UnderlinedStyle = false;
            // 
            // comment1Label
            // 
            this.comment1Label.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.comment1Label.AutoSize = true;
            this.comment1Label.Font = new System.Drawing.Font("Segoe UI", 10.25F);
            this.comment1Label.Location = new System.Drawing.Point(92, 0);
            this.comment1Label.Name = "comment1Label";
            this.comment1Label.Size = new System.Drawing.Size(311, 19);
            this.comment1Label.TabIndex = 3;
            this.comment1Label.Text = "What do you like the most about your professor?";
            // 
            // secondCommentPanel
            // 
            this.secondCommentPanel.ColumnCount = 1;
            this.secondCommentPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.secondCommentPanel.Controls.Add(this.comment2Box, 0, 1);
            this.secondCommentPanel.Controls.Add(this.comment2Label, 0, 0);
            this.secondCommentPanel.Location = new System.Drawing.Point(160, 278);
            this.secondCommentPanel.Margin = new System.Windows.Forms.Padding(160, 10, 3, 3);
            this.secondCommentPanel.Name = "secondCommentPanel";
            this.secondCommentPanel.RowCount = 2;
            this.secondCommentPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.secondCommentPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.secondCommentPanel.Size = new System.Drawing.Size(495, 254);
            this.secondCommentPanel.TabIndex = 6;
            this.secondCommentPanel.DoubleClick += new System.EventHandler(this.CommentPanel_DoubleClick);
            // 
            // comment2Box
            // 
            this.comment2Box.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.comment2Box.BackColor = System.Drawing.SystemColors.Window;
            this.comment2Box.BorderColor = System.Drawing.Color.Gray;
            this.comment2Box.BorderFocusColor = System.Drawing.Color.CornflowerBlue;
            this.comment2Box.BorderRadius = 10;
            this.comment2Box.BorderSize = 2;
            this.comment2Box.Font = new System.Drawing.Font("Segoe UI", 10.25F);
            this.comment2Box.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.comment2Box.Location = new System.Drawing.Point(11, 24);
            this.comment2Box.Margin = new System.Windows.Forms.Padding(5, 5, 5, 2);
            this.comment2Box.Multiline = true;
            this.comment2Box.Name = "comment2Box";
            this.comment2Box.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.comment2Box.PasswordChar = false;
            this.comment2Box.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.comment2Box.PlaceholderText = "";
            this.comment2Box.RemoveNewline = false;
            this.comment2Box.Size = new System.Drawing.Size(473, 228);
            this.comment2Box.TabIndex = 4;
            this.comment2Box.Texts = "";
            this.comment2Box.UnderlinedStyle = false;
            // 
            // comment2Label
            // 
            this.comment2Label.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.comment2Label.AutoSize = true;
            this.comment2Label.Font = new System.Drawing.Font("Segoe UI", 10.25F);
            this.comment2Label.Location = new System.Drawing.Point(109, 0);
            this.comment2Label.Name = "comment2Label";
            this.comment2Label.Size = new System.Drawing.Size(277, 19);
            this.comment2Label.TabIndex = 3;
            this.comment2Label.Text = "Any additional comments for the professor?";
            // 
            // questionFormButtonsPanel
            // 
            this.questionFormButtonsPanel.Controls.Add(this.closeFormButton);
            this.questionFormButtonsPanel.Controls.Add(this.submitFormButton);
            this.questionFormButtonsPanel.Location = new System.Drawing.Point(3, 538);
            this.questionFormButtonsPanel.Name = "questionFormButtonsPanel";
            this.questionFormButtonsPanel.Size = new System.Drawing.Size(798, 85);
            this.questionFormButtonsPanel.TabIndex = 4;
            // 
            // closeFormButton
            // 
            this.closeFormButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(239)))), ((int)(((byte)(240)))));
            this.closeFormButton.Enabled = false;
            this.closeFormButton.Image = ((System.Drawing.Image)(resources.GetObject("closeFormButton.Image")));
            this.closeFormButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.closeFormButton.Location = new System.Drawing.Point(604, 13);
            this.closeFormButton.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.closeFormButton.Name = "closeFormButton";
            this.closeFormButton.Size = new System.Drawing.Size(137, 58);
            this.closeFormButton.TabIndex = 59;
            this.closeFormButton.Text = "Close form";
            this.closeFormButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.closeFormButton.UseVisualStyleBackColor = false;
            this.closeFormButton.Click += new System.EventHandler(this.CloseFormButton_Click);
            this.closeFormButton.Paint += new System.Windows.Forms.PaintEventHandler(this.RoundedButton_Convert);
            this.closeFormButton.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseDown);
            this.closeFormButton.MouseEnter += new System.EventHandler(this.ProfessorButton_MouseEnter);
            this.closeFormButton.MouseLeave += new System.EventHandler(this.ProfessorButton_MouseLeave);
            this.closeFormButton.MouseMove += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseMove);
            // 
            // submitFormButton
            // 
            this.submitFormButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(239)))), ((int)(((byte)(240)))));
            this.submitFormButton.Enabled = false;
            this.submitFormButton.Image = ((System.Drawing.Image)(resources.GetObject("submitFormButton.Image")));
            this.submitFormButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.submitFormButton.Location = new System.Drawing.Point(57, 13);
            this.submitFormButton.Name = "submitFormButton";
            this.submitFormButton.Size = new System.Drawing.Size(179, 58);
            this.submitFormButton.TabIndex = 58;
            this.submitFormButton.Text = "Submit Feedback";
            this.submitFormButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.submitFormButton.UseVisualStyleBackColor = false;
            this.submitFormButton.Click += new System.EventHandler(this.SubmitFormButton_Click);
            this.submitFormButton.Paint += new System.Windows.Forms.PaintEventHandler(this.RoundedButton_Convert);
            this.submitFormButton.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseDown);
            this.submitFormButton.MouseEnter += new System.EventHandler(this.ProfessorButton_MouseEnter);
            this.submitFormButton.MouseLeave += new System.EventHandler(this.ProfessorButton_MouseLeave);
            this.submitFormButton.MouseMove += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseMove);
            // 
            // manageFeedbacksButton
            // 
            this.manageFeedbacksButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(239)))), ((int)(((byte)(240)))));
            this.manageFeedbacksButton.FlatAppearance.BorderSize = 0;
            this.manageFeedbacksButton.Font = new System.Drawing.Font("Segoe UI", 10.25F);
            this.manageFeedbacksButton.Image = ((System.Drawing.Image)(resources.GetObject("manageFeedbacksButton.Image")));
            this.manageFeedbacksButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.manageFeedbacksButton.Location = new System.Drawing.Point(14, 226);
            this.manageFeedbacksButton.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.manageFeedbacksButton.Name = "manageFeedbacksButton";
            this.manageFeedbacksButton.Size = new System.Drawing.Size(179, 57);
            this.manageFeedbacksButton.TabIndex = 51;
            this.manageFeedbacksButton.Text = "Feedback Data";
            this.manageFeedbacksButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.manageFeedbacksButton.UseVisualStyleBackColor = false;
            this.manageFeedbacksButton.Click += new System.EventHandler(this.ManageFeedbacksButton_Click);
            this.manageFeedbacksButton.Paint += new System.Windows.Forms.PaintEventHandler(this.RoundedButton_Convert);
            this.manageFeedbacksButton.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseDown);
            this.manageFeedbacksButton.MouseEnter += new System.EventHandler(this.ProfessorButton_MouseEnter);
            this.manageFeedbacksButton.MouseLeave += new System.EventHandler(this.ProfessorButton_MouseLeave);
            this.manageFeedbacksButton.MouseMove += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseMove);
            // 
            // professorFeedbackButton
            // 
            this.professorFeedbackButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(239)))), ((int)(((byte)(240)))));
            this.professorFeedbackButton.FlatAppearance.BorderSize = 0;
            this.professorFeedbackButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.professorFeedbackButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.25F);
            this.professorFeedbackButton.Image = ((System.Drawing.Image)(resources.GetObject("professorFeedbackButton.Image")));
            this.professorFeedbackButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.professorFeedbackButton.Location = new System.Drawing.Point(546, 543);
            this.professorFeedbackButton.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.professorFeedbackButton.Name = "professorFeedbackButton";
            this.professorFeedbackButton.Size = new System.Drawing.Size(209, 52);
            this.professorFeedbackButton.TabIndex = 54;
            this.professorFeedbackButton.Text = "Professor Feedback";
            this.professorFeedbackButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.professorFeedbackButton.UseVisualStyleBackColor = false;
            this.professorFeedbackButton.Click += new System.EventHandler(this.ProfessorFeedbackButton_Click);
            this.professorFeedbackButton.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseDown);
            this.professorFeedbackButton.MouseEnter += new System.EventHandler(this.ProfessorButton_MouseEnter);
            this.professorFeedbackButton.MouseLeave += new System.EventHandler(this.ProfessorButton_MouseLeave);
            this.professorFeedbackButton.MouseMove += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseMove);
            // 
            // studentFeedbackButton
            // 
            this.studentFeedbackButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(239)))), ((int)(((byte)(240)))));
            this.studentFeedbackButton.FlatAppearance.BorderSize = 0;
            this.studentFeedbackButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.studentFeedbackButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.25F);
            this.studentFeedbackButton.Image = ((System.Drawing.Image)(resources.GetObject("studentFeedbackButton.Image")));
            this.studentFeedbackButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.studentFeedbackButton.Location = new System.Drawing.Point(179, 543);
            this.studentFeedbackButton.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.studentFeedbackButton.Name = "studentFeedbackButton";
            this.studentFeedbackButton.Size = new System.Drawing.Size(195, 52);
            this.studentFeedbackButton.TabIndex = 53;
            this.studentFeedbackButton.Text = "Student Feedback";
            this.studentFeedbackButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.studentFeedbackButton.UseVisualStyleBackColor = false;
            this.studentFeedbackButton.Click += new System.EventHandler(this.StudentFeedbackButton_Click);
            this.studentFeedbackButton.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseDown);
            this.studentFeedbackButton.MouseEnter += new System.EventHandler(this.ProfessorButton_MouseEnter);
            this.studentFeedbackButton.MouseLeave += new System.EventHandler(this.ProfessorButton_MouseLeave);
            this.studentFeedbackButton.MouseMove += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseMove);
            // 
            // exitProgramButton
            // 
            this.exitProgramButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(239)))), ((int)(((byte)(240)))));
            this.exitProgramButton.FlatAppearance.BorderSize = 0;
            this.exitProgramButton.Font = new System.Drawing.Font("Segoe UI", 10.25F);
            this.exitProgramButton.Image = ((System.Drawing.Image)(resources.GetObject("exitProgramButton.Image")));
            this.exitProgramButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.exitProgramButton.Location = new System.Drawing.Point(12, 540);
            this.exitProgramButton.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.exitProgramButton.Name = "exitProgramButton";
            this.exitProgramButton.Size = new System.Drawing.Size(181, 58);
            this.exitProgramButton.TabIndex = 56;
            this.exitProgramButton.Text = "Exit program";
            this.exitProgramButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.exitProgramButton.UseVisualStyleBackColor = false;
            this.exitProgramButton.Click += new System.EventHandler(this.ExitProgramButton_Click);
            this.exitProgramButton.Paint += new System.Windows.Forms.PaintEventHandler(this.RoundedButton_Convert);
            this.exitProgramButton.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseDown);
            this.exitProgramButton.MouseEnter += new System.EventHandler(this.ProfessorButton_MouseEnter);
            this.exitProgramButton.MouseLeave += new System.EventHandler(this.ProfessorButton_MouseLeave);
            this.exitProgramButton.MouseMove += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseMove);
            // 
            // studentsFeedbackPanel
            // 
            this.studentsFeedbackPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(239)))), ((int)(((byte)(240)))));
            this.studentsFeedbackPanel.Controls.Add(this.professorsFeedbackSearch);
            this.studentsFeedbackPanel.Controls.Add(this.studentsFeedbackSearch);
            this.studentsFeedbackPanel.Controls.Add(this.viewDataLabel);
            this.studentsFeedbackPanel.Controls.Add(this.searchFeedbackButton);
            this.studentsFeedbackPanel.Controls.Add(this.viewArchivedData);
            this.studentsFeedbackPanel.Controls.Add(this.viewCurrentData);
            this.studentsFeedbackPanel.Controls.Add(this.feedbackTable);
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
            this.professorsFeedbackSearch.Controls.Add(this.profSubTarget);
            this.professorsFeedbackSearch.Controls.Add(this.feedbackSubLabel);
            this.professorsFeedbackSearch.Controls.Add(this.feedbackSchoolYearLabel);
            this.professorsFeedbackSearch.Controls.Add(this.feedbackSemLabel);
            this.professorsFeedbackSearch.Controls.Add(this.feedbackProfessorNameLabel);
            this.professorsFeedbackSearch.Controls.Add(this.semesterTarget);
            this.professorsFeedbackSearch.Controls.Add(this.profNameTarget);
            this.professorsFeedbackSearch.Controls.Add(this.profSYTarget);
            this.professorsFeedbackSearch.Location = new System.Drawing.Point(309, 61);
            this.professorsFeedbackSearch.Name = "professorsFeedbackSearch";
            this.professorsFeedbackSearch.Size = new System.Drawing.Size(596, 101);
            this.professorsFeedbackSearch.TabIndex = 61;
            this.professorsFeedbackSearch.Visible = false;
            // 
            // profSubTarget
            // 
            this.profSubTarget.BackColor = System.Drawing.SystemColors.Window;
            this.profSubTarget.BorderColor = System.Drawing.Color.Gray;
            this.profSubTarget.BorderFocusColor = System.Drawing.Color.CornflowerBlue;
            this.profSubTarget.BorderRadius = 10;
            this.profSubTarget.BorderSize = 2;
            this.profSubTarget.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.profSubTarget.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.profSubTarget.Location = new System.Drawing.Point(454, 54);
            this.profSubTarget.Margin = new System.Windows.Forms.Padding(4);
            this.profSubTarget.Multiline = false;
            this.profSubTarget.Name = "profSubTarget";
            this.profSubTarget.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.profSubTarget.PasswordChar = false;
            this.profSubTarget.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.profSubTarget.PlaceholderText = "";
            this.profSubTarget.RemoveNewline = false;
            this.profSubTarget.Size = new System.Drawing.Size(124, 31);
            this.profSubTarget.TabIndex = 75;
            this.profSubTarget.Texts = "";
            this.profSubTarget.UnderlinedStyle = false;
            // 
            // feedbackSubLabel
            // 
            this.feedbackSubLabel.AutoSize = true;
            this.feedbackSubLabel.Location = new System.Drawing.Point(382, 60);
            this.feedbackSubLabel.Name = "feedbackSubLabel";
            this.feedbackSubLabel.Size = new System.Drawing.Size(71, 19);
            this.feedbackSubLabel.TabIndex = 74;
            this.feedbackSubLabel.Text = "By subject";
            // 
            // feedbackSchoolYearLabel
            // 
            this.feedbackSchoolYearLabel.AutoSize = true;
            this.feedbackSchoolYearLabel.Location = new System.Drawing.Point(358, 15);
            this.feedbackSchoolYearLabel.Name = "feedbackSchoolYearLabel";
            this.feedbackSchoolYearLabel.Size = new System.Drawing.Size(97, 19);
            this.feedbackSchoolYearLabel.TabIndex = 73;
            this.feedbackSchoolYearLabel.Text = "By school year";
            // 
            // feedbackSemLabel
            // 
            this.feedbackSemLabel.AutoSize = true;
            this.feedbackSemLabel.Location = new System.Drawing.Point(73, 59);
            this.feedbackSemLabel.Name = "feedbackSemLabel";
            this.feedbackSemLabel.Size = new System.Drawing.Size(83, 19);
            this.feedbackSemLabel.TabIndex = 72;
            this.feedbackSemLabel.Text = "By semester";
            // 
            // feedbackProfessorNameLabel
            // 
            this.feedbackProfessorNameLabel.AutoSize = true;
            this.feedbackProfessorNameLabel.Location = new System.Drawing.Point(32, 15);
            this.feedbackProfessorNameLabel.Name = "feedbackProfessorNameLabel";
            this.feedbackProfessorNameLabel.Size = new System.Drawing.Size(123, 19);
            this.feedbackProfessorNameLabel.TabIndex = 71;
            this.feedbackProfessorNameLabel.Text = "By professor name";
            // 
            // semesterTarget
            // 
            this.semesterTarget.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.semesterTarget.FormattingEnabled = true;
            this.semesterTarget.Items.AddRange(new object[] {
            "1st Semester",
            "2nd Semester",
            "All Semester"});
            this.semesterTarget.Location = new System.Drawing.Point(159, 56);
            this.semesterTarget.Name = "semesterTarget";
            this.semesterTarget.Size = new System.Drawing.Size(153, 27);
            this.semesterTarget.TabIndex = 69;
            // 
            // profNameTarget
            // 
            this.profNameTarget.BackColor = System.Drawing.SystemColors.Window;
            this.profNameTarget.BorderColor = System.Drawing.Color.Gray;
            this.profNameTarget.BorderFocusColor = System.Drawing.Color.CornflowerBlue;
            this.profNameTarget.BorderRadius = 10;
            this.profNameTarget.BorderSize = 2;
            this.profNameTarget.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.profNameTarget.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.profNameTarget.Location = new System.Drawing.Point(156, 9);
            this.profNameTarget.Margin = new System.Windows.Forms.Padding(4);
            this.profNameTarget.Multiline = false;
            this.profNameTarget.Name = "profNameTarget";
            this.profNameTarget.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.profNameTarget.PasswordChar = false;
            this.profNameTarget.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.profNameTarget.PlaceholderText = "";
            this.profNameTarget.RemoveNewline = false;
            this.profNameTarget.Size = new System.Drawing.Size(156, 31);
            this.profNameTarget.TabIndex = 61;
            this.profNameTarget.Texts = "";
            this.profNameTarget.UnderlinedStyle = false;
            // 
            // profSYTarget
            // 
            this.profSYTarget.BackColor = System.Drawing.SystemColors.Window;
            this.profSYTarget.BorderColor = System.Drawing.Color.Gray;
            this.profSYTarget.BorderFocusColor = System.Drawing.Color.CornflowerBlue;
            this.profSYTarget.BorderRadius = 10;
            this.profSYTarget.BorderSize = 2;
            this.profSYTarget.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.profSYTarget.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.profSYTarget.Location = new System.Drawing.Point(454, 9);
            this.profSYTarget.Margin = new System.Windows.Forms.Padding(4);
            this.profSYTarget.Multiline = false;
            this.profSYTarget.Name = "profSYTarget";
            this.profSYTarget.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.profSYTarget.PasswordChar = false;
            this.profSYTarget.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.profSYTarget.PlaceholderText = "";
            this.profSYTarget.RemoveNewline = false;
            this.profSYTarget.Size = new System.Drawing.Size(124, 31);
            this.profSYTarget.TabIndex = 63;
            this.profSYTarget.Texts = "";
            this.profSYTarget.UnderlinedStyle = false;
            // 
            // studentsFeedbackSearch
            // 
            this.studentsFeedbackSearch.Controls.Add(this.feedbackProfNameLabel);
            this.studentsFeedbackSearch.Controls.Add(this.feedbackSectionLabel);
            this.studentsFeedbackSearch.Controls.Add(this.feedbackSemesterLabel);
            this.studentsFeedbackSearch.Controls.Add(this.feedbackYearLabel);
            this.studentsFeedbackSearch.Controls.Add(this.feedbackSchoolYrLabel);
            this.studentsFeedbackSearch.Controls.Add(this.feedbackCourseLabel);
            this.studentsFeedbackSearch.Controls.Add(this.currentYearLevel);
            this.studentsFeedbackSearch.Controls.Add(this.currentSemester);
            this.studentsFeedbackSearch.Controls.Add(this.studentSYTarget);
            this.studentsFeedbackSearch.Controls.Add(this.studentProfNameTarget);
            this.studentsFeedbackSearch.Controls.Add(this.studentSectTarget);
            this.studentsFeedbackSearch.Controls.Add(this.studentCourseTarget);
            this.studentsFeedbackSearch.Location = new System.Drawing.Point(335, 23);
            this.studentsFeedbackSearch.Name = "studentsFeedbackSearch";
            this.studentsFeedbackSearch.Size = new System.Drawing.Size(567, 160);
            this.studentsFeedbackSearch.TabIndex = 60;
            // 
            // feedbackProfNameLabel
            // 
            this.feedbackProfNameLabel.AutoSize = true;
            this.feedbackProfNameLabel.Location = new System.Drawing.Point(351, 99);
            this.feedbackProfNameLabel.Name = "feedbackProfNameLabel";
            this.feedbackProfNameLabel.Size = new System.Drawing.Size(123, 19);
            this.feedbackProfNameLabel.TabIndex = 19;
            this.feedbackProfNameLabel.Text = "By professor name";
            // 
            // feedbackSectionLabel
            // 
            this.feedbackSectionLabel.AutoSize = true;
            this.feedbackSectionLabel.Location = new System.Drawing.Point(351, 19);
            this.feedbackSectionLabel.Name = "feedbackSectionLabel";
            this.feedbackSectionLabel.Size = new System.Drawing.Size(71, 19);
            this.feedbackSectionLabel.TabIndex = 18;
            this.feedbackSectionLabel.Text = "By section";
            // 
            // feedbackSemesterLabel
            // 
            this.feedbackSemesterLabel.AutoSize = true;
            this.feedbackSemesterLabel.Location = new System.Drawing.Point(192, 98);
            this.feedbackSemesterLabel.Name = "feedbackSemesterLabel";
            this.feedbackSemesterLabel.Size = new System.Drawing.Size(83, 19);
            this.feedbackSemesterLabel.TabIndex = 17;
            this.feedbackSemesterLabel.Text = "By semester";
            this.feedbackSemesterLabel.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // feedbackYearLabel
            // 
            this.feedbackYearLabel.AutoSize = true;
            this.feedbackYearLabel.Location = new System.Drawing.Point(192, 17);
            this.feedbackYearLabel.Name = "feedbackYearLabel";
            this.feedbackYearLabel.Size = new System.Drawing.Size(85, 19);
            this.feedbackYearLabel.TabIndex = 16;
            this.feedbackYearLabel.Text = "By year level";
            // 
            // feedbackSchoolYrLabel
            // 
            this.feedbackSchoolYrLabel.AutoSize = true;
            this.feedbackSchoolYrLabel.Location = new System.Drawing.Point(19, 98);
            this.feedbackSchoolYrLabel.Name = "feedbackSchoolYrLabel";
            this.feedbackSchoolYrLabel.Size = new System.Drawing.Size(97, 19);
            this.feedbackSchoolYrLabel.TabIndex = 15;
            this.feedbackSchoolYrLabel.Text = "By school year";
            // 
            // feedbackCourseLabel
            // 
            this.feedbackCourseLabel.AutoSize = true;
            this.feedbackCourseLabel.Location = new System.Drawing.Point(19, 18);
            this.feedbackCourseLabel.Name = "feedbackCourseLabel";
            this.feedbackCourseLabel.Size = new System.Drawing.Size(68, 19);
            this.feedbackCourseLabel.TabIndex = 14;
            this.feedbackCourseLabel.Text = "By course";
            this.feedbackCourseLabel.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // currentYearLevel
            // 
            this.currentYearLevel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.currentYearLevel.FormattingEnabled = true;
            this.currentYearLevel.Items.AddRange(new object[] {
            "1st Year",
            "2nd Year",
            "3rd Year",
            "4th Year",
            "All Year"});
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
            "2nd Semester",
            "All Semester"});
            this.currentSemester.Location = new System.Drawing.Point(189, 121);
            this.currentSemester.Name = "currentSemester";
            this.currentSemester.Size = new System.Drawing.Size(111, 27);
            this.currentSemester.TabIndex = 12;
            // 
            // studentSYTarget
            // 
            this.studentSYTarget.BackColor = System.Drawing.SystemColors.Window;
            this.studentSYTarget.BorderColor = System.Drawing.Color.Gray;
            this.studentSYTarget.BorderFocusColor = System.Drawing.Color.CornflowerBlue;
            this.studentSYTarget.BorderRadius = 10;
            this.studentSYTarget.BorderSize = 2;
            this.studentSYTarget.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.studentSYTarget.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.studentSYTarget.Location = new System.Drawing.Point(12, 121);
            this.studentSYTarget.Margin = new System.Windows.Forms.Padding(4);
            this.studentSYTarget.Multiline = false;
            this.studentSYTarget.Name = "studentSYTarget";
            this.studentSYTarget.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.studentSYTarget.PasswordChar = false;
            this.studentSYTarget.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.studentSYTarget.PlaceholderText = "";
            this.studentSYTarget.RemoveNewline = false;
            this.studentSYTarget.Size = new System.Drawing.Size(116, 31);
            this.studentSYTarget.TabIndex = 5;
            this.studentSYTarget.Texts = "";
            this.studentSYTarget.UnderlinedStyle = false;
            // 
            // studentProfNameTarget
            // 
            this.studentProfNameTarget.BackColor = System.Drawing.SystemColors.Window;
            this.studentProfNameTarget.BorderColor = System.Drawing.Color.Gray;
            this.studentProfNameTarget.BorderFocusColor = System.Drawing.Color.CornflowerBlue;
            this.studentProfNameTarget.BorderRadius = 10;
            this.studentProfNameTarget.BorderSize = 2;
            this.studentProfNameTarget.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.studentProfNameTarget.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.studentProfNameTarget.Location = new System.Drawing.Point(346, 121);
            this.studentProfNameTarget.Margin = new System.Windows.Forms.Padding(4);
            this.studentProfNameTarget.Multiline = false;
            this.studentProfNameTarget.Name = "studentProfNameTarget";
            this.studentProfNameTarget.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.studentProfNameTarget.PasswordChar = false;
            this.studentProfNameTarget.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.studentProfNameTarget.PlaceholderText = "";
            this.studentProfNameTarget.RemoveNewline = false;
            this.studentProfNameTarget.Size = new System.Drawing.Size(206, 31);
            this.studentProfNameTarget.TabIndex = 2;
            this.studentProfNameTarget.Texts = "";
            this.studentProfNameTarget.UnderlinedStyle = false;
            // 
            // studentSectTarget
            // 
            this.studentSectTarget.BackColor = System.Drawing.SystemColors.Window;
            this.studentSectTarget.BorderColor = System.Drawing.Color.Gray;
            this.studentSectTarget.BorderFocusColor = System.Drawing.Color.CornflowerBlue;
            this.studentSectTarget.BorderRadius = 10;
            this.studentSectTarget.BorderSize = 2;
            this.studentSectTarget.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.studentSectTarget.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.studentSectTarget.Location = new System.Drawing.Point(343, 41);
            this.studentSectTarget.Margin = new System.Windows.Forms.Padding(4);
            this.studentSectTarget.Multiline = false;
            this.studentSectTarget.Name = "studentSectTarget";
            this.studentSectTarget.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.studentSectTarget.PasswordChar = false;
            this.studentSectTarget.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.studentSectTarget.PlaceholderText = "";
            this.studentSectTarget.RemoveNewline = false;
            this.studentSectTarget.Size = new System.Drawing.Size(209, 31);
            this.studentSectTarget.TabIndex = 1;
            this.studentSectTarget.Texts = "";
            this.studentSectTarget.UnderlinedStyle = false;
            // 
            // studentCourseTarget
            // 
            this.studentCourseTarget.BackColor = System.Drawing.SystemColors.Window;
            this.studentCourseTarget.BorderColor = System.Drawing.Color.Gray;
            this.studentCourseTarget.BorderFocusColor = System.Drawing.Color.CornflowerBlue;
            this.studentCourseTarget.BorderRadius = 10;
            this.studentCourseTarget.BorderSize = 2;
            this.studentCourseTarget.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.studentCourseTarget.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.studentCourseTarget.Location = new System.Drawing.Point(12, 41);
            this.studentCourseTarget.Margin = new System.Windows.Forms.Padding(4);
            this.studentCourseTarget.Multiline = false;
            this.studentCourseTarget.Name = "studentCourseTarget";
            this.studentCourseTarget.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.studentCourseTarget.PasswordChar = false;
            this.studentCourseTarget.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.studentCourseTarget.PlaceholderText = "";
            this.studentCourseTarget.RemoveNewline = false;
            this.studentCourseTarget.Size = new System.Drawing.Size(116, 31);
            this.studentCourseTarget.TabIndex = 0;
            this.studentCourseTarget.Texts = "";
            this.studentCourseTarget.UnderlinedStyle = false;
            // 
            // viewDataLabel
            // 
            this.viewDataLabel.AutoSize = true;
            this.viewDataLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.viewDataLabel.Location = new System.Drawing.Point(334, 209);
            this.viewDataLabel.Name = "viewDataLabel";
            this.viewDataLabel.Size = new System.Drawing.Size(101, 17);
            this.viewDataLabel.TabIndex = 59;
            this.viewDataLabel.Text = "View data from";
            // 
            // searchFeedbackButton
            // 
            this.searchFeedbackButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(239)))), ((int)(((byte)(240)))));
            this.searchFeedbackButton.FlatAppearance.BorderSize = 0;
            this.searchFeedbackButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.searchFeedbackButton.Image = ((System.Drawing.Image)(resources.GetObject("searchFeedbackButton.Image")));
            this.searchFeedbackButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.searchFeedbackButton.Location = new System.Drawing.Point(48, 71);
            this.searchFeedbackButton.Name = "searchFeedbackButton";
            this.searchFeedbackButton.Size = new System.Drawing.Size(179, 78);
            this.searchFeedbackButton.TabIndex = 58;
            this.searchFeedbackButton.Text = "Search feedback";
            this.searchFeedbackButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.searchFeedbackButton.UseVisualStyleBackColor = false;
            this.searchFeedbackButton.Click += new System.EventHandler(this.SearchFeedbackButton_Click);
            this.searchFeedbackButton.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseDown);
            this.searchFeedbackButton.MouseEnter += new System.EventHandler(this.ProfessorButton_MouseEnter);
            this.searchFeedbackButton.MouseLeave += new System.EventHandler(this.ProfessorButton_MouseLeave);
            this.searchFeedbackButton.MouseMove += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseMove);
            // 
            // viewArchivedData
            // 
            this.viewArchivedData.AutoSize = true;
            this.viewArchivedData.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.viewArchivedData.Location = new System.Drawing.Point(547, 208);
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
            this.viewCurrentData.Location = new System.Drawing.Point(454, 208);
            this.viewCurrentData.Name = "viewCurrentData";
            this.viewCurrentData.Size = new System.Drawing.Size(74, 21);
            this.viewCurrentData.TabIndex = 56;
            this.viewCurrentData.Text = "Current";
            this.viewCurrentData.UseVisualStyleBackColor = true;
            this.viewCurrentData.CheckedChanged += new System.EventHandler(this.ViewCurrentData_CheckedChanged);
            // 
            // feedbackTable
            // 
            this.feedbackTable.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.feedbackTable.Location = new System.Drawing.Point(48, 241);
            this.feedbackTable.Name = "feedbackTable";
            this.feedbackTable.Size = new System.Drawing.Size(837, 284);
            this.feedbackTable.TabIndex = 55;
            // 
            // addQuestionButton
            // 
            this.addQuestionButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(239)))), ((int)(((byte)(240)))));
            this.addQuestionButton.FlatAppearance.BorderSize = 0;
            this.addQuestionButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.addQuestionButton.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            this.addQuestionButton.Image = ((System.Drawing.Image)(resources.GetObject("addQuestionButton.Image")));
            this.addQuestionButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.addQuestionButton.Location = new System.Drawing.Point(11, 52);
            this.addQuestionButton.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.addQuestionButton.Name = "addQuestionButton";
            this.addQuestionButton.Size = new System.Drawing.Size(159, 53);
            this.addQuestionButton.TabIndex = 58;
            this.addQuestionButton.Text = "Add question";
            this.addQuestionButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.addQuestionButton.UseVisualStyleBackColor = false;
            this.addQuestionButton.Click += new System.EventHandler(this.AddQuestionButton_Click);
            this.addQuestionButton.Paint += new System.Windows.Forms.PaintEventHandler(this.RoundedButton_Convert);
            this.addQuestionButton.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseDown);
            this.addQuestionButton.MouseEnter += new System.EventHandler(this.ProfessorButton_MouseEnter);
            this.addQuestionButton.MouseLeave += new System.EventHandler(this.ProfessorButton_MouseLeave);
            this.addQuestionButton.MouseMove += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseMove);
            // 
            // newQuesLabel
            // 
            this.newQuesLabel.AutoSize = true;
            this.newQuesLabel.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            this.newQuesLabel.Location = new System.Drawing.Point(197, 71);
            this.newQuesLabel.Name = "newQuesLabel";
            this.newQuesLabel.Size = new System.Drawing.Size(92, 17);
            this.newQuesLabel.TabIndex = 62;
            this.newQuesLabel.Text = "Enter question";
            // 
            // positionLabel
            // 
            this.positionLabel.AutoSize = true;
            this.positionLabel.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            this.positionLabel.Location = new System.Drawing.Point(512, 68);
            this.positionLabel.Name = "positionLabel";
            this.positionLabel.Size = new System.Drawing.Size(71, 17);
            this.positionLabel.TabIndex = 63;
            this.positionLabel.Text = "At position";
            // 
            // addLabelButton
            // 
            this.addLabelButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(239)))), ((int)(((byte)(240)))));
            this.addLabelButton.FlatAppearance.BorderSize = 0;
            this.addLabelButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.addLabelButton.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            this.addLabelButton.Image = ((System.Drawing.Image)(resources.GetObject("addLabelButton.Image")));
            this.addLabelButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.addLabelButton.Location = new System.Drawing.Point(22, 113);
            this.addLabelButton.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.addLabelButton.Name = "addLabelButton";
            this.addLabelButton.Size = new System.Drawing.Size(136, 55);
            this.addLabelButton.TabIndex = 64;
            this.addLabelButton.Text = "Add label";
            this.addLabelButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.addLabelButton.UseVisualStyleBackColor = false;
            this.addLabelButton.Click += new System.EventHandler(this.AddLabelButton_Click);
            this.addLabelButton.Paint += new System.Windows.Forms.PaintEventHandler(this.RoundedButton_Convert);
            this.addLabelButton.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseDown);
            this.addLabelButton.MouseEnter += new System.EventHandler(this.ProfessorButton_MouseEnter);
            this.addLabelButton.MouseLeave += new System.EventHandler(this.ProfessorButton_MouseLeave);
            this.addLabelButton.MouseMove += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseMove);
            // 
            // addLabelLbl
            // 
            this.addLabelLbl.AutoSize = true;
            this.addLabelLbl.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            this.addLabelLbl.Location = new System.Drawing.Point(193, 133);
            this.addLabelLbl.Name = "addLabelLbl";
            this.addLabelLbl.Size = new System.Drawing.Size(97, 17);
            this.addLabelLbl.TabIndex = 66;
            this.addLabelLbl.Text = "Enter new label";
            // 
            // editQuestionPanel
            // 
            this.editQuestionPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(239)))), ((int)(((byte)(240)))));
            this.editQuestionPanel.Controls.Add(this.fontSizeMenu);
            this.editQuestionPanel.Controls.Add(this.fontSizeLabel);
            this.editQuestionPanel.Controls.Add(this.hideFirstBox);
            this.editQuestionPanel.Controls.Add(this.hideSecondBox);
            this.editQuestionPanel.Controls.Add(this.fontStyleLabel);
            this.editQuestionPanel.Controls.Add(this.newTxtLbl);
            this.editQuestionPanel.Controls.Add(this.fontStyleMenu);
            this.editQuestionPanel.Controls.Add(this.editTextBox);
            this.editQuestionPanel.Controls.Add(this.editTextButton);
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
            this.editQuestionPanel.Location = new System.Drawing.Point(0, 60);
            this.editQuestionPanel.Name = "editQuestionPanel";
            this.editQuestionPanel.Size = new System.Drawing.Size(12, 12);
            this.editQuestionPanel.TabIndex = 67;
            this.editQuestionPanel.Visible = false;
            // 
            // fontSizeMenu
            // 
            this.fontSizeMenu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.fontSizeMenu.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.fontSizeMenu.FormattingEnabled = true;
            this.fontSizeMenu.Items.AddRange(new object[] {
            "10",
            "11",
            "12",
            "13",
            "14",
            "15",
            "16",
            "17",
            "18",
            "19",
            "20",
            "21",
            "22",
            "23",
            "24",
            "25",
            "26",
            "27",
            "28",
            "29",
            "30",
            "31",
            "32",
            "33",
            "34",
            "35",
            "36"});
            this.fontSizeMenu.Location = new System.Drawing.Point(425, 11);
            this.fontSizeMenu.Name = "fontSizeMenu";
            this.fontSizeMenu.Size = new System.Drawing.Size(43, 28);
            this.fontSizeMenu.TabIndex = 74;
            this.profToolTip.SetToolTip(this.fontSizeMenu, "This setting applies to all text operations.\r\n(Add question/label, edit text)\r\n");
            // 
            // fontSizeLabel
            // 
            this.fontSizeLabel.AutoSize = true;
            this.fontSizeLabel.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            this.fontSizeLabel.Location = new System.Drawing.Point(362, 17);
            this.fontSizeLabel.Name = "fontSizeLabel";
            this.fontSizeLabel.Size = new System.Drawing.Size(60, 17);
            this.fontSizeLabel.TabIndex = 76;
            this.fontSizeLabel.Text = "Font Size";
            // 
            // hideFirstBox
            // 
            this.hideFirstBox.AutoSize = true;
            this.hideFirstBox.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            this.hideFirstBox.Location = new System.Drawing.Point(675, 177);
            this.hideFirstBox.Name = "hideFirstBox";
            this.hideFirstBox.Size = new System.Drawing.Size(164, 21);
            this.hideFirstBox.TabIndex = 71;
            this.hideFirstBox.Text = "Hide first comment box";
            this.profToolTip.SetToolTip(this.hideFirstBox, "This setting applies when a student is answering the form.");
            this.hideFirstBox.UseVisualStyleBackColor = true;
            this.hideFirstBox.CheckedChanged += new System.EventHandler(this.HideFirstBox_CheckedChanged);
            // 
            // hideSecondBox
            // 
            this.hideSecondBox.AutoSize = true;
            this.hideSecondBox.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            this.hideSecondBox.Location = new System.Drawing.Point(675, 206);
            this.hideSecondBox.Name = "hideSecondBox";
            this.hideSecondBox.Size = new System.Drawing.Size(184, 21);
            this.hideSecondBox.TabIndex = 72;
            this.hideSecondBox.Text = "Hide second comment box";
            this.profToolTip.SetToolTip(this.hideSecondBox, "This setting applies when a student is answering the form.");
            this.hideSecondBox.UseVisualStyleBackColor = true;
            this.hideSecondBox.CheckedChanged += new System.EventHandler(this.HideSecondBox_CheckedChanged);
            // 
            // fontStyleLabel
            // 
            this.fontStyleLabel.AutoSize = true;
            this.fontStyleLabel.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            this.fontStyleLabel.Location = new System.Drawing.Point(182, 17);
            this.fontStyleLabel.Name = "fontStyleLabel";
            this.fontStyleLabel.Size = new System.Drawing.Size(64, 17);
            this.fontStyleLabel.TabIndex = 75;
            this.fontStyleLabel.Text = "Font Style";
            // 
            // newTxtLbl
            // 
            this.newTxtLbl.AutoSize = true;
            this.newTxtLbl.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            this.newTxtLbl.Location = new System.Drawing.Point(200, 193);
            this.newTxtLbl.Name = "newTxtLbl";
            this.newTxtLbl.Size = new System.Drawing.Size(90, 17);
            this.newTxtLbl.TabIndex = 70;
            this.newTxtLbl.Text = "Enter new text";
            // 
            // fontStyleMenu
            // 
            this.fontStyleMenu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.fontStyleMenu.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.fontStyleMenu.FormattingEnabled = true;
            this.fontStyleMenu.Items.AddRange(new object[] {
            "Regular",
            "Bold",
            "Italic",
            "Underline"});
            this.fontStyleMenu.Location = new System.Drawing.Point(249, 12);
            this.fontStyleMenu.Name = "fontStyleMenu";
            this.fontStyleMenu.Size = new System.Drawing.Size(90, 28);
            this.fontStyleMenu.TabIndex = 73;
            this.profToolTip.SetToolTip(this.fontStyleMenu, "This setting applies to all text operations.\r\n(Add question/label, edit text)\r\n");
            // 
            // editTextBox
            // 
            this.editTextBox.BackColor = System.Drawing.SystemColors.Window;
            this.editTextBox.BorderColor = System.Drawing.Color.Gray;
            this.editTextBox.BorderFocusColor = System.Drawing.Color.CornflowerBlue;
            this.editTextBox.BorderRadius = 10;
            this.editTextBox.BorderSize = 2;
            this.editTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.editTextBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.editTextBox.Location = new System.Drawing.Point(292, 175);
            this.editTextBox.Margin = new System.Windows.Forms.Padding(4);
            this.editTextBox.Multiline = true;
            this.editTextBox.Name = "editTextBox";
            this.editTextBox.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.editTextBox.PasswordChar = false;
            this.editTextBox.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.editTextBox.PlaceholderText = "";
            this.editTextBox.RemoveNewline = false;
            this.editTextBox.Size = new System.Drawing.Size(180, 54);
            this.editTextBox.TabIndex = 69;
            this.editTextBox.Texts = "";
            this.editTextBox.UnderlinedStyle = false;
            // 
            // editTextButton
            // 
            this.editTextButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(239)))), ((int)(((byte)(240)))));
            this.editTextButton.FlatAppearance.BorderSize = 0;
            this.editTextButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.editTextButton.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            this.editTextButton.Image = ((System.Drawing.Image)(resources.GetObject("editTextButton.Image")));
            this.editTextButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.editTextButton.Location = new System.Drawing.Point(24, 174);
            this.editTextButton.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.editTextButton.Name = "editTextButton";
            this.editTextButton.Size = new System.Drawing.Size(132, 55);
            this.editTextButton.TabIndex = 68;
            this.editTextButton.Text = "Edit text";
            this.editTextButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.editTextButton.UseVisualStyleBackColor = false;
            this.editTextButton.Click += new System.EventHandler(this.EditTextButton_Click);
            this.editTextButton.Paint += new System.Windows.Forms.PaintEventHandler(this.RoundedButton_Convert);
            this.editTextButton.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseDown);
            this.editTextButton.MouseEnter += new System.EventHandler(this.ProfessorButton_MouseEnter);
            this.editTextButton.MouseLeave += new System.EventHandler(this.ProfessorButton_MouseLeave);
            this.editTextButton.MouseMove += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseMove);
            // 
            // labelBox
            // 
            this.labelBox.BackColor = System.Drawing.SystemColors.Window;
            this.labelBox.BorderColor = System.Drawing.Color.Gray;
            this.labelBox.BorderFocusColor = System.Drawing.Color.CornflowerBlue;
            this.labelBox.BorderRadius = 10;
            this.labelBox.BorderSize = 2;
            this.labelBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.labelBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.labelBox.Location = new System.Drawing.Point(292, 115);
            this.labelBox.Margin = new System.Windows.Forms.Padding(4);
            this.labelBox.Multiline = true;
            this.labelBox.Name = "labelBox";
            this.labelBox.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.labelBox.PasswordChar = false;
            this.labelBox.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.labelBox.PlaceholderText = "";
            this.labelBox.RemoveNewline = false;
            this.labelBox.Size = new System.Drawing.Size(180, 54);
            this.labelBox.TabIndex = 65;
            this.labelBox.Texts = "";
            this.labelBox.UnderlinedStyle = false;
            // 
            // questionBox
            // 
            this.questionBox.BackColor = System.Drawing.SystemColors.Window;
            this.questionBox.BorderColor = System.Drawing.Color.Gray;
            this.questionBox.BorderFocusColor = System.Drawing.Color.CornflowerBlue;
            this.questionBox.BorderRadius = 10;
            this.questionBox.BorderSize = 2;
            this.questionBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.questionBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.questionBox.Location = new System.Drawing.Point(291, 53);
            this.questionBox.Margin = new System.Windows.Forms.Padding(4);
            this.questionBox.Multiline = true;
            this.questionBox.Name = "questionBox";
            this.questionBox.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.questionBox.PasswordChar = false;
            this.questionBox.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.questionBox.PlaceholderText = "";
            this.questionBox.RemoveNewline = false;
            this.questionBox.Size = new System.Drawing.Size(180, 54);
            this.questionBox.TabIndex = 60;
            this.questionBox.Texts = "";
            this.questionBox.UnderlinedStyle = false;
            // 
            // removeQuestionBox
            // 
            this.removeQuestionBox.BackColor = System.Drawing.SystemColors.Window;
            this.removeQuestionBox.BorderColor = System.Drawing.Color.Gray;
            this.removeQuestionBox.BorderFocusColor = System.Drawing.Color.CornflowerBlue;
            this.removeQuestionBox.BorderRadius = 10;
            this.removeQuestionBox.BorderSize = 2;
            this.removeQuestionBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.removeQuestionBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.removeQuestionBox.Location = new System.Drawing.Point(585, 61);
            this.removeQuestionBox.Margin = new System.Windows.Forms.Padding(4);
            this.removeQuestionBox.Multiline = false;
            this.removeQuestionBox.Name = "removeQuestionBox";
            this.removeQuestionBox.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.removeQuestionBox.PasswordChar = false;
            this.removeQuestionBox.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.removeQuestionBox.PlaceholderText = "";
            this.removeQuestionBox.RemoveNewline = false;
            this.removeQuestionBox.Size = new System.Drawing.Size(66, 32);
            this.removeQuestionBox.TabIndex = 61;
            this.removeQuestionBox.Texts = "";
            this.removeQuestionBox.UnderlinedStyle = false;
            // 
            // manageCoursesButton
            // 
            this.manageCoursesButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(239)))), ((int)(((byte)(240)))));
            this.manageCoursesButton.FlatAppearance.BorderSize = 0;
            this.manageCoursesButton.Font = new System.Drawing.Font("Segoe UI", 10.25F);
            this.manageCoursesButton.Image = ((System.Drawing.Image)(resources.GetObject("manageCoursesButton.Image")));
            this.manageCoursesButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.manageCoursesButton.Location = new System.Drawing.Point(14, 289);
            this.manageCoursesButton.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.manageCoursesButton.Name = "manageCoursesButton";
            this.manageCoursesButton.Size = new System.Drawing.Size(179, 57);
            this.manageCoursesButton.TabIndex = 68;
            this.manageCoursesButton.Text = "College courses";
            this.manageCoursesButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.manageCoursesButton.UseVisualStyleBackColor = false;
            this.manageCoursesButton.Click += new System.EventHandler(this.ManageCoursesButton_Click);
            this.manageCoursesButton.Paint += new System.Windows.Forms.PaintEventHandler(this.RoundedButton_Convert);
            this.manageCoursesButton.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseDown);
            this.manageCoursesButton.MouseEnter += new System.EventHandler(this.ProfessorButton_MouseEnter);
            this.manageCoursesButton.MouseLeave += new System.EventHandler(this.ProfessorButton_MouseLeave);
            this.manageCoursesButton.MouseMove += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseMove);
            // 
            // formHelpButton
            // 
            this.formHelpButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(239)))), ((int)(((byte)(240)))));
            this.formHelpButton.Enabled = false;
            this.formHelpButton.FlatAppearance.BorderSize = 0;
            this.formHelpButton.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            this.formHelpButton.Image = ((System.Drawing.Image)(resources.GetObject("formHelpButton.Image")));
            this.formHelpButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.formHelpButton.Location = new System.Drawing.Point(12, 478);
            this.formHelpButton.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.formHelpButton.Name = "formHelpButton";
            this.formHelpButton.Size = new System.Drawing.Size(181, 57);
            this.formHelpButton.TabIndex = 71;
            this.formHelpButton.Text = "Help";
            this.formHelpButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.formHelpButton.UseVisualStyleBackColor = false;
            this.formHelpButton.Click += new System.EventHandler(this.FormHelpButton_Click);
            this.formHelpButton.Paint += new System.Windows.Forms.PaintEventHandler(this.RoundedButton_Convert);
            this.formHelpButton.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseDown);
            this.formHelpButton.MouseEnter += new System.EventHandler(this.ProfessorButton_MouseEnter);
            this.formHelpButton.MouseLeave += new System.EventHandler(this.ProfessorButton_MouseLeave);
            this.formHelpButton.MouseMove += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseMove);
            // 
            // courseSectionsPanel
            // 
            this.courseSectionsPanel.Controls.Add(this.yearSectionLabel8);
            this.courseSectionsPanel.Controls.Add(this.yearSectionLabel7);
            this.courseSectionsPanel.Controls.Add(this.yearSectionLabel6);
            this.courseSectionsPanel.Controls.Add(this.yearSectionLabel5);
            this.courseSectionsPanel.Controls.Add(this.fourthYear2ndSemSections);
            this.courseSectionsPanel.Controls.Add(this.firstYear2ndSemSections);
            this.courseSectionsPanel.Controls.Add(this.thirdYear2ndSemSections);
            this.courseSectionsPanel.Controls.Add(this.secondYear2ndSemSections);
            this.courseSectionsPanel.Controls.Add(this.yearSectionLabel1);
            this.courseSectionsPanel.Controls.Add(this.yearSectionLabel2);
            this.courseSectionsPanel.Controls.Add(this.yearSectionLabel3);
            this.courseSectionsPanel.Controls.Add(this.yearSectionLabel4);
            this.courseSectionsPanel.Controls.Add(this.course4thYrLabel);
            this.courseSectionsPanel.Controls.Add(this.course3rdYrLabel);
            this.courseSectionsPanel.Controls.Add(this.course2ndYrLabel);
            this.courseSectionsPanel.Controls.Add(this.course1stYrLabel);
            this.courseSectionsPanel.Controls.Add(this.fourthYear1stSemSections);
            this.courseSectionsPanel.Controls.Add(this.firstYear1stSemSections);
            this.courseSectionsPanel.Controls.Add(this.thirdYear1stSemSections);
            this.courseSectionsPanel.Controls.Add(this.secondYear1stSemSections);
            this.courseSectionsPanel.Location = new System.Drawing.Point(3, 157);
            this.courseSectionsPanel.Name = "courseSectionsPanel";
            this.courseSectionsPanel.Size = new System.Drawing.Size(965, 273);
            this.courseSectionsPanel.TabIndex = 2;
            // 
            // yearSectionLabel8
            // 
            this.yearSectionLabel8.AutoSize = true;
            this.yearSectionLabel8.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.yearSectionLabel8.Location = new System.Drawing.Point(798, 155);
            this.yearSectionLabel8.Name = "yearSectionLabel8";
            this.yearSectionLabel8.Size = new System.Drawing.Size(99, 20);
            this.yearSectionLabel8.TabIndex = 64;
            this.yearSectionLabel8.Text = "2nd Semester";
            // 
            // yearSectionLabel7
            // 
            this.yearSectionLabel7.AutoSize = true;
            this.yearSectionLabel7.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.yearSectionLabel7.Location = new System.Drawing.Point(557, 155);
            this.yearSectionLabel7.Name = "yearSectionLabel7";
            this.yearSectionLabel7.Size = new System.Drawing.Size(99, 20);
            this.yearSectionLabel7.TabIndex = 63;
            this.yearSectionLabel7.Text = "2nd Semester";
            // 
            // yearSectionLabel6
            // 
            this.yearSectionLabel6.AutoSize = true;
            this.yearSectionLabel6.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.yearSectionLabel6.Location = new System.Drawing.Point(315, 157);
            this.yearSectionLabel6.Name = "yearSectionLabel6";
            this.yearSectionLabel6.Size = new System.Drawing.Size(99, 20);
            this.yearSectionLabel6.TabIndex = 62;
            this.yearSectionLabel6.Text = "2nd Semester";
            // 
            // yearSectionLabel5
            // 
            this.yearSectionLabel5.AutoSize = true;
            this.yearSectionLabel5.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.yearSectionLabel5.Location = new System.Drawing.Point(75, 157);
            this.yearSectionLabel5.Name = "yearSectionLabel5";
            this.yearSectionLabel5.Size = new System.Drawing.Size(99, 20);
            this.yearSectionLabel5.TabIndex = 61;
            this.yearSectionLabel5.Text = "2nd Semester";
            // 
            // fourthYear2ndSemSections
            // 
            this.fourthYear2ndSemSections.BackColor = System.Drawing.SystemColors.Window;
            this.fourthYear2ndSemSections.BorderColor = System.Drawing.Color.Gray;
            this.fourthYear2ndSemSections.BorderFocusColor = System.Drawing.Color.CornflowerBlue;
            this.fourthYear2ndSemSections.BorderRadius = 10;
            this.fourthYear2ndSemSections.BorderSize = 2;
            this.fourthYear2ndSemSections.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.fourthYear2ndSemSections.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.fourthYear2ndSemSections.Location = new System.Drawing.Point(749, 181);
            this.fourthYear2ndSemSections.Margin = new System.Windows.Forms.Padding(4);
            this.fourthYear2ndSemSections.Multiline = true;
            this.fourthYear2ndSemSections.Name = "fourthYear2ndSemSections";
            this.fourthYear2ndSemSections.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.fourthYear2ndSemSections.PasswordChar = false;
            this.fourthYear2ndSemSections.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.fourthYear2ndSemSections.PlaceholderText = "";
            this.fourthYear2ndSemSections.RemoveNewline = false;
            this.fourthYear2ndSemSections.Size = new System.Drawing.Size(200, 80);
            this.fourthYear2ndSemSections.TabIndex = 60;
            this.fourthYear2ndSemSections.Texts = "";
            this.fourthYear2ndSemSections.UnderlinedStyle = false;
            // 
            // firstYear2ndSemSections
            // 
            this.firstYear2ndSemSections.BackColor = System.Drawing.SystemColors.Window;
            this.firstYear2ndSemSections.BorderColor = System.Drawing.Color.Gray;
            this.firstYear2ndSemSections.BorderFocusColor = System.Drawing.Color.CornflowerBlue;
            this.firstYear2ndSemSections.BorderRadius = 10;
            this.firstYear2ndSemSections.BorderSize = 2;
            this.firstYear2ndSemSections.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.firstYear2ndSemSections.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.firstYear2ndSemSections.Location = new System.Drawing.Point(24, 183);
            this.firstYear2ndSemSections.Margin = new System.Windows.Forms.Padding(4);
            this.firstYear2ndSemSections.Multiline = true;
            this.firstYear2ndSemSections.Name = "firstYear2ndSemSections";
            this.firstYear2ndSemSections.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.firstYear2ndSemSections.PasswordChar = false;
            this.firstYear2ndSemSections.PlaceholderColor = System.Drawing.Color.Gray;
            this.firstYear2ndSemSections.PlaceholderText = "IS1, IS2";
            this.firstYear2ndSemSections.RemoveNewline = false;
            this.firstYear2ndSemSections.Size = new System.Drawing.Size(200, 80);
            this.firstYear2ndSemSections.TabIndex = 59;
            this.firstYear2ndSemSections.Texts = "";
            this.firstYear2ndSemSections.UnderlinedStyle = false;
            // 
            // thirdYear2ndSemSections
            // 
            this.thirdYear2ndSemSections.BackColor = System.Drawing.SystemColors.Window;
            this.thirdYear2ndSemSections.BorderColor = System.Drawing.Color.Gray;
            this.thirdYear2ndSemSections.BorderFocusColor = System.Drawing.Color.CornflowerBlue;
            this.thirdYear2ndSemSections.BorderRadius = 10;
            this.thirdYear2ndSemSections.BorderSize = 2;
            this.thirdYear2ndSemSections.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.thirdYear2ndSemSections.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.thirdYear2ndSemSections.Location = new System.Drawing.Point(507, 181);
            this.thirdYear2ndSemSections.Margin = new System.Windows.Forms.Padding(4);
            this.thirdYear2ndSemSections.Multiline = true;
            this.thirdYear2ndSemSections.Name = "thirdYear2ndSemSections";
            this.thirdYear2ndSemSections.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.thirdYear2ndSemSections.PasswordChar = false;
            this.thirdYear2ndSemSections.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.thirdYear2ndSemSections.PlaceholderText = "";
            this.thirdYear2ndSemSections.RemoveNewline = false;
            this.thirdYear2ndSemSections.Size = new System.Drawing.Size(200, 80);
            this.thirdYear2ndSemSections.TabIndex = 58;
            this.thirdYear2ndSemSections.Texts = "";
            this.thirdYear2ndSemSections.UnderlinedStyle = false;
            // 
            // secondYear2ndSemSections
            // 
            this.secondYear2ndSemSections.BackColor = System.Drawing.SystemColors.Window;
            this.secondYear2ndSemSections.BorderColor = System.Drawing.Color.Gray;
            this.secondYear2ndSemSections.BorderFocusColor = System.Drawing.Color.CornflowerBlue;
            this.secondYear2ndSemSections.BorderRadius = 10;
            this.secondYear2ndSemSections.BorderSize = 2;
            this.secondYear2ndSemSections.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.secondYear2ndSemSections.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.secondYear2ndSemSections.Location = new System.Drawing.Point(265, 183);
            this.secondYear2ndSemSections.Margin = new System.Windows.Forms.Padding(4);
            this.secondYear2ndSemSections.Multiline = true;
            this.secondYear2ndSemSections.Name = "secondYear2ndSemSections";
            this.secondYear2ndSemSections.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.secondYear2ndSemSections.PasswordChar = false;
            this.secondYear2ndSemSections.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.secondYear2ndSemSections.PlaceholderText = "";
            this.secondYear2ndSemSections.RemoveNewline = false;
            this.secondYear2ndSemSections.Size = new System.Drawing.Size(200, 80);
            this.secondYear2ndSemSections.TabIndex = 57;
            this.secondYear2ndSemSections.Texts = "";
            this.secondYear2ndSemSections.UnderlinedStyle = false;
            // 
            // yearSectionLabel1
            // 
            this.yearSectionLabel1.AutoSize = true;
            this.yearSectionLabel1.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.yearSectionLabel1.Location = new System.Drawing.Point(796, 34);
            this.yearSectionLabel1.Name = "yearSectionLabel1";
            this.yearSectionLabel1.Size = new System.Drawing.Size(93, 20);
            this.yearSectionLabel1.TabIndex = 56;
            this.yearSectionLabel1.Text = "1st Semester";
            // 
            // yearSectionLabel2
            // 
            this.yearSectionLabel2.AutoSize = true;
            this.yearSectionLabel2.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.yearSectionLabel2.Location = new System.Drawing.Point(556, 34);
            this.yearSectionLabel2.Name = "yearSectionLabel2";
            this.yearSectionLabel2.Size = new System.Drawing.Size(93, 20);
            this.yearSectionLabel2.TabIndex = 55;
            this.yearSectionLabel2.Text = "1st Semester";
            // 
            // yearSectionLabel3
            // 
            this.yearSectionLabel3.AutoSize = true;
            this.yearSectionLabel3.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.yearSectionLabel3.Location = new System.Drawing.Point(316, 36);
            this.yearSectionLabel3.Name = "yearSectionLabel3";
            this.yearSectionLabel3.Size = new System.Drawing.Size(93, 20);
            this.yearSectionLabel3.TabIndex = 54;
            this.yearSectionLabel3.Text = "1st Semester";
            // 
            // yearSectionLabel4
            // 
            this.yearSectionLabel4.AutoSize = true;
            this.yearSectionLabel4.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.yearSectionLabel4.Location = new System.Drawing.Point(76, 36);
            this.yearSectionLabel4.Name = "yearSectionLabel4";
            this.yearSectionLabel4.Size = new System.Drawing.Size(93, 20);
            this.yearSectionLabel4.TabIndex = 53;
            this.yearSectionLabel4.Text = "1st Semester";
            // 
            // course4thYrLabel
            // 
            this.course4thYrLabel.AutoSize = true;
            this.course4thYrLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.course4thYrLabel.Location = new System.Drawing.Point(784, 5);
            this.course4thYrLabel.Name = "course4thYrLabel";
            this.course4thYrLabel.Size = new System.Drawing.Size(121, 20);
            this.course4thYrLabel.TabIndex = 40;
            this.course4thYrLabel.Text = "4th Year Sections";
            // 
            // course3rdYrLabel
            // 
            this.course3rdYrLabel.AutoSize = true;
            this.course3rdYrLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.course3rdYrLabel.Location = new System.Drawing.Point(542, 5);
            this.course3rdYrLabel.Name = "course3rdYrLabel";
            this.course3rdYrLabel.Size = new System.Drawing.Size(122, 20);
            this.course3rdYrLabel.TabIndex = 39;
            this.course3rdYrLabel.Text = "3rd Year Sections";
            // 
            // course2ndYrLabel
            // 
            this.course2ndYrLabel.AutoSize = true;
            this.course2ndYrLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.course2ndYrLabel.Location = new System.Drawing.Point(301, 6);
            this.course2ndYrLabel.Name = "course2ndYrLabel";
            this.course2ndYrLabel.Size = new System.Drawing.Size(125, 20);
            this.course2ndYrLabel.TabIndex = 38;
            this.course2ndYrLabel.Text = "2nd Year Sections";
            // 
            // course1stYrLabel
            // 
            this.course1stYrLabel.AutoSize = true;
            this.course1stYrLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.course1stYrLabel.Location = new System.Drawing.Point(64, 6);
            this.course1stYrLabel.Name = "course1stYrLabel";
            this.course1stYrLabel.Size = new System.Drawing.Size(119, 20);
            this.course1stYrLabel.TabIndex = 37;
            this.course1stYrLabel.Text = "1st Year Sections";
            // 
            // fourthYear1stSemSections
            // 
            this.fourthYear1stSemSections.BackColor = System.Drawing.SystemColors.Window;
            this.fourthYear1stSemSections.BorderColor = System.Drawing.Color.Gray;
            this.fourthYear1stSemSections.BorderFocusColor = System.Drawing.Color.CornflowerBlue;
            this.fourthYear1stSemSections.BorderRadius = 10;
            this.fourthYear1stSemSections.BorderSize = 2;
            this.fourthYear1stSemSections.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.fourthYear1stSemSections.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.fourthYear1stSemSections.Location = new System.Drawing.Point(749, 60);
            this.fourthYear1stSemSections.Margin = new System.Windows.Forms.Padding(4);
            this.fourthYear1stSemSections.Multiline = true;
            this.fourthYear1stSemSections.Name = "fourthYear1stSemSections";
            this.fourthYear1stSemSections.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.fourthYear1stSemSections.PasswordChar = false;
            this.fourthYear1stSemSections.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.fourthYear1stSemSections.PlaceholderText = "";
            this.fourthYear1stSemSections.RemoveNewline = false;
            this.fourthYear1stSemSections.Size = new System.Drawing.Size(200, 80);
            this.fourthYear1stSemSections.TabIndex = 36;
            this.fourthYear1stSemSections.Texts = "";
            this.fourthYear1stSemSections.UnderlinedStyle = false;
            // 
            // firstYear1stSemSections
            // 
            this.firstYear1stSemSections.BackColor = System.Drawing.SystemColors.Window;
            this.firstYear1stSemSections.BorderColor = System.Drawing.Color.Gray;
            this.firstYear1stSemSections.BorderFocusColor = System.Drawing.Color.CornflowerBlue;
            this.firstYear1stSemSections.BorderRadius = 10;
            this.firstYear1stSemSections.BorderSize = 2;
            this.firstYear1stSemSections.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.firstYear1stSemSections.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.firstYear1stSemSections.Location = new System.Drawing.Point(24, 62);
            this.firstYear1stSemSections.Margin = new System.Windows.Forms.Padding(4);
            this.firstYear1stSemSections.Multiline = true;
            this.firstYear1stSemSections.Name = "firstYear1stSemSections";
            this.firstYear1stSemSections.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.firstYear1stSemSections.PasswordChar = false;
            this.firstYear1stSemSections.PlaceholderColor = System.Drawing.Color.Gray;
            this.firstYear1stSemSections.PlaceholderText = "";
            this.firstYear1stSemSections.RemoveNewline = false;
            this.firstYear1stSemSections.Size = new System.Drawing.Size(200, 80);
            this.firstYear1stSemSections.TabIndex = 35;
            this.firstYear1stSemSections.Texts = "";
            this.firstYear1stSemSections.UnderlinedStyle = false;
            // 
            // thirdYear1stSemSections
            // 
            this.thirdYear1stSemSections.BackColor = System.Drawing.SystemColors.Window;
            this.thirdYear1stSemSections.BorderColor = System.Drawing.Color.Gray;
            this.thirdYear1stSemSections.BorderFocusColor = System.Drawing.Color.CornflowerBlue;
            this.thirdYear1stSemSections.BorderRadius = 10;
            this.thirdYear1stSemSections.BorderSize = 2;
            this.thirdYear1stSemSections.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.thirdYear1stSemSections.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.thirdYear1stSemSections.Location = new System.Drawing.Point(507, 60);
            this.thirdYear1stSemSections.Margin = new System.Windows.Forms.Padding(4);
            this.thirdYear1stSemSections.Multiline = true;
            this.thirdYear1stSemSections.Name = "thirdYear1stSemSections";
            this.thirdYear1stSemSections.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.thirdYear1stSemSections.PasswordChar = false;
            this.thirdYear1stSemSections.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.thirdYear1stSemSections.PlaceholderText = "";
            this.thirdYear1stSemSections.RemoveNewline = false;
            this.thirdYear1stSemSections.Size = new System.Drawing.Size(200, 80);
            this.thirdYear1stSemSections.TabIndex = 34;
            this.thirdYear1stSemSections.Texts = "";
            this.thirdYear1stSemSections.UnderlinedStyle = false;
            // 
            // secondYear1stSemSections
            // 
            this.secondYear1stSemSections.BackColor = System.Drawing.SystemColors.Window;
            this.secondYear1stSemSections.BorderColor = System.Drawing.Color.Gray;
            this.secondYear1stSemSections.BorderFocusColor = System.Drawing.Color.CornflowerBlue;
            this.secondYear1stSemSections.BorderRadius = 10;
            this.secondYear1stSemSections.BorderSize = 2;
            this.secondYear1stSemSections.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.secondYear1stSemSections.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.secondYear1stSemSections.Location = new System.Drawing.Point(265, 62);
            this.secondYear1stSemSections.Margin = new System.Windows.Forms.Padding(4);
            this.secondYear1stSemSections.Multiline = true;
            this.secondYear1stSemSections.Name = "secondYear1stSemSections";
            this.secondYear1stSemSections.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.secondYear1stSemSections.PasswordChar = false;
            this.secondYear1stSemSections.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.secondYear1stSemSections.PlaceholderText = "";
            this.secondYear1stSemSections.RemoveNewline = false;
            this.secondYear1stSemSections.Size = new System.Drawing.Size(200, 80);
            this.secondYear1stSemSections.TabIndex = 33;
            this.secondYear1stSemSections.Texts = "";
            this.secondYear1stSemSections.UnderlinedStyle = false;
            // 
            // courseSectionsLabel
            // 
            this.courseSectionsLabel.AutoSize = true;
            this.courseSectionsLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.courseSectionsLabel.Location = new System.Drawing.Point(374, 131);
            this.courseSectionsLabel.Margin = new System.Windows.Forms.Padding(374, 7, 3, 2);
            this.courseSectionsLabel.Name = "courseSectionsLabel";
            this.courseSectionsLabel.Size = new System.Drawing.Size(237, 21);
            this.courseSectionsLabel.TabIndex = 1;
            this.courseSectionsLabel.Text = "Course Sections Input (Expand)";
            this.courseSectionsLabel.MouseDown += new System.Windows.Forms.MouseEventHandler(this.CourseSectionsLabel_MouseDown);
            this.courseSectionsLabel.MouseEnter += new System.EventHandler(this.ProfessorCoursesLabel_MouseEnter);
            this.courseSectionsLabel.MouseLeave += new System.EventHandler(this.ProfessorCoursesLabel_MouseLeave);
            this.courseSectionsLabel.MouseMove += new System.Windows.Forms.MouseEventHandler(this.ProfessorCoursesLabel_MouseMove);
            // 
            // topManageCoursesPanel
            // 
            this.topManageCoursesPanel.Controls.Add(this.newCourseLabel);
            this.topManageCoursesPanel.Controls.Add(this.courseName);
            this.topManageCoursesPanel.Controls.Add(this.courseAbbre);
            this.topManageCoursesPanel.Controls.Add(this.courseNameLabel);
            this.topManageCoursesPanel.Controls.Add(this.courseAbbreLabel);
            this.topManageCoursesPanel.Controls.Add(this.newCourseName);
            this.topManageCoursesPanel.Controls.Add(this.newCourseAbbre);
            this.topManageCoursesPanel.Controls.Add(this.newCourseAbbreLabel);
            this.topManageCoursesPanel.Location = new System.Drawing.Point(3, 3);
            this.topManageCoursesPanel.Name = "topManageCoursesPanel";
            this.topManageCoursesPanel.Size = new System.Drawing.Size(965, 118);
            this.topManageCoursesPanel.TabIndex = 0;
            // 
            // newCourseLabel
            // 
            this.newCourseLabel.AutoSize = true;
            this.newCourseLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.newCourseLabel.Location = new System.Drawing.Point(37, 82);
            this.newCourseLabel.Name = "newCourseLabel";
            this.newCourseLabel.Size = new System.Drawing.Size(127, 20);
            this.newCourseLabel.TabIndex = 39;
            this.newCourseLabel.Text = "New course name";
            // 
            // courseName
            // 
            this.courseName.BackColor = System.Drawing.SystemColors.Window;
            this.courseName.BorderColor = System.Drawing.Color.Gray;
            this.courseName.BorderFocusColor = System.Drawing.Color.CornflowerBlue;
            this.courseName.BorderRadius = 10;
            this.courseName.BorderSize = 2;
            this.courseName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.courseName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.courseName.Location = new System.Drawing.Point(166, 9);
            this.courseName.Margin = new System.Windows.Forms.Padding(4);
            this.courseName.Multiline = false;
            this.courseName.Name = "courseName";
            this.courseName.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.courseName.PasswordChar = false;
            this.courseName.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.courseName.PlaceholderText = "";
            this.courseName.RemoveNewline = false;
            this.courseName.Size = new System.Drawing.Size(300, 32);
            this.courseName.TabIndex = 1;
            this.courseName.Texts = "";
            this.courseName.UnderlinedStyle = false;
            // 
            // courseAbbre
            // 
            this.courseAbbre.BackColor = System.Drawing.SystemColors.Window;
            this.courseAbbre.BorderColor = System.Drawing.Color.Gray;
            this.courseAbbre.BorderFocusColor = System.Drawing.Color.CornflowerBlue;
            this.courseAbbre.BorderRadius = 10;
            this.courseAbbre.BorderSize = 2;
            this.courseAbbre.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.courseAbbre.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.courseAbbre.Location = new System.Drawing.Point(807, 10);
            this.courseAbbre.Margin = new System.Windows.Forms.Padding(4);
            this.courseAbbre.Multiline = true;
            this.courseAbbre.Name = "courseAbbre";
            this.courseAbbre.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.courseAbbre.PasswordChar = false;
            this.courseAbbre.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.courseAbbre.PlaceholderText = "";
            this.courseAbbre.RemoveNewline = false;
            this.courseAbbre.Size = new System.Drawing.Size(140, 32);
            this.courseAbbre.TabIndex = 2;
            this.courseAbbre.Texts = "";
            this.courseAbbre.UnderlinedStyle = false;
            // 
            // courseNameLabel
            // 
            this.courseNameLabel.AutoSize = true;
            this.courseNameLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.courseNameLabel.Location = new System.Drawing.Point(20, 16);
            this.courseNameLabel.Name = "courseNameLabel";
            this.courseNameLabel.Size = new System.Drawing.Size(145, 20);
            this.courseNameLabel.TabIndex = 15;
            this.courseNameLabel.Text = "Current course name";
            // 
            // courseAbbreLabel
            // 
            this.courseAbbreLabel.AutoSize = true;
            this.courseAbbreLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.courseAbbreLabel.Location = new System.Drawing.Point(614, 17);
            this.courseAbbreLabel.Name = "courseAbbreLabel";
            this.courseAbbreLabel.Size = new System.Drawing.Size(192, 20);
            this.courseAbbreLabel.TabIndex = 16;
            this.courseAbbreLabel.Text = "Current course abbreviation";
            // 
            // newCourseName
            // 
            this.newCourseName.BackColor = System.Drawing.SystemColors.Window;
            this.newCourseName.BorderColor = System.Drawing.Color.Gray;
            this.newCourseName.BorderFocusColor = System.Drawing.Color.CornflowerBlue;
            this.newCourseName.BorderRadius = 10;
            this.newCourseName.BorderSize = 2;
            this.newCourseName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.newCourseName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.newCourseName.Location = new System.Drawing.Point(166, 75);
            this.newCourseName.Margin = new System.Windows.Forms.Padding(4);
            this.newCourseName.Multiline = false;
            this.newCourseName.Name = "newCourseName";
            this.newCourseName.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.newCourseName.PasswordChar = false;
            this.newCourseName.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.newCourseName.PlaceholderText = "";
            this.newCourseName.RemoveNewline = false;
            this.newCourseName.Size = new System.Drawing.Size(300, 32);
            this.newCourseName.TabIndex = 37;
            this.newCourseName.Texts = "";
            this.newCourseName.UnderlinedStyle = false;
            // 
            // newCourseAbbre
            // 
            this.newCourseAbbre.BackColor = System.Drawing.SystemColors.Window;
            this.newCourseAbbre.BorderColor = System.Drawing.Color.Gray;
            this.newCourseAbbre.BorderFocusColor = System.Drawing.Color.CornflowerBlue;
            this.newCourseAbbre.BorderRadius = 10;
            this.newCourseAbbre.BorderSize = 2;
            this.newCourseAbbre.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.newCourseAbbre.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.newCourseAbbre.Location = new System.Drawing.Point(807, 75);
            this.newCourseAbbre.Margin = new System.Windows.Forms.Padding(4);
            this.newCourseAbbre.Multiline = true;
            this.newCourseAbbre.Name = "newCourseAbbre";
            this.newCourseAbbre.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.newCourseAbbre.PasswordChar = false;
            this.newCourseAbbre.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.newCourseAbbre.PlaceholderText = "";
            this.newCourseAbbre.RemoveNewline = false;
            this.newCourseAbbre.Size = new System.Drawing.Size(140, 32);
            this.newCourseAbbre.TabIndex = 38;
            this.newCourseAbbre.Texts = "";
            this.newCourseAbbre.UnderlinedStyle = false;
            // 
            // newCourseAbbreLabel
            // 
            this.newCourseAbbreLabel.AutoSize = true;
            this.newCourseAbbreLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.newCourseAbbreLabel.Location = new System.Drawing.Point(631, 82);
            this.newCourseAbbreLabel.Name = "newCourseAbbreLabel";
            this.newCourseAbbreLabel.Size = new System.Drawing.Size(174, 20);
            this.newCourseAbbreLabel.TabIndex = 40;
            this.newCourseAbbreLabel.Text = "New course abbreviation";
            // 
            // coursesPanel
            // 
            this.coursesPanel.AutoScroll = true;
            this.coursesPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(239)))), ((int)(((byte)(240)))));
            this.coursesPanel.Controls.Add(this.topManageCoursesPanel);
            this.coursesPanel.Controls.Add(this.courseSectionsLabel);
            this.coursesPanel.Controls.Add(this.courseSectionsPanel);
            this.coursesPanel.Controls.Add(this.courseButtonPanel);
            this.coursesPanel.Controls.Add(this.manageCoursesPanel);
            this.coursesPanel.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.coursesPanel.Location = new System.Drawing.Point(0, 48);
            this.coursesPanel.Name = "coursesPanel";
            this.coursesPanel.Size = new System.Drawing.Size(12, 12);
            this.coursesPanel.TabIndex = 72;
            this.coursesPanel.WrapContents = false;
            // 
            // courseButtonPanel
            // 
            this.courseButtonPanel.Controls.Add(this.fillCourseButton);
            this.courseButtonPanel.Controls.Add(this.addCourseButton);
            this.courseButtonPanel.Controls.Add(this.removeCourseButton);
            this.courseButtonPanel.Controls.Add(this.updateCourseButton);
            this.courseButtonPanel.Location = new System.Drawing.Point(3, 436);
            this.courseButtonPanel.Name = "courseButtonPanel";
            this.courseButtonPanel.Size = new System.Drawing.Size(965, 64);
            this.courseButtonPanel.TabIndex = 70;
            // 
            // fillCourseButton
            // 
            this.fillCourseButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(239)))), ((int)(((byte)(240)))));
            this.fillCourseButton.FlatAppearance.BorderSize = 0;
            this.fillCourseButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.fillCourseButton.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            this.fillCourseButton.Image = ((System.Drawing.Image)(resources.GetObject("fillCourseButton.Image")));
            this.fillCourseButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.fillCourseButton.Location = new System.Drawing.Point(749, 3);
            this.fillCourseButton.Name = "fillCourseButton";
            this.fillCourseButton.Size = new System.Drawing.Size(195, 57);
            this.fillCourseButton.TabIndex = 44;
            this.fillCourseButton.Text = "Load course details";
            this.fillCourseButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.fillCourseButton.UseVisualStyleBackColor = false;
            this.fillCourseButton.Click += new System.EventHandler(this.FillCourseButton_Click);
            this.fillCourseButton.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseDown);
            this.fillCourseButton.MouseEnter += new System.EventHandler(this.ProfessorButton_MouseEnter);
            this.fillCourseButton.MouseLeave += new System.EventHandler(this.ProfessorButton_MouseLeave);
            this.fillCourseButton.MouseMove += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseMove);
            // 
            // addCourseButton
            // 
            this.addCourseButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(239)))), ((int)(((byte)(240)))));
            this.addCourseButton.FlatAppearance.BorderSize = 0;
            this.addCourseButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.addCourseButton.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            this.addCourseButton.Image = ((System.Drawing.Image)(resources.GetObject("addCourseButton.Image")));
            this.addCourseButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.addCourseButton.Location = new System.Drawing.Point(47, 3);
            this.addCourseButton.Name = "addCourseButton";
            this.addCourseButton.Size = new System.Drawing.Size(145, 57);
            this.addCourseButton.TabIndex = 41;
            this.addCourseButton.Text = "Add course";
            this.addCourseButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.addCourseButton.UseVisualStyleBackColor = false;
            this.addCourseButton.Click += new System.EventHandler(this.AddCourseButton_Click);
            this.addCourseButton.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseDown);
            this.addCourseButton.MouseEnter += new System.EventHandler(this.ProfessorButton_MouseEnter);
            this.addCourseButton.MouseLeave += new System.EventHandler(this.ProfessorButton_MouseLeave);
            this.addCourseButton.MouseMove += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseMove);
            // 
            // removeCourseButton
            // 
            this.removeCourseButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(239)))), ((int)(((byte)(240)))));
            this.removeCourseButton.FlatAppearance.BorderSize = 0;
            this.removeCourseButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.removeCourseButton.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            this.removeCourseButton.Image = ((System.Drawing.Image)(resources.GetObject("removeCourseButton.Image")));
            this.removeCourseButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.removeCourseButton.Location = new System.Drawing.Point(279, 3);
            this.removeCourseButton.Name = "removeCourseButton";
            this.removeCourseButton.Size = new System.Drawing.Size(167, 57);
            this.removeCourseButton.TabIndex = 42;
            this.removeCourseButton.Text = "Remove course";
            this.removeCourseButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.removeCourseButton.UseVisualStyleBackColor = false;
            this.removeCourseButton.Click += new System.EventHandler(this.RemoveCourseButton_Click);
            this.removeCourseButton.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseDown);
            this.removeCourseButton.MouseEnter += new System.EventHandler(this.ProfessorButton_MouseEnter);
            this.removeCourseButton.MouseLeave += new System.EventHandler(this.ProfessorButton_MouseLeave);
            this.removeCourseButton.MouseMove += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseMove);
            // 
            // updateCourseButton
            // 
            this.updateCourseButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(239)))), ((int)(((byte)(240)))));
            this.updateCourseButton.FlatAppearance.BorderSize = 0;
            this.updateCourseButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.updateCourseButton.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            this.updateCourseButton.Image = ((System.Drawing.Image)(resources.GetObject("updateCourseButton.Image")));
            this.updateCourseButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.updateCourseButton.Location = new System.Drawing.Point(521, 3);
            this.updateCourseButton.Name = "updateCourseButton";
            this.updateCourseButton.Size = new System.Drawing.Size(165, 57);
            this.updateCourseButton.TabIndex = 43;
            this.updateCourseButton.Text = "Update course";
            this.updateCourseButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.updateCourseButton.UseVisualStyleBackColor = false;
            this.updateCourseButton.Click += new System.EventHandler(this.UpdateCourseButton_Click);
            this.updateCourseButton.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseDown);
            this.updateCourseButton.MouseEnter += new System.EventHandler(this.ProfessorButton_MouseEnter);
            this.updateCourseButton.MouseLeave += new System.EventHandler(this.ProfessorButton_MouseLeave);
            this.updateCourseButton.MouseMove += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseMove);
            // 
            // manageCoursesPanel
            // 
            this.manageCoursesPanel.AutoScroll = true;
            this.manageCoursesPanel.Controls.Add(this.courseClearInputButton);
            this.manageCoursesPanel.Controls.Add(this.courseNameTarget);
            this.manageCoursesPanel.Controls.Add(this.searchByCourseNameLbl);
            this.manageCoursesPanel.Controls.Add(this.searchBySubLbl);
            this.manageCoursesPanel.Controls.Add(this.coursesTable);
            this.manageCoursesPanel.Controls.Add(this.courseSubjectTarget);
            this.manageCoursesPanel.Controls.Add(this.searchCourseButton);
            this.manageCoursesPanel.Location = new System.Drawing.Point(3, 506);
            this.manageCoursesPanel.Name = "manageCoursesPanel";
            this.manageCoursesPanel.Size = new System.Drawing.Size(963, 535);
            this.manageCoursesPanel.TabIndex = 69;
            // 
            // courseClearInputButton
            // 
            this.courseClearInputButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(239)))), ((int)(((byte)(240)))));
            this.courseClearInputButton.FlatAppearance.BorderSize = 0;
            this.courseClearInputButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.courseClearInputButton.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            this.courseClearInputButton.Image = ((System.Drawing.Image)(resources.GetObject("courseClearInputButton.Image")));
            this.courseClearInputButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.courseClearInputButton.Location = new System.Drawing.Point(34, 7);
            this.courseClearInputButton.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.courseClearInputButton.Name = "courseClearInputButton";
            this.courseClearInputButton.Size = new System.Drawing.Size(200, 60);
            this.courseClearInputButton.TabIndex = 57;
            this.courseClearInputButton.Text = "Clear all input boxes";
            this.courseClearInputButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.courseClearInputButton.UseVisualStyleBackColor = false;
            this.courseClearInputButton.Click += new System.EventHandler(this.CourseClearInputButton_Click);
            this.courseClearInputButton.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseDown);
            this.courseClearInputButton.MouseEnter += new System.EventHandler(this.ProfessorButton_MouseEnter);
            this.courseClearInputButton.MouseLeave += new System.EventHandler(this.ProfessorButton_MouseLeave);
            this.courseClearInputButton.MouseMove += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseMove);
            // 
            // courseNameTarget
            // 
            this.courseNameTarget.BackColor = System.Drawing.SystemColors.Window;
            this.courseNameTarget.BorderColor = System.Drawing.Color.Gray;
            this.courseNameTarget.BorderFocusColor = System.Drawing.Color.CornflowerBlue;
            this.courseNameTarget.BorderRadius = 10;
            this.courseNameTarget.BorderSize = 2;
            this.courseNameTarget.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.courseNameTarget.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.courseNameTarget.Location = new System.Drawing.Point(293, 31);
            this.courseNameTarget.Margin = new System.Windows.Forms.Padding(4);
            this.courseNameTarget.Multiline = false;
            this.courseNameTarget.Name = "courseNameTarget";
            this.courseNameTarget.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.courseNameTarget.PasswordChar = false;
            this.courseNameTarget.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.courseNameTarget.PlaceholderText = "";
            this.courseNameTarget.RemoveNewline = false;
            this.courseNameTarget.Size = new System.Drawing.Size(612, 32);
            this.courseNameTarget.TabIndex = 53;
            this.courseNameTarget.Texts = "";
            this.courseNameTarget.UnderlinedStyle = false;
            // 
            // searchByCourseNameLbl
            // 
            this.searchByCourseNameLbl.AutoSize = true;
            this.searchByCourseNameLbl.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.searchByCourseNameLbl.Location = new System.Drawing.Point(496, 4);
            this.searchByCourseNameLbl.Name = "searchByCourseNameLbl";
            this.searchByCourseNameLbl.Size = new System.Drawing.Size(203, 20);
            this.searchByCourseNameLbl.TabIndex = 52;
            this.searchByCourseNameLbl.Text = "By course name/abbreviation";
            // 
            // searchBySubLbl
            // 
            this.searchBySubLbl.AutoSize = true;
            this.searchBySubLbl.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.searchBySubLbl.Location = new System.Drawing.Point(529, 81);
            this.searchBySubLbl.Name = "searchBySubLbl";
            this.searchBySubLbl.Size = new System.Drawing.Size(129, 20);
            this.searchBySubLbl.TabIndex = 51;
            this.searchBySubLbl.Text = "By course subjects";
            // 
            // coursesTable
            // 
            this.coursesTable.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.coursesTable.Location = new System.Drawing.Point(27, 164);
            this.coursesTable.Name = "coursesTable";
            this.coursesTable.Size = new System.Drawing.Size(920, 367);
            this.coursesTable.TabIndex = 49;
            this.coursesTable.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.CoursesTable_CellContentClick);
            // 
            // courseSubjectTarget
            // 
            this.courseSubjectTarget.BackColor = System.Drawing.SystemColors.Window;
            this.courseSubjectTarget.BorderColor = System.Drawing.Color.Gray;
            this.courseSubjectTarget.BorderFocusColor = System.Drawing.Color.CornflowerBlue;
            this.courseSubjectTarget.BorderRadius = 10;
            this.courseSubjectTarget.BorderSize = 2;
            this.courseSubjectTarget.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.courseSubjectTarget.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.courseSubjectTarget.Location = new System.Drawing.Point(294, 108);
            this.courseSubjectTarget.Margin = new System.Windows.Forms.Padding(4);
            this.courseSubjectTarget.Multiline = false;
            this.courseSubjectTarget.Name = "courseSubjectTarget";
            this.courseSubjectTarget.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.courseSubjectTarget.PasswordChar = false;
            this.courseSubjectTarget.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.courseSubjectTarget.PlaceholderText = "";
            this.courseSubjectTarget.RemoveNewline = false;
            this.courseSubjectTarget.Size = new System.Drawing.Size(611, 32);
            this.courseSubjectTarget.TabIndex = 48;
            this.courseSubjectTarget.Texts = "";
            this.courseSubjectTarget.UnderlinedStyle = false;
            // 
            // searchCourseButton
            // 
            this.searchCourseButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(239)))), ((int)(((byte)(240)))));
            this.searchCourseButton.FlatAppearance.BorderSize = 0;
            this.searchCourseButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.searchCourseButton.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            this.searchCourseButton.Image = ((System.Drawing.Image)(resources.GetObject("searchCourseButton.Image")));
            this.searchCourseButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.searchCourseButton.Location = new System.Drawing.Point(52, 87);
            this.searchCourseButton.Name = "searchCourseButton";
            this.searchCourseButton.Size = new System.Drawing.Size(161, 57);
            this.searchCourseButton.TabIndex = 45;
            this.searchCourseButton.Text = "Search course";
            this.searchCourseButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.searchCourseButton.UseVisualStyleBackColor = false;
            this.searchCourseButton.Click += new System.EventHandler(this.SearchCourseButton_Click);
            this.searchCourseButton.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseDown);
            this.searchCourseButton.MouseEnter += new System.EventHandler(this.ProfessorButton_MouseEnter);
            this.searchCourseButton.MouseLeave += new System.EventHandler(this.ProfessorButton_MouseLeave);
            this.searchCourseButton.MouseMove += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseMove);
            // 
            // professorStatistics
            // 
            chartArea1.AxisX.IsLabelAutoFit = false;
            chartArea1.AxisX.LabelStyle.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            chartArea1.AxisY.Interval = 0.2D;
            chartArea1.Name = "FeedbackArea";
            this.professorStatistics.ChartAreas.Add(chartArea1);
            this.professorStatistics.Location = new System.Drawing.Point(8, 121);
            this.professorStatistics.Name = "professorStatistics";
            series1.ChartArea = "FeedbackArea";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Bar;
            series1.Name = "profStatsSeries";
            series1.XValueType = System.Windows.Forms.DataVisualization.Charting.ChartValueType.Single;
            series1.YValueType = System.Windows.Forms.DataVisualization.Charting.ChartValueType.Double;
            this.professorStatistics.Series.Add(series1);
            this.professorStatistics.Size = new System.Drawing.Size(966, 480);
            this.professorStatistics.TabIndex = 73;
            this.professorStatistics.Text = "N/A";
            title1.Font = new System.Drawing.Font("Segoe UI", 10F);
            title1.Name = "chartTitle";
            title1.Text = "Chart Title";
            this.professorStatistics.Titles.Add(title1);
            this.professorStatistics.Paint += new System.Windows.Forms.PaintEventHandler(this.TopTenChart_Paint);
            // 
            // returnToProfPanel
            // 
            this.returnToProfPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(239)))), ((int)(((byte)(240)))));
            this.returnToProfPanel.FlatAppearance.BorderSize = 0;
            this.returnToProfPanel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.returnToProfPanel.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.returnToProfPanel.Image = ((System.Drawing.Image)(resources.GetObject("returnToProfPanel.Image")));
            this.returnToProfPanel.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.returnToProfPanel.Location = new System.Drawing.Point(725, 45);
            this.returnToProfPanel.Name = "returnToProfPanel";
            this.returnToProfPanel.Size = new System.Drawing.Size(219, 60);
            this.returnToProfPanel.TabIndex = 83;
            this.returnToProfPanel.Text = "Close statistics panel";
            this.returnToProfPanel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.returnToProfPanel.UseVisualStyleBackColor = false;
            this.returnToProfPanel.Click += new System.EventHandler(this.ReturnToProfPanel_Click);
            this.returnToProfPanel.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseDown);
            this.returnToProfPanel.MouseEnter += new System.EventHandler(this.ProfessorButton_MouseEnter);
            this.returnToProfPanel.MouseLeave += new System.EventHandler(this.ProfessorButton_MouseLeave);
            this.returnToProfPanel.MouseMove += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseMove);
            // 
            // changeQuestionButton
            // 
            this.changeQuestionButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(239)))), ((int)(((byte)(240)))));
            this.changeQuestionButton.FlatAppearance.BorderSize = 0;
            this.changeQuestionButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.changeQuestionButton.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.changeQuestionButton.Image = ((System.Drawing.Image)(resources.GetObject("changeQuestionButton.Image")));
            this.changeQuestionButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.changeQuestionButton.Location = new System.Drawing.Point(71, 2);
            this.changeQuestionButton.Name = "changeQuestionButton";
            this.changeQuestionButton.Size = new System.Drawing.Size(196, 58);
            this.changeQuestionButton.TabIndex = 82;
            this.changeQuestionButton.Text = "Change question";
            this.changeQuestionButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.changeQuestionButton.UseVisualStyleBackColor = false;
            this.changeQuestionButton.Click += new System.EventHandler(this.ChangeQuestionButton_Click);
            this.changeQuestionButton.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseDown);
            this.changeQuestionButton.MouseEnter += new System.EventHandler(this.ProfessorButton_MouseEnter);
            this.changeQuestionButton.MouseLeave += new System.EventHandler(this.ProfessorButton_MouseLeave);
            this.changeQuestionButton.MouseMove += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseMove);
            // 
            // commentQuestionLabel
            // 
            this.commentQuestionLabel.AutoSize = true;
            this.commentQuestionLabel.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.commentQuestionLabel.Location = new System.Drawing.Point(3, 81);
            this.commentQuestionLabel.MaximumSize = new System.Drawing.Size(335, 0);
            this.commentQuestionLabel.Name = "commentQuestionLabel";
            this.commentQuestionLabel.Padding = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.commentQuestionLabel.Size = new System.Drawing.Size(298, 31);
            this.commentQuestionLabel.TabIndex = 81;
            this.commentQuestionLabel.Text = "Current comment box question goes here";
            // 
            // commentsPanel
            // 
            this.commentsPanel.AutoScroll = true;
            this.commentsPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.commentsPanel.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.commentsPanel.Location = new System.Drawing.Point(639, 119);
            this.commentsPanel.Name = "commentsPanel";
            this.commentsPanel.Size = new System.Drawing.Size(335, 471);
            this.commentsPanel.TabIndex = 80;
            // 
            // syStatsLabel
            // 
            this.syStatsLabel.AutoSize = true;
            this.syStatsLabel.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.syStatsLabel.Location = new System.Drawing.Point(200, 48);
            this.syStatsLabel.Name = "syStatsLabel";
            this.syStatsLabel.Size = new System.Drawing.Size(112, 20);
            this.syStatsLabel.TabIndex = 79;
            this.syStatsLabel.Text = "Select semester";
            // 
            // semStatsLabel
            // 
            this.semStatsLabel.AutoSize = true;
            this.semStatsLabel.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.semStatsLabel.Location = new System.Drawing.Point(44, 48);
            this.semStatsLabel.Name = "semStatsLabel";
            this.semStatsLabel.Size = new System.Drawing.Size(128, 20);
            this.semStatsLabel.TabIndex = 78;
            this.semStatsLabel.Text = "Select school year";
            // 
            // statsYearMenu
            // 
            this.statsYearMenu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.statsYearMenu.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.statsYearMenu.FormattingEnabled = true;
            this.statsYearMenu.Location = new System.Drawing.Point(44, 76);
            this.statsYearMenu.Name = "statsYearMenu";
            this.statsYearMenu.Size = new System.Drawing.Size(127, 28);
            this.statsYearMenu.TabIndex = 77;
            this.profToolTip.SetToolTip(this.statsYearMenu, "The \"All School Year\" is only\r\napplicable for the pie chart.\r\n");
            this.statsYearMenu.TextChanged += new System.EventHandler(this.StatsYearMenu_TextChanged);
            // 
            // statsSemesterMenu
            // 
            this.statsSemesterMenu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.statsSemesterMenu.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.statsSemesterMenu.FormattingEnabled = true;
            this.statsSemesterMenu.Items.AddRange(new object[] {
            "1st Semester",
            "2nd Semester",
            "All Semester"});
            this.statsSemesterMenu.Location = new System.Drawing.Point(195, 76);
            this.statsSemesterMenu.Name = "statsSemesterMenu";
            this.statsSemesterMenu.Size = new System.Drawing.Size(121, 28);
            this.statsSemesterMenu.TabIndex = 76;
            this.statsSemesterMenu.TextChanged += new System.EventHandler(this.StatsSemesterMenu_TextChanged);
            // 
            // viewCurrentStatsData
            // 
            this.viewCurrentStatsData.AutoSize = true;
            this.viewCurrentStatsData.Font = new System.Drawing.Font("Segoe UI", 10.25F);
            this.viewCurrentStatsData.Location = new System.Drawing.Point(57, 16);
            this.viewCurrentStatsData.Name = "viewCurrentStatsData";
            this.viewCurrentStatsData.Size = new System.Drawing.Size(108, 23);
            this.viewCurrentStatsData.TabIndex = 75;
            this.viewCurrentStatsData.Text = "Current Data";
            this.viewCurrentStatsData.UseVisualStyleBackColor = true;
            this.viewCurrentStatsData.CheckedChanged += new System.EventHandler(this.ViewCurrentStatsData_CheckedChanged);
            // 
            // viewArchivedStatsData
            // 
            this.viewArchivedStatsData.AutoSize = true;
            this.viewArchivedStatsData.Font = new System.Drawing.Font("Segoe UI", 10.25F);
            this.viewArchivedStatsData.Location = new System.Drawing.Point(201, 16);
            this.viewArchivedStatsData.Name = "viewArchivedStatsData";
            this.viewArchivedStatsData.Size = new System.Drawing.Size(114, 23);
            this.viewArchivedStatsData.TabIndex = 74;
            this.viewArchivedStatsData.Text = "Archived Data";
            this.viewArchivedStatsData.UseVisualStyleBackColor = true;
            this.viewArchivedStatsData.CheckedChanged += new System.EventHandler(this.ViewArchiveStatsData_CheckedChanged);
            // 
            // topTenYearLabel
            // 
            this.topTenYearLabel.AutoSize = true;
            this.topTenYearLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.topTenYearLabel.Location = new System.Drawing.Point(812, 338);
            this.topTenYearLabel.Name = "topTenYearLabel";
            this.topTenYearLabel.Size = new System.Drawing.Size(128, 20);
            this.topTenYearLabel.TabIndex = 11;
            this.topTenYearLabel.Text = "Select school year";
            // 
            // topTenSemLabel
            // 
            this.topTenSemLabel.AutoSize = true;
            this.topTenSemLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.topTenSemLabel.Location = new System.Drawing.Point(814, 260);
            this.topTenSemLabel.Name = "topTenSemLabel";
            this.topTenSemLabel.Size = new System.Drawing.Size(112, 20);
            this.topTenSemLabel.TabIndex = 10;
            this.topTenSemLabel.Text = "Select semester";
            // 
            // topTenSemesterMenu
            // 
            this.topTenSemesterMenu.BackColor = System.Drawing.SystemColors.Control;
            this.topTenSemesterMenu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.topTenSemesterMenu.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.topTenSemesterMenu.ForeColor = System.Drawing.SystemColors.WindowText;
            this.topTenSemesterMenu.FormattingEnabled = true;
            this.topTenSemesterMenu.Items.AddRange(new object[] {
            "1st Semester",
            "2nd Semester",
            "All Semester"});
            this.topTenSemesterMenu.Location = new System.Drawing.Point(815, 285);
            this.topTenSemesterMenu.Name = "topTenSemesterMenu";
            this.topTenSemesterMenu.Size = new System.Drawing.Size(122, 28);
            this.topTenSemesterMenu.TabIndex = 9;
            this.topTenSemesterMenu.TextChanged += new System.EventHandler(this.TopTenSemesterMenu_TextChanged);
            // 
            // topTenYearMenu
            // 
            this.topTenYearMenu.BackColor = System.Drawing.SystemColors.Control;
            this.topTenYearMenu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.topTenYearMenu.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.topTenYearMenu.ForeColor = System.Drawing.SystemColors.WindowText;
            this.topTenYearMenu.FormattingEnabled = true;
            this.topTenYearMenu.Items.AddRange(new object[] {
            "0000 - 0000"});
            this.topTenYearMenu.Location = new System.Drawing.Point(815, 365);
            this.topTenYearMenu.Name = "topTenYearMenu";
            this.topTenYearMenu.Size = new System.Drawing.Size(122, 28);
            this.topTenYearMenu.TabIndex = 8;
            this.topTenYearMenu.TextChanged += new System.EventHandler(this.TopTenYearMenu_TextChanged);
            // 
            // archiveTopTen
            // 
            this.archiveTopTen.AutoSize = true;
            this.archiveTopTen.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.archiveTopTen.Location = new System.Drawing.Point(817, 208);
            this.archiveTopTen.Name = "archiveTopTen";
            this.archiveTopTen.Size = new System.Drawing.Size(113, 24);
            this.archiveTopTen.TabIndex = 7;
            this.archiveTopTen.Text = "Archive Data";
            this.archiveTopTen.UseVisualStyleBackColor = true;
            this.archiveTopTen.CheckedChanged += new System.EventHandler(this.ArchiveTopTen_CheckedChanged);
            // 
            // currentTopTen
            // 
            this.currentTopTen.AutoSize = true;
            this.currentTopTen.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.currentTopTen.Location = new System.Drawing.Point(817, 156);
            this.currentTopTen.Name = "currentTopTen";
            this.currentTopTen.Size = new System.Drawing.Size(112, 24);
            this.currentTopTen.TabIndex = 6;
            this.currentTopTen.Text = "Current Data";
            this.currentTopTen.UseVisualStyleBackColor = true;
            this.currentTopTen.CheckedChanged += new System.EventHandler(this.CurrentTopTen_CheckedChanged);
            // 
            // topTenLabel
            // 
            this.topTenLabel.AutoSize = true;
            this.topTenLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.topTenLabel.Location = new System.Drawing.Point(228, 20);
            this.topTenLabel.Name = "topTenLabel";
            this.topTenLabel.Size = new System.Drawing.Size(182, 20);
            this.topTenLabel.TabIndex = 5;
            this.topTenLabel.Text = "(Professor and Subject) by";
            // 
            // profCategoryMenu
            // 
            this.profCategoryMenu.BackColor = System.Drawing.SystemColors.Control;
            this.profCategoryMenu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.profCategoryMenu.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.profCategoryMenu.ForeColor = System.Drawing.SystemColors.WindowText;
            this.profCategoryMenu.FormattingEnabled = true;
            this.profCategoryMenu.Items.AddRange(new object[] {
            "Score (Highest)",
            "Score (Lowest)",
            "Feedback Received (Highest)",
            "Feedback Received (Lowest)",
            "Comment 1 Amount",
            "Comment 2 Amount"});
            this.profCategoryMenu.Location = new System.Drawing.Point(413, 16);
            this.profCategoryMenu.Name = "profCategoryMenu";
            this.profCategoryMenu.Size = new System.Drawing.Size(216, 28);
            this.profCategoryMenu.TabIndex = 4;
            this.profCategoryMenu.SelectedIndexChanged += new System.EventHandler(this.ProfCategoryMenu_SelectedIndexChanged);
            // 
            // topTenChart
            // 
            chartArea2.Name = "topTenChartArea";
            this.topTenChart.ChartAreas.Add(chartArea2);
            legend1.Name = "Legend1";
            this.topTenChart.Legends.Add(legend1);
            this.topTenChart.Location = new System.Drawing.Point(4, 10);
            this.topTenChart.Name = "topTenChart";
            this.topTenChart.Size = new System.Drawing.Size(947, 440);
            this.topTenChart.TabIndex = 0;
            this.topTenChart.Text = "chart1";
            title2.Font = new System.Drawing.Font("Segoe UI", 10F);
            title2.Name = "overallChartTitle";
            title2.Text = "Chart Title";
            this.topTenChart.Titles.Add(title2);
            this.topTenChart.Paint += new System.Windows.Forms.PaintEventHandler(this.TopTenChart_Paint);
            // 
            // adminDashboardPanel
            // 
            this.adminDashboardPanel.AutoScroll = true;
            this.adminDashboardPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(239)))), ((int)(((byte)(240)))));
            this.adminDashboardPanel.Controls.Add(this.topAdminPanel);
            this.adminDashboardPanel.Controls.Add(this.adminTopPanel);
            this.adminDashboardPanel.Controls.Add(this.adminGraphPanel);
            this.adminDashboardPanel.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.adminDashboardPanel.Location = new System.Drawing.Point(0, 84);
            this.adminDashboardPanel.Name = "adminDashboardPanel";
            this.adminDashboardPanel.Size = new System.Drawing.Size(12, 12);
            this.adminDashboardPanel.TabIndex = 76;
            this.adminDashboardPanel.WrapContents = false;
            // 
            // topAdminPanel
            // 
            this.topAdminPanel.Controls.Add(this.guidelinesLabel);
            this.topAdminPanel.Controls.Add(this.archiveStudLabel);
            this.topAdminPanel.Controls.Add(this.currentStudLabel);
            this.topAdminPanel.Controls.Add(this.overStudSemester);
            this.topAdminPanel.Controls.Add(this.overallStudSchoolYear);
            this.topAdminPanel.Controls.Add(this.archiveOverallStudent);
            this.topAdminPanel.Controls.Add(this.currentOverallStudent);
            this.topAdminPanel.Controls.Add(this.overallChart);
            this.topAdminPanel.Location = new System.Drawing.Point(3, 3);
            this.topAdminPanel.Name = "topAdminPanel";
            this.topAdminPanel.Size = new System.Drawing.Size(959, 467);
            this.topAdminPanel.TabIndex = 2;
            // 
            // guidelinesLabel
            // 
            this.guidelinesLabel.AutoSize = true;
            this.guidelinesLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guidelinesLabel.Location = new System.Drawing.Point(755, 287);
            this.guidelinesLabel.Name = "guidelinesLabel";
            this.guidelinesLabel.Size = new System.Drawing.Size(202, 120);
            this.guidelinesLabel.TabIndex = 18;
            this.guidelinesLabel.Text = "Feedback Ranking Guidelines\r\nRating: Feedback Score\r\nExcellent: Rating >= 4.0\r\nGo" +
    "od: 3.0 <= Rating < 4.0\r\nAverage: 2.0 <= Rating < 3.0\r\nPoor: 1.0 <= Rating < 2.0" +
    "";
            this.guidelinesLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // archiveStudLabel
            // 
            this.archiveStudLabel.AutoSize = true;
            this.archiveStudLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.archiveStudLabel.Location = new System.Drawing.Point(790, 200);
            this.archiveStudLabel.Name = "archiveStudLabel";
            this.archiveStudLabel.Size = new System.Drawing.Size(128, 20);
            this.archiveStudLabel.TabIndex = 17;
            this.archiveStudLabel.Text = "Select school year";
            // 
            // currentStudLabel
            // 
            this.currentStudLabel.AutoSize = true;
            this.currentStudLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.currentStudLabel.Location = new System.Drawing.Point(792, 133);
            this.currentStudLabel.Name = "currentStudLabel";
            this.currentStudLabel.Size = new System.Drawing.Size(112, 20);
            this.currentStudLabel.TabIndex = 16;
            this.currentStudLabel.Text = "Select semester";
            // 
            // overStudSemester
            // 
            this.overStudSemester.BackColor = System.Drawing.SystemColors.Control;
            this.overStudSemester.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.overStudSemester.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.overStudSemester.ForeColor = System.Drawing.SystemColors.WindowText;
            this.overStudSemester.FormattingEnabled = true;
            this.overStudSemester.Items.AddRange(new object[] {
            "1st Semester",
            "2nd Semester",
            "All Semester"});
            this.overStudSemester.Location = new System.Drawing.Point(793, 158);
            this.overStudSemester.Name = "overStudSemester";
            this.overStudSemester.Size = new System.Drawing.Size(125, 28);
            this.overStudSemester.TabIndex = 15;
            this.overStudSemester.TextChanged += new System.EventHandler(this.OverStudSemester_TextChanged);
            // 
            // overallStudSchoolYear
            // 
            this.overallStudSchoolYear.BackColor = System.Drawing.SystemColors.Control;
            this.overallStudSchoolYear.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.overallStudSchoolYear.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.overallStudSchoolYear.ForeColor = System.Drawing.SystemColors.WindowText;
            this.overallStudSchoolYear.FormattingEnabled = true;
            this.overallStudSchoolYear.Items.AddRange(new object[] {
            "0000 - 0000"});
            this.overallStudSchoolYear.Location = new System.Drawing.Point(793, 227);
            this.overallStudSchoolYear.Name = "overallStudSchoolYear";
            this.overallStudSchoolYear.Size = new System.Drawing.Size(125, 28);
            this.overallStudSchoolYear.TabIndex = 14;
            this.overallStudSchoolYear.TextChanged += new System.EventHandler(this.OverallStudSchoolYear_TextChanged);
            // 
            // archiveOverallStudent
            // 
            this.archiveOverallStudent.AutoSize = true;
            this.archiveOverallStudent.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.archiveOverallStudent.Location = new System.Drawing.Point(795, 86);
            this.archiveOverallStudent.Name = "archiveOverallStudent";
            this.archiveOverallStudent.Size = new System.Drawing.Size(113, 24);
            this.archiveOverallStudent.TabIndex = 13;
            this.archiveOverallStudent.Text = "Archive Data";
            this.archiveOverallStudent.UseVisualStyleBackColor = true;
            this.archiveOverallStudent.CheckedChanged += new System.EventHandler(this.ArchiveOverallStudent_CheckedChanged);
            // 
            // currentOverallStudent
            // 
            this.currentOverallStudent.AutoSize = true;
            this.currentOverallStudent.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.currentOverallStudent.Location = new System.Drawing.Point(795, 44);
            this.currentOverallStudent.Name = "currentOverallStudent";
            this.currentOverallStudent.Size = new System.Drawing.Size(112, 24);
            this.currentOverallStudent.TabIndex = 12;
            this.currentOverallStudent.Text = "Current Data";
            this.currentOverallStudent.UseVisualStyleBackColor = true;
            this.currentOverallStudent.CheckedChanged += new System.EventHandler(this.CurrentOverallStudent_CheckedChanged);
            // 
            // overallChart
            // 
            chartArea3.Name = "overallChartArea";
            this.overallChart.ChartAreas.Add(chartArea3);
            legend2.Name = "Legend1";
            this.overallChart.Legends.Add(legend2);
            this.overallChart.Location = new System.Drawing.Point(4, 6);
            this.overallChart.Name = "overallChart";
            series2.ChartArea = "overallChartArea";
            series2.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie;
            series2.Legend = "Legend1";
            series2.Name = "overallChartSeries";
            this.overallChart.Series.Add(series2);
            this.overallChart.Size = new System.Drawing.Size(723, 454);
            this.overallChart.TabIndex = 0;
            title3.Font = new System.Drawing.Font("Segoe UI", 11F);
            title3.Name = "topTitle";
            title3.Text = "Overall Student Feedback Chart";
            this.overallChart.Titles.Add(title3);
            this.overallChart.Paint += new System.Windows.Forms.PaintEventHandler(this.TopTenChart_Paint);
            // 
            // adminTopPanel
            // 
            this.adminTopPanel.Controls.Add(this.topNMenu);
            this.adminTopPanel.Controls.Add(this.topLabel);
            this.adminTopPanel.Controls.Add(this.topTenYearLabel);
            this.adminTopPanel.Controls.Add(this.profCategoryMenu);
            this.adminTopPanel.Controls.Add(this.topTenSemLabel);
            this.adminTopPanel.Controls.Add(this.topTenProfessorsTable);
            this.adminTopPanel.Controls.Add(this.topTenSemesterMenu);
            this.adminTopPanel.Controls.Add(this.topTenLabel);
            this.adminTopPanel.Controls.Add(this.topTenYearMenu);
            this.adminTopPanel.Controls.Add(this.nextSemesterButton);
            this.adminTopPanel.Controls.Add(this.archiveTopTen);
            this.adminTopPanel.Controls.Add(this.currentTopTen);
            this.adminTopPanel.Location = new System.Drawing.Point(3, 476);
            this.adminTopPanel.Name = "adminTopPanel";
            this.adminTopPanel.Size = new System.Drawing.Size(959, 420);
            this.adminTopPanel.TabIndex = 0;
            // 
            // topNMenu
            // 
            this.topNMenu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.topNMenu.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.topNMenu.FormattingEnabled = true;
            this.topNMenu.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8",
            "9",
            "10"});
            this.topNMenu.Location = new System.Drawing.Point(186, 17);
            this.topNMenu.Name = "topNMenu";
            this.topNMenu.Size = new System.Drawing.Size(40, 28);
            this.topNMenu.TabIndex = 13;
            this.topNMenu.SelectedIndexChanged += new System.EventHandler(this.TopNMenu_SelectedIndexChanged);
            // 
            // topLabel
            // 
            this.topLabel.AutoSize = true;
            this.topLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.topLabel.Location = new System.Drawing.Point(149, 21);
            this.topLabel.Name = "topLabel";
            this.topLabel.Size = new System.Drawing.Size(34, 20);
            this.topLabel.TabIndex = 12;
            this.topLabel.Text = "Top";
            // 
            // adminGraphPanel
            // 
            this.adminGraphPanel.Controls.Add(this.topTenChart);
            this.adminGraphPanel.Location = new System.Drawing.Point(3, 902);
            this.adminGraphPanel.Name = "adminGraphPanel";
            this.adminGraphPanel.Size = new System.Drawing.Size(959, 457);
            this.adminGraphPanel.TabIndex = 1;
            // 
            // profToolTip
            // 
            this.profToolTip.AutomaticDelay = 0;
            this.profToolTip.AutoPopDelay = 15000;
            this.profToolTip.InitialDelay = 1;
            this.profToolTip.ReshowDelay = 1;
            // 
            // statsProfSubjectMenu
            // 
            this.statsProfSubjectMenu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.statsProfSubjectMenu.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.statsProfSubjectMenu.FormattingEnabled = true;
            this.statsProfSubjectMenu.Items.AddRange(new object[] {
            "1st Semester",
            "2nd Semester",
            "All Semester"});
            this.statsProfSubjectMenu.Location = new System.Drawing.Point(342, 76);
            this.statsProfSubjectMenu.Name = "statsProfSubjectMenu";
            this.statsProfSubjectMenu.Size = new System.Drawing.Size(341, 28);
            this.statsProfSubjectMenu.TabIndex = 84;
            this.profToolTip.SetToolTip(this.statsProfSubjectMenu, "This option only applies to the pie chart.");
            this.statsProfSubjectMenu.TextChanged += new System.EventHandler(this.StatsProfSubjectMenu_TextChanged);
            // 
            // allowSemUpdate
            // 
            this.allowSemUpdate.AutoSize = true;
            this.allowSemUpdate.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.allowSemUpdate.Location = new System.Drawing.Point(494, 424);
            this.allowSemUpdate.Name = "allowSemUpdate";
            this.allowSemUpdate.Size = new System.Drawing.Size(211, 24);
            this.allowSemUpdate.TabIndex = 30;
            this.allowSemUpdate.Text = "Allow updating of semester";
            this.profToolTip.SetToolTip(this.allowSemUpdate, "Check this checkbox if the user desires\r\nto modify the semester of a subject\r\n");
            this.allowSemUpdate.UseVisualStyleBackColor = true;
            // 
            // allowYearUpdate
            // 
            this.allowYearUpdate.AutoSize = true;
            this.allowYearUpdate.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.allowYearUpdate.Location = new System.Drawing.Point(494, 397);
            this.allowYearUpdate.Name = "allowYearUpdate";
            this.allowYearUpdate.Size = new System.Drawing.Size(215, 24);
            this.allowYearUpdate.TabIndex = 29;
            this.allowYearUpdate.Text = "Allow updating of year level";
            this.profToolTip.SetToolTip(this.allowYearUpdate, "Check this checkbox if the user desires\r\nto modify the year level of a subject");
            this.allowYearUpdate.UseVisualStyleBackColor = true;
            // 
            // professorStatisticsPanel
            // 
            this.professorStatisticsPanel.AutoScroll = true;
            this.professorStatisticsPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(239)))), ((int)(((byte)(240)))));
            this.professorStatisticsPanel.Controls.Add(this.topProfStatPanel);
            this.professorStatisticsPanel.Controls.Add(this.bottomProfStatPanel);
            this.professorStatisticsPanel.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.professorStatisticsPanel.Location = new System.Drawing.Point(0, 72);
            this.professorStatisticsPanel.Name = "professorStatisticsPanel";
            this.professorStatisticsPanel.Size = new System.Drawing.Size(12, 12);
            this.professorStatisticsPanel.TabIndex = 77;
            this.professorStatisticsPanel.WrapContents = false;
            // 
            // topProfStatPanel
            // 
            this.topProfStatPanel.Controls.Add(this.statSubLabel);
            this.topProfStatPanel.Controls.Add(this.statsProfSubjectMenu);
            this.topProfStatPanel.Controls.Add(this.returnToProfPanel);
            this.topProfStatPanel.Controls.Add(this.syStatsLabel);
            this.topProfStatPanel.Controls.Add(this.professorStatistics);
            this.topProfStatPanel.Controls.Add(this.semStatsLabel);
            this.topProfStatPanel.Controls.Add(this.viewArchivedStatsData);
            this.topProfStatPanel.Controls.Add(this.statsYearMenu);
            this.topProfStatPanel.Controls.Add(this.viewCurrentStatsData);
            this.topProfStatPanel.Controls.Add(this.statsSemesterMenu);
            this.topProfStatPanel.Location = new System.Drawing.Point(3, 3);
            this.topProfStatPanel.Name = "topProfStatPanel";
            this.topProfStatPanel.Size = new System.Drawing.Size(974, 608);
            this.topProfStatPanel.TabIndex = 0;
            // 
            // statSubLabel
            // 
            this.statSubLabel.AutoSize = true;
            this.statSubLabel.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.statSubLabel.Location = new System.Drawing.Point(434, 46);
            this.statSubLabel.Name = "statSubLabel";
            this.statSubLabel.Size = new System.Drawing.Size(166, 20);
            this.statSubLabel.TabIndex = 85;
            this.statSubLabel.Text = "Select professor subject";
            // 
            // bottomProfStatPanel
            // 
            this.bottomProfStatPanel.Controls.Add(this.profQuestionPanel);
            this.bottomProfStatPanel.Controls.Add(this.profChart);
            this.bottomProfStatPanel.Controls.Add(this.commentsPanel);
            this.bottomProfStatPanel.Location = new System.Drawing.Point(3, 617);
            this.bottomProfStatPanel.Name = "bottomProfStatPanel";
            this.bottomProfStatPanel.Size = new System.Drawing.Size(974, 596);
            this.bottomProfStatPanel.TabIndex = 1;
            // 
            // profQuestionPanel
            // 
            this.profQuestionPanel.AutoScroll = true;
            this.profQuestionPanel.Controls.Add(this.commentQuestionLabel);
            this.profQuestionPanel.Controls.Add(this.changeQuestionButton);
            this.profQuestionPanel.Location = new System.Drawing.Point(639, 4);
            this.profQuestionPanel.Margin = new System.Windows.Forms.Padding(3, 3, 3, 15);
            this.profQuestionPanel.Name = "profQuestionPanel";
            this.profQuestionPanel.Size = new System.Drawing.Size(335, 114);
            this.profQuestionPanel.TabIndex = 83;
            // 
            // profChart
            // 
            chartArea4.Name = "profChartArea";
            this.profChart.ChartAreas.Add(chartArea4);
            legend3.Name = "Legend1";
            this.profChart.Legends.Add(legend3);
            this.profChart.Location = new System.Drawing.Point(8, 6);
            this.profChart.Name = "profChart";
            series3.ChartArea = "profChartArea";
            series3.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie;
            series3.Legend = "Legend1";
            series3.Name = "profChartSeries";
            this.profChart.Series.Add(series3);
            this.profChart.Size = new System.Drawing.Size(611, 584);
            this.profChart.TabIndex = 1;
            title4.Font = new System.Drawing.Font("Segoe UI", 10F);
            title4.Name = "topTitle";
            title4.Text = "Chart Title";
            this.profChart.Titles.Add(title4);
            this.profChart.Paint += new System.Windows.Forms.PaintEventHandler(this.TopTenChart_Paint);
            // 
            // manageSubjectsButton
            // 
            this.manageSubjectsButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(239)))), ((int)(((byte)(240)))));
            this.manageSubjectsButton.FlatAppearance.BorderSize = 0;
            this.manageSubjectsButton.Font = new System.Drawing.Font("Segoe UI", 10.25F);
            this.manageSubjectsButton.Image = ((System.Drawing.Image)(resources.GetObject("manageSubjectsButton.Image")));
            this.manageSubjectsButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.manageSubjectsButton.Location = new System.Drawing.Point(13, 352);
            this.manageSubjectsButton.Name = "manageSubjectsButton";
            this.manageSubjectsButton.Size = new System.Drawing.Size(180, 57);
            this.manageSubjectsButton.TabIndex = 78;
            this.manageSubjectsButton.Text = "College subjects";
            this.manageSubjectsButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.manageSubjectsButton.UseVisualStyleBackColor = false;
            this.manageSubjectsButton.Click += new System.EventHandler(this.ManageSubjectsButton_Click);
            this.manageSubjectsButton.Paint += new System.Windows.Forms.PaintEventHandler(this.RoundedButton_Convert);
            this.manageSubjectsButton.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseDown);
            this.manageSubjectsButton.MouseEnter += new System.EventHandler(this.ProfessorButton_MouseEnter);
            this.manageSubjectsButton.MouseLeave += new System.EventHandler(this.ProfessorButton_MouseLeave);
            this.manageSubjectsButton.MouseMove += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseMove);
            // 
            // manageSubjectPanel
            // 
            this.manageSubjectPanel.AutoScroll = true;
            this.manageSubjectPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(239)))), ((int)(((byte)(240)))));
            this.manageSubjectPanel.Controls.Add(this.topSubjectPanel);
            this.manageSubjectPanel.Controls.Add(this.bottomSubjectPanel);
            this.manageSubjectPanel.Location = new System.Drawing.Point(0, 96);
            this.manageSubjectPanel.Name = "manageSubjectPanel";
            this.manageSubjectPanel.Size = new System.Drawing.Size(12, 12);
            this.manageSubjectPanel.TabIndex = 79;
            // 
            // topSubjectPanel
            // 
            this.topSubjectPanel.Controls.Add(this.allowSemUpdate);
            this.topSubjectPanel.Controls.Add(this.allowYearUpdate);
            this.topSubjectPanel.Controls.Add(this.newSubNameLabel);
            this.topSubjectPanel.Controls.Add(this.newSubName);
            this.topSubjectPanel.Controls.Add(this.subSemLabel);
            this.topSubjectPanel.Controls.Add(this.subYearLabel);
            this.topSubjectPanel.Controls.Add(this.subCourseLabel);
            this.topSubjectPanel.Controls.Add(this.subDescLabel);
            this.topSubjectPanel.Controls.Add(this.subCodeLabel);
            this.topSubjectPanel.Controls.Add(this.clearSubjectInputButton);
            this.topSubjectPanel.Controls.Add(this.subNameLabel);
            this.topSubjectPanel.Controls.Add(this.loadSubjectInfoButton);
            this.topSubjectPanel.Controls.Add(this.updateSubjectButton);
            this.topSubjectPanel.Controls.Add(this.removeSubjectButton);
            this.topSubjectPanel.Controls.Add(this.addSubjectButton);
            this.topSubjectPanel.Controls.Add(this.secondSemesterBox);
            this.topSubjectPanel.Controls.Add(this.firstSemesterBox);
            this.topSubjectPanel.Controls.Add(this.fourthYearBox);
            this.topSubjectPanel.Controls.Add(this.thirdYearBox);
            this.topSubjectPanel.Controls.Add(this.secondYearBox);
            this.topSubjectPanel.Controls.Add(this.subCourses);
            this.topSubjectPanel.Controls.Add(this.firstYearBox);
            this.topSubjectPanel.Controls.Add(this.subDesc);
            this.topSubjectPanel.Controls.Add(this.subCode);
            this.topSubjectPanel.Controls.Add(this.subName);
            this.topSubjectPanel.Location = new System.Drawing.Point(3, 3);
            this.topSubjectPanel.Name = "topSubjectPanel";
            this.topSubjectPanel.Size = new System.Drawing.Size(773, 461);
            this.topSubjectPanel.TabIndex = 0;
            // 
            // newSubNameLabel
            // 
            this.newSubNameLabel.AutoSize = true;
            this.newSubNameLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.newSubNameLabel.Location = new System.Drawing.Point(13, 76);
            this.newSubNameLabel.Name = "newSubNameLabel";
            this.newSubNameLabel.Size = new System.Drawing.Size(131, 20);
            this.newSubNameLabel.TabIndex = 28;
            this.newSubNameLabel.Text = "New subject name";
            // 
            // newSubName
            // 
            this.newSubName.BackColor = System.Drawing.SystemColors.Window;
            this.newSubName.BorderColor = System.Drawing.Color.Gray;
            this.newSubName.BorderFocusColor = System.Drawing.Color.CornflowerBlue;
            this.newSubName.BorderRadius = 10;
            this.newSubName.BorderSize = 2;
            this.newSubName.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.newSubName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.newSubName.Location = new System.Drawing.Point(146, 69);
            this.newSubName.Margin = new System.Windows.Forms.Padding(4);
            this.newSubName.Multiline = false;
            this.newSubName.Name = "newSubName";
            this.newSubName.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.newSubName.PasswordChar = false;
            this.newSubName.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.newSubName.PlaceholderText = "";
            this.newSubName.RemoveNewline = false;
            this.newSubName.Size = new System.Drawing.Size(289, 35);
            this.newSubName.TabIndex = 27;
            this.newSubName.Texts = "";
            this.newSubName.UnderlinedStyle = false;
            // 
            // subSemLabel
            // 
            this.subSemLabel.AutoSize = true;
            this.subSemLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.subSemLabel.Location = new System.Drawing.Point(641, 73);
            this.subSemLabel.Name = "subSemLabel";
            this.subSemLabel.Size = new System.Drawing.Size(123, 20);
            this.subSemLabel.TabIndex = 25;
            this.subSemLabel.Text = "Subject Semester";
            // 
            // subYearLabel
            // 
            this.subYearLabel.AutoSize = true;
            this.subYearLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.subYearLabel.Location = new System.Drawing.Point(488, 73);
            this.subYearLabel.Name = "subYearLabel";
            this.subYearLabel.Size = new System.Drawing.Size(128, 20);
            this.subYearLabel.TabIndex = 24;
            this.subYearLabel.Text = "Subject Year Level";
            // 
            // subCourseLabel
            // 
            this.subCourseLabel.AutoSize = true;
            this.subCourseLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.subCourseLabel.Location = new System.Drawing.Point(29, 173);
            this.subCourseLabel.Name = "subCourseLabel";
            this.subCourseLabel.Size = new System.Drawing.Size(113, 20);
            this.subCourseLabel.TabIndex = 23;
            this.subCourseLabel.Text = "Subject Courses";
            // 
            // subDescLabel
            // 
            this.subDescLabel.AutoSize = true;
            this.subDescLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.subDescLabel.Location = new System.Drawing.Point(4, 219);
            this.subDescLabel.Name = "subDescLabel";
            this.subDescLabel.Size = new System.Drawing.Size(138, 20);
            this.subDescLabel.TabIndex = 22;
            this.subDescLabel.Text = "Subject Description";
            // 
            // subCodeLabel
            // 
            this.subCodeLabel.AutoSize = true;
            this.subCodeLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.subCodeLabel.Location = new System.Drawing.Point(47, 124);
            this.subCodeLabel.Name = "subCodeLabel";
            this.subCodeLabel.Size = new System.Drawing.Size(97, 20);
            this.subCodeLabel.TabIndex = 21;
            this.subCodeLabel.Text = "Subject Code";
            // 
            // clearSubjectInputButton
            // 
            this.clearSubjectInputButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(239)))), ((int)(((byte)(240)))));
            this.clearSubjectInputButton.FlatAppearance.BorderSize = 0;
            this.clearSubjectInputButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.clearSubjectInputButton.Font = new System.Drawing.Font("Segoe UI", 10.25F);
            this.clearSubjectInputButton.Image = ((System.Drawing.Image)(resources.GetObject("clearSubjectInputButton.Image")));
            this.clearSubjectInputButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.clearSubjectInputButton.Location = new System.Drawing.Point(93, 394);
            this.clearSubjectInputButton.Name = "clearSubjectInputButton";
            this.clearSubjectInputButton.Size = new System.Drawing.Size(162, 57);
            this.clearSubjectInputButton.TabIndex = 15;
            this.clearSubjectInputButton.Text = "Clear all input";
            this.clearSubjectInputButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.clearSubjectInputButton.UseVisualStyleBackColor = false;
            this.clearSubjectInputButton.Click += new System.EventHandler(this.ClearSubjectInputButton_Click);
            this.clearSubjectInputButton.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseDown);
            this.clearSubjectInputButton.MouseEnter += new System.EventHandler(this.ProfessorButton_MouseEnter);
            this.clearSubjectInputButton.MouseLeave += new System.EventHandler(this.ProfessorButton_MouseLeave);
            this.clearSubjectInputButton.MouseMove += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseMove);
            // 
            // subNameLabel
            // 
            this.subNameLabel.AutoSize = true;
            this.subNameLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.subNameLabel.Location = new System.Drawing.Point(213, 21);
            this.subNameLabel.Name = "subNameLabel";
            this.subNameLabel.Size = new System.Drawing.Size(99, 20);
            this.subNameLabel.TabIndex = 20;
            this.subNameLabel.Text = "Subject name";
            // 
            // loadSubjectInfoButton
            // 
            this.loadSubjectInfoButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(239)))), ((int)(((byte)(240)))));
            this.loadSubjectInfoButton.FlatAppearance.BorderSize = 0;
            this.loadSubjectInfoButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.loadSubjectInfoButton.Font = new System.Drawing.Font("Segoe UI", 10.25F);
            this.loadSubjectInfoButton.Image = ((System.Drawing.Image)(resources.GetObject("loadSubjectInfoButton.Image")));
            this.loadSubjectInfoButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.loadSubjectInfoButton.Location = new System.Drawing.Point(480, 325);
            this.loadSubjectInfoButton.Name = "loadSubjectInfoButton";
            this.loadSubjectInfoButton.Size = new System.Drawing.Size(231, 57);
            this.loadSubjectInfoButton.TabIndex = 13;
            this.loadSubjectInfoButton.Text = "Load subject information";
            this.loadSubjectInfoButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.loadSubjectInfoButton.UseVisualStyleBackColor = false;
            this.loadSubjectInfoButton.Click += new System.EventHandler(this.LoadSubjectInfoButton_Click);
            this.loadSubjectInfoButton.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseDown);
            this.loadSubjectInfoButton.MouseEnter += new System.EventHandler(this.ProfessorButton_MouseEnter);
            this.loadSubjectInfoButton.MouseLeave += new System.EventHandler(this.ProfessorButton_MouseLeave);
            this.loadSubjectInfoButton.MouseMove += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseMove);
            // 
            // updateSubjectButton
            // 
            this.updateSubjectButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(239)))), ((int)(((byte)(240)))));
            this.updateSubjectButton.FlatAppearance.BorderSize = 0;
            this.updateSubjectButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.updateSubjectButton.Font = new System.Drawing.Font("Segoe UI", 10.25F);
            this.updateSubjectButton.Image = ((System.Drawing.Image)(resources.GetObject("updateSubjectButton.Image")));
            this.updateSubjectButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.updateSubjectButton.Location = new System.Drawing.Point(285, 394);
            this.updateSubjectButton.Name = "updateSubjectButton";
            this.updateSubjectButton.Size = new System.Drawing.Size(175, 57);
            this.updateSubjectButton.TabIndex = 12;
            this.updateSubjectButton.Text = "Update subject";
            this.updateSubjectButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.updateSubjectButton.UseVisualStyleBackColor = false;
            this.updateSubjectButton.Click += new System.EventHandler(this.UpdateSubjectButton_Click);
            this.updateSubjectButton.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseDown);
            this.updateSubjectButton.MouseEnter += new System.EventHandler(this.ProfessorButton_MouseEnter);
            this.updateSubjectButton.MouseLeave += new System.EventHandler(this.ProfessorButton_MouseLeave);
            this.updateSubjectButton.MouseMove += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseMove);
            // 
            // removeSubjectButton
            // 
            this.removeSubjectButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(239)))), ((int)(((byte)(240)))));
            this.removeSubjectButton.FlatAppearance.BorderSize = 0;
            this.removeSubjectButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.removeSubjectButton.Font = new System.Drawing.Font("Segoe UI", 10.25F);
            this.removeSubjectButton.Image = ((System.Drawing.Image)(resources.GetObject("removeSubjectButton.Image")));
            this.removeSubjectButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.removeSubjectButton.Location = new System.Drawing.Point(285, 325);
            this.removeSubjectButton.Name = "removeSubjectButton";
            this.removeSubjectButton.Size = new System.Drawing.Size(178, 57);
            this.removeSubjectButton.TabIndex = 11;
            this.removeSubjectButton.Text = "Remove subject";
            this.removeSubjectButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.removeSubjectButton.UseVisualStyleBackColor = false;
            this.removeSubjectButton.Click += new System.EventHandler(this.RemoveSubjectButton_Click);
            this.removeSubjectButton.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseDown);
            this.removeSubjectButton.MouseEnter += new System.EventHandler(this.ProfessorButton_MouseEnter);
            this.removeSubjectButton.MouseLeave += new System.EventHandler(this.ProfessorButton_MouseLeave);
            this.removeSubjectButton.MouseMove += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseMove);
            // 
            // addSubjectButton
            // 
            this.addSubjectButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(239)))), ((int)(((byte)(240)))));
            this.addSubjectButton.FlatAppearance.BorderSize = 0;
            this.addSubjectButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.addSubjectButton.Font = new System.Drawing.Font("Segoe UI", 10.25F);
            this.addSubjectButton.Image = ((System.Drawing.Image)(resources.GetObject("addSubjectButton.Image")));
            this.addSubjectButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.addSubjectButton.Location = new System.Drawing.Point(97, 325);
            this.addSubjectButton.Name = "addSubjectButton";
            this.addSubjectButton.Size = new System.Drawing.Size(154, 57);
            this.addSubjectButton.TabIndex = 10;
            this.addSubjectButton.Text = "Add subject";
            this.addSubjectButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.addSubjectButton.UseVisualStyleBackColor = false;
            this.addSubjectButton.Click += new System.EventHandler(this.AddSubjectButton_Click);
            this.addSubjectButton.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseDown);
            this.addSubjectButton.MouseEnter += new System.EventHandler(this.ProfessorButton_MouseEnter);
            this.addSubjectButton.MouseLeave += new System.EventHandler(this.ProfessorButton_MouseLeave);
            this.addSubjectButton.MouseMove += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseMove);
            // 
            // secondSemesterBox
            // 
            this.secondSemesterBox.AutoSize = true;
            this.secondSemesterBox.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.secondSemesterBox.Location = new System.Drawing.Point(646, 133);
            this.secondSemesterBox.Name = "secondSemesterBox";
            this.secondSemesterBox.Size = new System.Drawing.Size(118, 24);
            this.secondSemesterBox.TabIndex = 9;
            this.secondSemesterBox.Text = "2nd Semester";
            this.secondSemesterBox.UseVisualStyleBackColor = true;
            // 
            // firstSemesterBox
            // 
            this.firstSemesterBox.AutoSize = true;
            this.firstSemesterBox.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.firstSemesterBox.Location = new System.Drawing.Point(646, 104);
            this.firstSemesterBox.Name = "firstSemesterBox";
            this.firstSemesterBox.Size = new System.Drawing.Size(112, 24);
            this.firstSemesterBox.TabIndex = 8;
            this.firstSemesterBox.Text = "1st Semester";
            this.firstSemesterBox.UseVisualStyleBackColor = true;
            // 
            // fourthYearBox
            // 
            this.fourthYearBox.AutoSize = true;
            this.fourthYearBox.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.fourthYearBox.Location = new System.Drawing.Point(492, 191);
            this.fourthYearBox.Name = "fourthYearBox";
            this.fourthYearBox.Size = new System.Drawing.Size(81, 24);
            this.fourthYearBox.TabIndex = 7;
            this.fourthYearBox.Text = "4th Year";
            this.fourthYearBox.UseVisualStyleBackColor = true;
            // 
            // thirdYearBox
            // 
            this.thirdYearBox.AutoSize = true;
            this.thirdYearBox.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.thirdYearBox.Location = new System.Drawing.Point(492, 162);
            this.thirdYearBox.Name = "thirdYearBox";
            this.thirdYearBox.Size = new System.Drawing.Size(82, 24);
            this.thirdYearBox.TabIndex = 6;
            this.thirdYearBox.Text = "3rd Year";
            this.thirdYearBox.UseVisualStyleBackColor = true;
            // 
            // secondYearBox
            // 
            this.secondYearBox.AutoSize = true;
            this.secondYearBox.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.secondYearBox.Location = new System.Drawing.Point(492, 133);
            this.secondYearBox.Name = "secondYearBox";
            this.secondYearBox.Size = new System.Drawing.Size(85, 24);
            this.secondYearBox.TabIndex = 5;
            this.secondYearBox.Text = "2nd Year";
            this.secondYearBox.UseVisualStyleBackColor = true;
            // 
            // subCourses
            // 
            this.subCourses.BackColor = System.Drawing.SystemColors.Window;
            this.subCourses.BorderColor = System.Drawing.Color.Gray;
            this.subCourses.BorderFocusColor = System.Drawing.Color.CornflowerBlue;
            this.subCourses.BorderRadius = 10;
            this.subCourses.BorderSize = 2;
            this.subCourses.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.subCourses.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.subCourses.Location = new System.Drawing.Point(145, 165);
            this.subCourses.Margin = new System.Windows.Forms.Padding(4);
            this.subCourses.Multiline = false;
            this.subCourses.Name = "subCourses";
            this.subCourses.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.subCourses.PasswordChar = false;
            this.subCourses.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.subCourses.PlaceholderText = "";
            this.subCourses.RemoveNewline = true;
            this.subCourses.Size = new System.Drawing.Size(289, 35);
            this.subCourses.TabIndex = 4;
            this.subCourses.Texts = "";
            this.subCourses.UnderlinedStyle = false;
            // 
            // firstYearBox
            // 
            this.firstYearBox.AutoSize = true;
            this.firstYearBox.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.firstYearBox.Location = new System.Drawing.Point(492, 104);
            this.firstYearBox.Name = "firstYearBox";
            this.firstYearBox.Size = new System.Drawing.Size(79, 24);
            this.firstYearBox.TabIndex = 3;
            this.firstYearBox.Text = "1st Year";
            this.firstYearBox.UseVisualStyleBackColor = true;
            // 
            // subDesc
            // 
            this.subDesc.BackColor = System.Drawing.SystemColors.Window;
            this.subDesc.BorderColor = System.Drawing.Color.Gray;
            this.subDesc.BorderFocusColor = System.Drawing.Color.CornflowerBlue;
            this.subDesc.BorderRadius = 10;
            this.subDesc.BorderSize = 2;
            this.subDesc.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.subDesc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.subDesc.Location = new System.Drawing.Point(145, 212);
            this.subDesc.Margin = new System.Windows.Forms.Padding(4);
            this.subDesc.Multiline = true;
            this.subDesc.Name = "subDesc";
            this.subDesc.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.subDesc.PasswordChar = false;
            this.subDesc.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.subDesc.PlaceholderText = "";
            this.subDesc.RemoveNewline = false;
            this.subDesc.Size = new System.Drawing.Size(289, 99);
            this.subDesc.TabIndex = 2;
            this.subDesc.Texts = "";
            this.subDesc.UnderlinedStyle = false;
            // 
            // subCode
            // 
            this.subCode.BackColor = System.Drawing.SystemColors.Window;
            this.subCode.BorderColor = System.Drawing.Color.Gray;
            this.subCode.BorderFocusColor = System.Drawing.Color.CornflowerBlue;
            this.subCode.BorderRadius = 10;
            this.subCode.BorderSize = 2;
            this.subCode.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.subCode.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.subCode.Location = new System.Drawing.Point(145, 118);
            this.subCode.Margin = new System.Windows.Forms.Padding(4);
            this.subCode.Multiline = false;
            this.subCode.Name = "subCode";
            this.subCode.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.subCode.PasswordChar = false;
            this.subCode.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.subCode.PlaceholderText = "";
            this.subCode.RemoveNewline = false;
            this.subCode.Size = new System.Drawing.Size(289, 35);
            this.subCode.TabIndex = 1;
            this.subCode.Texts = "";
            this.subCode.UnderlinedStyle = false;
            // 
            // subName
            // 
            this.subName.BackColor = System.Drawing.SystemColors.Window;
            this.subName.BorderColor = System.Drawing.Color.Gray;
            this.subName.BorderFocusColor = System.Drawing.Color.CornflowerBlue;
            this.subName.BorderRadius = 10;
            this.subName.BorderSize = 2;
            this.subName.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.subName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.subName.Location = new System.Drawing.Point(314, 14);
            this.subName.Margin = new System.Windows.Forms.Padding(4);
            this.subName.Multiline = false;
            this.subName.Name = "subName";
            this.subName.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.subName.PasswordChar = false;
            this.subName.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.subName.PlaceholderText = "";
            this.subName.RemoveNewline = false;
            this.subName.Size = new System.Drawing.Size(289, 35);
            this.subName.TabIndex = 0;
            this.subName.Texts = "";
            this.subName.UnderlinedStyle = false;
            // 
            // bottomSubjectPanel
            // 
            this.bottomSubjectPanel.Controls.Add(this.searchSubSemLabel);
            this.bottomSubjectPanel.Controls.Add(this.searchSubYearLabel);
            this.bottomSubjectPanel.Controls.Add(this.searchSubCourseLabel);
            this.bottomSubjectPanel.Controls.Add(this.searchSubSem);
            this.bottomSubjectPanel.Controls.Add(this.searchSubjectButton);
            this.bottomSubjectPanel.Controls.Add(this.subjectsTable);
            this.bottomSubjectPanel.Controls.Add(this.searchSubCourse);
            this.bottomSubjectPanel.Controls.Add(this.searchSubYear);
            this.bottomSubjectPanel.Location = new System.Drawing.Point(3, 470);
            this.bottomSubjectPanel.Name = "bottomSubjectPanel";
            this.bottomSubjectPanel.Size = new System.Drawing.Size(773, 396);
            this.bottomSubjectPanel.TabIndex = 1;
            // 
            // searchSubSemLabel
            // 
            this.searchSubSemLabel.AutoSize = true;
            this.searchSubSemLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.searchSubSemLabel.Location = new System.Drawing.Point(639, 11);
            this.searchSubSemLabel.Name = "searchSubSemLabel";
            this.searchSubSemLabel.Size = new System.Drawing.Size(123, 20);
            this.searchSubSemLabel.TabIndex = 25;
            this.searchSubSemLabel.Text = "Subject Semester";
            // 
            // searchSubYearLabel
            // 
            this.searchSubYearLabel.AutoSize = true;
            this.searchSubYearLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.searchSubYearLabel.Location = new System.Drawing.Point(513, 12);
            this.searchSubYearLabel.Name = "searchSubYearLabel";
            this.searchSubYearLabel.Size = new System.Drawing.Size(90, 20);
            this.searchSubYearLabel.TabIndex = 24;
            this.searchSubYearLabel.Text = "Subject Year";
            // 
            // searchSubCourseLabel
            // 
            this.searchSubCourseLabel.AutoSize = true;
            this.searchSubCourseLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.searchSubCourseLabel.Location = new System.Drawing.Point(291, 9);
            this.searchSubCourseLabel.Name = "searchSubCourseLabel";
            this.searchSubCourseLabel.Size = new System.Drawing.Size(107, 20);
            this.searchSubCourseLabel.TabIndex = 23;
            this.searchSubCourseLabel.Text = "Subject Course";
            // 
            // searchSubSem
            // 
            this.searchSubSem.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.searchSubSem.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.searchSubSem.FormattingEnabled = true;
            this.searchSubSem.Items.AddRange(new object[] {
            "1st Semester",
            "2nd Semester"});
            this.searchSubSem.Location = new System.Drawing.Point(639, 41);
            this.searchSubSem.Name = "searchSubSem";
            this.searchSubSem.Size = new System.Drawing.Size(121, 28);
            this.searchSubSem.TabIndex = 19;
            // 
            // searchSubjectButton
            // 
            this.searchSubjectButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(239)))), ((int)(((byte)(240)))));
            this.searchSubjectButton.FlatAppearance.BorderSize = 0;
            this.searchSubjectButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.searchSubjectButton.Font = new System.Drawing.Font("Segoe UI", 10.25F);
            this.searchSubjectButton.Image = ((System.Drawing.Image)(resources.GetObject("searchSubjectButton.Image")));
            this.searchSubjectButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.searchSubjectButton.Location = new System.Drawing.Point(10, 13);
            this.searchSubjectButton.Name = "searchSubjectButton";
            this.searchSubjectButton.Size = new System.Drawing.Size(168, 63);
            this.searchSubjectButton.TabIndex = 14;
            this.searchSubjectButton.Text = "Search subject";
            this.searchSubjectButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.searchSubjectButton.UseVisualStyleBackColor = false;
            this.searchSubjectButton.Click += new System.EventHandler(this.SearchSubjectButton_Click);
            this.searchSubjectButton.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseDown);
            this.searchSubjectButton.MouseEnter += new System.EventHandler(this.ProfessorButton_MouseEnter);
            this.searchSubjectButton.MouseLeave += new System.EventHandler(this.ProfessorButton_MouseLeave);
            this.searchSubjectButton.MouseMove += new System.Windows.Forms.MouseEventHandler(this.ProfessorButton_MouseMove);
            // 
            // subjectsTable
            // 
            this.subjectsTable.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.subjectsTable.Location = new System.Drawing.Point(8, 92);
            this.subjectsTable.Name = "subjectsTable";
            this.subjectsTable.Size = new System.Drawing.Size(753, 301);
            this.subjectsTable.TabIndex = 16;
            this.subjectsTable.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.SubjectsTable_CellContentClick);
            // 
            // searchSubCourse
            // 
            this.searchSubCourse.BackColor = System.Drawing.SystemColors.Window;
            this.searchSubCourse.BorderColor = System.Drawing.Color.Gray;
            this.searchSubCourse.BorderFocusColor = System.Drawing.Color.CornflowerBlue;
            this.searchSubCourse.BorderRadius = 10;
            this.searchSubCourse.BorderSize = 2;
            this.searchSubCourse.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.searchSubCourse.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.searchSubCourse.Location = new System.Drawing.Point(200, 37);
            this.searchSubCourse.Margin = new System.Windows.Forms.Padding(4);
            this.searchSubCourse.Multiline = false;
            this.searchSubCourse.Name = "searchSubCourse";
            this.searchSubCourse.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.searchSubCourse.PasswordChar = false;
            this.searchSubCourse.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.searchSubCourse.PlaceholderText = "";
            this.searchSubCourse.RemoveNewline = false;
            this.searchSubCourse.Size = new System.Drawing.Size(270, 35);
            this.searchSubCourse.TabIndex = 17;
            this.searchSubCourse.Texts = "";
            this.searchSubCourse.UnderlinedStyle = false;
            // 
            // searchSubYear
            // 
            this.searchSubYear.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.searchSubYear.Font = new System.Drawing.Font("Segoe UI", 11.25F);
            this.searchSubYear.FormattingEnabled = true;
            this.searchSubYear.Items.AddRange(new object[] {
            "1st Year",
            "2nd Year",
            "3rd Year",
            "4th Year"});
            this.searchSubYear.Location = new System.Drawing.Point(494, 41);
            this.searchSubYear.Name = "searchSubYear";
            this.searchSubYear.Size = new System.Drawing.Size(121, 28);
            this.searchSubYear.TabIndex = 18;
            // 
            // FeedbackAppForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(239)))), ((int)(((byte)(240)))));
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1254, 641);
            this.Controls.Add(this.manageSubjectPanel);
            this.Controls.Add(this.manageSubjectsButton);
            this.Controls.Add(this.professorStatisticsPanel);
            this.Controls.Add(this.adminDashboardPanel);
            this.Controls.Add(this.coursesPanel);
            this.Controls.Add(this.formHelpButton);
            this.Controls.Add(this.studentDashboardPanel);
            this.Controls.Add(this.manageCoursesButton);
            this.Controls.Add(this.editQuestionPanel);
            this.Controls.Add(this.studentsFeedbackPanel);
            this.Controls.Add(this.exitProgramButton);
            this.Controls.Add(this.manageFeedbacksButton);
            this.Controls.Add(this.professorsPanel);
            this.Controls.Add(this.loginAdminPanel);
            this.Controls.Add(this.manageFormButton);
            this.Controls.Add(this.professorButton);
            this.Controls.Add(this.dashboardButton);
            this.Controls.Add(this.loginMenuButton);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.25F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FeedbackAppForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Feedback Evaluation System";
            this.loginAdminPanel.ResumeLayout(false);
            this.loginAdminPanel.PerformLayout();
            this.mainAdminInput.ResumeLayout(false);
            this.mainAdminInput.PerformLayout();
            this.extraAdminInput.ResumeLayout(false);
            this.extraAdminInput.PerformLayout();
            this.studentDashboardPanel.ResumeLayout(false);
            this.studentDashboardPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.professorsData)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.topTenProfessorsTable)).EndInit();
            this.professorsPanel.ResumeLayout(false);
            this.professorsPanel.PerformLayout();
            this.topProfPanel.ResumeLayout(false);
            this.topProfPanel.PerformLayout();
            this.profCoursesPanel.ResumeLayout(false);
            this.profCoursesPanel.PerformLayout();
            this.profSectionsPanel.ResumeLayout(false);
            this.profSectionsPanel.PerformLayout();
            this.profSubjectsPanel.ResumeLayout(false);
            this.profSubjectsPanel.PerformLayout();
            this.buttonProfessorPanel.ResumeLayout(false);
            this.extraProfessorPanel.ResumeLayout(false);
            this.extraProfessorPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.professorTable)).EndInit();
            this.questionFormPanel.ResumeLayout(false);
            this.firstCommentPanel.ResumeLayout(false);
            this.firstCommentPanel.PerformLayout();
            this.secondCommentPanel.ResumeLayout(false);
            this.secondCommentPanel.PerformLayout();
            this.questionFormButtonsPanel.ResumeLayout(false);
            this.studentsFeedbackPanel.ResumeLayout(false);
            this.studentsFeedbackPanel.PerformLayout();
            this.professorsFeedbackSearch.ResumeLayout(false);
            this.professorsFeedbackSearch.PerformLayout();
            this.studentsFeedbackSearch.ResumeLayout(false);
            this.studentsFeedbackSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.feedbackTable)).EndInit();
            this.editQuestionPanel.ResumeLayout(false);
            this.editQuestionPanel.PerformLayout();
            this.courseSectionsPanel.ResumeLayout(false);
            this.courseSectionsPanel.PerformLayout();
            this.topManageCoursesPanel.ResumeLayout(false);
            this.topManageCoursesPanel.PerformLayout();
            this.coursesPanel.ResumeLayout(false);
            this.coursesPanel.PerformLayout();
            this.courseButtonPanel.ResumeLayout(false);
            this.manageCoursesPanel.ResumeLayout(false);
            this.manageCoursesPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.coursesTable)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.professorStatistics)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.topTenChart)).EndInit();
            this.adminDashboardPanel.ResumeLayout(false);
            this.topAdminPanel.ResumeLayout(false);
            this.topAdminPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.overallChart)).EndInit();
            this.adminTopPanel.ResumeLayout(false);
            this.adminTopPanel.PerformLayout();
            this.adminGraphPanel.ResumeLayout(false);
            this.professorStatisticsPanel.ResumeLayout(false);
            this.topProfStatPanel.ResumeLayout(false);
            this.topProfStatPanel.PerformLayout();
            this.bottomProfStatPanel.ResumeLayout(false);
            this.profQuestionPanel.ResumeLayout(false);
            this.profQuestionPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.profChart)).EndInit();
            this.manageSubjectPanel.ResumeLayout(false);
            this.topSubjectPanel.ResumeLayout(false);
            this.topSubjectPanel.PerformLayout();
            this.bottomSubjectPanel.ResumeLayout(false);
            this.bottomSubjectPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.subjectsTable)).EndInit();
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
        private System.Windows.Forms.FlowLayoutPanel professorsPanel;
        private System.Windows.Forms.FlowLayoutPanel questionFormPanel;
        private System.Windows.Forms.Button manageFeedbacksButton;
        private System.Windows.Forms.Button professorFeedbackButton;
        private System.Windows.Forms.Button studentFeedbackButton;
        private System.Windows.Forms.Button exitProgramButton;
        private System.Windows.Forms.Panel studentsFeedbackPanel;
        private System.Windows.Forms.Button addQuestionButton;
        private System.Windows.Forms.Button removeQuestionButton;
        private CustomControls.ModernControls.ModernTextBox questionBox;
        private CustomControls.ModernControls.ModernTextBox removeQuestionBox;
        private System.Windows.Forms.Label newQuesLabel;
        private System.Windows.Forms.Label positionLabel;
        private System.Windows.Forms.Button addLabelButton;
        private System.Windows.Forms.Label addLabelLbl;
        private CustomControls.ModernControls.ModernTextBox labelBox;
        private System.Windows.Forms.Panel editQuestionPanel;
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
        private System.Windows.Forms.Button searchFeedbackButton;
        private System.Windows.Forms.CheckBox viewArchivedData;
        private System.Windows.Forms.CheckBox viewCurrentData;
        private System.Windows.Forms.DataGridView feedbackTable;
        private System.Windows.Forms.Label viewDataLabel;
        private System.Windows.Forms.Label semesterLabel;
        private System.Windows.Forms.ComboBox semesterMenu;
        private System.Windows.Forms.Panel studentsFeedbackSearch;
        private CustomControls.ModernControls.ModernTextBox studentSYTarget;
        private CustomControls.ModernControls.ModernTextBox studentProfNameTarget;
        private CustomControls.ModernControls.ModernTextBox studentSectTarget;
        private CustomControls.ModernControls.ModernTextBox studentCourseTarget;
        private System.Windows.Forms.ComboBox currentYearLevel;
        private System.Windows.Forms.ComboBox currentSemester;
        private System.Windows.Forms.Panel professorsFeedbackSearch;
        private System.Windows.Forms.ComboBox semesterTarget;
        private CustomControls.ModernControls.ModernTextBox profNameTarget;
        private CustomControls.ModernControls.ModernTextBox profSYTarget;
        private CustomControls.ModernControls.ModernTextBox adminUsername;
        private CustomControls.ModernControls.ModernTextBox adminPassword;
        private CustomControls.ModernControls.ModernTextBox newAdminUsername;
        private CustomControls.ModernControls.ModernTextBox newAdminPassword;
        private System.Windows.Forms.Label feedbackSubLabel;
        private System.Windows.Forms.Label feedbackSchoolYearLabel;
        private System.Windows.Forms.Label feedbackSemLabel;
        private System.Windows.Forms.Label feedbackProfessorNameLabel;
        private System.Windows.Forms.Label feedbackProfNameLabel;
        private System.Windows.Forms.Label feedbackSectionLabel;
        private System.Windows.Forms.Label feedbackSemesterLabel;
        private System.Windows.Forms.Label feedbackYearLabel;
        private System.Windows.Forms.Label feedbackSchoolYrLabel;
        private System.Windows.Forms.Label feedbackCourseLabel;
        private CustomControls.ModernControls.ModernTextBox profSubTarget;
        private System.Windows.Forms.Panel buttonProfessorPanel;
        private System.Windows.Forms.Button fillProfInformationButton;
        private System.Windows.Forms.Button addProfessorButton;
        private System.Windows.Forms.Button removeProfessorButton;
        private System.Windows.Forms.Button editProfessorButton;
        private System.Windows.Forms.Panel extraProfessorPanel;
        private System.Windows.Forms.Label searchSubjectProfLabel;
        private CustomControls.ModernControls.ModernTextBox searchProfSection;
        private System.Windows.Forms.Label profCourseSearchLabel;
        private CustomControls.ModernControls.ModernTextBox searchCourse;
        private System.Windows.Forms.Label byProfDepLabel;
        private System.Windows.Forms.Label byProfSubLabel;
        private System.Windows.Forms.Label byNameLabel;
        private System.Windows.Forms.Button searchModeButton;
        private CustomControls.ModernControls.ModernTextBox searchName;
        private CustomControls.ModernControls.ModernTextBox searchSubject;
        private System.Windows.Forms.DataGridView professorTable;
        private CustomControls.ModernControls.ModernTextBox searchDepartment;
        private System.Windows.Forms.Button viewProfStatsButton;
        private System.Windows.Forms.Label step7Label;
        private System.Windows.Forms.Label step6Label;
        private System.Windows.Forms.Label step5Label;
        private System.Windows.Forms.Label step4Label;
        private System.Windows.Forms.Label step3Label;
        private System.Windows.Forms.Label step2Label;
        private System.Windows.Forms.Label step1Label;
        private System.Windows.Forms.CheckBox showStepsCheckbox;
        private System.Windows.Forms.TextBox selectedProfessorTextbox;
        private System.Windows.Forms.Label profCoursesLabel;
        private System.Windows.Forms.Panel profCoursesPanel;
        private System.Windows.Forms.Label prof4thYear2ndSemCoursesLabel;
        private CustomControls.ModernControls.ModernTextBox prof4thYear2ndSemCourses;
        private System.Windows.Forms.Label prof3rdYear2ndSemCoursesLabel;
        private CustomControls.ModernControls.ModernTextBox prof3rdYear2ndSemCourses;
        private System.Windows.Forms.Label prof2ndYear2ndSemCoursesLabel;
        private CustomControls.ModernControls.ModernTextBox prof2ndYear2ndSemCourses;
        private System.Windows.Forms.Label prof1stYear2ndSemCoursesLabel;
        private CustomControls.ModernControls.ModernTextBox prof1stYear2ndSemCourses;
        private System.Windows.Forms.Label prof4thYrCoursesLabel;
        private CustomControls.ModernControls.ModernTextBox prof4thYear1stSemCourses;
        private System.Windows.Forms.Label prof3rdYrCoursesLabel;
        private CustomControls.ModernControls.ModernTextBox prof3rdYear1stSemCourses;
        private System.Windows.Forms.Label prof2ndYrCoursesLabel;
        private CustomControls.ModernControls.ModernTextBox prof2ndYear1stSemCourses;
        private System.Windows.Forms.Label profCourseLabel;
        private CustomControls.ModernControls.ModernTextBox prof1stYear1stSemCourses;
        private System.Windows.Forms.Label profSectionsLabel;
        private System.Windows.Forms.Panel profSectionsPanel;
        private System.Windows.Forms.Label prof4thYear2ndSemSectionLabel;
        private CustomControls.ModernControls.ModernTextBox prof4thYear2ndSemSections;
        private System.Windows.Forms.Label prof3rdYear2ndSemSectionLabel;
        private CustomControls.ModernControls.ModernTextBox prof3rdYear2ndSemSections;
        private System.Windows.Forms.Label prof2ndYear2ndSemSectionLabel;
        private CustomControls.ModernControls.ModernTextBox prof2ndYear2ndSemSections;
        private System.Windows.Forms.Label prof1stYear2ndSemSectionLabel;
        private CustomControls.ModernControls.ModernTextBox prof1stYear2ndSemSections;
        private System.Windows.Forms.Label prof4thYearSectionLabel;
        private CustomControls.ModernControls.ModernTextBox prof4thYear1stSemSections;
        private System.Windows.Forms.Label prof3rdYearSectionLabel;
        private CustomControls.ModernControls.ModernTextBox prof3rdYear1stSemSections;
        private System.Windows.Forms.Label prof2ndYearSectionLabel;
        private CustomControls.ModernControls.ModernTextBox prof2ndYear1stSemSections;
        private System.Windows.Forms.Label prof1stYearSectionLabel;
        private CustomControls.ModernControls.ModernTextBox prof1stYear1stSemSections;
        private System.Windows.Forms.Label profSubjectsLabel;
        private System.Windows.Forms.Panel profSubjectsPanel;
        private System.Windows.Forms.Label thirdYear1stSemLabel;
        private System.Windows.Forms.Label professor4thSubLabel;
        private CustomControls.ModernControls.ModernTextBox prof4thYr1stSemSubs;
        private CustomControls.ModernControls.ModernTextBox prof3rdYr1stSemSubs;
        private System.Windows.Forms.Label professor2ndSubLabel;
        private CustomControls.ModernControls.ModernTextBox prof2ndYr1stSemSubs;
        private System.Windows.Forms.Label professorSubLabel;
        private CustomControls.ModernControls.ModernTextBox prof1stYr1stSemSubs;
        private System.Windows.Forms.Label fourthYear2ndSemLabel;
        private System.Windows.Forms.Label thirdYear2ndSemLabel;
        private System.Windows.Forms.Label secondYear2ndSemLabel;
        private System.Windows.Forms.Label firstYear2ndSemLabel;
        private CustomControls.ModernControls.ModernTextBox prof4thYr2ndSemSubs;
        private CustomControls.ModernControls.ModernTextBox prof3rdYr2ndSemSubs;
        private CustomControls.ModernControls.ModernTextBox prof2ndYr2ndSemSubs;
        private CustomControls.ModernControls.ModernTextBox prof1stYr2ndSemSubs;
        private System.Windows.Forms.Panel topProfPanel;
        private CustomControls.ModernControls.ModernTextBox newProfDepartment;
        private System.Windows.Forms.Label newProfNameLabel;
        private System.Windows.Forms.Label professorDepLabel;
        private System.Windows.Forms.Label profNameLabel;
        private CustomControls.ModernControls.ModernTextBox newProfessorName;
        private CustomControls.ModernControls.ModernTextBox professorName;
        private System.Windows.Forms.Label newTxtLbl;
        private CustomControls.ModernControls.ModernTextBox editTextBox;
        private System.Windows.Forms.Button editTextButton;
        private System.Windows.Forms.Button formHelpButton;
        private System.Windows.Forms.Panel courseSectionsPanel;
        private System.Windows.Forms.Label course4thYrLabel;
        private System.Windows.Forms.Label course3rdYrLabel;
        private System.Windows.Forms.Label course2ndYrLabel;
        private System.Windows.Forms.Label course1stYrLabel;
        private CustomControls.ModernControls.ModernTextBox fourthYear1stSemSections;
        private CustomControls.ModernControls.ModernTextBox firstYear1stSemSections;
        private CustomControls.ModernControls.ModernTextBox thirdYear1stSemSections;
        private CustomControls.ModernControls.ModernTextBox secondYear1stSemSections;
        private System.Windows.Forms.Label courseSectionsLabel;
        private System.Windows.Forms.Panel topManageCoursesPanel;
        private System.Windows.Forms.Label newCourseLabel;
        private CustomControls.ModernControls.ModernTextBox courseName;
        private CustomControls.ModernControls.ModernTextBox courseAbbre;
        private System.Windows.Forms.Label courseNameLabel;
        private System.Windows.Forms.Label courseAbbreLabel;
        private CustomControls.ModernControls.ModernTextBox newCourseName;
        private CustomControls.ModernControls.ModernTextBox newCourseAbbre;
        private System.Windows.Forms.Label newCourseAbbreLabel;
        private System.Windows.Forms.FlowLayoutPanel coursesPanel;
        private System.Windows.Forms.Panel questionFormButtonsPanel;
        private System.Windows.Forms.Button closeFormButton;
        private System.Windows.Forms.Button submitFormButton;
        private System.Windows.Forms.DataVisualization.Charting.Chart professorStatistics;
        private System.Windows.Forms.Label syStatsLabel;
        private System.Windows.Forms.Label semStatsLabel;
        private System.Windows.Forms.ComboBox statsYearMenu;
        private System.Windows.Forms.ComboBox statsSemesterMenu;
        private System.Windows.Forms.CheckBox viewCurrentStatsData;
        private System.Windows.Forms.CheckBox viewArchivedStatsData;
        private System.Windows.Forms.FlowLayoutPanel commentsPanel;
        private System.Windows.Forms.Button changeQuestionButton;
        private System.Windows.Forms.Label commentQuestionLabel;
        private System.Windows.Forms.Button returnToProfPanel;
        private System.Windows.Forms.DataGridView topTenProfessorsTable;
        private System.Windows.Forms.ComboBox profCategoryMenu;
        private System.Windows.Forms.Label topTenLabel;
        private System.Windows.Forms.ComboBox topTenSemesterMenu;
        private System.Windows.Forms.ComboBox topTenYearMenu;
        private System.Windows.Forms.CheckBox archiveTopTen;
        private System.Windows.Forms.CheckBox currentTopTen;
        private System.Windows.Forms.Label topTenYearLabel;
        private System.Windows.Forms.Label topTenSemLabel;
        private System.Windows.Forms.DataVisualization.Charting.Chart topTenChart;
        private System.Windows.Forms.FlowLayoutPanel adminDashboardPanel;
        private System.Windows.Forms.Panel adminTopPanel;
        private System.Windows.Forms.Panel adminGraphPanel;
        private System.Windows.Forms.ComboBox topNMenu;
        private System.Windows.Forms.Label topLabel;
        private CustomControls.ModernControls.ModernTextBox fourthYear2ndSemSections;
        private CustomControls.ModernControls.ModernTextBox firstYear2ndSemSections;
        private CustomControls.ModernControls.ModernTextBox thirdYear2ndSemSections;
        private CustomControls.ModernControls.ModernTextBox secondYear2ndSemSections;
        private System.Windows.Forms.Label yearSectionLabel1;
        private System.Windows.Forms.Label yearSectionLabel2;
        private System.Windows.Forms.Label yearSectionLabel3;
        private System.Windows.Forms.Label yearSectionLabel4;
        private System.Windows.Forms.Label yearSectionLabel8;
        private System.Windows.Forms.Label yearSectionLabel7;
        private System.Windows.Forms.Label yearSectionLabel6;
        private System.Windows.Forms.Label yearSectionLabel5;
        private System.Windows.Forms.ToolTip profToolTip;
        private System.Windows.Forms.Panel topAdminPanel;
        private System.Windows.Forms.DataVisualization.Charting.Chart overallChart;
        private System.Windows.Forms.Button clearProfInputButton;
        private System.Windows.Forms.Panel manageCoursesPanel;
        private CustomControls.ModernControls.ModernTextBox courseNameTarget;
        private System.Windows.Forms.Label searchByCourseNameLbl;
        private System.Windows.Forms.Label searchBySubLbl;
        private System.Windows.Forms.DataGridView coursesTable;
        private CustomControls.ModernControls.ModernTextBox courseSubjectTarget;
        private System.Windows.Forms.Button searchCourseButton;
        private System.Windows.Forms.Button fillCourseButton;
        private System.Windows.Forms.Button updateCourseButton;
        private System.Windows.Forms.Button removeCourseButton;
        private System.Windows.Forms.Button addCourseButton;
        private System.Windows.Forms.Button courseClearInputButton;
        private System.Windows.Forms.Label archiveStudLabel;
        private System.Windows.Forms.Label currentStudLabel;
        private System.Windows.Forms.ComboBox overStudSemester;
        private System.Windows.Forms.ComboBox overallStudSchoolYear;
        private System.Windows.Forms.CheckBox archiveOverallStudent;
        private System.Windows.Forms.CheckBox currentOverallStudent;
        private System.Windows.Forms.Label guidelinesLabel;
        private System.Windows.Forms.FlowLayoutPanel professorStatisticsPanel;
        private System.Windows.Forms.Panel topProfStatPanel;
        private System.Windows.Forms.Panel bottomProfStatPanel;
        private System.Windows.Forms.DataVisualization.Charting.Chart profChart;
        private System.Windows.Forms.Label statSubLabel;
        private System.Windows.Forms.ComboBox statsProfSubjectMenu;
        private System.Windows.Forms.CheckBox hideSecondBox;
        private System.Windows.Forms.CheckBox hideFirstBox;
        private System.Windows.Forms.TableLayoutPanel firstCommentPanel;
        private CustomControls.ModernControls.ModernTextBox comment1Box;
        private System.Windows.Forms.Label comment1Label;
        private System.Windows.Forms.TableLayoutPanel secondCommentPanel;
        private CustomControls.ModernControls.ModernTextBox comment2Box;
        private System.Windows.Forms.Label comment2Label;
        private System.Windows.Forms.Panel profQuestionPanel;
        private System.Windows.Forms.ComboBox fontSizeMenu;
        private System.Windows.Forms.ComboBox fontStyleMenu;
        private System.Windows.Forms.Label fontSizeLabel;
        private System.Windows.Forms.Label fontStyleLabel;
        private System.Windows.Forms.Button manageSubjectsButton;
        private System.Windows.Forms.FlowLayoutPanel manageSubjectPanel;
        private System.Windows.Forms.Panel topSubjectPanel;
        private CustomControls.ModernControls.ModernTextBox subCode;
        private CustomControls.ModernControls.ModernTextBox subName;
        private System.Windows.Forms.ComboBox searchSubSem;
        private System.Windows.Forms.ComboBox searchSubYear;
        private CustomControls.ModernControls.ModernTextBox searchSubCourse;
        private System.Windows.Forms.DataGridView subjectsTable;
        private System.Windows.Forms.Button clearSubjectInputButton;
        private System.Windows.Forms.Button searchSubjectButton;
        private System.Windows.Forms.Button loadSubjectInfoButton;
        private System.Windows.Forms.Button updateSubjectButton;
        private System.Windows.Forms.Button removeSubjectButton;
        private System.Windows.Forms.Button addSubjectButton;
        private System.Windows.Forms.CheckBox secondSemesterBox;
        private System.Windows.Forms.CheckBox firstSemesterBox;
        private System.Windows.Forms.CheckBox fourthYearBox;
        private System.Windows.Forms.CheckBox thirdYearBox;
        private System.Windows.Forms.CheckBox secondYearBox;
        private CustomControls.ModernControls.ModernTextBox subCourses;
        private System.Windows.Forms.CheckBox firstYearBox;
        private CustomControls.ModernControls.ModernTextBox subDesc;
        private System.Windows.Forms.Label subSemLabel;
        private System.Windows.Forms.Label subYearLabel;
        private System.Windows.Forms.Label subCourseLabel;
        private System.Windows.Forms.Label subDescLabel;
        private System.Windows.Forms.Label subCodeLabel;
        private System.Windows.Forms.Label subNameLabel;
        private System.Windows.Forms.Panel bottomSubjectPanel;
        private System.Windows.Forms.Label searchSubSemLabel;
        private System.Windows.Forms.Label searchSubYearLabel;
        private System.Windows.Forms.Label searchSubCourseLabel;
        private System.Windows.Forms.Label newSubNameLabel;
        private CustomControls.ModernControls.ModernTextBox newSubName;
        private System.Windows.Forms.CheckBox allowSemUpdate;
        private System.Windows.Forms.CheckBox allowYearUpdate;
        private System.Windows.Forms.Panel courseButtonPanel;
    }
}

