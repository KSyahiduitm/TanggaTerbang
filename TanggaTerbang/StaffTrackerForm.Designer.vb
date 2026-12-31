<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class StaffTrackerForm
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
        btnEdit = New Button()
        btnNew = New Button()
        pnlSearch = New Panel()
        pic4 = New PictureBox()
        txtSearch = New TextBox()
        btnRefresh = New Button()
        pnlGrid = New Panel()
        dgvStaff = New DataGridView()
        dgvStaffCol0 = New DataGridViewTextBoxColumn()
        dgvStaffCol1 = New DataGridViewTextBoxColumn()
        dgvStaffCol2 = New DataGridViewTextBoxColumn()
        dgvStaffCol3 = New DataGridViewTextBoxColumn()
        dgvStaffCol4 = New DataGridViewTextBoxColumn()
        lbl5 = New Label()
        btnPrev = New Button()
        btnNext = New Button()
        btnAttendance = New Button()
        pnlSidebar.SuspendLayout()
        CType(picLogo, ComponentModel.ISupportInitialize).BeginInit()
        pnlSearch.SuspendLayout()
        CType(pic4, ComponentModel.ISupportInitialize).BeginInit()
        pnlGrid.SuspendLayout()
        CType(dgvStaff, ComponentModel.ISupportInitialize).BeginInit()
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
        lbl1.Font = New Font("Bahnschrift SemiCondensed", 12.0F, FontStyle.Bold)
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
        lbl2.Font = New Font("Bahnschrift SemiCondensed", 12.0F, FontStyle.Bold)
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
        lblTitle.Location = New Point(276, 32)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(472, 40)
        lblTitle.TabIndex = 1
        lblTitle.Text = "Staff Work Tracker"
        lblTitle.TextAlign = ContentAlignment.MiddleLeft
        lblTitle.UseMnemonic = False
        ' 
        ' lblSubtitle
        ' 
        lblSubtitle.BackColor = Color.FromArgb(CByte(248), CByte(249), CByte(251))
        lblSubtitle.Font = New Font("Bahnschrift SemiCondensed", 12.0F)
        lblSubtitle.ForeColor = Color.FromArgb(CByte(95), CByte(103), CByte(117))
        lblSubtitle.Location = New Point(278, 72)
        lblSubtitle.Name = "lblSubtitle"
        lblSubtitle.Size = New Size(450, 22)
        lblSubtitle.TabIndex = 2
        lblSubtitle.Text = "Monitor staff assignments and KPIs"
        lblSubtitle.TextAlign = ContentAlignment.MiddleLeft
        lblSubtitle.UseMnemonic = False
        ' 
        ' btnEdit
        ' 
        btnEdit.BackColor = Color.FromArgb(CByte(255), CByte(251), CByte(240))
        btnEdit.Cursor = Cursors.Hand
        btnEdit.FlatAppearance.BorderColor = Color.FromArgb(CByte(243), CByte(227), CByte(181))
        btnEdit.FlatStyle = FlatStyle.Flat
        btnEdit.Font = New Font("Bahnschrift SemiCondensed", 12.75F)
        btnEdit.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        btnEdit.Location = New Point(914, 45)
        btnEdit.Name = "btnEdit"
        btnEdit.Size = New Size(137, 48)
        btnEdit.TabIndex = 3
        btnEdit.Text = "Edit Staff"
        btnEdit.UseMnemonic = False
        btnEdit.UseVisualStyleBackColor = False
        ' 
        ' btnNew
        ' 
        btnNew.BackColor = Color.FromArgb(CByte(253), CByte(185), CByte(39))
        btnNew.Cursor = Cursors.Hand
        btnNew.FlatAppearance.BorderSize = 0
        btnNew.FlatStyle = FlatStyle.Flat
        btnNew.Font = New Font("Bahnschrift SemiCondensed", 12.75F, FontStyle.Bold)
        btnNew.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        btnNew.Location = New Point(1065, 45)
        btnNew.Name = "btnNew"
        btnNew.Size = New Size(141, 48)
        btnNew.TabIndex = 4
        btnNew.Text = "+  New Staff"
        btnNew.UseMnemonic = False
        btnNew.UseVisualStyleBackColor = False
        ' 
        ' pnlSearch
        ' 
        pnlSearch.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        pnlSearch.Controls.Add(pic4)
        pnlSearch.Controls.Add(txtSearch)
        pnlSearch.Location = New Point(280, 140)
        pnlSearch.Name = "pnlSearch"
        pnlSearch.Size = New Size(322, 41)
        pnlSearch.TabIndex = 5
        ' 
        ' pic4
        ' 
        pic4.Location = New Point(11, 11)
        pic4.Name = "pic4"
        pic4.Size = New Size(18, 18)
        pic4.SizeMode = PictureBoxSizeMode.Zoom
        pic4.TabIndex = 0
        pic4.TabStop = False
        ' 
        ' txtSearch
        ' 
        txtSearch.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        txtSearch.BorderStyle = BorderStyle.None
        txtSearch.Font = New Font("Bahnschrift SemiCondensed", 12.0F)
        txtSearch.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        txtSearch.Location = New Point(38, 10)
        txtSearch.Name = "txtSearch"
        txtSearch.PlaceholderText = "Find Name / Staff ID"
        txtSearch.Size = New Size(276, 20)
        txtSearch.TabIndex = 1
        ' 
        ' btnRefresh
        ' 
        btnRefresh.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        btnRefresh.Cursor = Cursors.Hand
        btnRefresh.FlatAppearance.BorderColor = Color.FromArgb(CByte(205), CByte(210), CByte(218))
        btnRefresh.FlatStyle = FlatStyle.Flat
        btnRefresh.Font = New Font("Bahnschrift SemiCondensed", 12.75F)
        btnRefresh.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        btnRefresh.Location = New Point(1096, 140)
        btnRefresh.Name = "btnRefresh"
        btnRefresh.Size = New Size(110, 41)
        btnRefresh.TabIndex = 6
        btnRefresh.Text = "Refresh"
        btnRefresh.UseMnemonic = False
        btnRefresh.UseVisualStyleBackColor = False
        ' 
        ' pnlGrid
        ' 
        pnlGrid.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        pnlGrid.Controls.Add(dgvStaff)
        pnlGrid.Controls.Add(lbl5)
        pnlGrid.Controls.Add(btnPrev)
        pnlGrid.Controls.Add(btnNext)
        pnlGrid.Location = New Point(280, 204)
        pnlGrid.Name = "pnlGrid"
        pnlGrid.Size = New Size(926, 410)
        pnlGrid.TabIndex = 7
        ' 
        ' dgvStaff
        ' 
        dgvStaff.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvStaff.BackgroundColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        dgvStaff.BorderStyle = BorderStyle.None
        dgvStaff.ColumnHeadersHeight = 53
        dgvStaff.Columns.AddRange(New DataGridViewColumn() {dgvStaffCol0, dgvStaffCol1, dgvStaffCol2, dgvStaffCol3, dgvStaffCol4})
        dgvStaff.Font = New Font("Bahnschrift SemiCondensed", 12.0F)
        dgvStaff.Location = New Point(1, 1)
        dgvStaff.Name = "dgvStaff"
        dgvStaff.Size = New Size(924, 365)
        dgvStaff.TabIndex = 0
        ' 
        ' dgvStaffCol0
        ' 
        dgvStaffCol0.FillWeight = 112.0F
        dgvStaffCol0.HeaderText = "Staff ID"
        dgvStaffCol0.Name = "dgvStaffCol0"
        dgvStaffCol0.SortMode = DataGridViewColumnSortMode.NotSortable
        ' 
        ' dgvStaffCol1
        ' 
        dgvStaffCol1.FillWeight = 214.0F
        dgvStaffCol1.HeaderText = "Staff Name"
        dgvStaffCol1.Name = "dgvStaffCol1"
        dgvStaffCol1.SortMode = DataGridViewColumnSortMode.NotSortable
        ' 
        ' dgvStaffCol2
        ' 
        dgvStaffCol2.FillWeight = 280.0F
        dgvStaffCol2.HeaderText = "Department"
        dgvStaffCol2.Name = "dgvStaffCol2"
        dgvStaffCol2.SortMode = DataGridViewColumnSortMode.NotSortable
        ' 
        ' dgvStaffCol3
        ' 
        dgvStaffCol3.FillWeight = 175.0F
        dgvStaffCol3.HeaderText = "KPI"
        dgvStaffCol3.Name = "dgvStaffCol3"
        dgvStaffCol3.SortMode = DataGridViewColumnSortMode.NotSortable
        ' 
        ' dgvStaffCol4
        ' 
        dgvStaffCol4.FillWeight = 143.0F
        dgvStaffCol4.HeaderText = "Status"
        dgvStaffCol4.Name = "dgvStaffCol4"
        dgvStaffCol4.SortMode = DataGridViewColumnSortMode.NotSortable
        ' 
        ' lbl5
        ' 
        lbl5.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        lbl5.Font = New Font("Bahnschrift SemiCondensed", 12.0F)
        lbl5.ForeColor = Color.FromArgb(CByte(95), CByte(103), CByte(117))
        lbl5.Location = New Point(18, 375)
        lbl5.Name = "lbl5"
        lbl5.Size = New Size(420, 22)
        lbl5.TabIndex = 1
        lbl5.Text = "Showing 0 to 0 of 0 staff members  •  Page 1 of 1"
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
        btnPrev.Location = New Point(844, 370)
        btnPrev.Name = "btnPrev"
        btnPrev.Size = New Size(30, 32)
        btnPrev.TabIndex = 2
        btnPrev.Text = "‹"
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
        btnNext.Location = New Point(880, 370)
        btnNext.Name = "btnNext"
        btnNext.Size = New Size(30, 32)
        btnNext.TabIndex = 3
        btnNext.Text = "›"
        btnNext.UseVisualStyleBackColor = False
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
        ' StaffTrackerForm
        ' 
        AutoScaleDimensions = New SizeF(96.0F, 96.0F)
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = Color.FromArgb(CByte(248), CByte(249), CByte(251))
        ClientSize = New Size(1244, 620)
        Controls.Add(pnlSidebar)
        Controls.Add(lblTitle)
        Controls.Add(lblSubtitle)
        Controls.Add(btnEdit)
        Controls.Add(btnNew)
        Controls.Add(pnlSearch)
        Controls.Add(btnRefresh)
        Controls.Add(pnlGrid)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        Name = "StaffTrackerForm"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Tangga Terbang Workshop Sdn. Bhd. - Work Tracker"
        pnlSidebar.ResumeLayout(False)
        CType(picLogo, ComponentModel.ISupportInitialize).EndInit()
        pnlSearch.ResumeLayout(False)
        pnlSearch.PerformLayout()
        CType(pic4, ComponentModel.ISupportInitialize).EndInit()
        pnlGrid.ResumeLayout(False)
        CType(dgvStaff, ComponentModel.ISupportInitialize).EndInit()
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
    Friend WithEvents btnEdit As Button
    Friend WithEvents btnNew As Button
    Friend WithEvents pnlSearch As Panel
    Friend WithEvents pic4 As PictureBox
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents btnRefresh As Button
    Friend WithEvents pnlGrid As Panel
    Friend WithEvents dgvStaff As DataGridView
    Friend WithEvents dgvStaffCol0 As DataGridViewTextBoxColumn
    Friend WithEvents dgvStaffCol1 As DataGridViewTextBoxColumn
    Friend WithEvents dgvStaffCol2 As DataGridViewTextBoxColumn
    Friend WithEvents dgvStaffCol3 As DataGridViewTextBoxColumn
    Friend WithEvents dgvStaffCol4 As DataGridViewTextBoxColumn
    Friend WithEvents lbl5 As Label
    Friend WithEvents btnPrev As Button
    Friend WithEvents btnNext As Button
    Friend WithEvents btnAttendance As Button
End Class
