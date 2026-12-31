<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class AttendanceForm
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
        btnAttendance = New Button()
        btnLogout = New Button()
        lblTitle = New Label()
        lblSubtitle = New Label()
        btnClock = New Button()
        pnlPresent = New Panel()
        lbl4 = New Label()
        lblPresentValue = New Label()
        pic5 = New PictureBox()
        lbl6 = New Label()
        pnlLate = New Panel()
        lbl7 = New Label()
        lblLateValue = New Label()
        pic8 = New PictureBox()
        lbl9 = New Label()
        btnRefresh = New Button()
        pnlGrid = New Panel()
        dgvAttendance = New DataGridView()
        lbl5 = New Label()
        btnPrev = New Button()
        btnNext = New Button()
        dgvAttendanceCol0 = New DataGridViewTextBoxColumn()
        dgvAttendanceCol1 = New DataGridViewTextBoxColumn()
        dgvAttendanceCol2 = New DataGridViewTextBoxColumn()
        dgvAttendanceCol3 = New DataGridViewTextBoxColumn()
        dgvAttendanceCol4 = New DataGridViewTextBoxColumn()
        dgvAttendanceCol5 = New DataGridViewTextBoxColumn()
        dgvAttendanceCol6 = New DataGridViewTextBoxColumn()
        dgvAttendanceCol7 = New DataGridViewTextBoxColumn()
        dgvAttendanceCol8 = New DataGridViewTextBoxColumn()
        pnlSidebar.SuspendLayout()
        CType(picLogo, ComponentModel.ISupportInitialize).BeginInit()
        pnlPresent.SuspendLayout()
        CType(pic5, ComponentModel.ISupportInitialize).BeginInit()
        pnlLate.SuspendLayout()
        CType(pic8, ComponentModel.ISupportInitialize).BeginInit()
        pnlGrid.SuspendLayout()
        CType(dgvAttendance, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' pnlSidebar
        ' 
        pnlSidebar.BackColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        pnlSidebar.Controls.Add(picLogo)
        pnlSidebar.Controls.Add(lbl1)
        pnlSidebar.Controls.Add(lbl2)
        pnlSidebar.Controls.Add(lbl3)
        pnlSidebar.Controls.Add(btnDashboard)
        pnlSidebar.Controls.Add(btnJob)
        pnlSidebar.Controls.Add(btnStock)
        pnlSidebar.Controls.Add(btnFinance)
        pnlSidebar.Controls.Add(btnTracker)
        pnlSidebar.Controls.Add(btnAttendance)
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
        btnTracker.BackColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        btnTracker.Cursor = Cursors.Hand
        btnTracker.FlatAppearance.BorderSize = 0
        btnTracker.FlatStyle = FlatStyle.Flat
        btnTracker.Font = New Font("Bahnschrift SemiCondensed", 12.75F)
        btnTracker.ForeColor = Color.FromArgb(CByte(232), CByte(235), CByte(240))
        btnTracker.Location = New Point(20, 373)
        btnTracker.Name = "btnTracker"
        btnTracker.Size = New Size(202, 49)
        btnTracker.TabIndex = 8
        btnTracker.Text = "Work Tracker"
        btnTracker.TextAlign = ContentAlignment.MiddleLeft
        btnTracker.UseMnemonic = False
        btnTracker.UseVisualStyleBackColor = False
        ' 
        ' btnAttendance
        ' 
        btnAttendance.BackColor = Color.FromArgb(CByte(253), CByte(185), CByte(39))
        btnAttendance.Cursor = Cursors.Hand
        btnAttendance.FlatAppearance.BorderSize = 0
        btnAttendance.FlatStyle = FlatStyle.Flat
        btnAttendance.Font = New Font("Bahnschrift SemiCondensed", 12.75F, FontStyle.Bold)
        btnAttendance.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        btnAttendance.Location = New Point(20, 432)
        btnAttendance.Name = "btnAttendance"
        btnAttendance.Size = New Size(202, 49)
        btnAttendance.TabIndex = 9
        btnAttendance.Text = "Attendance"
        btnAttendance.TextAlign = ContentAlignment.MiddleLeft
        btnAttendance.UseMnemonic = False
        btnAttendance.UseVisualStyleBackColor = False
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
        btnLogout.TabIndex = 10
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
        lblTitle.Text = "Staff Attendance"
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
        lblSubtitle.Text = "Daily Clock-In/Out • December 30, 2026"
        lblSubtitle.TextAlign = ContentAlignment.MiddleLeft
        lblSubtitle.UseMnemonic = False
        ' 
        ' btnClock
        ' 
        btnClock.BackColor = Color.FromArgb(CByte(253), CByte(185), CByte(39))
        btnClock.Cursor = Cursors.Hand
        btnClock.FlatAppearance.BorderSize = 0
        btnClock.FlatStyle = FlatStyle.Flat
        btnClock.Font = New Font("Bahnschrift SemiCondensed", 12.75F, FontStyle.Bold)
        btnClock.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        btnClock.Location = New Point(1064, 38)
        btnClock.Name = "btnClock"
        btnClock.Size = New Size(150, 41)
        btnClock.TabIndex = 3
        btnClock.Text = "Clock In / Out"
        btnClock.UseMnemonic = False
        btnClock.UseVisualStyleBackColor = False
        ' 
        ' pnlPresent
        ' 
        pnlPresent.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        pnlPresent.Controls.Add(lbl4)
        pnlPresent.Controls.Add(lblPresentValue)
        pnlPresent.Controls.Add(pic5)
        pnlPresent.Controls.Add(lbl6)
        pnlPresent.Location = New Point(271, 112)
        pnlPresent.Name = "pnlPresent"
        pnlPresent.Size = New Size(465, 117)
        pnlPresent.TabIndex = 4
        ' 
        ' lbl4
        ' 
        lbl4.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        lbl4.Font = New Font("Bahnschrift SemiCondensed", 12.75F)
        lbl4.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        lbl4.Location = New Point(15, 16)
        lbl4.Name = "lbl4"
        lbl4.Size = New Size(300, 24)
        lbl4.TabIndex = 0
        lbl4.Text = "Present Today"
        lbl4.TextAlign = ContentAlignment.MiddleLeft
        lbl4.UseMnemonic = False
        ' 
        ' lblPresentValue
        ' 
        lblPresentValue.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        lblPresentValue.Font = New Font("Bahnschrift SemiCondensed", 23.25F, FontStyle.Bold)
        lblPresentValue.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        lblPresentValue.Location = New Point(13, 40)
        lblPresentValue.Name = "lblPresentValue"
        lblPresentValue.Size = New Size(300, 40)
        lblPresentValue.TabIndex = 1
        lblPresentValue.Text = "9 / 11"
        lblPresentValue.TextAlign = ContentAlignment.MiddleLeft
        lblPresentValue.UseMnemonic = False
        ' 
        ' pic5
        ' 
        pic5.Location = New Point(18, 82)
        pic5.Name = "pic5"
        pic5.Size = New Size(16, 16)
        pic5.SizeMode = PictureBoxSizeMode.Zoom
        pic5.TabIndex = 2
        pic5.TabStop = False
        ' 
        ' lbl6
        ' 
        lbl6.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        lbl6.Font = New Font("Bahnschrift SemiCondensed", 10.5F)
        lbl6.ForeColor = Color.FromArgb(CByte(95), CByte(103), CByte(117))
        lbl6.Location = New Point(40, 79)
        lbl6.Name = "lbl6"
        lbl6.Size = New Size(300, 22)
        lbl6.TabIndex = 3
        lbl6.Text = "82% Attendance"
        lbl6.TextAlign = ContentAlignment.MiddleLeft
        lbl6.UseMnemonic = False
        ' 
        ' pnlLate
        ' 
        pnlLate.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        pnlLate.Controls.Add(lbl7)
        pnlLate.Controls.Add(lblLateValue)
        pnlLate.Controls.Add(pic8)
        pnlLate.Controls.Add(lbl9)
        pnlLate.Location = New Point(749, 112)
        pnlLate.Name = "pnlLate"
        pnlLate.Size = New Size(465, 117)
        pnlLate.TabIndex = 5
        ' 
        ' lbl7
        ' 
        lbl7.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        lbl7.Font = New Font("Bahnschrift SemiCondensed", 12.75F)
        lbl7.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        lbl7.Location = New Point(15, 16)
        lbl7.Name = "lbl7"
        lbl7.Size = New Size(300, 24)
        lbl7.TabIndex = 0
        lbl7.Text = "Late Today"
        lbl7.TextAlign = ContentAlignment.MiddleLeft
        lbl7.UseMnemonic = False
        ' 
        ' lblLateValue
        ' 
        lblLateValue.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        lblLateValue.Font = New Font("Bahnschrift SemiCondensed", 23.25F, FontStyle.Bold)
        lblLateValue.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        lblLateValue.Location = New Point(13, 40)
        lblLateValue.Name = "lblLateValue"
        lblLateValue.Size = New Size(300, 40)
        lblLateValue.TabIndex = 1
        lblLateValue.Text = "1"
        lblLateValue.TextAlign = ContentAlignment.MiddleLeft
        lblLateValue.UseMnemonic = False
        ' 
        ' pic8
        ' 
        pic8.Location = New Point(18, 82)
        pic8.Name = "pic8"
        pic8.Size = New Size(16, 16)
        pic8.SizeMode = PictureBoxSizeMode.Zoom
        pic8.TabIndex = 2
        pic8.TabStop = False
        ' 
        ' lbl9
        ' 
        lbl9.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        lbl9.Font = New Font("Bahnschrift SemiCondensed", 10.5F)
        lbl9.ForeColor = Color.FromArgb(CByte(95), CByte(103), CByte(117))
        lbl9.Location = New Point(40, 79)
        lbl9.Name = "lbl9"
        lbl9.Size = New Size(300, 22)
        lbl9.TabIndex = 3
        lbl9.Text = "Ahmad Zaki (12m)"
        lbl9.TextAlign = ContentAlignment.MiddleLeft
        lbl9.UseMnemonic = False
        ' 
        ' btnRefresh
        ' 
        btnRefresh.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        btnRefresh.Cursor = Cursors.Hand
        btnRefresh.FlatAppearance.BorderColor = Color.FromArgb(CByte(205), CByte(210), CByte(218))
        btnRefresh.FlatStyle = FlatStyle.Flat
        btnRefresh.Font = New Font("Bahnschrift SemiCondensed", 12.75F)
        btnRefresh.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        btnRefresh.Location = New Point(1105, 254)
        btnRefresh.Name = "btnRefresh"
        btnRefresh.Size = New Size(109, 39)
        btnRefresh.TabIndex = 6
        btnRefresh.Text = "Refresh"
        btnRefresh.UseMnemonic = False
        btnRefresh.UseVisualStyleBackColor = False
        ' 
        ' pnlGrid
        ' 
        pnlGrid.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        pnlGrid.Controls.Add(dgvAttendance)
        pnlGrid.Controls.Add(lbl5)
        pnlGrid.Controls.Add(btnPrev)
        pnlGrid.Controls.Add(btnNext)
        pnlGrid.Location = New Point(271, 310)
        pnlGrid.Name = "pnlGrid"
        pnlGrid.Size = New Size(943, 295)
        pnlGrid.TabIndex = 7
        ' 
        ' dgvAttendance
        ' 
        dgvAttendance.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvAttendance.BackgroundColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        dgvAttendance.BorderStyle = BorderStyle.None
        dgvAttendance.ColumnHeadersHeight = 35
        dgvAttendance.Columns.AddRange(New DataGridViewColumn() {dgvAttendanceCol0, dgvAttendanceCol1, dgvAttendanceCol2, dgvAttendanceCol3, dgvAttendanceCol4, dgvAttendanceCol5, dgvAttendanceCol6, dgvAttendanceCol7, dgvAttendanceCol8})
        dgvAttendance.Font = New Font("Bahnschrift SemiCondensed", 10.5F)
        dgvAttendance.Location = New Point(1, 1)
        dgvAttendance.Name = "dgvAttendance"
        dgvAttendance.Size = New Size(941, 246)
        dgvAttendance.TabIndex = 0
        ' 
        ' lbl5
        ' 
        lbl5.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        lbl5.Font = New Font("Bahnschrift SemiCondensed", 12F)
        lbl5.ForeColor = Color.FromArgb(CByte(95), CByte(103), CByte(117))
        lbl5.Location = New Point(18, 260)
        lbl5.Name = "lbl5"
        lbl5.Size = New Size(420, 22)
        lbl5.TabIndex = 1
        lbl5.Text = "Showing 0 to 0 of 0 attendance records  •  Page 1 of 1"
        lbl5.TextAlign = ContentAlignment.MiddleLeft
        lbl5.UseMnemonic = False
        ' 
        ' btnPrev
        ' 
        btnPrev.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        btnPrev.Cursor = Cursors.Hand
        btnPrev.FlatAppearance.BorderSize = 0
        btnPrev.FlatStyle = FlatStyle.Flat
        btnPrev.Font = New Font("Bahnschrift SemiCondensed", 16.5F)
        btnPrev.ForeColor = Color.FromArgb(CByte(95), CByte(103), CByte(117))
        btnPrev.Location = New Point(862, 255)
        btnPrev.Name = "btnPrev"
        btnPrev.Size = New Size(30, 32)
        btnPrev.TabIndex = 2
        btnPrev.Text = "‹"
        btnPrev.UseMnemonic = False
        btnPrev.UseVisualStyleBackColor = False
        ' 
        ' btnNext
        ' 
        btnNext.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        btnNext.Cursor = Cursors.Hand
        btnNext.FlatAppearance.BorderSize = 0
        btnNext.FlatStyle = FlatStyle.Flat
        btnNext.Font = New Font("Bahnschrift SemiCondensed", 16.5F)
        btnNext.ForeColor = Color.FromArgb(CByte(95), CByte(103), CByte(117))
        btnNext.Location = New Point(898, 255)
        btnNext.Name = "btnNext"
        btnNext.Size = New Size(30, 32)
        btnNext.TabIndex = 3
        btnNext.Text = "›"
        btnNext.UseMnemonic = False
        btnNext.UseVisualStyleBackColor = False
        ' 
        ' dgvAttendanceCol0
        ' 
        dgvAttendanceCol0.FillWeight = 69F
        dgvAttendanceCol0.HeaderText = "Staff ID"
        dgvAttendanceCol0.Name = "dgvAttendanceCol0"
        dgvAttendanceCol0.SortMode = DataGridViewColumnSortMode.NotSortable
        ' 
        ' dgvAttendanceCol1
        ' 
        dgvAttendanceCol1.FillWeight = 141F
        dgvAttendanceCol1.HeaderText = "Staff Name"
        dgvAttendanceCol1.Name = "dgvAttendanceCol1"
        dgvAttendanceCol1.SortMode = DataGridViewColumnSortMode.NotSortable
        ' 
        ' dgvAttendanceCol2
        ' 
        dgvAttendanceCol2.FillWeight = 133F
        dgvAttendanceCol2.HeaderText = "Department"
        dgvAttendanceCol2.Name = "dgvAttendanceCol2"
        dgvAttendanceCol2.SortMode = DataGridViewColumnSortMode.NotSortable
        ' 
        ' dgvAttendanceCol3
        ' 
        dgvAttendanceCol3.FillWeight = 76F
        dgvAttendanceCol3.HeaderText = "Clock In"
        dgvAttendanceCol3.Name = "dgvAttendanceCol3"
        dgvAttendanceCol3.SortMode = DataGridViewColumnSortMode.NotSortable
        ' 
        ' dgvAttendanceCol4
        ' 
        dgvAttendanceCol4.FillWeight = 78F
        dgvAttendanceCol4.HeaderText = "Clock Out"
        dgvAttendanceCol4.Name = "dgvAttendanceCol4"
        dgvAttendanceCol4.SortMode = DataGridViewColumnSortMode.NotSortable
        ' 
        ' dgvAttendanceCol5
        ' 
        dgvAttendanceCol5.FillWeight = 87F
        dgvAttendanceCol5.HeaderText = "Normal Hrs"
        dgvAttendanceCol5.Name = "dgvAttendanceCol5"
        dgvAttendanceCol5.SortMode = DataGridViewColumnSortMode.NotSortable
        ' 
        ' dgvAttendanceCol6
        ' 
        dgvAttendanceCol6.FillWeight = 68F
        dgvAttendanceCol6.HeaderText = "OT Hrs"
        dgvAttendanceCol6.Name = "dgvAttendanceCol6"
        dgvAttendanceCol6.SortMode = DataGridViewColumnSortMode.NotSortable
        ' 
        ' dgvAttendanceCol7
        ' 
        dgvAttendanceCol7.FillWeight = 128F
        dgvAttendanceCol7.HeaderText = "Status"
        dgvAttendanceCol7.Name = "dgvAttendanceCol7"
        dgvAttendanceCol7.SortMode = DataGridViewColumnSortMode.NotSortable
        ' 
        ' dgvAttendanceCol8
        ' 
        dgvAttendanceCol8.FillWeight = 175F
        dgvAttendanceCol8.HeaderText = "Notes"
        dgvAttendanceCol8.Name = "dgvAttendanceCol8"
        dgvAttendanceCol8.SortMode = DataGridViewColumnSortMode.NotSortable
        ' 
        ' AttendanceForm
        ' 
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = Color.FromArgb(CByte(248), CByte(249), CByte(251))
        ClientSize = New Size(1244, 620)
        Controls.Add(pnlSidebar)
        Controls.Add(lblTitle)
        Controls.Add(lblSubtitle)
        Controls.Add(btnClock)
        Controls.Add(pnlPresent)
        Controls.Add(pnlLate)
        Controls.Add(btnRefresh)
        Controls.Add(pnlGrid)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        Name = "AttendanceForm"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Tangga Terbang Workshop Sdn. Bhd. - Attendance System (Rekod Kehadiran)"
        pnlSidebar.ResumeLayout(False)
        CType(picLogo, ComponentModel.ISupportInitialize).EndInit()
        pnlPresent.ResumeLayout(False)
        CType(pic5, ComponentModel.ISupportInitialize).EndInit()
        pnlLate.ResumeLayout(False)
        CType(pic8, ComponentModel.ISupportInitialize).EndInit()
        pnlGrid.ResumeLayout(False)
        CType(dgvAttendance, ComponentModel.ISupportInitialize).EndInit()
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
    Friend WithEvents btnAttendance As Button
    Friend WithEvents btnLogout As Button
    Friend WithEvents lblTitle As Label
    Friend WithEvents lblSubtitle As Label
    Friend WithEvents btnClock As Button
    Friend WithEvents pnlPresent As Panel
    Friend WithEvents lbl4 As Label
    Friend WithEvents lblPresentValue As Label
    Friend WithEvents pic5 As PictureBox
    Friend WithEvents lbl6 As Label
    Friend WithEvents pnlLate As Panel
    Friend WithEvents lbl7 As Label
    Friend WithEvents lblLateValue As Label
    Friend WithEvents pic8 As PictureBox
    Friend WithEvents lbl9 As Label
    Friend WithEvents btnRefresh As Button
    Friend WithEvents pnlGrid As Panel
    Friend WithEvents dgvAttendance As DataGridView
    Friend WithEvents dgvAttendanceCol0 As DataGridViewTextBoxColumn
    Friend WithEvents dgvAttendanceCol1 As DataGridViewTextBoxColumn
    Friend WithEvents dgvAttendanceCol2 As DataGridViewTextBoxColumn
    Friend WithEvents dgvAttendanceCol3 As DataGridViewTextBoxColumn
    Friend WithEvents dgvAttendanceCol4 As DataGridViewTextBoxColumn
    Friend WithEvents dgvAttendanceCol5 As DataGridViewTextBoxColumn
    Friend WithEvents dgvAttendanceCol6 As DataGridViewTextBoxColumn
    Friend WithEvents dgvAttendanceCol7 As DataGridViewTextBoxColumn
    Friend WithEvents dgvAttendanceCol8 As DataGridViewTextBoxColumn
    Friend WithEvents lbl5 As Label
    Friend WithEvents btnPrev As Button
    Friend WithEvents btnNext As Button
End Class
