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
        Me.pnlSidebar = New Panel()
        Me.picLogo = New PictureBox()
        Me.lbl1 = New Label()
        Me.lbl2 = New Label()
        Me.lbl3 = New Label()
        Me.btnDashboard = New Button()
        Me.btnJob = New Button()
        Me.btnStock = New Button()
        Me.btnFinance = New Button()
        Me.btnTracker = New Button()
        Me.btnAttendance = New Button()
        Me.btnLogout = New Button()
        Me.lblTitle = New Label()
        Me.lblSubtitle = New Label()
        Me.btnClock = New Button()
        Me.pnlPresent = New Panel()
        Me.lbl4 = New Label()
        Me.lblPresentValue = New Label()
        Me.pic5 = New PictureBox()
        Me.lbl6 = New Label()
        Me.pnlLate = New Panel()
        Me.lbl7 = New Label()
        Me.lblLateValue = New Label()
        Me.pic8 = New PictureBox()
        Me.lbl9 = New Label()
        Me.btnRefresh = New Button()
        Me.pnlGrid = New Panel()
        Me.dgvAttendance = New DataGridView()
        Me.dgvAttendanceCol0 = New DataGridViewTextBoxColumn()
        Me.dgvAttendanceCol1 = New DataGridViewTextBoxColumn()
        Me.dgvAttendanceCol2 = New DataGridViewTextBoxColumn()
        Me.dgvAttendanceCol3 = New DataGridViewTextBoxColumn()
        Me.dgvAttendanceCol4 = New DataGridViewTextBoxColumn()
        Me.dgvAttendanceCol5 = New DataGridViewTextBoxColumn()
        Me.dgvAttendanceCol6 = New DataGridViewTextBoxColumn()
        Me.dgvAttendanceCol7 = New DataGridViewTextBoxColumn()
        Me.dgvAttendanceCol8 = New DataGridViewTextBoxColumn()
        Me.SuspendLayout()
        '
        'pnlSidebar
        '
        Me.pnlSidebar.Name = "pnlSidebar"
        Me.pnlSidebar.Location = New Point(0, 0)
        Me.pnlSidebar.Size = New Size(242, 620)
        Me.pnlSidebar.BackColor = Color.FromArgb(27, 36, 48)
        '
        'picLogo
        '
        Me.picLogo.Name = "picLogo"
        Me.picLogo.Location = New Point(23, 38)
        Me.picLogo.Size = New Size(78, 58)
        Me.picLogo.SizeMode = PictureBoxSizeMode.Zoom
        '
        'lbl1
        '
        Me.lbl1.Name = "lbl1"
        Me.lbl1.Location = New Point(104, 35)
        Me.lbl1.Size = New Size(138, 22)
        Me.lbl1.Text = "Tangga Terbang"
        Me.lbl1.Font = New Font("Bahnschrift SemiCondensed", 12.00F, FontStyle.Bold)
        Me.lbl1.ForeColor = Color.FromArgb(255, 255, 255)
        Me.lbl1.BackColor = Color.FromArgb(27, 36, 48)
        Me.lbl1.TextAlign = ContentAlignment.MiddleLeft
        Me.lbl1.UseMnemonic = False
        '
        'lbl2
        '
        Me.lbl2.Name = "lbl2"
        Me.lbl2.Location = New Point(104, 56)
        Me.lbl2.Size = New Size(138, 22)
        Me.lbl2.Text = "Workshop"
        Me.lbl2.Font = New Font("Bahnschrift SemiCondensed", 12.00F, FontStyle.Bold)
        Me.lbl2.ForeColor = Color.FromArgb(255, 255, 255)
        Me.lbl2.BackColor = Color.FromArgb(27, 36, 48)
        Me.lbl2.TextAlign = ContentAlignment.MiddleLeft
        Me.lbl2.UseMnemonic = False
        '
        'lbl3
        '
        Me.lbl3.Name = "lbl3"
        Me.lbl3.Location = New Point(104, 80)
        Me.lbl3.Size = New Size(138, 20)
        Me.lbl3.Text = "Sdn. Bhd."
        Me.lbl3.Font = New Font("Bahnschrift SemiCondensed", 10.50F, FontStyle.Regular)
        Me.lbl3.ForeColor = Color.FromArgb(154, 163, 178)
        Me.lbl3.BackColor = Color.FromArgb(27, 36, 48)
        Me.lbl3.TextAlign = ContentAlignment.MiddleLeft
        Me.lbl3.UseMnemonic = False
        '
        'btnDashboard
        '
        Me.btnDashboard.Name = "btnDashboard"
        Me.btnDashboard.Location = New Point(20, 137)
        Me.btnDashboard.Size = New Size(202, 49)
        Me.btnDashboard.Text = "Dashboard"
        Me.btnDashboard.Font = New Font("Bahnschrift SemiCondensed", 12.75F, FontStyle.Regular)
        Me.btnDashboard.BackColor = Color.FromArgb(27, 36, 48)
        Me.btnDashboard.ForeColor = Color.FromArgb(232, 235, 240)
        Me.btnDashboard.FlatStyle = FlatStyle.Flat
        Me.btnDashboard.FlatAppearance.BorderSize = 0
        Me.btnDashboard.TextAlign = ContentAlignment.MiddleLeft
        Me.btnDashboard.UseMnemonic = False
        Me.btnDashboard.Cursor = Cursors.Hand
        Me.btnDashboard.UseVisualStyleBackColor = False
        '
        'btnJob
        '
        Me.btnJob.Name = "btnJob"
        Me.btnJob.Location = New Point(20, 196)
        Me.btnJob.Size = New Size(202, 49)
        Me.btnJob.Text = "Job"
        Me.btnJob.Font = New Font("Bahnschrift SemiCondensed", 12.75F, FontStyle.Regular)
        Me.btnJob.BackColor = Color.FromArgb(27, 36, 48)
        Me.btnJob.ForeColor = Color.FromArgb(232, 235, 240)
        Me.btnJob.FlatStyle = FlatStyle.Flat
        Me.btnJob.FlatAppearance.BorderSize = 0
        Me.btnJob.TextAlign = ContentAlignment.MiddleLeft
        Me.btnJob.UseMnemonic = False
        Me.btnJob.Cursor = Cursors.Hand
        Me.btnJob.UseVisualStyleBackColor = False
        '
        'btnStock
        '
        Me.btnStock.Name = "btnStock"
        Me.btnStock.Location = New Point(20, 255)
        Me.btnStock.Size = New Size(202, 49)
        Me.btnStock.Text = "Stock"
        Me.btnStock.Font = New Font("Bahnschrift SemiCondensed", 12.75F, FontStyle.Regular)
        Me.btnStock.BackColor = Color.FromArgb(27, 36, 48)
        Me.btnStock.ForeColor = Color.FromArgb(232, 235, 240)
        Me.btnStock.FlatStyle = FlatStyle.Flat
        Me.btnStock.FlatAppearance.BorderSize = 0
        Me.btnStock.TextAlign = ContentAlignment.MiddleLeft
        Me.btnStock.UseMnemonic = False
        Me.btnStock.Cursor = Cursors.Hand
        Me.btnStock.UseVisualStyleBackColor = False
        '
        'btnFinance
        '
        Me.btnFinance.Name = "btnFinance"
        Me.btnFinance.Location = New Point(20, 314)
        Me.btnFinance.Size = New Size(202, 49)
        Me.btnFinance.Text = "Finance Report"
        Me.btnFinance.Font = New Font("Bahnschrift SemiCondensed", 12.75F, FontStyle.Regular)
        Me.btnFinance.BackColor = Color.FromArgb(27, 36, 48)
        Me.btnFinance.ForeColor = Color.FromArgb(232, 235, 240)
        Me.btnFinance.FlatStyle = FlatStyle.Flat
        Me.btnFinance.FlatAppearance.BorderSize = 0
        Me.btnFinance.TextAlign = ContentAlignment.MiddleLeft
        Me.btnFinance.UseMnemonic = False
        Me.btnFinance.Cursor = Cursors.Hand
        Me.btnFinance.UseVisualStyleBackColor = False
        '
        'btnTracker
        '
        Me.btnTracker.Name = "btnTracker"
        Me.btnTracker.Location = New Point(20, 373)
        Me.btnTracker.Size = New Size(202, 49)
        Me.btnTracker.Text = "Work Tracker"
        Me.btnTracker.Font = New Font("Bahnschrift SemiCondensed", 12.75F, FontStyle.Regular)
        Me.btnTracker.BackColor = Color.FromArgb(27, 36, 48)
        Me.btnTracker.ForeColor = Color.FromArgb(232, 235, 240)
        Me.btnTracker.FlatStyle = FlatStyle.Flat
        Me.btnTracker.FlatAppearance.BorderSize = 0
        Me.btnTracker.TextAlign = ContentAlignment.MiddleLeft
        Me.btnTracker.UseMnemonic = False
        Me.btnTracker.Cursor = Cursors.Hand
        Me.btnTracker.UseVisualStyleBackColor = False
        '
        'btnAttendance
        '
        Me.btnAttendance.Name = "btnAttendance"
        Me.btnAttendance.Location = New Point(20, 432)
        Me.btnAttendance.Size = New Size(202, 49)
        Me.btnAttendance.Text = "Attendance"
        Me.btnAttendance.Font = New Font("Bahnschrift SemiCondensed", 12.75F, FontStyle.Bold)
        Me.btnAttendance.BackColor = Color.FromArgb(253, 185, 39)
        Me.btnAttendance.ForeColor = Color.FromArgb(27, 36, 48)
        Me.btnAttendance.FlatStyle = FlatStyle.Flat
        Me.btnAttendance.FlatAppearance.BorderSize = 0
        Me.btnAttendance.TextAlign = ContentAlignment.MiddleLeft
        Me.btnAttendance.UseMnemonic = False
        Me.btnAttendance.Cursor = Cursors.Hand
        Me.btnAttendance.UseVisualStyleBackColor = False
        '
        'btnLogout
        '
        Me.btnLogout.Name = "btnLogout"
        Me.btnLogout.Location = New Point(20, 550)
        Me.btnLogout.Size = New Size(202, 49)
        Me.btnLogout.Text = "Log Out"
        Me.btnLogout.Font = New Font("Bahnschrift SemiCondensed", 12.75F, FontStyle.Regular)
        Me.btnLogout.BackColor = Color.FromArgb(27, 36, 48)
        Me.btnLogout.ForeColor = Color.FromArgb(232, 235, 240)
        Me.btnLogout.FlatStyle = FlatStyle.Flat
        Me.btnLogout.FlatAppearance.BorderSize = 0
        Me.btnLogout.TextAlign = ContentAlignment.MiddleLeft
        Me.btnLogout.UseMnemonic = False
        Me.btnLogout.Cursor = Cursors.Hand
        Me.btnLogout.UseVisualStyleBackColor = False
        '
        'lblTitle
        '
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Location = New Point(267, 32)
        Me.lblTitle.Size = New Size(472, 40)
        Me.lblTitle.Text = "Staff Attendance"
        Me.lblTitle.Font = New Font("Bahnschrift SemiCondensed", 22.50F, FontStyle.Bold)
        Me.lblTitle.ForeColor = Color.FromArgb(27, 36, 48)
        Me.lblTitle.BackColor = Color.FromArgb(248, 249, 251)
        Me.lblTitle.TextAlign = ContentAlignment.MiddleLeft
        Me.lblTitle.UseMnemonic = False
        '
        'lblSubtitle
        '
        Me.lblSubtitle.Name = "lblSubtitle"
        Me.lblSubtitle.Location = New Point(269, 72)
        Me.lblSubtitle.Size = New Size(450, 22)
        Me.lblSubtitle.Text = "Daily Clock-In/Out • December 30, 2026"
        Me.lblSubtitle.Font = New Font("Bahnschrift SemiCondensed", 12.00F, FontStyle.Regular)
        Me.lblSubtitle.ForeColor = Color.FromArgb(95, 103, 117)
        Me.lblSubtitle.BackColor = Color.FromArgb(248, 249, 251)
        Me.lblSubtitle.TextAlign = ContentAlignment.MiddleLeft
        Me.lblSubtitle.UseMnemonic = False
        '
        'btnClock
        '
        Me.btnClock.Name = "btnClock"
        Me.btnClock.Location = New Point(1064, 38)
        Me.btnClock.Size = New Size(150, 41)
        Me.btnClock.Text = "Clock In / Out"
        Me.btnClock.Font = New Font("Bahnschrift SemiCondensed", 12.75F, FontStyle.Bold)
        Me.btnClock.BackColor = Color.FromArgb(253, 185, 39)
        Me.btnClock.ForeColor = Color.FromArgb(27, 36, 48)
        Me.btnClock.FlatStyle = FlatStyle.Flat
        Me.btnClock.FlatAppearance.BorderSize = 0
        Me.btnClock.TextAlign = ContentAlignment.MiddleCenter
        Me.btnClock.UseMnemonic = False
        Me.btnClock.Cursor = Cursors.Hand
        Me.btnClock.UseVisualStyleBackColor = False
        '
        'pnlPresent
        '
        Me.pnlPresent.Name = "pnlPresent"
        Me.pnlPresent.Location = New Point(271, 112)
        Me.pnlPresent.Size = New Size(465, 117)
        Me.pnlPresent.BackColor = Color.FromArgb(255, 255, 255)
        '
        'lbl4
        '
        Me.lbl4.Name = "lbl4"
        Me.lbl4.Location = New Point(15, 16)
        Me.lbl4.Size = New Size(300, 24)
        Me.lbl4.Text = "Present Today"
        Me.lbl4.Font = New Font("Bahnschrift SemiCondensed", 12.75F, FontStyle.Regular)
        Me.lbl4.ForeColor = Color.FromArgb(27, 36, 48)
        Me.lbl4.BackColor = Color.FromArgb(255, 255, 255)
        Me.lbl4.TextAlign = ContentAlignment.MiddleLeft
        Me.lbl4.UseMnemonic = False
        '
        'lblPresentValue
        '
        Me.lblPresentValue.Name = "lblPresentValue"
        Me.lblPresentValue.Location = New Point(13, 40)
        Me.lblPresentValue.Size = New Size(300, 40)
        Me.lblPresentValue.Text = "9 / 11"
        Me.lblPresentValue.Font = New Font("Bahnschrift SemiCondensed", 23.25F, FontStyle.Bold)
        Me.lblPresentValue.ForeColor = Color.FromArgb(27, 36, 48)
        Me.lblPresentValue.BackColor = Color.FromArgb(255, 255, 255)
        Me.lblPresentValue.TextAlign = ContentAlignment.MiddleLeft
        Me.lblPresentValue.UseMnemonic = False
        '
        'pic5
        '
        Me.pic5.Name = "pic5"
        Me.pic5.Location = New Point(18, 82)
        Me.pic5.Size = New Size(16, 16)
        Me.pic5.SizeMode = PictureBoxSizeMode.Zoom
        '
        'lbl6
        '
        Me.lbl6.Name = "lbl6"
        Me.lbl6.Location = New Point(40, 79)
        Me.lbl6.Size = New Size(300, 22)
        Me.lbl6.Text = "82% Attendance"
        Me.lbl6.Font = New Font("Bahnschrift SemiCondensed", 10.50F, FontStyle.Regular)
        Me.lbl6.ForeColor = Color.FromArgb(95, 103, 117)
        Me.lbl6.BackColor = Color.FromArgb(255, 255, 255)
        Me.lbl6.TextAlign = ContentAlignment.MiddleLeft
        Me.lbl6.UseMnemonic = False
        '
        'pnlLate
        '
        Me.pnlLate.Name = "pnlLate"
        Me.pnlLate.Location = New Point(749, 112)
        Me.pnlLate.Size = New Size(465, 117)
        Me.pnlLate.BackColor = Color.FromArgb(255, 255, 255)
        '
        'lbl7
        '
        Me.lbl7.Name = "lbl7"
        Me.lbl7.Location = New Point(15, 16)
        Me.lbl7.Size = New Size(300, 24)
        Me.lbl7.Text = "Late Today"
        Me.lbl7.Font = New Font("Bahnschrift SemiCondensed", 12.75F, FontStyle.Regular)
        Me.lbl7.ForeColor = Color.FromArgb(27, 36, 48)
        Me.lbl7.BackColor = Color.FromArgb(255, 255, 255)
        Me.lbl7.TextAlign = ContentAlignment.MiddleLeft
        Me.lbl7.UseMnemonic = False
        '
        'lblLateValue
        '
        Me.lblLateValue.Name = "lblLateValue"
        Me.lblLateValue.Location = New Point(13, 40)
        Me.lblLateValue.Size = New Size(300, 40)
        Me.lblLateValue.Text = "1"
        Me.lblLateValue.Font = New Font("Bahnschrift SemiCondensed", 23.25F, FontStyle.Bold)
        Me.lblLateValue.ForeColor = Color.FromArgb(27, 36, 48)
        Me.lblLateValue.BackColor = Color.FromArgb(255, 255, 255)
        Me.lblLateValue.TextAlign = ContentAlignment.MiddleLeft
        Me.lblLateValue.UseMnemonic = False
        '
        'pic8
        '
        Me.pic8.Name = "pic8"
        Me.pic8.Location = New Point(18, 82)
        Me.pic8.Size = New Size(16, 16)
        Me.pic8.SizeMode = PictureBoxSizeMode.Zoom
        '
        'lbl9
        '
        Me.lbl9.Name = "lbl9"
        Me.lbl9.Location = New Point(40, 79)
        Me.lbl9.Size = New Size(300, 22)
        Me.lbl9.Text = "Ahmad Zaki (12m)"
        Me.lbl9.Font = New Font("Bahnschrift SemiCondensed", 10.50F, FontStyle.Regular)
        Me.lbl9.ForeColor = Color.FromArgb(95, 103, 117)
        Me.lbl9.BackColor = Color.FromArgb(255, 255, 255)
        Me.lbl9.TextAlign = ContentAlignment.MiddleLeft
        Me.lbl9.UseMnemonic = False
        '
        'btnRefresh
        '
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Location = New Point(1105, 254)
        Me.btnRefresh.Size = New Size(109, 39)
        Me.btnRefresh.Text = "Refresh"
        Me.btnRefresh.Font = New Font("Bahnschrift SemiCondensed", 12.75F, FontStyle.Regular)
        Me.btnRefresh.BackColor = Color.FromArgb(255, 255, 255)
        Me.btnRefresh.ForeColor = Color.FromArgb(27, 36, 48)
        Me.btnRefresh.FlatStyle = FlatStyle.Flat
        Me.btnRefresh.FlatAppearance.BorderSize = 1
        Me.btnRefresh.FlatAppearance.BorderColor = Color.FromArgb(205, 210, 218)
        Me.btnRefresh.TextAlign = ContentAlignment.MiddleCenter
        Me.btnRefresh.UseMnemonic = False
        Me.btnRefresh.Cursor = Cursors.Hand
        Me.btnRefresh.UseVisualStyleBackColor = False
        '
        'pnlGrid
        '
        Me.pnlGrid.Name = "pnlGrid"
        Me.pnlGrid.Location = New Point(271, 310)
        Me.pnlGrid.Size = New Size(943, 249)
        Me.pnlGrid.BackColor = Color.FromArgb(255, 255, 255)
        '
        'dgvAttendance
        '
        Me.dgvAttendance.Name = "dgvAttendance"
        Me.dgvAttendance.Location = New Point(1, 1)
        Me.dgvAttendance.Size = New Size(941, 246)
        Me.dgvAttendance.BackgroundColor = Color.FromArgb(255, 255, 255)
        Me.dgvAttendance.BorderStyle = BorderStyle.None
        Me.dgvAttendance.Font = New Font("Bahnschrift SemiCondensed", 10.50F, FontStyle.Regular)
        Me.dgvAttendance.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvAttendance.ColumnHeadersHeight = 35
        Me.dgvAttendanceCol0.Name = "dgvAttendanceCol0"
        Me.dgvAttendanceCol0.HeaderText = "Staff ID"
        Me.dgvAttendanceCol0.FillWeight = 69
        Me.dgvAttendanceCol0.SortMode = DataGridViewColumnSortMode.NotSortable
        Me.dgvAttendanceCol1.Name = "dgvAttendanceCol1"
        Me.dgvAttendanceCol1.HeaderText = "Staff Name"
        Me.dgvAttendanceCol1.FillWeight = 141
        Me.dgvAttendanceCol1.SortMode = DataGridViewColumnSortMode.NotSortable
        Me.dgvAttendanceCol2.Name = "dgvAttendanceCol2"
        Me.dgvAttendanceCol2.HeaderText = "Department"
        Me.dgvAttendanceCol2.FillWeight = 133
        Me.dgvAttendanceCol2.SortMode = DataGridViewColumnSortMode.NotSortable
        Me.dgvAttendanceCol3.Name = "dgvAttendanceCol3"
        Me.dgvAttendanceCol3.HeaderText = "Clock In"
        Me.dgvAttendanceCol3.FillWeight = 76
        Me.dgvAttendanceCol3.SortMode = DataGridViewColumnSortMode.NotSortable
        Me.dgvAttendanceCol4.Name = "dgvAttendanceCol4"
        Me.dgvAttendanceCol4.HeaderText = "Clock Out"
        Me.dgvAttendanceCol4.FillWeight = 78
        Me.dgvAttendanceCol4.SortMode = DataGridViewColumnSortMode.NotSortable
        Me.dgvAttendanceCol5.Name = "dgvAttendanceCol5"
        Me.dgvAttendanceCol5.HeaderText = "Normal Hrs"
        Me.dgvAttendanceCol5.FillWeight = 87
        Me.dgvAttendanceCol5.SortMode = DataGridViewColumnSortMode.NotSortable
        Me.dgvAttendanceCol6.Name = "dgvAttendanceCol6"
        Me.dgvAttendanceCol6.HeaderText = "OT Hrs"
        Me.dgvAttendanceCol6.FillWeight = 68
        Me.dgvAttendanceCol6.SortMode = DataGridViewColumnSortMode.NotSortable
        Me.dgvAttendanceCol7.Name = "dgvAttendanceCol7"
        Me.dgvAttendanceCol7.HeaderText = "Status"
        Me.dgvAttendanceCol7.FillWeight = 128
        Me.dgvAttendanceCol7.SortMode = DataGridViewColumnSortMode.NotSortable
        Me.dgvAttendanceCol8.Name = "dgvAttendanceCol8"
        Me.dgvAttendanceCol8.HeaderText = "Notes"
        Me.dgvAttendanceCol8.FillWeight = 175
        Me.dgvAttendanceCol8.SortMode = DataGridViewColumnSortMode.NotSortable
        Me.dgvAttendance.Columns.AddRange(New DataGridViewColumn() {Me.dgvAttendanceCol0, Me.dgvAttendanceCol1, Me.dgvAttendanceCol2, Me.dgvAttendanceCol3, Me.dgvAttendanceCol4, Me.dgvAttendanceCol5, Me.dgvAttendanceCol6, Me.dgvAttendanceCol7, Me.dgvAttendanceCol8})
        Me.Controls.Add(Me.pnlSidebar)
        Me.Controls.Add(Me.lblTitle)
        Me.Controls.Add(Me.lblSubtitle)
        Me.Controls.Add(Me.btnClock)
        Me.Controls.Add(Me.pnlPresent)
        Me.Controls.Add(Me.pnlLate)
        Me.Controls.Add(Me.btnRefresh)
        Me.Controls.Add(Me.pnlGrid)
        Me.pnlSidebar.Controls.Add(Me.picLogo)
        Me.pnlSidebar.Controls.Add(Me.lbl1)
        Me.pnlSidebar.Controls.Add(Me.lbl2)
        Me.pnlSidebar.Controls.Add(Me.lbl3)
        Me.pnlSidebar.Controls.Add(Me.btnDashboard)
        Me.pnlSidebar.Controls.Add(Me.btnJob)
        Me.pnlSidebar.Controls.Add(Me.btnStock)
        Me.pnlSidebar.Controls.Add(Me.btnFinance)
        Me.pnlSidebar.Controls.Add(Me.btnTracker)
        Me.pnlSidebar.Controls.Add(Me.btnAttendance)
        Me.pnlSidebar.Controls.Add(Me.btnLogout)
        Me.pnlPresent.Controls.Add(Me.lbl4)
        Me.pnlPresent.Controls.Add(Me.lblPresentValue)
        Me.pnlPresent.Controls.Add(Me.pic5)
        Me.pnlPresent.Controls.Add(Me.lbl6)
        Me.pnlLate.Controls.Add(Me.lbl7)
        Me.pnlLate.Controls.Add(Me.lblLateValue)
        Me.pnlLate.Controls.Add(Me.pic8)
        Me.pnlLate.Controls.Add(Me.lbl9)
        Me.pnlGrid.Controls.Add(Me.dgvAttendance)
        '
        'AttendanceForm
        '
        Me.AutoScaleDimensions = New SizeF(96.0F, 96.0F)
        Me.AutoScaleMode = AutoScaleMode.Dpi
        Me.BackColor = Color.FromArgb(248, 249, 251)
        Me.ClientSize = New Size(1244, 620)
        Me.FormBorderStyle = FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "AttendanceForm"
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.Text = "Tangga Terbang Workshop Sdn. Bhd. - Attendance System (Rekod Kehadiran)"
        Me.ResumeLayout(False)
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
End Class
