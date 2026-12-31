<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class NewJobForm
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
        line1 = New Panel()
        lbl5 = New Label()
        pnlCustomer = New Panel()
        txtCustomer = New TextBox()
        lbl6 = New Label()
        pnlPlate = New Panel()
        txtPlate = New TextBox()
        lbl7 = New Label()
        pnlContact = New Panel()
        txtContact = New TextBox()
        lbl8 = New Label()
        pnlVehicle = New Panel()
        txtVehicle = New TextBox()
        lbl9 = New Label()
        pnlReview = New Panel()
        txtReview = New TextBox()
        lbl10 = New Label()
        pnlDone = New Panel()
        txtDone = New TextBox()
        lbl11 = New Label()
        pnlNotes = New Panel()
        txtNotes = New TextBox()
        lbl12 = New Label()
        pnlMechanic = New Panel()
        cboMechanic = New ComboBox()
        lbl13 = New Label()
        pnlStatus = New Panel()
        cboStatus = New ComboBox()
        btnCancel = New Button()
        btnSave = New Button()
        btnAttendance = New Button()
        pnlSidebar.SuspendLayout()
        CType(picLogo, ComponentModel.ISupportInitialize).BeginInit()
        pnlForm.SuspendLayout()
        pnlCustomer.SuspendLayout()
        pnlPlate.SuspendLayout()
        pnlContact.SuspendLayout()
        pnlVehicle.SuspendLayout()
        pnlReview.SuspendLayout()
        pnlDone.SuspendLayout()
        pnlNotes.SuspendLayout()
        pnlMechanic.SuspendLayout()
        pnlStatus.SuspendLayout()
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
        btnJob.BackColor = Color.FromArgb(CByte(253), CByte(185), CByte(39))
        btnJob.Cursor = Cursors.Hand
        btnJob.FlatAppearance.BorderSize = 0
        btnJob.FlatStyle = FlatStyle.Flat
        btnJob.Font = New Font("Bahnschrift SemiCondensed", 12.75F, FontStyle.Bold)
        btnJob.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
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
        lblTitle.Text = "New Jobs"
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
        lblSubtitle.Text = "Create and assign a new workshop repair job"
        lblSubtitle.TextAlign = ContentAlignment.MiddleLeft
        lblSubtitle.UseMnemonic = False
        ' 
        ' pnlForm
        ' 
        pnlForm.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        pnlForm.Controls.Add(lbl4)
        pnlForm.Controls.Add(line1)
        pnlForm.Controls.Add(lbl5)
        pnlForm.Controls.Add(pnlCustomer)
        pnlForm.Controls.Add(lbl6)
        pnlForm.Controls.Add(pnlPlate)
        pnlForm.Controls.Add(lbl7)
        pnlForm.Controls.Add(pnlContact)
        pnlForm.Controls.Add(lbl8)
        pnlForm.Controls.Add(pnlVehicle)
        pnlForm.Controls.Add(lbl9)
        pnlForm.Controls.Add(pnlReview)
        pnlForm.Controls.Add(lbl10)
        pnlForm.Controls.Add(pnlDone)
        pnlForm.Controls.Add(lbl11)
        pnlForm.Controls.Add(pnlNotes)
        pnlForm.Controls.Add(lbl12)
        pnlForm.Controls.Add(pnlMechanic)
        pnlForm.Controls.Add(lbl13)
        pnlForm.Controls.Add(pnlStatus)
        pnlForm.Controls.Add(btnCancel)
        pnlForm.Controls.Add(btnSave)
        pnlForm.Location = New Point(271, 114)
        pnlForm.Name = "pnlForm"
        pnlForm.Size = New Size(944, 477)
        pnlForm.TabIndex = 3
        ' 
        ' lbl4
        ' 
        lbl4.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        lbl4.Font = New Font("Bahnschrift SemiCondensed", 15.75F, FontStyle.Bold)
        lbl4.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        lbl4.Location = New Point(19, 15)
        lbl4.Name = "lbl4"
        lbl4.Size = New Size(300, 34)
        lbl4.TabIndex = 0
        lbl4.Text = "New Jobs Form"
        lbl4.TextAlign = ContentAlignment.MiddleLeft
        lbl4.UseMnemonic = False
        ' 
        ' line1
        ' 
        line1.BackColor = Color.FromArgb(CByte(227), CByte(230), CByte(235))
        line1.Location = New Point(22, 52)
        line1.Name = "line1"
        line1.Size = New Size(900, 1)
        line1.TabIndex = 1
        ' 
        ' lbl5
        ' 
        lbl5.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        lbl5.Font = New Font("Bahnschrift SemiCondensed", 12F)
        lbl5.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        lbl5.Location = New Point(19, 65)
        lbl5.Name = "lbl5"
        lbl5.Size = New Size(289, 22)
        lbl5.TabIndex = 2
        lbl5.Text = "Customer Name"
        lbl5.TextAlign = ContentAlignment.MiddleLeft
        lbl5.UseMnemonic = False
        ' 
        ' pnlCustomer
        ' 
        pnlCustomer.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        pnlCustomer.Controls.Add(txtCustomer)
        pnlCustomer.Location = New Point(22, 89)
        pnlCustomer.Name = "pnlCustomer"
        pnlCustomer.Size = New Size(289, 32)
        pnlCustomer.TabIndex = 3
        ' 
        ' txtCustomer
        ' 
        txtCustomer.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        txtCustomer.BorderStyle = BorderStyle.None
        txtCustomer.Font = New Font("Bahnschrift SemiCondensed", 12F)
        txtCustomer.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        txtCustomer.Location = New Point(10, 5)
        txtCustomer.Name = "txtCustomer"
        txtCustomer.PlaceholderText = "Enter customer name"
        txtCustomer.Size = New Size(271, 20)
        txtCustomer.TabIndex = 0
        ' 
        ' lbl6
        ' 
        lbl6.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        lbl6.Font = New Font("Bahnschrift SemiCondensed", 12F)
        lbl6.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        lbl6.Location = New Point(324, 65)
        lbl6.Name = "lbl6"
        lbl6.Size = New Size(290, 22)
        lbl6.TabIndex = 4
        lbl6.Text = "No. Plat (Plate Number)"
        lbl6.TextAlign = ContentAlignment.MiddleLeft
        lbl6.UseMnemonic = False
        ' 
        ' pnlPlate
        ' 
        pnlPlate.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        pnlPlate.Controls.Add(txtPlate)
        pnlPlate.Location = New Point(327, 89)
        pnlPlate.Name = "pnlPlate"
        pnlPlate.Size = New Size(290, 32)
        pnlPlate.TabIndex = 5
        ' 
        ' txtPlate
        ' 
        txtPlate.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        txtPlate.BorderStyle = BorderStyle.None
        txtPlate.Font = New Font("Bahnschrift SemiCondensed", 12F)
        txtPlate.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        txtPlate.Location = New Point(10, 5)
        txtPlate.Name = "txtPlate"
        txtPlate.PlaceholderText = "e.g. WXC 4821"
        txtPlate.Size = New Size(272, 20)
        txtPlate.TabIndex = 0
        ' 
        ' lbl7
        ' 
        lbl7.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        lbl7.Font = New Font("Bahnschrift SemiCondensed", 12F)
        lbl7.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        lbl7.Location = New Point(630, 65)
        lbl7.Name = "lbl7"
        lbl7.Size = New Size(289, 22)
        lbl7.TabIndex = 6
        lbl7.Text = "Contact Information"
        lbl7.TextAlign = ContentAlignment.MiddleLeft
        lbl7.UseMnemonic = False
        ' 
        ' pnlContact
        ' 
        pnlContact.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        pnlContact.Controls.Add(txtContact)
        pnlContact.Location = New Point(633, 89)
        pnlContact.Name = "pnlContact"
        pnlContact.Size = New Size(289, 32)
        pnlContact.TabIndex = 7
        ' 
        ' txtContact
        ' 
        txtContact.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        txtContact.BorderStyle = BorderStyle.None
        txtContact.Font = New Font("Bahnschrift SemiCondensed", 12F)
        txtContact.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        txtContact.Location = New Point(10, 5)
        txtContact.Name = "txtContact"
        txtContact.PlaceholderText = "e.g. +6012-345 6789"
        txtContact.Size = New Size(271, 20)
        txtContact.TabIndex = 0
        ' 
        ' lbl8
        ' 
        lbl8.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        lbl8.Font = New Font("Bahnschrift SemiCondensed", 12F)
        lbl8.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        lbl8.Location = New Point(19, 129)
        lbl8.Name = "lbl8"
        lbl8.Size = New Size(300, 22)
        lbl8.TabIndex = 8
        lbl8.Text = "Vehicle Information"
        lbl8.TextAlign = ContentAlignment.MiddleLeft
        lbl8.UseMnemonic = False
        ' 
        ' pnlVehicle
        ' 
        pnlVehicle.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        pnlVehicle.Controls.Add(txtVehicle)
        pnlVehicle.Location = New Point(22, 153)
        pnlVehicle.Name = "pnlVehicle"
        pnlVehicle.Size = New Size(900, 32)
        pnlVehicle.TabIndex = 9
        ' 
        ' txtVehicle
        ' 
        txtVehicle.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        txtVehicle.BorderStyle = BorderStyle.None
        txtVehicle.Font = New Font("Bahnschrift SemiCondensed", 12F)
        txtVehicle.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        txtVehicle.Location = New Point(10, 5)
        txtVehicle.Name = "txtVehicle"
        txtVehicle.PlaceholderText = "e.g. Proton Saga 1.3 (2018), Mileage: 85,000 km, Engine No: 4G13"
        txtVehicle.Size = New Size(882, 20)
        txtVehicle.TabIndex = 0
        ' 
        ' lbl9
        ' 
        lbl9.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        lbl9.Font = New Font("Bahnschrift SemiCondensed", 12F)
        lbl9.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        lbl9.Location = New Point(19, 193)
        lbl9.Name = "lbl9"
        lbl9.Size = New Size(300, 22)
        lbl9.TabIndex = 10
        lbl9.Text = "Initial Review"
        lbl9.TextAlign = ContentAlignment.MiddleLeft
        lbl9.UseMnemonic = False
        ' 
        ' pnlReview
        ' 
        pnlReview.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        pnlReview.Controls.Add(txtReview)
        pnlReview.Location = New Point(22, 217)
        pnlReview.Name = "pnlReview"
        pnlReview.Size = New Size(900, 32)
        pnlReview.TabIndex = 11
        ' 
        ' txtReview
        ' 
        txtReview.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        txtReview.BorderStyle = BorderStyle.None
        txtReview.Font = New Font("Bahnschrift SemiCondensed", 12F)
        txtReview.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        txtReview.Location = New Point(10, 5)
        txtReview.Name = "txtReview"
        txtReview.PlaceholderText = "Customer reports squeaking brakes and engine check light on."
        txtReview.Size = New Size(882, 20)
        txtReview.TabIndex = 0
        ' 
        ' lbl10
        ' 
        lbl10.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        lbl10.Font = New Font("Bahnschrift SemiCondensed", 12F)
        lbl10.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        lbl10.Location = New Point(19, 257)
        lbl10.Name = "lbl10"
        lbl10.Size = New Size(300, 22)
        lbl10.TabIndex = 12
        lbl10.Text = "What Has Been Done"
        lbl10.TextAlign = ContentAlignment.MiddleLeft
        lbl10.UseMnemonic = False
        ' 
        ' pnlDone
        ' 
        pnlDone.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        pnlDone.Controls.Add(txtDone)
        pnlDone.Location = New Point(22, 281)
        pnlDone.Name = "pnlDone"
        pnlDone.Size = New Size(900, 32)
        pnlDone.TabIndex = 13
        ' 
        ' txtDone
        ' 
        txtDone.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        txtDone.BorderStyle = BorderStyle.None
        txtDone.Font = New Font("Bahnschrift SemiCondensed", 12F)
        txtDone.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        txtDone.Location = New Point(10, 5)
        txtDone.Name = "txtDone"
        txtDone.PlaceholderText = "Inspection complete. Replaced front brake pads, topped up coolant."
        txtDone.Size = New Size(882, 20)
        txtDone.TabIndex = 0
        ' 
        ' lbl11
        ' 
        lbl11.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        lbl11.Font = New Font("Bahnschrift SemiCondensed", 12F)
        lbl11.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        lbl11.Location = New Point(19, 321)
        lbl11.Name = "lbl11"
        lbl11.Size = New Size(300, 22)
        lbl11.TabIndex = 14
        lbl11.Text = "Final Notes"
        lbl11.TextAlign = ContentAlignment.MiddleLeft
        lbl11.UseMnemonic = False
        ' 
        ' pnlNotes
        ' 
        pnlNotes.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        pnlNotes.Controls.Add(txtNotes)
        pnlNotes.Location = New Point(22, 345)
        pnlNotes.Name = "pnlNotes"
        pnlNotes.Size = New Size(900, 32)
        pnlNotes.TabIndex = 15
        ' 
        ' txtNotes
        ' 
        txtNotes.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        txtNotes.BorderStyle = BorderStyle.None
        txtNotes.Font = New Font("Bahnschrift SemiCondensed", 12F)
        txtNotes.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        txtNotes.Location = New Point(10, 5)
        txtNotes.Name = "txtNotes"
        txtNotes.PlaceholderText = "Recommendation: Replace rear tires within next 5,000km."
        txtNotes.Size = New Size(882, 20)
        txtNotes.TabIndex = 0
        ' 
        ' lbl12
        ' 
        lbl12.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        lbl12.Font = New Font("Bahnschrift SemiCondensed", 12F)
        lbl12.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        lbl12.Location = New Point(19, 385)
        lbl12.Name = "lbl12"
        lbl12.Size = New Size(200, 22)
        lbl12.TabIndex = 16
        lbl12.Text = "Assigned Mechanic"
        lbl12.TextAlign = ContentAlignment.MiddleLeft
        lbl12.UseMnemonic = False
        ' 
        ' pnlMechanic
        ' 
        pnlMechanic.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        pnlMechanic.Controls.Add(cboMechanic)
        pnlMechanic.Location = New Point(22, 409)
        pnlMechanic.Name = "pnlMechanic"
        pnlMechanic.Size = New Size(442, 32)
        pnlMechanic.TabIndex = 17
        ' 
        ' cboMechanic
        ' 
        cboMechanic.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        cboMechanic.DropDownStyle = ComboBoxStyle.DropDownList
        cboMechanic.FlatStyle = FlatStyle.Flat
        cboMechanic.Font = New Font("Bahnschrift SemiCondensed", 12F)
        cboMechanic.Items.AddRange(New Object() {"Select staff / mechanic...", "Ahmad Zaki", "Tan Wei Sheng", "Mohd Faiz"})
        cboMechanic.Location = New Point(4, 4)
        cboMechanic.Name = "cboMechanic"
        cboMechanic.Size = New Size(435, 27)
        cboMechanic.TabIndex = 0
        ' 
        ' lbl13
        ' 
        lbl13.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        lbl13.Font = New Font("Bahnschrift SemiCondensed", 12F)
        lbl13.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        lbl13.Location = New Point(477, 385)
        lbl13.Name = "lbl13"
        lbl13.Size = New Size(100, 22)
        lbl13.TabIndex = 18
        lbl13.Text = "Status"
        lbl13.TextAlign = ContentAlignment.MiddleLeft
        lbl13.UseMnemonic = False
        ' 
        ' pnlStatus
        ' 
        pnlStatus.BackColor = Color.FromArgb(CByte(255), CByte(241), CByte(204))
        pnlStatus.Controls.Add(cboStatus)
        pnlStatus.Location = New Point(480, 409)
        pnlStatus.Name = "pnlStatus"
        pnlStatus.Size = New Size(120, 32)
        pnlStatus.TabIndex = 19
        ' 
        ' cboStatus
        ' 
        cboStatus.BackColor = Color.FromArgb(CByte(255), CByte(241), CByte(204))
        cboStatus.DropDownStyle = ComboBoxStyle.DropDownList
        cboStatus.FlatStyle = FlatStyle.Flat
        cboStatus.Font = New Font("Bahnschrift SemiCondensed", 12F)
        cboStatus.Items.AddRange(New Object() {"In Progress", "Waiting For Part", "Done"})
        cboStatus.Location = New Point(4, 4)
        cboStatus.Name = "cboStatus"
        cboStatus.Size = New Size(113, 27)
        cboStatus.TabIndex = 0
        ' 
        ' btnCancel
        ' 
        btnCancel.BackColor = Color.FromArgb(CByte(223), CByte(227), CByte(235))
        btnCancel.Cursor = Cursors.Hand
        btnCancel.FlatAppearance.BorderSize = 0
        btnCancel.FlatStyle = FlatStyle.Flat
        btnCancel.Font = New Font("Bahnschrift SemiCondensed", 12.75F)
        btnCancel.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        btnCancel.Location = New Point(722, 416)
        btnCancel.Name = "btnCancel"
        btnCancel.Size = New Size(82, 39)
        btnCancel.TabIndex = 20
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
        btnSave.Location = New Point(816, 416)
        btnSave.Name = "btnSave"
        btnSave.Size = New Size(106, 39)
        btnSave.TabIndex = 21
        btnSave.Text = "Save Jobs"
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
        btnAttendance.Location = New Point(23, 428)
        btnAttendance.Name = "btnAttendance"
        btnAttendance.Size = New Size(202, 49)
        btnAttendance.TabIndex = 11
        btnAttendance.Text = "Attendance"
        btnAttendance.TextAlign = ContentAlignment.MiddleLeft
        btnAttendance.UseMnemonic = False
        btnAttendance.UseVisualStyleBackColor = False
        ' 
        ' NewJobForm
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
        Name = "NewJobForm"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Tangga Terbang Workshop Sdn. Bhd. - New Job"
        pnlSidebar.ResumeLayout(False)
        CType(picLogo, ComponentModel.ISupportInitialize).EndInit()
        pnlForm.ResumeLayout(False)
        pnlCustomer.ResumeLayout(False)
        pnlCustomer.PerformLayout()
        pnlPlate.ResumeLayout(False)
        pnlPlate.PerformLayout()
        pnlContact.ResumeLayout(False)
        pnlContact.PerformLayout()
        pnlVehicle.ResumeLayout(False)
        pnlVehicle.PerformLayout()
        pnlReview.ResumeLayout(False)
        pnlReview.PerformLayout()
        pnlDone.ResumeLayout(False)
        pnlDone.PerformLayout()
        pnlNotes.ResumeLayout(False)
        pnlNotes.PerformLayout()
        pnlMechanic.ResumeLayout(False)
        pnlStatus.ResumeLayout(False)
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
    Friend WithEvents line1 As Panel
    Friend WithEvents lbl5 As Label
    Friend WithEvents pnlCustomer As Panel
    Friend WithEvents txtCustomer As TextBox
    Friend WithEvents lbl6 As Label
    Friend WithEvents pnlPlate As Panel
    Friend WithEvents txtPlate As TextBox
    Friend WithEvents lbl7 As Label
    Friend WithEvents pnlContact As Panel
    Friend WithEvents txtContact As TextBox
    Friend WithEvents lbl8 As Label
    Friend WithEvents pnlVehicle As Panel
    Friend WithEvents txtVehicle As TextBox
    Friend WithEvents lbl9 As Label
    Friend WithEvents pnlReview As Panel
    Friend WithEvents txtReview As TextBox
    Friend WithEvents lbl10 As Label
    Friend WithEvents pnlDone As Panel
    Friend WithEvents txtDone As TextBox
    Friend WithEvents lbl11 As Label
    Friend WithEvents pnlNotes As Panel
    Friend WithEvents txtNotes As TextBox
    Friend WithEvents lbl12 As Label
    Friend WithEvents pnlMechanic As Panel
    Friend WithEvents cboMechanic As ComboBox
    Friend WithEvents lbl13 As Label
    Friend WithEvents pnlStatus As Panel
    Friend WithEvents cboStatus As ComboBox
    Friend WithEvents btnCancel As Button
    Friend WithEvents btnSave As Button
    Friend WithEvents btnAttendance As Button
End Class
