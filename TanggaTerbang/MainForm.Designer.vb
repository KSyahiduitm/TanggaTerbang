<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class MainForm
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
        btnAttendance = New Button()
        picLogo = New PictureBox()
        lblCompany = New Label()
        lblCompany2 = New Label()
        lblSdn = New Label()
        btnDashboard = New Button()
        btnJob = New Button()
        btnStock = New Button()
        btnFinance = New Button()
        btnTracker = New Button()
        btnLogout = New Button()
        lblTitle = New Label()
        lblSubtitle = New Label()
        btnRefresh = New Button()
        btnNewJobs = New Button()
        pnlToday = New Panel()
        picToday = New PictureBox()
        lblTodayTitle = New Label()
        lblTodayCount = New Label()
        lblTrend = New Label()
        pnlProgress = New Panel()
        picProgress = New PictureBox()
        lblProgressTitle = New Label()
        lblProgressCount = New Label()
        pnlDone = New Panel()
        picDone = New PictureBox()
        lblDoneTitle = New Label()
        lblDoneCount = New Label()
        lblNewJobs = New Label()
        dgvJobs = New DataGridView()
        colJobNo = New DataGridViewTextBoxColumn()
        colCustomer = New DataGridViewTextBoxColumn()
        colStatus = New DataGridViewTextBoxColumn()
        lbl5 = New Label()
        btnPrev = New Button()
        btnNext = New Button()
        pnlSidebar.SuspendLayout()
        CType(picLogo, ComponentModel.ISupportInitialize).BeginInit()
        pnlToday.SuspendLayout()
        CType(picToday, ComponentModel.ISupportInitialize).BeginInit()
        pnlProgress.SuspendLayout()
        CType(picProgress, ComponentModel.ISupportInitialize).BeginInit()
        pnlDone.SuspendLayout()
        CType(picDone, ComponentModel.ISupportInitialize).BeginInit()
        CType(dgvJobs, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' pnlSidebar
        ' 
        pnlSidebar.BackColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        pnlSidebar.Controls.Add(btnAttendance)
        pnlSidebar.Controls.Add(picLogo)
        pnlSidebar.Controls.Add(lblCompany)
        pnlSidebar.Controls.Add(lblCompany2)
        pnlSidebar.Controls.Add(lblSdn)
        pnlSidebar.Controls.Add(btnDashboard)
        pnlSidebar.Controls.Add(btnJob)
        pnlSidebar.Controls.Add(btnStock)
        pnlSidebar.Controls.Add(btnFinance)
        pnlSidebar.Controls.Add(btnTracker)
        pnlSidebar.Controls.Add(btnLogout)
        pnlSidebar.Dock = DockStyle.Left
        pnlSidebar.Location = New Point(0, 0)
        pnlSidebar.Name = "pnlSidebar"
        pnlSidebar.Size = New Size(242, 620)
        pnlSidebar.TabIndex = 0
        ' 
        ' btnAttendance
        ' 
        btnAttendance.BackColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        btnAttendance.Cursor = Cursors.Hand
        btnAttendance.FlatAppearance.BorderSize = 0
        btnAttendance.FlatStyle = FlatStyle.Flat
        btnAttendance.Font = New Font("Bahnschrift SemiCondensed", 12.75F, FontStyle.Bold)
        btnAttendance.ForeColor = Color.FromArgb(CByte(232), CByte(235), CByte(240))
        btnAttendance.Location = New Point(20, 429)
        btnAttendance.Name = "btnAttendance"
        btnAttendance.Size = New Size(202, 49)
        btnAttendance.TabIndex = 10
        btnAttendance.Text = "Attendance"
        btnAttendance.TextAlign = ContentAlignment.MiddleLeft
        btnAttendance.UseMnemonic = False
        btnAttendance.UseVisualStyleBackColor = False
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
        ' lblCompany
        ' 
        lblCompany.BackColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        lblCompany.Font = New Font("Bahnschrift SemiCondensed", 12.0F, FontStyle.Bold)
        lblCompany.ForeColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        lblCompany.Location = New Point(104, 34)
        lblCompany.Name = "lblCompany"
        lblCompany.Size = New Size(138, 22)
        lblCompany.TabIndex = 1
        lblCompany.Text = "Tangga Terbang"
        lblCompany.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblCompany2
        ' 
        lblCompany2.BackColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        lblCompany2.Font = New Font("Bahnschrift SemiCondensed", 12.0F, FontStyle.Bold)
        lblCompany2.ForeColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        lblCompany2.Location = New Point(106, 56)
        lblCompany2.Name = "lblCompany2"
        lblCompany2.Size = New Size(132, 22)
        lblCompany2.TabIndex = 2
        lblCompany2.Text = "Workshop"
        lblCompany2.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblSdn
        ' 
        lblSdn.BackColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        lblSdn.Font = New Font("Bahnschrift SemiCondensed", 10.5F)
        lblSdn.ForeColor = Color.FromArgb(CByte(154), CByte(163), CByte(178))
        lblSdn.Location = New Point(106, 80)
        lblSdn.Name = "lblSdn"
        lblSdn.Size = New Size(132, 20)
        lblSdn.TabIndex = 3
        lblSdn.Text = "Sdn. Bhd."
        lblSdn.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' btnDashboard
        ' 
        btnDashboard.BackColor = Color.FromArgb(CByte(253), CByte(185), CByte(39))
        btnDashboard.Cursor = Cursors.Hand
        btnDashboard.FlatAppearance.BorderSize = 0
        btnDashboard.FlatStyle = FlatStyle.Flat
        btnDashboard.Font = New Font("Bahnschrift SemiCondensed", 12.75F)
        btnDashboard.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        btnDashboard.Location = New Point(20, 137)
        btnDashboard.Name = "btnDashboard"
        btnDashboard.Size = New Size(202, 50)
        btnDashboard.TabIndex = 4
        btnDashboard.Text = "Dashboard"
        btnDashboard.TextAlign = ContentAlignment.MiddleLeft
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
        btnJob.Size = New Size(202, 50)
        btnJob.TabIndex = 5
        btnJob.Text = "Job"
        btnJob.TextAlign = ContentAlignment.MiddleLeft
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
        btnStock.Size = New Size(202, 50)
        btnStock.TabIndex = 6
        btnStock.Text = "Stock"
        btnStock.TextAlign = ContentAlignment.MiddleLeft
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
        btnFinance.Size = New Size(202, 50)
        btnFinance.TabIndex = 7
        btnFinance.Text = "Finance Report"
        btnFinance.TextAlign = ContentAlignment.MiddleLeft
        btnFinance.UseVisualStyleBackColor = False
        ' 
        ' btnTracker
        ' 
        btnTracker.BackColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        btnTracker.Cursor = Cursors.Hand
        btnTracker.FlatAppearance.BorderSize = 0
        btnTracker.FlatStyle = FlatStyle.Flat
        btnTracker.Font = New Font("Bahnschrift SemiCondensed", 12.75F)
        btnTracker.ForeColor = Color.FromArgb(CByte(232), CByte(235), CByte(240))
        btnTracker.Location = New Point(20, 373)
        btnTracker.Name = "btnTracker"
        btnTracker.Size = New Size(202, 50)
        btnTracker.TabIndex = 8
        btnTracker.Text = "Work Tracker"
        btnTracker.TextAlign = ContentAlignment.MiddleLeft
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
        btnLogout.Size = New Size(202, 50)
        btnLogout.TabIndex = 9
        btnLogout.Text = "Log Out"
        btnLogout.TextAlign = ContentAlignment.MiddleLeft
        btnLogout.UseVisualStyleBackColor = False
        ' 
        ' lblTitle
        ' 
        lblTitle.BackColor = Color.FromArgb(CByte(248), CByte(249), CByte(251))
        lblTitle.Font = New Font("Bahnschrift SemiCondensed", 23.25F, FontStyle.Bold)
        lblTitle.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        lblTitle.Location = New Point(265, 38)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(300, 40)
        lblTitle.TabIndex = 1
        lblTitle.Text = "Dashboard"
        lblTitle.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblSubtitle
        ' 
        lblSubtitle.BackColor = Color.FromArgb(CByte(248), CByte(249), CByte(251))
        lblSubtitle.Font = New Font("Bahnschrift SemiCondensed", 12.75F)
        lblSubtitle.ForeColor = Color.FromArgb(CByte(95), CByte(103), CByte(117))
        lblSubtitle.Location = New Point(267, 79)
        lblSubtitle.Name = "lblSubtitle"
        lblSubtitle.Size = New Size(400, 22)
        lblSubtitle.TabIndex = 2
        lblSubtitle.Text = "Internal Recording System • Overview"
        lblSubtitle.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' btnRefresh
        ' 
        btnRefresh.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        btnRefresh.Cursor = Cursors.Hand
        btnRefresh.FlatAppearance.BorderColor = Color.FromArgb(CByte(205), CByte(210), CByte(218))
        btnRefresh.FlatStyle = FlatStyle.Flat
        btnRefresh.Font = New Font("Bahnschrift SemiCondensed", 12.75F)
        btnRefresh.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        btnRefresh.Location = New Point(914, 44)
        btnRefresh.Name = "btnRefresh"
        btnRefresh.Size = New Size(132, 50)
        btnRefresh.TabIndex = 3
        btnRefresh.Text = "Refresh"
        btnRefresh.UseMnemonic = False
        btnRefresh.UseVisualStyleBackColor = False
        ' 
        ' btnNewJobs
        ' 
        btnNewJobs.BackColor = Color.FromArgb(CByte(253), CByte(185), CByte(39))
        btnNewJobs.Cursor = Cursors.Hand
        btnNewJobs.FlatAppearance.BorderSize = 0
        btnNewJobs.FlatStyle = FlatStyle.Flat
        btnNewJobs.Font = New Font("Bahnschrift SemiCondensed", 13.5F)
        btnNewJobs.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        btnNewJobs.Location = New Point(1064, 44)
        btnNewJobs.Name = "btnNewJobs"
        btnNewJobs.Size = New Size(142, 50)
        btnNewJobs.TabIndex = 3
        btnNewJobs.Text = "+  New Jobs"
        btnNewJobs.UseVisualStyleBackColor = False
        ' 
        ' pnlToday
        ' 
        pnlToday.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        pnlToday.Controls.Add(picToday)
        pnlToday.Controls.Add(lblTodayTitle)
        pnlToday.Controls.Add(lblTodayCount)
        pnlToday.Controls.Add(lblTrend)
        pnlToday.Location = New Point(271, 140)
        pnlToday.Name = "pnlToday"
        pnlToday.Size = New Size(300, 123)
        pnlToday.TabIndex = 4
        ' 
        ' picToday
        ' 
        picToday.Location = New Point(21, 22)
        picToday.Name = "picToday"
        picToday.Size = New Size(22, 22)
        picToday.TabIndex = 0
        picToday.TabStop = False
        ' 
        ' lblTodayTitle
        ' 
        lblTodayTitle.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        lblTodayTitle.Font = New Font("Bahnschrift SemiCondensed", 12.75F)
        lblTodayTitle.ForeColor = Color.FromArgb(CByte(58), CByte(66), CByte(82))
        lblTodayTitle.Location = New Point(48, 22)
        lblTodayTitle.Name = "lblTodayTitle"
        lblTodayTitle.Size = New Size(180, 22)
        lblTodayTitle.TabIndex = 1
        lblTodayTitle.Text = "Today Jobs"
        lblTodayTitle.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblTodayCount
        ' 
        lblTodayCount.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        lblTodayCount.Font = New Font("Bahnschrift SemiCondensed", 31.5F, FontStyle.Bold)
        lblTodayCount.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        lblTodayCount.Location = New Point(16, 48)
        lblTodayCount.Name = "lblTodayCount"
        lblTodayCount.Size = New Size(115, 66)
        lblTodayCount.TabIndex = 2
        lblTodayCount.Text = "12"
        lblTodayCount.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblTrend
        ' 
        lblTrend.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        lblTrend.Enabled = False
        lblTrend.Font = New Font("Bahnschrift SemiCondensed", 10.5F)
        lblTrend.ForeColor = Color.FromArgb(CByte(30), CByte(142), CByte(78))
        lblTrend.Location = New Point(155, 82)
        lblTrend.Name = "lblTrend"
        lblTrend.Size = New Size(135, 22)
        lblTrend.TabIndex = 3
        lblTrend.Text = "↗ +2 since morning"
        lblTrend.TextAlign = ContentAlignment.MiddleLeft
        lblTrend.Visible = False
        ' 
        ' pnlProgress
        ' 
        pnlProgress.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        pnlProgress.Controls.Add(picProgress)
        pnlProgress.Controls.Add(lblProgressTitle)
        pnlProgress.Controls.Add(lblProgressCount)
        pnlProgress.Location = New Point(589, 140)
        pnlProgress.Name = "pnlProgress"
        pnlProgress.Size = New Size(300, 123)
        pnlProgress.TabIndex = 5
        ' 
        ' picProgress
        ' 
        picProgress.Location = New Point(21, 22)
        picProgress.Name = "picProgress"
        picProgress.Size = New Size(22, 22)
        picProgress.TabIndex = 0
        picProgress.TabStop = False
        ' 
        ' lblProgressTitle
        ' 
        lblProgressTitle.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        lblProgressTitle.Font = New Font("Bahnschrift SemiCondensed", 12.75F)
        lblProgressTitle.ForeColor = Color.FromArgb(CByte(58), CByte(66), CByte(82))
        lblProgressTitle.Location = New Point(48, 22)
        lblProgressTitle.Name = "lblProgressTitle"
        lblProgressTitle.Size = New Size(180, 22)
        lblProgressTitle.TabIndex = 1
        lblProgressTitle.Text = "In Progress"
        lblProgressTitle.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblProgressCount
        ' 
        lblProgressCount.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        lblProgressCount.Font = New Font("Bahnschrift SemiCondensed", 31.5F, FontStyle.Bold)
        lblProgressCount.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        lblProgressCount.Location = New Point(16, 48)
        lblProgressCount.Name = "lblProgressCount"
        lblProgressCount.Size = New Size(115, 66)
        lblProgressCount.TabIndex = 2
        lblProgressCount.Text = "7"
        lblProgressCount.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' pnlDone
        ' 
        pnlDone.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        pnlDone.Controls.Add(picDone)
        pnlDone.Controls.Add(lblDoneTitle)
        pnlDone.Controls.Add(lblDoneCount)
        pnlDone.Location = New Point(906, 140)
        pnlDone.Name = "pnlDone"
        pnlDone.Size = New Size(300, 123)
        pnlDone.TabIndex = 6
        ' 
        ' picDone
        ' 
        picDone.Location = New Point(21, 22)
        picDone.Name = "picDone"
        picDone.Size = New Size(22, 22)
        picDone.TabIndex = 0
        picDone.TabStop = False
        ' 
        ' lblDoneTitle
        ' 
        lblDoneTitle.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        lblDoneTitle.Font = New Font("Bahnschrift SemiCondensed", 12.75F)
        lblDoneTitle.ForeColor = Color.FromArgb(CByte(58), CByte(66), CByte(82))
        lblDoneTitle.Location = New Point(48, 22)
        lblDoneTitle.Name = "lblDoneTitle"
        lblDoneTitle.Size = New Size(180, 22)
        lblDoneTitle.TabIndex = 1
        lblDoneTitle.Text = "Done"
        lblDoneTitle.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblDoneCount
        ' 
        lblDoneCount.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        lblDoneCount.Font = New Font("Bahnschrift SemiCondensed", 31.5F, FontStyle.Bold)
        lblDoneCount.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        lblDoneCount.Location = New Point(16, 48)
        lblDoneCount.Name = "lblDoneCount"
        lblDoneCount.Size = New Size(115, 66)
        lblDoneCount.TabIndex = 2
        lblDoneCount.Text = "4"
        lblDoneCount.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblNewJobs
        ' 
        lblNewJobs.BackColor = Color.FromArgb(CByte(248), CByte(249), CByte(251))
        lblNewJobs.Font = New Font("Bahnschrift SemiCondensed", 17.25F, FontStyle.Bold)
        lblNewJobs.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        lblNewJobs.Location = New Point(265, 273)
        lblNewJobs.Name = "lblNewJobs"
        lblNewJobs.Size = New Size(250, 32)
        lblNewJobs.TabIndex = 7
        lblNewJobs.Text = "New Jobs"
        lblNewJobs.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' dgvJobs
        ' 
        dgvJobs.AllowUserToAddRows = False
        dgvJobs.AllowUserToDeleteRows = False
        dgvJobs.AllowUserToResizeColumns = False
        dgvJobs.AllowUserToResizeRows = False
        dgvJobs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvJobs.BackgroundColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        dgvJobs.BorderStyle = BorderStyle.None
        dgvJobs.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
        dgvJobs.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
        dgvJobs.ColumnHeadersHeight = 56
        dgvJobs.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        dgvJobs.Columns.AddRange(New DataGridViewColumn() {colJobNo, colCustomer, colStatus})
        dgvJobs.EnableHeadersVisualStyles = False
        dgvJobs.Font = New Font("Bahnschrift SemiCondensed", 12.75F)
        dgvJobs.GridColor = Color.FromArgb(CByte(227), CByte(230), CByte(235))
        dgvJobs.Location = New Point(265, 314)
        dgvJobs.MultiSelect = False
        dgvJobs.Name = "dgvJobs"
        dgvJobs.ReadOnly = True
        dgvJobs.RowHeadersVisible = False
        dgvJobs.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvJobs.Size = New Size(941, 267)
        dgvJobs.TabIndex = 8
        ' 
        ' colJobNo
        ' 
        colJobNo.FillWeight = 220.0F
        colJobNo.HeaderText = "No. Job"
        colJobNo.Name = "colJobNo"
        colJobNo.ReadOnly = True
        colJobNo.SortMode = DataGridViewColumnSortMode.NotSortable
        ' 
        ' colCustomer
        ' 
        colCustomer.FillWeight = 404.0F
        colCustomer.HeaderText = "Customer"
        colCustomer.Name = "colCustomer"
        colCustomer.ReadOnly = True
        colCustomer.SortMode = DataGridViewColumnSortMode.NotSortable
        ' 
        ' colStatus
        ' 
        colStatus.FillWeight = 304.0F
        colStatus.HeaderText = "Status"
        colStatus.Name = "colStatus"
        colStatus.ReadOnly = True
        colStatus.SortMode = DataGridViewColumnSortMode.NotSortable
        ' 
        ' lbl5
        ' 
        lbl5.BackColor = Color.FromArgb(CByte(248), CByte(249), CByte(251))
        lbl5.Font = New Font("Bahnschrift SemiCondensed", 12.0F)
        lbl5.ForeColor = Color.FromArgb(CByte(95), CByte(103), CByte(117))
        lbl5.Location = New Point(265, 584)
        lbl5.Name = "lbl5"
        lbl5.Size = New Size(420, 22)
        lbl5.TabIndex = 9
        lbl5.Text = "Showing 0 to 0 of 0 jobs  •  Page 1 of 1"
        lbl5.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' btnPrev
        ' 
        btnPrev.BackColor = Color.FromArgb(CByte(248), CByte(249), CByte(251))
        btnPrev.Cursor = Cursors.Hand
        btnPrev.FlatAppearance.BorderSize = 0
        btnPrev.FlatStyle = FlatStyle.Flat
        btnPrev.Font = New Font("Bahnschrift SemiCondensed", 16.5F)
        btnPrev.ForeColor = Color.FromArgb(CByte(95), CByte(103), CByte(117))
        btnPrev.Location = New Point(1123, 580)
        btnPrev.Name = "btnPrev"
        btnPrev.Size = New Size(30, 32)
        btnPrev.TabIndex = 10
        btnPrev.Text = "‹"
        btnPrev.UseMnemonic = False
        btnPrev.UseVisualStyleBackColor = False
        ' 
        ' btnNext
        ' 
        btnNext.BackColor = Color.FromArgb(CByte(248), CByte(249), CByte(251))
        btnNext.Cursor = Cursors.Hand
        btnNext.FlatAppearance.BorderSize = 0
        btnNext.FlatStyle = FlatStyle.Flat
        btnNext.Font = New Font("Bahnschrift SemiCondensed", 16.5F)
        btnNext.ForeColor = Color.FromArgb(CByte(95), CByte(103), CByte(117))
        btnNext.Location = New Point(1159, 580)
        btnNext.Name = "btnNext"
        btnNext.Size = New Size(30, 32)
        btnNext.TabIndex = 11
        btnNext.Text = "›"
        btnNext.UseMnemonic = False
        btnNext.UseVisualStyleBackColor = False
        ' 
        ' MainForm
        ' 
        AutoScaleDimensions = New SizeF(96.0F, 96.0F)
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = Color.FromArgb(CByte(248), CByte(249), CByte(251))
        ClientSize = New Size(1244, 620)
        Controls.Add(pnlSidebar)
        Controls.Add(lblTitle)
        Controls.Add(lblSubtitle)
        Controls.Add(btnRefresh)
        Controls.Add(btnNewJobs)
        Controls.Add(pnlToday)
        Controls.Add(pnlProgress)
        Controls.Add(pnlDone)
        Controls.Add(lblNewJobs)
        Controls.Add(dgvJobs)
        Controls.Add(lbl5)
        Controls.Add(btnPrev)
        Controls.Add(btnNext)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        Name = "MainForm"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Tangga Terbang Workshop Sdn. Bhd. - Internal Recording System"
        pnlSidebar.ResumeLayout(False)
        CType(picLogo, ComponentModel.ISupportInitialize).EndInit()
        pnlToday.ResumeLayout(False)
        CType(picToday, ComponentModel.ISupportInitialize).EndInit()
        pnlProgress.ResumeLayout(False)
        CType(picProgress, ComponentModel.ISupportInitialize).EndInit()
        pnlDone.ResumeLayout(False)
        CType(picDone, ComponentModel.ISupportInitialize).EndInit()
        CType(dgvJobs, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend pnlSidebar As Panel
    Friend picLogo As PictureBox
    Friend lblCompany As Label
    Friend lblCompany2 As Label
    Friend lblSdn As Label
    Friend WithEvents btnDashboard As Button
    Friend WithEvents btnJob As Button
    Friend WithEvents btnStock As Button
    Friend WithEvents btnFinance As Button
    Friend WithEvents btnTracker As Button
    Friend WithEvents btnLogout As Button
    Friend lblTitle As Label
    Friend lblSubtitle As Label
    Friend WithEvents btnRefresh As Button
    Friend WithEvents btnNewJobs As Button
    Friend pnlToday As Panel
    Friend picToday As PictureBox
    Friend lblTodayTitle As Label
    Friend lblTodayCount As Label
    Friend pnlProgress As Panel
    Friend picProgress As PictureBox
    Friend lblProgressTitle As Label
    Friend lblProgressCount As Label
    Friend pnlDone As Panel
    Friend picDone As PictureBox
    Friend lblDoneTitle As Label
    Friend lblDoneCount As Label
    Friend lblNewJobs As Label
    Friend WithEvents dgvJobs As DataGridView
    Friend WithEvents colJobNo As DataGridViewTextBoxColumn
    Friend WithEvents colCustomer As DataGridViewTextBoxColumn
    Friend WithEvents colStatus As DataGridViewTextBoxColumn
    Friend WithEvents btnAttendance As Button
    Friend WithEvents lbl5 As Label
    Friend WithEvents btnPrev As Button
    Friend WithEvents btnNext As Button
    Friend WithEvents lblTrend As Label
End Class
