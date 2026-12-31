<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class AddStaffForm
    Inherits System.Windows.Forms.Form

    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then components.Dispose()
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        pnlSidebar = New Panel()
        picLogo = New PictureBox()
        lbl1 = New Label()
        lbl2 = New Label()
        lbl3 = New Label()
        btnDashboard = New Button()
        btnJob = New Button()
        btnStock = New Button()
        btnFinance = New Button()
        btnTracker = New Button()
        btnLogout = New Button()
        lblTitle = New Label()
        lblSubtitle = New Label()
        pnlForm = New Panel()
        lbl4 = New Label()
        line5 = New Panel()
        lbl6 = New Label()
        pnlEmployeeId = New Panel()
        txtEmployeeId = New TextBox()
        lbl7 = New Label()
        pnlFirstName = New Panel()
        txtFirstName = New TextBox()
        lbl8 = New Label()
        pnlLastName = New Panel()
        txtLastName = New TextBox()
        lbl9 = New Label()
        pnlIC = New Panel()
        txtIC = New TextBox()
        lbl10 = New Label()
        dtpBirth = New DateTimePicker()
        lbl11 = New Label()
        dtpStart = New DateTimePicker()
        lbl12 = New Label()
        pnlStatus = New Panel()
        cboStatus = New ComboBox()
        lbl13 = New Label()
        pnlRole = New Panel()
        cboRole = New ComboBox()
        lbl14 = New Label()
        pnlPhone = New Panel()
        txtPhone = New TextBox()
        lbl15 = New Label()
        pnlEmail = New Panel()
        txtEmail = New TextBox()
        lbl16 = New Label()
        pnlAddress = New Panel()
        txtAddress = New TextBox()
        lbl17 = New Label()
        pnlKpi = New Panel()
        txtKpi = New TextBox()
        lbl18 = New Label()
        pnlDepartment = New Panel()
        cboDepartment = New ComboBox()
        lbl19 = New Label()
        line20 = New Panel()
        lbl21 = New Label()
        pnlUsername = New Panel()
        txtUsername = New TextBox()
        lbl22 = New Label()
        pnlPassword = New Panel()
        txtPassword = New TextBox()
        pic23 = New PictureBox()
        lbl24 = New Label()
        line25 = New Panel()
        lbl26 = New Label()
        dtpStartHour = New DateTimePicker()
        lbl27 = New Label()
        dtpEndHour = New DateTimePicker()
        lbl28 = New Label()
        pnlShift = New Panel()
        txtShift = New TextBox()
        lbl29 = New Label()
        pnlNormalRate = New Panel()
        txtNormalRate = New TextBox()
        lbl30 = New Label()
        pnlOvertimeRate = New Panel()
        txtOvertimeRate = New TextBox()
        lineFoot = New Panel()
        btnCancel = New Button()
        btnSave = New Button()
        btnAttendance = New Button()
        pnlSidebar.SuspendLayout()
        CType(picLogo, ComponentModel.ISupportInitialize).BeginInit()
        pnlForm.SuspendLayout()
        pnlEmployeeId.SuspendLayout()
        pnlFirstName.SuspendLayout()
        pnlLastName.SuspendLayout()
        pnlIC.SuspendLayout()
        pnlStatus.SuspendLayout()
        pnlRole.SuspendLayout()
        pnlPhone.SuspendLayout()
        pnlEmail.SuspendLayout()
        pnlAddress.SuspendLayout()
        pnlKpi.SuspendLayout()
        pnlDepartment.SuspendLayout()
        pnlUsername.SuspendLayout()
        pnlPassword.SuspendLayout()
        CType(pic23, ComponentModel.ISupportInitialize).BeginInit()
        pnlShift.SuspendLayout()
        pnlNormalRate.SuspendLayout()
        pnlOvertimeRate.SuspendLayout()
        SuspendLayout()
        ' 
        ' pnlSidebar
        ' 
        pnlSidebar.BackColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        pnlSidebar.Controls.Add(btnAttendance)
        pnlSidebar.Controls.Add(picLogo)
        pnlSidebar.Controls.Add(lbl1)
        pnlSidebar.Controls.Add(lbl2)
        pnlSidebar.Controls.Add(lbl3)
        pnlSidebar.Controls.Add(btnDashboard)
        pnlSidebar.Controls.Add(btnJob)
        pnlSidebar.Controls.Add(btnStock)
        pnlSidebar.Controls.Add(btnFinance)
        pnlSidebar.Controls.Add(btnTracker)
        pnlSidebar.Controls.Add(btnLogout)
        pnlSidebar.Location = New Point(0, 0)
        pnlSidebar.Name = "pnlSidebar"
        pnlSidebar.Size = New Size(242, 620)
        pnlSidebar.TabIndex = 0
        ' 
        ' picLogo
        ' 
        picLogo.Location = New Point(23, 38)
        picLogo.Name = "picLogo"
        picLogo.Size = New Size(78, 58)
        picLogo.SizeMode = PictureBoxSizeMode.Zoom
        picLogo.TabIndex = 0
        picLogo.TabStop = False
        ' 
        ' lbl1
        ' 
        lbl1.BackColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        lbl1.Font = New Font("Bahnschrift SemiCondensed", 12F, FontStyle.Bold)
        lbl1.ForeColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        lbl1.Location = New Point(104, 35)
        lbl1.Name = "lbl1"
        lbl1.Size = New Size(138, 22)
        lbl1.TabIndex = 1
        lbl1.Text = "Tangga Terbang"
        lbl1.TextAlign = ContentAlignment.MiddleLeft
        lbl1.UseMnemonic = False
        ' 
        ' lbl2
        ' 
        lbl2.BackColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        lbl2.Font = New Font("Bahnschrift SemiCondensed", 12F, FontStyle.Bold)
        lbl2.ForeColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        lbl2.Location = New Point(104, 56)
        lbl2.Name = "lbl2"
        lbl2.Size = New Size(138, 22)
        lbl2.TabIndex = 2
        lbl2.Text = "Workshop"
        lbl2.TextAlign = ContentAlignment.MiddleLeft
        lbl2.UseMnemonic = False
        ' 
        ' lbl3
        ' 
        lbl3.BackColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        lbl3.Font = New Font("Bahnschrift SemiCondensed", 10.5F)
        lbl3.ForeColor = Color.FromArgb(CByte(154), CByte(163), CByte(178))
        lbl3.Location = New Point(104, 80)
        lbl3.Name = "lbl3"
        lbl3.Size = New Size(138, 20)
        lbl3.TabIndex = 3
        lbl3.Text = "Sdn. Bhd."
        lbl3.TextAlign = ContentAlignment.MiddleLeft
        lbl3.UseMnemonic = False
        ' 
        ' btnDashboard
        ' 
        btnDashboard.BackColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        btnDashboard.Cursor = Cursors.Hand
        btnDashboard.FlatAppearance.BorderSize = 0
        btnDashboard.FlatStyle = FlatStyle.Flat
        btnDashboard.Font = New Font("Bahnschrift SemiCondensed", 12.75F)
        btnDashboard.ForeColor = Color.FromArgb(CByte(232), CByte(235), CByte(240))
        btnDashboard.Location = New Point(20, 137)
        btnDashboard.Name = "btnDashboard"
        btnDashboard.Size = New Size(202, 49)
        btnDashboard.TabIndex = 4
        btnDashboard.Text = "Dashboard"
        btnDashboard.TextAlign = ContentAlignment.MiddleLeft
        btnDashboard.UseMnemonic = False
        btnDashboard.UseVisualStyleBackColor = False
        ' 
        ' btnJob
        ' 
        btnJob.BackColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        btnJob.Cursor = Cursors.Hand
        btnJob.FlatAppearance.BorderSize = 0
        btnJob.FlatStyle = FlatStyle.Flat
        btnJob.Font = New Font("Bahnschrift SemiCondensed", 12.75F)
        btnJob.ForeColor = Color.FromArgb(CByte(232), CByte(235), CByte(240))
        btnJob.Location = New Point(20, 196)
        btnJob.Name = "btnJob"
        btnJob.Size = New Size(202, 49)
        btnJob.TabIndex = 5
        btnJob.Text = "Job"
        btnJob.TextAlign = ContentAlignment.MiddleLeft
        btnJob.UseMnemonic = False
        btnJob.UseVisualStyleBackColor = False
        ' 
        ' btnStock
        ' 
        btnStock.BackColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        btnStock.Cursor = Cursors.Hand
        btnStock.FlatAppearance.BorderSize = 0
        btnStock.FlatStyle = FlatStyle.Flat
        btnStock.Font = New Font("Bahnschrift SemiCondensed", 12.75F)
        btnStock.ForeColor = Color.FromArgb(CByte(232), CByte(235), CByte(240))
        btnStock.Location = New Point(20, 255)
        btnStock.Name = "btnStock"
        btnStock.Size = New Size(202, 49)
        btnStock.TabIndex = 6
        btnStock.Text = "Stock"
        btnStock.TextAlign = ContentAlignment.MiddleLeft
        btnStock.UseMnemonic = False
        btnStock.UseVisualStyleBackColor = False
        ' 
        ' btnFinance
        ' 
        btnFinance.BackColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        btnFinance.Cursor = Cursors.Hand
        btnFinance.FlatAppearance.BorderSize = 0
        btnFinance.FlatStyle = FlatStyle.Flat
        btnFinance.Font = New Font("Bahnschrift SemiCondensed", 12.75F)
        btnFinance.ForeColor = Color.FromArgb(CByte(232), CByte(235), CByte(240))
        btnFinance.Location = New Point(20, 314)
        btnFinance.Name = "btnFinance"
        btnFinance.Size = New Size(202, 49)
        btnFinance.TabIndex = 7
        btnFinance.Text = "Finance Report"
        btnFinance.TextAlign = ContentAlignment.MiddleLeft
        btnFinance.UseMnemonic = False
        btnFinance.UseVisualStyleBackColor = False
        ' 
        ' btnTracker
        ' 
        btnTracker.BackColor = Color.FromArgb(CByte(253), CByte(185), CByte(39))
        btnTracker.Cursor = Cursors.Hand
        btnTracker.FlatAppearance.BorderSize = 0
        btnTracker.FlatStyle = FlatStyle.Flat
        btnTracker.Font = New Font("Bahnschrift SemiCondensed", 12.75F, FontStyle.Bold)
        btnTracker.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        btnTracker.Location = New Point(20, 373)
        btnTracker.Name = "btnTracker"
        btnTracker.Size = New Size(202, 49)
        btnTracker.TabIndex = 8
        btnTracker.Text = "Work Tracker"
        btnTracker.TextAlign = ContentAlignment.MiddleLeft
        btnTracker.UseMnemonic = False
        btnTracker.UseVisualStyleBackColor = False
        ' 
        ' btnLogout
        ' 
        btnLogout.BackColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        btnLogout.Cursor = Cursors.Hand
        btnLogout.FlatAppearance.BorderSize = 0
        btnLogout.FlatStyle = FlatStyle.Flat
        btnLogout.Font = New Font("Bahnschrift SemiCondensed", 12.75F)
        btnLogout.ForeColor = Color.FromArgb(CByte(232), CByte(235), CByte(240))
        btnLogout.Location = New Point(20, 550)
        btnLogout.Name = "btnLogout"
        btnLogout.Size = New Size(202, 49)
        btnLogout.TabIndex = 9
        btnLogout.Text = "Log Out"
        btnLogout.TextAlign = ContentAlignment.MiddleLeft
        btnLogout.UseMnemonic = False
        btnLogout.UseVisualStyleBackColor = False
        ' 
        ' lblTitle
        ' 
        lblTitle.BackColor = Color.FromArgb(CByte(248), CByte(249), CByte(251))
        lblTitle.Font = New Font("Bahnschrift SemiCondensed", 22.5F, FontStyle.Bold)
        lblTitle.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        lblTitle.Location = New Point(267, 32)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(472, 40)
        lblTitle.TabIndex = 1
        lblTitle.Text = "Add New Staff"
        lblTitle.TextAlign = ContentAlignment.MiddleLeft
        lblTitle.UseMnemonic = False
        ' 
        ' lblSubtitle
        ' 
        lblSubtitle.BackColor = Color.FromArgb(CByte(248), CByte(249), CByte(251))
        lblSubtitle.Font = New Font("Bahnschrift SemiCondensed", 12F)
        lblSubtitle.ForeColor = Color.FromArgb(CByte(95), CByte(103), CByte(117))
        lblSubtitle.Location = New Point(269, 72)
        lblSubtitle.Name = "lblSubtitle"
        lblSubtitle.Size = New Size(450, 22)
        lblSubtitle.TabIndex = 2
        lblSubtitle.Text = "Create a new employee profile and record staff details"
        lblSubtitle.TextAlign = ContentAlignment.MiddleLeft
        lblSubtitle.UseMnemonic = False
        ' 
        ' pnlForm
        ' 
        pnlForm.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        pnlForm.Controls.Add(lbl4)
        pnlForm.Controls.Add(line5)
        pnlForm.Controls.Add(lbl6)
        pnlForm.Controls.Add(pnlEmployeeId)
        pnlForm.Controls.Add(lbl7)
        pnlForm.Controls.Add(pnlFirstName)
        pnlForm.Controls.Add(lbl8)
        pnlForm.Controls.Add(pnlLastName)
        pnlForm.Controls.Add(lbl9)
        pnlForm.Controls.Add(pnlIC)
        pnlForm.Controls.Add(lbl10)
        pnlForm.Controls.Add(dtpBirth)
        pnlForm.Controls.Add(lbl11)
        pnlForm.Controls.Add(dtpStart)
        pnlForm.Controls.Add(lbl12)
        pnlForm.Controls.Add(pnlStatus)
        pnlForm.Controls.Add(lbl13)
        pnlForm.Controls.Add(pnlRole)
        pnlForm.Controls.Add(lbl14)
        pnlForm.Controls.Add(pnlPhone)
        pnlForm.Controls.Add(lbl15)
        pnlForm.Controls.Add(pnlEmail)
        pnlForm.Controls.Add(lbl16)
        pnlForm.Controls.Add(pnlAddress)
        pnlForm.Controls.Add(lbl17)
        pnlForm.Controls.Add(pnlKpi)
        pnlForm.Controls.Add(lbl18)
        pnlForm.Controls.Add(pnlDepartment)
        pnlForm.Controls.Add(lbl19)
        pnlForm.Controls.Add(line20)
        pnlForm.Controls.Add(lbl21)
        pnlForm.Controls.Add(pnlUsername)
        pnlForm.Controls.Add(lbl22)
        pnlForm.Controls.Add(pnlPassword)
        pnlForm.Controls.Add(lbl24)
        pnlForm.Controls.Add(line25)
        pnlForm.Controls.Add(lbl26)
        pnlForm.Controls.Add(dtpStartHour)
        pnlForm.Controls.Add(lbl27)
        pnlForm.Controls.Add(dtpEndHour)
        pnlForm.Controls.Add(lbl28)
        pnlForm.Controls.Add(pnlShift)
        pnlForm.Controls.Add(lbl29)
        pnlForm.Controls.Add(pnlNormalRate)
        pnlForm.Controls.Add(lbl30)
        pnlForm.Controls.Add(pnlOvertimeRate)
        pnlForm.Controls.Add(lineFoot)
        pnlForm.Controls.Add(btnCancel)
        pnlForm.Controls.Add(btnSave)
        pnlForm.Location = New Point(271, 108)
        pnlForm.Name = "pnlForm"
        pnlForm.Size = New Size(944, 511)
        pnlForm.TabIndex = 3
        ' 
        ' lbl4
        ' 
        lbl4.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        lbl4.Font = New Font("Bahnschrift SemiCondensed", 12F, FontStyle.Bold)
        lbl4.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        lbl4.Location = New Point(19, 16)
        lbl4.Name = "lbl4"
        lbl4.Size = New Size(150, 22)
        lbl4.TabIndex = 0
        lbl4.Text = "Staff Information"
        lbl4.TextAlign = ContentAlignment.MiddleLeft
        lbl4.UseMnemonic = False
        ' 
        ' line5
        ' 
        line5.BackColor = Color.FromArgb(CByte(227), CByte(230), CByte(235))
        line5.Location = New Point(174, 27)
        line5.Name = "line5"
        line5.Size = New Size(748, 1)
        line5.TabIndex = 1
        ' 
        ' lbl6
        ' 
        lbl6.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        lbl6.Font = New Font("Bahnschrift SemiCondensed", 11.25F)
        lbl6.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        lbl6.Location = New Point(26, 45)
        lbl6.Name = "lbl6"
        lbl6.Size = New Size(141, 22)
        lbl6.TabIndex = 2
        lbl6.Text = "Employee ID"
        lbl6.TextAlign = ContentAlignment.MiddleLeft
        lbl6.UseMnemonic = False
        ' 
        ' pnlEmployeeId
        ' 
        pnlEmployeeId.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        pnlEmployeeId.Controls.Add(txtEmployeeId)
        pnlEmployeeId.Location = New Point(168, 44)
        pnlEmployeeId.Name = "pnlEmployeeId"
        pnlEmployeeId.Size = New Size(296, 24)
        pnlEmployeeId.TabIndex = 3
        ' 
        ' txtEmployeeId
        ' 
        txtEmployeeId.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        txtEmployeeId.BorderStyle = BorderStyle.None
        txtEmployeeId.Font = New Font("Bahnschrift SemiCondensed", 11.25F)
        txtEmployeeId.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        txtEmployeeId.Location = New Point(10, 2)
        txtEmployeeId.Name = "txtEmployeeId"
        txtEmployeeId.PlaceholderText = "e.g. ST-0062"
        txtEmployeeId.Size = New Size(278, 19)
        txtEmployeeId.TabIndex = 0
        ' 
        ' lbl7
        ' 
        lbl7.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        lbl7.Font = New Font("Bahnschrift SemiCondensed", 11.25F)
        lbl7.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        lbl7.Location = New Point(26, 75)
        lbl7.Name = "lbl7"
        lbl7.Size = New Size(141, 22)
        lbl7.TabIndex = 4
        lbl7.Text = "First Name"
        lbl7.TextAlign = ContentAlignment.MiddleLeft
        lbl7.UseMnemonic = False
        ' 
        ' pnlFirstName
        ' 
        pnlFirstName.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        pnlFirstName.Controls.Add(txtFirstName)
        pnlFirstName.Location = New Point(168, 74)
        pnlFirstName.Name = "pnlFirstName"
        pnlFirstName.Size = New Size(296, 24)
        pnlFirstName.TabIndex = 5
        ' 
        ' txtFirstName
        ' 
        txtFirstName.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        txtFirstName.BorderStyle = BorderStyle.None
        txtFirstName.Font = New Font("Bahnschrift SemiCondensed", 11.25F)
        txtFirstName.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        txtFirstName.Location = New Point(10, 2)
        txtFirstName.Name = "txtFirstName"
        txtFirstName.PlaceholderText = "Enter first name"
        txtFirstName.Size = New Size(278, 19)
        txtFirstName.TabIndex = 0
        ' 
        ' lbl8
        ' 
        lbl8.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        lbl8.Font = New Font("Bahnschrift SemiCondensed", 11.25F)
        lbl8.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        lbl8.Location = New Point(26, 106)
        lbl8.Name = "lbl8"
        lbl8.Size = New Size(141, 22)
        lbl8.TabIndex = 6
        lbl8.Text = "Last Name"
        lbl8.TextAlign = ContentAlignment.MiddleLeft
        lbl8.UseMnemonic = False
        ' 
        ' pnlLastName
        ' 
        pnlLastName.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        pnlLastName.Controls.Add(txtLastName)
        pnlLastName.Location = New Point(168, 105)
        pnlLastName.Name = "pnlLastName"
        pnlLastName.Size = New Size(296, 24)
        pnlLastName.TabIndex = 7
        ' 
        ' txtLastName
        ' 
        txtLastName.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        txtLastName.BorderStyle = BorderStyle.None
        txtLastName.Font = New Font("Bahnschrift SemiCondensed", 11.25F)
        txtLastName.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        txtLastName.Location = New Point(10, 2)
        txtLastName.Name = "txtLastName"
        txtLastName.PlaceholderText = "Enter last name"
        txtLastName.Size = New Size(278, 19)
        txtLastName.TabIndex = 0
        ' 
        ' lbl9
        ' 
        lbl9.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        lbl9.Font = New Font("Bahnschrift SemiCondensed", 11.25F)
        lbl9.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        lbl9.Location = New Point(26, 136)
        lbl9.Name = "lbl9"
        lbl9.Size = New Size(141, 22)
        lbl9.TabIndex = 8
        lbl9.Text = "IC Number"
        lbl9.TextAlign = ContentAlignment.MiddleLeft
        lbl9.UseMnemonic = False
        ' 
        ' pnlIC
        ' 
        pnlIC.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        pnlIC.Controls.Add(txtIC)
        pnlIC.Location = New Point(168, 135)
        pnlIC.Name = "pnlIC"
        pnlIC.Size = New Size(296, 24)
        pnlIC.TabIndex = 9
        ' 
        ' txtIC
        ' 
        txtIC.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        txtIC.BorderStyle = BorderStyle.None
        txtIC.Font = New Font("Bahnschrift SemiCondensed", 11.25F)
        txtIC.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        txtIC.Location = New Point(10, 2)
        txtIC.Name = "txtIC"
        txtIC.PlaceholderText = "e.g. 950101-11-5432"
        txtIC.Size = New Size(278, 19)
        txtIC.TabIndex = 0
        ' 
        ' lbl10
        ' 
        lbl10.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        lbl10.Font = New Font("Bahnschrift SemiCondensed", 11.25F)
        lbl10.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        lbl10.Location = New Point(26, 167)
        lbl10.Name = "lbl10"
        lbl10.Size = New Size(141, 22)
        lbl10.TabIndex = 10
        lbl10.Text = "Date Of Birth"
        lbl10.TextAlign = ContentAlignment.MiddleLeft
        lbl10.UseMnemonic = False
        ' 
        ' dtpBirth
        ' 
        dtpBirth.CustomFormat = "MM/dd/yyyy"
        dtpBirth.Font = New Font("Bahnschrift SemiCondensed", 11.25F)
        dtpBirth.Format = DateTimePickerFormat.Custom
        dtpBirth.Location = New Point(168, 167)
        dtpBirth.Name = "dtpBirth"
        dtpBirth.Size = New Size(296, 26)
        dtpBirth.TabIndex = 11
        dtpBirth.Value = New Date(1995, 12, 30, 0, 0, 0, 0)
        ' 
        ' lbl11
        ' 
        lbl11.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        lbl11.Font = New Font("Bahnschrift SemiCondensed", 11.25F)
        lbl11.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        lbl11.Location = New Point(26, 197)
        lbl11.Name = "lbl11"
        lbl11.Size = New Size(141, 22)
        lbl11.TabIndex = 12
        lbl11.Text = "Start Date"
        lbl11.TextAlign = ContentAlignment.MiddleLeft
        lbl11.UseMnemonic = False
        ' 
        ' dtpStart
        ' 
        dtpStart.CustomFormat = "MM/dd/yyyy"
        dtpStart.Font = New Font("Bahnschrift SemiCondensed", 11.25F)
        dtpStart.Format = DateTimePickerFormat.Custom
        dtpStart.Location = New Point(168, 197)
        dtpStart.Name = "dtpStart"
        dtpStart.Size = New Size(296, 26)
        dtpStart.TabIndex = 13
        dtpStart.Value = New Date(2026, 12, 30, 0, 0, 0, 0)
        ' 
        ' lbl12
        ' 
        lbl12.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        lbl12.Font = New Font("Bahnschrift SemiCondensed", 11.25F)
        lbl12.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        lbl12.Location = New Point(26, 228)
        lbl12.Name = "lbl12"
        lbl12.Size = New Size(141, 22)
        lbl12.TabIndex = 14
        lbl12.Text = "Status"
        lbl12.TextAlign = ContentAlignment.MiddleLeft
        lbl12.UseMnemonic = False
        ' 
        ' pnlStatus
        ' 
        pnlStatus.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        pnlStatus.Controls.Add(cboStatus)
        pnlStatus.Location = New Point(168, 227)
        pnlStatus.Name = "pnlStatus"
        pnlStatus.Size = New Size(296, 28)
        pnlStatus.TabIndex = 15
        ' 
        ' cboStatus
        ' 
        cboStatus.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        cboStatus.DropDownStyle = ComboBoxStyle.DropDownList
        cboStatus.FlatStyle = FlatStyle.Flat
        cboStatus.Font = New Font("Bahnschrift SemiCondensed", 10.5F)
        cboStatus.Items.AddRange(New Object() {"Active", "On Leave", "Inactive"})
        cboStatus.Location = New Point(4, 1)
        cboStatus.Name = "cboStatus"
        cboStatus.Size = New Size(289, 25)
        cboStatus.TabIndex = 0
        ' 
        ' lbl13
        ' 
        lbl13.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        lbl13.Font = New Font("Bahnschrift SemiCondensed", 11.25F)
        lbl13.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        lbl13.Location = New Point(485, 45)
        lbl13.Name = "lbl13"
        lbl13.Size = New Size(141, 22)
        lbl13.TabIndex = 16
        lbl13.Text = "Role"
        lbl13.TextAlign = ContentAlignment.MiddleLeft
        lbl13.UseMnemonic = False
        ' 
        ' pnlRole
        ' 
        pnlRole.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        pnlRole.Controls.Add(cboRole)
        pnlRole.Location = New Point(626, 44)
        pnlRole.Name = "pnlRole"
        pnlRole.Size = New Size(296, 28)
        pnlRole.TabIndex = 17
        ' 
        ' cboRole
        ' 
        cboRole.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        cboRole.DropDownStyle = ComboBoxStyle.DropDownList
        cboRole.FlatStyle = FlatStyle.Flat
        cboRole.Font = New Font("Bahnschrift SemiCondensed", 10.5F)
        cboRole.Items.AddRange(New Object() {"Mechanic", "Service Advisor", "Technician"})
        cboRole.Location = New Point(10, 1)
        cboRole.Name = "cboRole"
        cboRole.Size = New Size(283, 25)
        cboRole.TabIndex = 0
        ' 
        ' lbl14
        ' 
        lbl14.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        lbl14.Font = New Font("Bahnschrift SemiCondensed", 11.25F)
        lbl14.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        lbl14.Location = New Point(485, 75)
        lbl14.Name = "lbl14"
        lbl14.Size = New Size(141, 22)
        lbl14.TabIndex = 18
        lbl14.Text = "Phone"
        lbl14.TextAlign = ContentAlignment.MiddleLeft
        lbl14.UseMnemonic = False
        ' 
        ' pnlPhone
        ' 
        pnlPhone.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        pnlPhone.Controls.Add(txtPhone)
        pnlPhone.Location = New Point(626, 76)
        pnlPhone.Name = "pnlPhone"
        pnlPhone.Size = New Size(296, 24)
        pnlPhone.TabIndex = 19
        ' 
        ' txtPhone
        ' 
        txtPhone.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        txtPhone.BorderStyle = BorderStyle.None
        txtPhone.Font = New Font("Bahnschrift SemiCondensed", 11.25F)
        txtPhone.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        txtPhone.Location = New Point(10, 2)
        txtPhone.Name = "txtPhone"
        txtPhone.PlaceholderText = "+6012-XXXXXXX"
        txtPhone.Size = New Size(278, 19)
        txtPhone.TabIndex = 0
        ' 
        ' lbl15
        ' 
        lbl15.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        lbl15.Font = New Font("Bahnschrift SemiCondensed", 11.25F)
        lbl15.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        lbl15.Location = New Point(485, 106)
        lbl15.Name = "lbl15"
        lbl15.Size = New Size(141, 22)
        lbl15.TabIndex = 20
        lbl15.Text = "Email"
        lbl15.TextAlign = ContentAlignment.MiddleLeft
        lbl15.UseMnemonic = False
        ' 
        ' pnlEmail
        ' 
        pnlEmail.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        pnlEmail.Controls.Add(txtEmail)
        pnlEmail.Location = New Point(626, 106)
        pnlEmail.Name = "pnlEmail"
        pnlEmail.Size = New Size(296, 24)
        pnlEmail.TabIndex = 21
        ' 
        ' txtEmail
        ' 
        txtEmail.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        txtEmail.BorderStyle = BorderStyle.None
        txtEmail.Font = New Font("Bahnschrift SemiCondensed", 11.25F)
        txtEmail.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        txtEmail.Location = New Point(10, 2)
        txtEmail.Name = "txtEmail"
        txtEmail.PlaceholderText = "name@example.com"
        txtEmail.Size = New Size(278, 19)
        txtEmail.TabIndex = 0
        ' 
        ' lbl16
        ' 
        lbl16.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        lbl16.Font = New Font("Bahnschrift SemiCondensed", 11.25F)
        lbl16.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        lbl16.Location = New Point(485, 136)
        lbl16.Name = "lbl16"
        lbl16.Size = New Size(141, 22)
        lbl16.TabIndex = 22
        lbl16.Text = "Address"
        lbl16.TextAlign = ContentAlignment.MiddleLeft
        lbl16.UseMnemonic = False
        ' 
        ' pnlAddress
        ' 
        pnlAddress.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        pnlAddress.Controls.Add(txtAddress)
        pnlAddress.Location = New Point(626, 136)
        pnlAddress.Name = "pnlAddress"
        pnlAddress.Size = New Size(296, 24)
        pnlAddress.TabIndex = 23
        ' 
        ' txtAddress
        ' 
        txtAddress.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        txtAddress.BorderStyle = BorderStyle.None
        txtAddress.Font = New Font("Bahnschrift SemiCondensed", 11.25F)
        txtAddress.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        txtAddress.Location = New Point(10, 2)
        txtAddress.Name = "txtAddress"
        txtAddress.PlaceholderText = "Residential address"
        txtAddress.Size = New Size(278, 19)
        txtAddress.TabIndex = 0
        ' 
        ' lbl17
        ' 
        lbl17.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        lbl17.Font = New Font("Bahnschrift SemiCondensed", 11.25F)
        lbl17.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        lbl17.Location = New Point(485, 167)
        lbl17.Name = "lbl17"
        lbl17.Size = New Size(141, 22)
        lbl17.TabIndex = 24
        lbl17.Text = "KPI Target"
        lbl17.TextAlign = ContentAlignment.MiddleLeft
        lbl17.UseMnemonic = False
        ' 
        ' pnlKpi
        ' 
        pnlKpi.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        pnlKpi.Controls.Add(txtKpi)
        pnlKpi.Location = New Point(626, 167)
        pnlKpi.Name = "pnlKpi"
        pnlKpi.Size = New Size(296, 24)
        pnlKpi.TabIndex = 25
        ' 
        ' txtKpi
        ' 
        txtKpi.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        txtKpi.BorderStyle = BorderStyle.None
        txtKpi.Font = New Font("Bahnschrift SemiCondensed", 11.25F)
        txtKpi.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        txtKpi.Location = New Point(10, 2)
        txtKpi.Name = "txtKpi"
        txtKpi.PlaceholderText = "e.g. 85%"
        txtKpi.Size = New Size(278, 19)
        txtKpi.TabIndex = 0
        ' 
        ' lbl18
        ' 
        lbl18.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        lbl18.Font = New Font("Bahnschrift SemiCondensed", 11.25F)
        lbl18.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        lbl18.Location = New Point(485, 197)
        lbl18.Name = "lbl18"
        lbl18.Size = New Size(141, 22)
        lbl18.TabIndex = 26
        lbl18.Text = "Department"
        lbl18.TextAlign = ContentAlignment.MiddleLeft
        lbl18.UseMnemonic = False
        ' 
        ' pnlDepartment
        ' 
        pnlDepartment.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        pnlDepartment.Controls.Add(cboDepartment)
        pnlDepartment.Location = New Point(626, 196)
        pnlDepartment.Name = "pnlDepartment"
        pnlDepartment.Size = New Size(296, 27)
        pnlDepartment.TabIndex = 27
        ' 
        ' cboDepartment
        ' 
        cboDepartment.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        cboDepartment.DropDownStyle = ComboBoxStyle.DropDownList
        cboDepartment.FlatStyle = FlatStyle.Flat
        cboDepartment.Font = New Font("Bahnschrift SemiCondensed", 10.5F)
        cboDepartment.Items.AddRange(New Object() {"Service & Repairs", "Front Office", "Electrical"})
        cboDepartment.Location = New Point(10, 1)
        cboDepartment.Name = "cboDepartment"
        cboDepartment.Size = New Size(283, 25)
        cboDepartment.TabIndex = 0
        ' 
        ' lbl19
        ' 
        lbl19.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        lbl19.Font = New Font("Bahnschrift SemiCondensed", 12F, FontStyle.Bold)
        lbl19.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        lbl19.Location = New Point(19, 264)
        lbl19.Name = "lbl19"
        lbl19.Size = New Size(170, 22)
        lbl19.TabIndex = 28
        lbl19.Text = "Staff Authentication"
        lbl19.TextAlign = ContentAlignment.MiddleLeft
        lbl19.UseMnemonic = False
        ' 
        ' line20
        ' 
        line20.BackColor = Color.FromArgb(CByte(227), CByte(230), CByte(235))
        line20.Location = New Point(194, 275)
        line20.Name = "line20"
        line20.Size = New Size(728, 1)
        line20.TabIndex = 29
        ' 
        ' lbl21
        ' 
        lbl21.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        lbl21.Font = New Font("Bahnschrift SemiCondensed", 11.25F)
        lbl21.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        lbl21.Location = New Point(26, 293)
        lbl21.Name = "lbl21"
        lbl21.Size = New Size(141, 22)
        lbl21.TabIndex = 30
        lbl21.Text = "Username"
        lbl21.TextAlign = ContentAlignment.MiddleLeft
        lbl21.UseMnemonic = False
        ' 
        ' pnlUsername
        ' 
        pnlUsername.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        pnlUsername.Controls.Add(txtUsername)
        pnlUsername.Location = New Point(168, 292)
        pnlUsername.Name = "pnlUsername"
        pnlUsername.Size = New Size(296, 24)
        pnlUsername.TabIndex = 31
        ' 
        ' txtUsername
        ' 
        txtUsername.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        txtUsername.BorderStyle = BorderStyle.None
        txtUsername.Font = New Font("Bahnschrift SemiCondensed", 11.25F)
        txtUsername.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        txtUsername.Location = New Point(10, 2)
        txtUsername.Name = "txtUsername"
        txtUsername.PlaceholderText = "Enter login username"
        txtUsername.Size = New Size(278, 19)
        txtUsername.TabIndex = 0
        ' 
        ' lbl22
        ' 
        lbl22.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        lbl22.Font = New Font("Bahnschrift SemiCondensed", 11.25F)
        lbl22.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        lbl22.Location = New Point(485, 293)
        lbl22.Name = "lbl22"
        lbl22.Size = New Size(141, 22)
        lbl22.TabIndex = 32
        lbl22.Text = "Password"
        lbl22.TextAlign = ContentAlignment.MiddleLeft
        lbl22.UseMnemonic = False
        ' 
        ' pnlPassword
        ' 
        pnlPassword.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        pnlPassword.Controls.Add(txtPassword)
        pnlPassword.Controls.Add(pic23)
        pnlPassword.Location = New Point(626, 292)
        pnlPassword.Name = "pnlPassword"
        pnlPassword.Size = New Size(296, 24)
        pnlPassword.TabIndex = 33
        ' 
        ' txtPassword
        ' 
        txtPassword.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        txtPassword.BorderStyle = BorderStyle.None
        txtPassword.Font = New Font("Bahnschrift SemiCondensed", 11.25F)
        txtPassword.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        txtPassword.Location = New Point(10, 2)
        txtPassword.Name = "txtPassword"
        txtPassword.PlaceholderText = "Password"
        txtPassword.Size = New Size(252, 19)
        txtPassword.TabIndex = 0
        txtPassword.UseSystemPasswordChar = True
        ' 
        ' pic23
        ' 
        pic23.Location = New Point(268, 4)
        pic23.Name = "pic23"
        pic23.Size = New Size(16, 16)
        pic23.SizeMode = PictureBoxSizeMode.Zoom
        pic23.TabIndex = 1
        pic23.TabStop = False
        ' 
        ' lbl24
        ' 
        lbl24.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        lbl24.Font = New Font("Bahnschrift SemiCondensed", 12F, FontStyle.Bold)
        lbl24.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        lbl24.Location = New Point(19, 329)
        lbl24.Name = "lbl24"
        lbl24.Size = New Size(230, 22)
        lbl24.TabIndex = 34
        lbl24.Text = "Staff Wage & Working Hours"
        lbl24.TextAlign = ContentAlignment.MiddleLeft
        lbl24.UseMnemonic = False
        ' 
        ' line25
        ' 
        line25.BackColor = Color.FromArgb(CByte(227), CByte(230), CByte(235))
        line25.Location = New Point(254, 340)
        line25.Name = "line25"
        line25.Size = New Size(668, 1)
        line25.TabIndex = 35
        ' 
        ' lbl26
        ' 
        lbl26.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        lbl26.Font = New Font("Bahnschrift SemiCondensed", 11.25F)
        lbl26.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        lbl26.Location = New Point(26, 359)
        lbl26.Name = "lbl26"
        lbl26.Size = New Size(141, 22)
        lbl26.TabIndex = 36
        lbl26.Text = "Start Hour"
        lbl26.TextAlign = ContentAlignment.MiddleLeft
        lbl26.UseMnemonic = False
        ' 
        ' dtpStartHour
        ' 
        dtpStartHour.CustomFormat = "hh:mm tt"
        dtpStartHour.Font = New Font("Bahnschrift SemiCondensed", 11.25F)
        dtpStartHour.Format = DateTimePickerFormat.Time
        dtpStartHour.Location = New Point(168, 358)
        dtpStartHour.Name = "dtpStartHour"
        dtpStartHour.ShowUpDown = True
        dtpStartHour.Size = New Size(296, 26)
        dtpStartHour.TabIndex = 37
        dtpStartHour.Value = New Date(2026, 12, 30, 9, 0, 0, 0)
        ' 
        ' lbl27
        ' 
        lbl27.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        lbl27.Font = New Font("Bahnschrift SemiCondensed", 11.25F)
        lbl27.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        lbl27.Location = New Point(26, 389)
        lbl27.Name = "lbl27"
        lbl27.Size = New Size(141, 22)
        lbl27.TabIndex = 38
        lbl27.Text = "End Hour"
        lbl27.TextAlign = ContentAlignment.MiddleLeft
        lbl27.UseMnemonic = False
        ' 
        ' dtpEndHour
        ' 
        dtpEndHour.CustomFormat = "hh:mm tt"
        dtpEndHour.Font = New Font("Bahnschrift SemiCondensed", 11.25F)
        dtpEndHour.Format = DateTimePickerFormat.Time
        dtpEndHour.Location = New Point(168, 388)
        dtpEndHour.Name = "dtpEndHour"
        dtpEndHour.ShowUpDown = True
        dtpEndHour.Size = New Size(296, 26)
        dtpEndHour.TabIndex = 39
        dtpEndHour.Value = New Date(2026, 12, 30, 18, 0, 0, 0)
        ' 
        ' lbl28
        ' 
        lbl28.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        lbl28.Font = New Font("Bahnschrift SemiCondensed", 11.25F)
        lbl28.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        lbl28.Location = New Point(26, 420)
        lbl28.Name = "lbl28"
        lbl28.Size = New Size(141, 22)
        lbl28.TabIndex = 40
        lbl28.Text = "Normal Shift Length"
        lbl28.TextAlign = ContentAlignment.MiddleLeft
        lbl28.UseMnemonic = False
        ' 
        ' pnlShift
        ' 
        pnlShift.BackColor = Color.FromArgb(CByte(241), CByte(243), CByte(246))
        pnlShift.Controls.Add(txtShift)
        pnlShift.Location = New Point(168, 419)
        pnlShift.Name = "pnlShift"
        pnlShift.Size = New Size(296, 24)
        pnlShift.TabIndex = 41
        ' 
        ' txtShift
        ' 
        txtShift.BackColor = Color.FromArgb(CByte(241), CByte(243), CByte(246))
        txtShift.BorderStyle = BorderStyle.None
        txtShift.Font = New Font("Bahnschrift SemiCondensed", 11.25F)
        txtShift.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        txtShift.Location = New Point(10, 2)
        txtShift.Name = "txtShift"
        txtShift.ReadOnly = True
        txtShift.Size = New Size(278, 19)
        txtShift.TabIndex = 0
        txtShift.Text = "8 Hours"
        ' 
        ' lbl29
        ' 
        lbl29.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        lbl29.Font = New Font("Bahnschrift SemiCondensed", 10.5F)
        lbl29.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        lbl29.Location = New Point(485, 359)
        lbl29.Name = "lbl29"
        lbl29.Size = New Size(141, 22)
        lbl29.TabIndex = 42
        lbl29.Text = "Normal Rate (RM/hr)"
        lbl29.TextAlign = ContentAlignment.MiddleLeft
        lbl29.UseMnemonic = False
        ' 
        ' pnlNormalRate
        ' 
        pnlNormalRate.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        pnlNormalRate.Controls.Add(txtNormalRate)
        pnlNormalRate.Location = New Point(626, 358)
        pnlNormalRate.Name = "pnlNormalRate"
        pnlNormalRate.Size = New Size(296, 24)
        pnlNormalRate.TabIndex = 43
        ' 
        ' txtNormalRate
        ' 
        txtNormalRate.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        txtNormalRate.BorderStyle = BorderStyle.None
        txtNormalRate.Font = New Font("Bahnschrift SemiCondensed", 11.25F)
        txtNormalRate.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        txtNormalRate.Location = New Point(10, 2)
        txtNormalRate.Name = "txtNormalRate"
        txtNormalRate.PlaceholderText = "e.g. 15.00"
        txtNormalRate.Size = New Size(278, 19)
        txtNormalRate.TabIndex = 0
        ' 
        ' lbl30
        ' 
        lbl30.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        lbl30.Font = New Font("Bahnschrift SemiCondensed", 10.5F)
        lbl30.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        lbl30.Location = New Point(485, 389)
        lbl30.Name = "lbl30"
        lbl30.Size = New Size(141, 22)
        lbl30.TabIndex = 44
        lbl30.Text = "Overtime Rate (RM/hr)"
        lbl30.TextAlign = ContentAlignment.MiddleLeft
        lbl30.UseMnemonic = False
        ' 
        ' pnlOvertimeRate
        ' 
        pnlOvertimeRate.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        pnlOvertimeRate.Controls.Add(txtOvertimeRate)
        pnlOvertimeRate.Location = New Point(626, 388)
        pnlOvertimeRate.Name = "pnlOvertimeRate"
        pnlOvertimeRate.Size = New Size(296, 24)
        pnlOvertimeRate.TabIndex = 45
        ' 
        ' txtOvertimeRate
        ' 
        txtOvertimeRate.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        txtOvertimeRate.BorderStyle = BorderStyle.None
        txtOvertimeRate.Font = New Font("Bahnschrift SemiCondensed", 11.25F)
        txtOvertimeRate.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        txtOvertimeRate.Location = New Point(10, 2)
        txtOvertimeRate.Name = "txtOvertimeRate"
        txtOvertimeRate.PlaceholderText = "e.g. 22.50"
        txtOvertimeRate.Size = New Size(278, 19)
        txtOvertimeRate.TabIndex = 0
        ' 
        ' lineFoot
        ' 
        lineFoot.BackColor = Color.FromArgb(CByte(227), CByte(230), CByte(235))
        lineFoot.Location = New Point(1, 448)
        lineFoot.Name = "lineFoot"
        lineFoot.Size = New Size(942, 1)
        lineFoot.TabIndex = 46
        ' 
        ' btnCancel
        ' 
        btnCancel.BackColor = Color.FromArgb(CByte(223), CByte(227), CByte(235))
        btnCancel.Cursor = Cursors.Hand
        btnCancel.FlatAppearance.BorderSize = 0
        btnCancel.FlatStyle = FlatStyle.Flat
        btnCancel.Font = New Font("Bahnschrift SemiCondensed", 12.75F)
        btnCancel.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        btnCancel.Location = New Point(734, 462)
        btnCancel.Name = "btnCancel"
        btnCancel.Size = New Size(75, 37)
        btnCancel.TabIndex = 47
        btnCancel.Text = "Cancel"
        btnCancel.UseMnemonic = False
        btnCancel.UseVisualStyleBackColor = False
        ' 
        ' btnSave
        ' 
        btnSave.BackColor = Color.FromArgb(CByte(253), CByte(185), CByte(39))
        btnSave.Cursor = Cursors.Hand
        btnSave.FlatAppearance.BorderSize = 0
        btnSave.FlatStyle = FlatStyle.Flat
        btnSave.Font = New Font("Bahnschrift SemiCondensed", 12.75F, FontStyle.Bold)
        btnSave.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        btnSave.Location = New Point(824, 462)
        btnSave.Name = "btnSave"
        btnSave.Size = New Size(98, 37)
        btnSave.TabIndex = 48
        btnSave.Text = "Save Staff"
        btnSave.UseMnemonic = False
        btnSave.UseVisualStyleBackColor = False
        ' 
        ' btnAttendance
        ' 
        btnAttendance.BackColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        btnAttendance.Cursor = Cursors.Hand
        btnAttendance.FlatAppearance.BorderSize = 0
        btnAttendance.FlatStyle = FlatStyle.Flat
        btnAttendance.Font = New Font("Bahnschrift SemiCondensed", 12.75F, FontStyle.Bold)
        btnAttendance.ForeColor = Color.FromArgb(CByte(232), CByte(235), CByte(240))
        btnAttendance.Location = New Point(20, 428)
        btnAttendance.Name = "btnAttendance"
        btnAttendance.Size = New Size(202, 49)
        btnAttendance.TabIndex = 11
        btnAttendance.Text = "Attendance"
        btnAttendance.TextAlign = ContentAlignment.MiddleLeft
        btnAttendance.UseMnemonic = False
        btnAttendance.UseVisualStyleBackColor = False
        ' 
        ' AddStaffForm
        ' 
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = Color.FromArgb(CByte(248), CByte(249), CByte(251))
        ClientSize = New Size(1244, 620)
        Controls.Add(pnlSidebar)
        Controls.Add(lblTitle)
        Controls.Add(lblSubtitle)
        Controls.Add(pnlForm)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        Name = "AddStaffForm"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Tangga Terbang Workshop Sdn. Bhd. - Add New Staff"
        pnlSidebar.ResumeLayout(False)
        CType(picLogo, ComponentModel.ISupportInitialize).EndInit()
        pnlForm.ResumeLayout(False)
        pnlEmployeeId.ResumeLayout(False)
        pnlEmployeeId.PerformLayout()
        pnlFirstName.ResumeLayout(False)
        pnlFirstName.PerformLayout()
        pnlLastName.ResumeLayout(False)
        pnlLastName.PerformLayout()
        pnlIC.ResumeLayout(False)
        pnlIC.PerformLayout()
        pnlStatus.ResumeLayout(False)
        pnlRole.ResumeLayout(False)
        pnlPhone.ResumeLayout(False)
        pnlPhone.PerformLayout()
        pnlEmail.ResumeLayout(False)
        pnlEmail.PerformLayout()
        pnlAddress.ResumeLayout(False)
        pnlAddress.PerformLayout()
        pnlKpi.ResumeLayout(False)
        pnlKpi.PerformLayout()
        pnlDepartment.ResumeLayout(False)
        pnlUsername.ResumeLayout(False)
        pnlUsername.PerformLayout()
        pnlPassword.ResumeLayout(False)
        pnlPassword.PerformLayout()
        CType(pic23, ComponentModel.ISupportInitialize).EndInit()
        pnlShift.ResumeLayout(False)
        pnlShift.PerformLayout()
        pnlNormalRate.ResumeLayout(False)
        pnlNormalRate.PerformLayout()
        pnlOvertimeRate.ResumeLayout(False)
        pnlOvertimeRate.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlSidebar As Panel
    Friend WithEvents picLogo As PictureBox
    Friend WithEvents lbl1 As Label
    Friend WithEvents lbl2 As Label
    Friend WithEvents lbl3 As Label
    Friend WithEvents btnDashboard As Button
    Friend WithEvents btnJob As Button
    Friend WithEvents btnStock As Button
    Friend WithEvents btnFinance As Button
    Friend WithEvents btnTracker As Button
    Friend WithEvents btnLogout As Button
    Friend WithEvents lblTitle As Label
    Friend WithEvents lblSubtitle As Label
    Friend WithEvents pnlForm As Panel
    Friend WithEvents lbl4 As Label
    Friend WithEvents line5 As Panel
    Friend WithEvents lbl6 As Label
    Friend WithEvents pnlEmployeeId As Panel
    Friend WithEvents txtEmployeeId As TextBox
    Friend WithEvents lbl7 As Label
    Friend WithEvents pnlFirstName As Panel
    Friend WithEvents txtFirstName As TextBox
    Friend WithEvents lbl8 As Label
    Friend WithEvents pnlLastName As Panel
    Friend WithEvents txtLastName As TextBox
    Friend WithEvents lbl9 As Label
    Friend WithEvents pnlIC As Panel
    Friend WithEvents txtIC As TextBox
    Friend WithEvents lbl10 As Label
    Friend WithEvents dtpBirth As DateTimePicker
    Friend WithEvents lbl11 As Label
    Friend WithEvents dtpStart As DateTimePicker
    Friend WithEvents lbl12 As Label
    Friend WithEvents pnlStatus As Panel
    Friend WithEvents cboStatus As ComboBox
    Friend WithEvents lbl13 As Label
    Friend WithEvents pnlRole As Panel
    Friend WithEvents cboRole As ComboBox
    Friend WithEvents lbl14 As Label
    Friend WithEvents pnlPhone As Panel
    Friend WithEvents txtPhone As TextBox
    Friend WithEvents lbl15 As Label
    Friend WithEvents pnlEmail As Panel
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents lbl16 As Label
    Friend WithEvents pnlAddress As Panel
    Friend WithEvents txtAddress As TextBox
    Friend WithEvents lbl17 As Label
    Friend WithEvents pnlKpi As Panel
    Friend WithEvents txtKpi As TextBox
    Friend WithEvents lbl18 As Label
    Friend WithEvents pnlDepartment As Panel
    Friend WithEvents cboDepartment As ComboBox
    Friend WithEvents lbl19 As Label
    Friend WithEvents line20 As Panel
    Friend WithEvents lbl21 As Label
    Friend WithEvents pnlUsername As Panel
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents lbl22 As Label
    Friend WithEvents pnlPassword As Panel
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents pic23 As PictureBox
    Friend WithEvents lbl24 As Label
    Friend WithEvents line25 As Panel
    Friend WithEvents lbl26 As Label
    Friend WithEvents dtpStartHour As DateTimePicker
    Friend WithEvents lbl27 As Label
    Friend WithEvents dtpEndHour As DateTimePicker
    Friend WithEvents lbl28 As Label
    Friend WithEvents pnlShift As Panel
    Friend WithEvents txtShift As TextBox
    Friend WithEvents lbl29 As Label
    Friend WithEvents pnlNormalRate As Panel
    Friend WithEvents txtNormalRate As TextBox
    Friend WithEvents lbl30 As Label
    Friend WithEvents pnlOvertimeRate As Panel
    Friend WithEvents txtOvertimeRate As TextBox
    Friend WithEvents lineFoot As Panel
    Friend WithEvents btnCancel As Button
    Friend WithEvents btnSave As Button
    Friend WithEvents btnAttendance As Button
End Class
