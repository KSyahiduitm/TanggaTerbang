<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FinanceForm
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
        pnlMonth = New Panel()
        cboMonth = New ComboBox()
        btnPdf = New Button()
        btnExcel = New Button()
        btnPrint = New Button()
        pnlSales = New Panel()
        pic4 = New PictureBox()
        lbl5 = New Label()
        lblSalesValue = New Label()
        lbl6 = New Label()
        pnlJobs = New Panel()
        pic7 = New PictureBox()
        lbl8 = New Label()
        lblJobsValue = New Label()
        lbl9 = New Label()
        pnlCost = New Panel()
        pic10 = New PictureBox()
        lbl11 = New Label()
        lblCostValue = New Label()
        lbl12 = New Label()
        pnlTrend = New Panel()
        lbl13 = New Label()
        lbl14 = New Label()
        pnlChart = New Panel()
        pnlLatest = New Panel()
        lbl15 = New Label()
        btnRefresh = New Button()
        dgvCompleted = New DataGridView()
        dgvCompletedCol0 = New DataGridViewTextBoxColumn()
        dgvCompletedCol1 = New DataGridViewTextBoxColumn()
        dgvCompletedCol2 = New DataGridViewTextBoxColumn()
        btnAttendance = New Button()
        pnlSidebar.SuspendLayout()
        CType(picLogo, ComponentModel.ISupportInitialize).BeginInit()
        pnlMonth.SuspendLayout()
        pnlSales.SuspendLayout()
        CType(pic4, ComponentModel.ISupportInitialize).BeginInit()
        pnlJobs.SuspendLayout()
        CType(pic7, ComponentModel.ISupportInitialize).BeginInit()
        pnlCost.SuspendLayout()
        CType(pic10, ComponentModel.ISupportInitialize).BeginInit()
        pnlTrend.SuspendLayout()
        pnlLatest.SuspendLayout()
        CType(dgvCompleted, ComponentModel.ISupportInitialize).BeginInit()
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
        btnFinance.BackColor = Color.FromArgb(CByte(253), CByte(185), CByte(39))
        btnFinance.Cursor = Cursors.Hand
        btnFinance.FlatAppearance.BorderSize = 0
        btnFinance.FlatStyle = FlatStyle.Flat
        btnFinance.Font = New Font("Bahnschrift SemiCondensed", 12.75F, FontStyle.Bold)
        btnFinance.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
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
        lblTitle.Text = "Finance Report For The [Month]"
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
        lblSubtitle.Text = "Internal Recording System • Financial Overview"
        lblSubtitle.TextAlign = ContentAlignment.MiddleLeft
        lblSubtitle.UseMnemonic = False
        ' 
        ' pnlMonth
        ' 
        pnlMonth.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        pnlMonth.Controls.Add(cboMonth)
        pnlMonth.Location = New Point(743, 49)
        pnlMonth.Name = "pnlMonth"
        pnlMonth.Size = New Size(156, 41)
        pnlMonth.TabIndex = 3
        ' 
        ' cboMonth
        ' 
        cboMonth.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        cboMonth.DropDownStyle = ComboBoxStyle.DropDownList
        cboMonth.FlatStyle = FlatStyle.Flat
        cboMonth.Font = New Font("Bahnschrift SemiCondensed", 12F)
        cboMonth.Items.AddRange(New Object() {"December 2026", "November 2026", "October 2026"})
        cboMonth.Location = New Point(4, 8)
        cboMonth.Name = "cboMonth"
        cboMonth.Size = New Size(149, 27)
        cboMonth.TabIndex = 0
        ' 
        ' btnPdf
        ' 
        btnPdf.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        btnPdf.Cursor = Cursors.Hand
        btnPdf.FlatAppearance.BorderColor = Color.FromArgb(CByte(205), CByte(210), CByte(218))
        btnPdf.FlatStyle = FlatStyle.Flat
        btnPdf.Font = New Font("Bahnschrift SemiCondensed", 12.75F)
        btnPdf.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        btnPdf.Location = New Point(919, 49)
        btnPdf.Name = "btnPdf"
        btnPdf.Size = New Size(83, 41)
        btnPdf.TabIndex = 4
        btnPdf.Text = "PDF"
        btnPdf.UseMnemonic = False
        btnPdf.UseVisualStyleBackColor = False
        ' 
        ' btnExcel
        ' 
        btnExcel.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        btnExcel.Cursor = Cursors.Hand
        btnExcel.FlatAppearance.BorderColor = Color.FromArgb(CByte(205), CByte(210), CByte(218))
        btnExcel.FlatStyle = FlatStyle.Flat
        btnExcel.Font = New Font("Bahnschrift SemiCondensed", 12.75F)
        btnExcel.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        btnExcel.Location = New Point(1014, 49)
        btnExcel.Name = "btnExcel"
        btnExcel.Size = New Size(92, 41)
        btnExcel.TabIndex = 5
        btnExcel.Text = "Excel"
        btnExcel.UseMnemonic = False
        btnExcel.UseVisualStyleBackColor = False
        ' 
        ' btnPrint
        ' 
        btnPrint.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        btnPrint.Cursor = Cursors.Hand
        btnPrint.FlatAppearance.BorderColor = Color.FromArgb(CByte(205), CByte(210), CByte(218))
        btnPrint.FlatStyle = FlatStyle.Flat
        btnPrint.Font = New Font("Bahnschrift SemiCondensed", 12.75F)
        btnPrint.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        btnPrint.Location = New Point(1118, 49)
        btnPrint.Name = "btnPrint"
        btnPrint.Size = New Size(88, 41)
        btnPrint.TabIndex = 6
        btnPrint.Text = "Print"
        btnPrint.UseMnemonic = False
        btnPrint.UseVisualStyleBackColor = False
        ' 
        ' pnlSales
        ' 
        pnlSales.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        pnlSales.Controls.Add(pic4)
        pnlSales.Controls.Add(lbl5)
        pnlSales.Controls.Add(lblSalesValue)
        pnlSales.Controls.Add(lbl6)
        pnlSales.Location = New Point(271, 140)
        pnlSales.Name = "pnlSales"
        pnlSales.Size = New Size(299, 130)
        pnlSales.TabIndex = 7
        ' 
        ' pic4
        ' 
        pic4.Location = New Point(22, 19)
        pic4.Name = "pic4"
        pic4.Size = New Size(20, 20)
        pic4.SizeMode = PictureBoxSizeMode.Zoom
        pic4.TabIndex = 0
        pic4.TabStop = False
        ' 
        ' lbl5
        ' 
        lbl5.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        lbl5.Font = New Font("Bahnschrift SemiCondensed", 12.75F)
        lbl5.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        lbl5.Location = New Point(46, 18)
        lbl5.Name = "lbl5"
        lbl5.Size = New Size(220, 22)
        lbl5.TabIndex = 1
        lbl5.Text = "Total Sales"
        lbl5.TextAlign = ContentAlignment.MiddleLeft
        lbl5.UseMnemonic = False
        ' 
        ' lblSalesValue
        ' 
        lblSalesValue.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        lblSalesValue.Font = New Font("Bahnschrift SemiCondensed", 29.25F, FontStyle.Bold)
        lblSalesValue.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        lblSalesValue.Location = New Point(15, 46)
        lblSalesValue.Name = "lblSalesValue"
        lblSalesValue.Size = New Size(270, 48)
        lblSalesValue.TabIndex = 2
        lblSalesValue.Text = "RM 24,000"
        lblSalesValue.TextAlign = ContentAlignment.MiddleLeft
        lblSalesValue.UseMnemonic = False
        ' 
        ' lbl6
        ' 
        lbl6.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        lbl6.Font = New Font("Bahnschrift SemiCondensed", 10.5F)
        lbl6.ForeColor = Color.FromArgb(CByte(95), CByte(103), CByte(117))
        lbl6.Location = New Point(17, 93)
        lbl6.Name = "lbl6"
        lbl6.Size = New Size(260, 20)
        lbl6.TabIndex = 3
        lbl6.Text = "+14% vs last month"
        lbl6.TextAlign = ContentAlignment.MiddleLeft
        lbl6.UseMnemonic = False
        ' 
        ' pnlJobs
        ' 
        pnlJobs.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        pnlJobs.Controls.Add(pic7)
        pnlJobs.Controls.Add(lbl8)
        pnlJobs.Controls.Add(lblJobsValue)
        pnlJobs.Controls.Add(lbl9)
        pnlJobs.Location = New Point(589, 140)
        pnlJobs.Name = "pnlJobs"
        pnlJobs.Size = New Size(299, 130)
        pnlJobs.TabIndex = 8
        ' 
        ' pic7
        ' 
        pic7.Location = New Point(22, 19)
        pic7.Name = "pic7"
        pic7.Size = New Size(20, 20)
        pic7.SizeMode = PictureBoxSizeMode.Zoom
        pic7.TabIndex = 0
        pic7.TabStop = False
        ' 
        ' lbl8
        ' 
        lbl8.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        lbl8.Font = New Font("Bahnschrift SemiCondensed", 12.75F)
        lbl8.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        lbl8.Location = New Point(46, 18)
        lbl8.Name = "lbl8"
        lbl8.Size = New Size(220, 22)
        lbl8.TabIndex = 1
        lbl8.Text = "Jobs Completed"
        lbl8.TextAlign = ContentAlignment.MiddleLeft
        lbl8.UseMnemonic = False
        ' 
        ' lblJobsValue
        ' 
        lblJobsValue.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        lblJobsValue.Font = New Font("Bahnschrift SemiCondensed", 29.25F, FontStyle.Bold)
        lblJobsValue.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        lblJobsValue.Location = New Point(15, 46)
        lblJobsValue.Name = "lblJobsValue"
        lblJobsValue.Size = New Size(270, 48)
        lblJobsValue.TabIndex = 2
        lblJobsValue.Text = "86"
        lblJobsValue.TextAlign = ContentAlignment.MiddleLeft
        lblJobsValue.UseMnemonic = False
        ' 
        ' lbl9
        ' 
        lbl9.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        lbl9.Font = New Font("Bahnschrift SemiCondensed", 10.5F)
        lbl9.ForeColor = Color.FromArgb(CByte(95), CByte(103), CByte(117))
        lbl9.Location = New Point(17, 93)
        lbl9.Name = "lbl9"
        lbl9.Size = New Size(260, 20)
        lbl9.TabIndex = 3
        lbl9.Text = "Jobs processed"
        lbl9.TextAlign = ContentAlignment.MiddleLeft
        lbl9.UseMnemonic = False
        ' 
        ' pnlCost
        ' 
        pnlCost.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        pnlCost.Controls.Add(pic10)
        pnlCost.Controls.Add(lbl11)
        pnlCost.Controls.Add(lblCostValue)
        pnlCost.Controls.Add(lbl12)
        pnlCost.Location = New Point(907, 140)
        pnlCost.Name = "pnlCost"
        pnlCost.Size = New Size(299, 130)
        pnlCost.TabIndex = 9
        ' 
        ' pic10
        ' 
        pic10.Location = New Point(22, 19)
        pic10.Name = "pic10"
        pic10.Size = New Size(20, 20)
        pic10.SizeMode = PictureBoxSizeMode.Zoom
        pic10.TabIndex = 0
        pic10.TabStop = False
        ' 
        ' lbl11
        ' 
        lbl11.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        lbl11.Font = New Font("Bahnschrift SemiCondensed", 12.75F)
        lbl11.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        lbl11.Location = New Point(46, 18)
        lbl11.Name = "lbl11"
        lbl11.Size = New Size(220, 22)
        lbl11.TabIndex = 1
        lbl11.Text = "Total Cost"
        lbl11.TextAlign = ContentAlignment.MiddleLeft
        lbl11.UseMnemonic = False
        ' 
        ' lblCostValue
        ' 
        lblCostValue.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        lblCostValue.Font = New Font("Bahnschrift SemiCondensed", 29.25F, FontStyle.Bold)
        lblCostValue.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        lblCostValue.Location = New Point(15, 46)
        lblCostValue.Name = "lblCostValue"
        lblCostValue.Size = New Size(270, 48)
        lblCostValue.TabIndex = 2
        lblCostValue.Text = "RM 15,294"
        lblCostValue.TextAlign = ContentAlignment.MiddleLeft
        lblCostValue.UseMnemonic = False
        ' 
        ' lbl12
        ' 
        lbl12.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        lbl12.Font = New Font("Bahnschrift SemiCondensed", 10.5F)
        lbl12.ForeColor = Color.FromArgb(CByte(95), CByte(103), CByte(117))
        lbl12.Location = New Point(17, 93)
        lbl12.Name = "lbl12"
        lbl12.Size = New Size(260, 20)
        lbl12.TabIndex = 3
        lbl12.Text = "Cost of materials & labor"
        lbl12.TextAlign = ContentAlignment.MiddleLeft
        lbl12.UseMnemonic = False
        ' 
        ' pnlTrend
        ' 
        pnlTrend.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        pnlTrend.Controls.Add(lbl13)
        pnlTrend.Controls.Add(lbl14)
        pnlTrend.Controls.Add(pnlChart)
        pnlTrend.Location = New Point(271, 290)
        pnlTrend.Name = "pnlTrend"
        pnlTrend.Size = New Size(457, 301)
        pnlTrend.TabIndex = 10
        ' 
        ' lbl13
        ' 
        lbl13.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        lbl13.Font = New Font("Bahnschrift SemiCondensed", 14.25F, FontStyle.Bold)
        lbl13.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        lbl13.Location = New Point(18, 15)
        lbl13.Name = "lbl13"
        lbl13.Size = New Size(280, 30)
        lbl13.TabIndex = 0
        lbl13.Text = "Monthly Sales Trend"
        lbl13.TextAlign = ContentAlignment.MiddleLeft
        lbl13.UseMnemonic = False
        ' 
        ' lbl14
        ' 
        lbl14.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        lbl14.Font = New Font("Bahnschrift SemiCondensed", 10.5F)
        lbl14.ForeColor = Color.FromArgb(CByte(95), CByte(103), CByte(117))
        lbl14.Location = New Point(19, 46)
        lbl14.Name = "lbl14"
        lbl14.Size = New Size(200, 20)
        lbl14.TabIndex = 1
        lbl14.Text = "Sales Distribution"
        lbl14.TextAlign = ContentAlignment.MiddleLeft
        lbl14.UseMnemonic = False
        ' 
        ' pnlChart
        ' 
        pnlChart.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        pnlChart.Location = New Point(9, 72)
        pnlChart.Name = "pnlChart"
        pnlChart.Size = New Size(440, 216)
        pnlChart.TabIndex = 2
        ' 
        ' pnlLatest
        ' 
        pnlLatest.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        pnlLatest.Controls.Add(lbl15)
        pnlLatest.Controls.Add(btnRefresh)
        pnlLatest.Controls.Add(dgvCompleted)
        pnlLatest.Location = New Point(749, 290)
        pnlLatest.Name = "pnlLatest"
        pnlLatest.Size = New Size(457, 301)
        pnlLatest.TabIndex = 11
        ' 
        ' lbl15
        ' 
        lbl15.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        lbl15.Font = New Font("Bahnschrift SemiCondensed", 14.25F, FontStyle.Bold)
        lbl15.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        lbl15.Location = New Point(18, 22)
        lbl15.Name = "lbl15"
        lbl15.Size = New Size(280, 30)
        lbl15.TabIndex = 0
        lbl15.Text = "Latest Completed Job"
        lbl15.TextAlign = ContentAlignment.MiddleLeft
        lbl15.UseMnemonic = False
        ' 
        ' btnRefresh
        ' 
        btnRefresh.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        btnRefresh.Cursor = Cursors.Hand
        btnRefresh.FlatAppearance.BorderColor = Color.FromArgb(CByte(253), CByte(185), CByte(39))
        btnRefresh.FlatStyle = FlatStyle.Flat
        btnRefresh.Font = New Font("Bahnschrift SemiCondensed", 10.5F)
        btnRefresh.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        btnRefresh.Location = New Point(365, 21)
        btnRefresh.Name = "btnRefresh"
        btnRefresh.Size = New Size(71, 31)
        btnRefresh.TabIndex = 1
        btnRefresh.Text = "Refresh"
        btnRefresh.UseMnemonic = False
        btnRefresh.UseVisualStyleBackColor = False
        ' 
        ' dgvCompleted
        ' 
        dgvCompleted.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvCompleted.BackgroundColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        dgvCompleted.BorderStyle = BorderStyle.None
        dgvCompleted.ColumnHeadersHeight = 44
        dgvCompleted.Columns.AddRange(New DataGridViewColumn() {dgvCompletedCol0, dgvCompletedCol1, dgvCompletedCol2})
        dgvCompleted.Font = New Font("Bahnschrift SemiCondensed", 12F)
        dgvCompleted.Location = New Point(21, 69)
        dgvCompleted.Name = "dgvCompleted"
        dgvCompleted.Size = New Size(415, 225)
        dgvCompleted.TabIndex = 2
        ' 
        ' dgvCompletedCol0
        ' 
        dgvCompletedCol0.FillWeight = 110F
        dgvCompletedCol0.HeaderText = "No Jobs"
        dgvCompletedCol0.Name = "dgvCompletedCol0"
        dgvCompletedCol0.SortMode = DataGridViewColumnSortMode.NotSortable
        ' 
        ' dgvCompletedCol1
        ' 
        dgvCompletedCol1.FillWeight = 172F
        dgvCompletedCol1.HeaderText = "Customer"
        dgvCompletedCol1.Name = "dgvCompletedCol1"
        dgvCompletedCol1.SortMode = DataGridViewColumnSortMode.NotSortable
        ' 
        ' dgvCompletedCol2
        ' 
        dgvCompletedCol2.FillWeight = 133F
        dgvCompletedCol2.HeaderText = "RM"
        dgvCompletedCol2.Name = "dgvCompletedCol2"
        dgvCompletedCol2.SortMode = DataGridViewColumnSortMode.NotSortable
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
        btnAttendance.TabIndex = 12
        btnAttendance.Text = "Attendance"
        btnAttendance.TextAlign = ContentAlignment.MiddleLeft
        btnAttendance.UseMnemonic = False
        btnAttendance.UseVisualStyleBackColor = False
        ' 
        ' FinanceForm
        ' 
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = Color.FromArgb(CByte(248), CByte(249), CByte(251))
        ClientSize = New Size(1244, 620)
        Controls.Add(pnlSidebar)
        Controls.Add(lblTitle)
        Controls.Add(lblSubtitle)
        Controls.Add(pnlMonth)
        Controls.Add(btnPdf)
        Controls.Add(btnExcel)
        Controls.Add(btnPrint)
        Controls.Add(pnlSales)
        Controls.Add(pnlJobs)
        Controls.Add(pnlCost)
        Controls.Add(pnlTrend)
        Controls.Add(pnlLatest)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        Name = "FinanceForm"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Tangga Terbang Workshop Sdn. Bhd. - Finance Report"
        pnlSidebar.ResumeLayout(False)
        CType(picLogo, ComponentModel.ISupportInitialize).EndInit()
        pnlMonth.ResumeLayout(False)
        pnlSales.ResumeLayout(False)
        CType(pic4, ComponentModel.ISupportInitialize).EndInit()
        pnlJobs.ResumeLayout(False)
        CType(pic7, ComponentModel.ISupportInitialize).EndInit()
        pnlCost.ResumeLayout(False)
        CType(pic10, ComponentModel.ISupportInitialize).EndInit()
        pnlTrend.ResumeLayout(False)
        pnlLatest.ResumeLayout(False)
        CType(dgvCompleted, ComponentModel.ISupportInitialize).EndInit()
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
    Friend WithEvents pnlMonth As Panel
    Friend WithEvents cboMonth As ComboBox
    Friend WithEvents btnPdf As Button
    Friend WithEvents btnExcel As Button
    Friend WithEvents btnPrint As Button
    Friend WithEvents pnlSales As Panel
    Friend WithEvents pic4 As PictureBox
    Friend WithEvents lbl5 As Label
    Friend WithEvents lblSalesValue As Label
    Friend WithEvents pnlJobs As Panel
    Friend WithEvents pic7 As PictureBox
    Friend WithEvents lbl8 As Label
    Friend WithEvents lblJobsValue As Label
    Friend WithEvents lbl9 As Label
    Friend WithEvents pnlCost As Panel
    Friend WithEvents pic10 As PictureBox
    Friend WithEvents lbl11 As Label
    Friend WithEvents lblCostValue As Label
    Friend WithEvents lbl12 As Label
    Friend WithEvents pnlTrend As Panel
    Friend WithEvents lbl13 As Label
    Friend WithEvents lbl14 As Label
    Friend WithEvents pnlChart As Panel
    Friend WithEvents pnlLatest As Panel
    Friend WithEvents lbl15 As Label
    Friend WithEvents btnRefresh As Button
    Friend WithEvents dgvCompleted As DataGridView
    Friend WithEvents dgvCompletedCol0 As DataGridViewTextBoxColumn
    Friend WithEvents dgvCompletedCol1 As DataGridViewTextBoxColumn
    Friend WithEvents dgvCompletedCol2 As DataGridViewTextBoxColumn
    Friend WithEvents lbl6 As Label
    Friend WithEvents btnAttendance As Button
End Class
