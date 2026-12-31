<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class NewItemForm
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
        pnlPartId = New Panel()
        pic6 = New PictureBox()
        txtPartId = New TextBox()
        lbl7 = New Label()
        pnlPartName = New Panel()
        txtPartName = New TextBox()
        lbl8 = New Label()
        pnlDescription = New Panel()
        txtDescription = New TextBox()
        lbl9 = New Label()
        pnlQuantity = New Panel()
        txtQuantity = New TextBox()
        btnPlus = New Button()
        btnMinus = New Button()
        lbl10 = New Label()
        pnlCost = New Panel()
        lbl11 = New Label()
        txtCost = New TextBox()
        lbl12 = New Label()
        pnlPrice = New Panel()
        lbl13 = New Label()
        txtPrice = New TextBox()
        lbl14 = New Label()
        pnlSupplier = New Panel()
        cboSupplier = New ComboBox()
        lbl15 = New Label()
        pnlCategory = New Panel()
        cboCategory = New ComboBox()
        btnCancel = New Button()
        btnSave = New Button()
        btnAttendance = New Button()
        pnlSidebar.SuspendLayout()
        CType(picLogo, ComponentModel.ISupportInitialize).BeginInit()
        pnlForm.SuspendLayout()
        pnlPartId.SuspendLayout()
        CType(pic6, ComponentModel.ISupportInitialize).BeginInit()
        pnlPartName.SuspendLayout()
        pnlDescription.SuspendLayout()
        pnlQuantity.SuspendLayout()
        pnlCost.SuspendLayout()
        pnlPrice.SuspendLayout()
        pnlSupplier.SuspendLayout()
        pnlCategory.SuspendLayout()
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
        btnStock.BackColor = Color.FromArgb(CByte(253), CByte(185), CByte(39))
        btnStock.Cursor = Cursors.Hand
        btnStock.FlatAppearance.BorderSize = 0
        btnStock.FlatStyle = FlatStyle.Flat
        btnStock.Font = New Font("Bahnschrift SemiCondensed", 12.75F, FontStyle.Bold)
        btnStock.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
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
        lblTitle.Text = "New Items"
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
        lblSubtitle.Text = "Add a new parts or inventory item to stock records"
        lblSubtitle.TextAlign = ContentAlignment.MiddleLeft
        lblSubtitle.UseMnemonic = False
        ' 
        ' pnlForm
        ' 
        pnlForm.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        pnlForm.Controls.Add(lbl4)
        pnlForm.Controls.Add(line1)
        pnlForm.Controls.Add(lbl5)
        pnlForm.Controls.Add(pnlPartId)
        pnlForm.Controls.Add(lbl7)
        pnlForm.Controls.Add(pnlPartName)
        pnlForm.Controls.Add(lbl8)
        pnlForm.Controls.Add(pnlDescription)
        pnlForm.Controls.Add(lbl9)
        pnlForm.Controls.Add(pnlQuantity)
        pnlForm.Controls.Add(btnPlus)
        pnlForm.Controls.Add(btnMinus)
        pnlForm.Controls.Add(lbl10)
        pnlForm.Controls.Add(pnlCost)
        pnlForm.Controls.Add(lbl12)
        pnlForm.Controls.Add(pnlPrice)
        pnlForm.Controls.Add(lbl14)
        pnlForm.Controls.Add(pnlSupplier)
        pnlForm.Controls.Add(lbl15)
        pnlForm.Controls.Add(pnlCategory)
        pnlForm.Location = New Point(271, 124)
        pnlForm.Name = "pnlForm"
        pnlForm.Size = New Size(944, 416)
        pnlForm.TabIndex = 3
        ' 
        ' lbl4
        ' 
        lbl4.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        lbl4.Font = New Font("Bahnschrift SemiCondensed", 15F, FontStyle.Bold)
        lbl4.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        lbl4.Location = New Point(22, 22)
        lbl4.Name = "lbl4"
        lbl4.Size = New Size(300, 26)
        lbl4.TabIndex = 0
        lbl4.Text = "New Items Form"
        lbl4.TextAlign = ContentAlignment.MiddleLeft
        lbl4.UseMnemonic = False
        ' 
        ' line1
        ' 
        line1.BackColor = Color.FromArgb(CByte(227), CByte(230), CByte(235))
        line1.Location = New Point(25, 56)
        line1.Name = "line1"
        line1.Size = New Size(894, 1)
        line1.TabIndex = 1
        ' 
        ' lbl5
        ' 
        lbl5.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        lbl5.Font = New Font("Bahnschrift SemiCondensed", 12F)
        lbl5.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        lbl5.Location = New Point(22, 73)
        lbl5.Name = "lbl5"
        lbl5.Size = New Size(300, 22)
        lbl5.TabIndex = 2
        lbl5.Text = "Part ID"
        lbl5.TextAlign = ContentAlignment.MiddleLeft
        lbl5.UseMnemonic = False
        ' 
        ' pnlPartId
        ' 
        pnlPartId.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        pnlPartId.Controls.Add(pic6)
        pnlPartId.Controls.Add(txtPartId)
        pnlPartId.Location = New Point(25, 100)
        pnlPartId.Name = "pnlPartId"
        pnlPartId.Size = New Size(437, 37)
        pnlPartId.TabIndex = 3
        ' 
        ' pic6
        ' 
        pic6.Location = New Point(11, 9)
        pic6.Name = "pic6"
        pic6.Size = New Size(18, 18)
        pic6.SizeMode = PictureBoxSizeMode.Zoom
        pic6.TabIndex = 0
        pic6.TabStop = False
        ' 
        ' txtPartId
        ' 
        txtPartId.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        txtPartId.BorderStyle = BorderStyle.None
        txtPartId.Font = New Font("Bahnschrift SemiCondensed", 12F)
        txtPartId.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        txtPartId.Location = New Point(38, 8)
        txtPartId.Name = "txtPartId"
        txtPartId.PlaceholderText = "e.g. PRT-5012"
        txtPartId.Size = New Size(391, 20)
        txtPartId.TabIndex = 1
        ' 
        ' lbl7
        ' 
        lbl7.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        lbl7.Font = New Font("Bahnschrift SemiCondensed", 12F)
        lbl7.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        lbl7.Location = New Point(479, 73)
        lbl7.Name = "lbl7"
        lbl7.Size = New Size(300, 22)
        lbl7.TabIndex = 4
        lbl7.Text = "Part Name"
        lbl7.TextAlign = ContentAlignment.MiddleLeft
        lbl7.UseMnemonic = False
        ' 
        ' pnlPartName
        ' 
        pnlPartName.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        pnlPartName.Controls.Add(txtPartName)
        pnlPartName.Location = New Point(482, 100)
        pnlPartName.Name = "pnlPartName"
        pnlPartName.Size = New Size(437, 37)
        pnlPartName.TabIndex = 5
        ' 
        ' txtPartName
        ' 
        txtPartName.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        txtPartName.BorderStyle = BorderStyle.None
        txtPartName.Font = New Font("Bahnschrift SemiCondensed", 12F)
        txtPartName.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        txtPartName.Location = New Point(10, 8)
        txtPartName.Name = "txtPartName"
        txtPartName.PlaceholderText = "e.g. Brake Pads (Front - Proton Saga)"
        txtPartName.Size = New Size(419, 20)
        txtPartName.TabIndex = 0
        ' 
        ' lbl8
        ' 
        lbl8.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        lbl8.Font = New Font("Bahnschrift SemiCondensed", 12F)
        lbl8.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        lbl8.Location = New Point(22, 146)
        lbl8.Name = "lbl8"
        lbl8.Size = New Size(300, 22)
        lbl8.TabIndex = 6
        lbl8.Text = "Description"
        lbl8.TextAlign = ContentAlignment.MiddleLeft
        lbl8.UseMnemonic = False
        ' 
        ' pnlDescription
        ' 
        pnlDescription.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        pnlDescription.Controls.Add(txtDescription)
        pnlDescription.Location = New Point(25, 173)
        pnlDescription.Name = "pnlDescription"
        pnlDescription.Size = New Size(437, 58)
        pnlDescription.TabIndex = 7
        ' 
        ' txtDescription
        ' 
        txtDescription.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        txtDescription.BorderStyle = BorderStyle.None
        txtDescription.Font = New Font("Bahnschrift SemiCondensed", 12F)
        txtDescription.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        txtDescription.Location = New Point(10, 6)
        txtDescription.Multiline = True
        txtDescription.Name = "txtDescription"
        txtDescription.PlaceholderText = "e.g. Heavy-duty ceramic brake pads for front wheels"
        txtDescription.Size = New Size(419, 50)
        txtDescription.TabIndex = 0
        ' 
        ' lbl9
        ' 
        lbl9.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        lbl9.Font = New Font("Bahnschrift SemiCondensed", 12F)
        lbl9.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        lbl9.Location = New Point(479, 159)
        lbl9.Name = "lbl9"
        lbl9.Size = New Size(300, 22)
        lbl9.TabIndex = 8
        lbl9.Text = "Quantity"
        lbl9.TextAlign = ContentAlignment.MiddleLeft
        lbl9.UseMnemonic = False
        ' 
        ' pnlQuantity
        ' 
        pnlQuantity.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        pnlQuantity.Controls.Add(txtQuantity)
        pnlQuantity.Location = New Point(482, 186)
        pnlQuantity.Name = "pnlQuantity"
        pnlQuantity.Size = New Size(150, 37)
        pnlQuantity.TabIndex = 9
        ' 
        ' txtQuantity
        ' 
        txtQuantity.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        txtQuantity.BorderStyle = BorderStyle.None
        txtQuantity.Font = New Font("Bahnschrift SemiCondensed", 12F)
        txtQuantity.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        txtQuantity.Location = New Point(10, 8)
        txtQuantity.Name = "txtQuantity"
        txtQuantity.Size = New Size(132, 20)
        txtQuantity.TabIndex = 0
        txtQuantity.Text = "1"
        ' 
        ' btnPlus
        ' 
        btnPlus.BackColor = Color.FromArgb(CByte(241), CByte(243), CByte(246))
        btnPlus.Cursor = Cursors.Hand
        btnPlus.FlatAppearance.BorderColor = Color.FromArgb(CByte(205), CByte(210), CByte(218))
        btnPlus.FlatStyle = FlatStyle.Flat
        btnPlus.Font = New Font("Bahnschrift SemiCondensed", 13.5F)
        btnPlus.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        btnPlus.Location = New Point(632, 186)
        btnPlus.Name = "btnPlus"
        btnPlus.Size = New Size(34, 37)
        btnPlus.TabIndex = 10
        btnPlus.Text = "+"
        btnPlus.UseMnemonic = False
        btnPlus.UseVisualStyleBackColor = False
        ' 
        ' btnMinus
        ' 
        btnMinus.BackColor = Color.FromArgb(CByte(241), CByte(243), CByte(246))
        btnMinus.Cursor = Cursors.Hand
        btnMinus.FlatAppearance.BorderColor = Color.FromArgb(CByte(205), CByte(210), CByte(218))
        btnMinus.FlatStyle = FlatStyle.Flat
        btnMinus.Font = New Font("Bahnschrift SemiCondensed", 13.5F)
        btnMinus.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        btnMinus.Location = New Point(665, 186)
        btnMinus.Name = "btnMinus"
        btnMinus.Size = New Size(34, 37)
        btnMinus.TabIndex = 11
        btnMinus.Text = "−"
        btnMinus.UseMnemonic = False
        btnMinus.UseVisualStyleBackColor = False
        ' 
        ' lbl10
        ' 
        lbl10.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        lbl10.Font = New Font("Bahnschrift SemiCondensed", 12F)
        lbl10.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        lbl10.Location = New Point(22, 246)
        lbl10.Name = "lbl10"
        lbl10.Size = New Size(300, 22)
        lbl10.TabIndex = 12
        lbl10.Text = "Cost / Unit (RM)"
        lbl10.TextAlign = ContentAlignment.MiddleLeft
        lbl10.UseMnemonic = False
        ' 
        ' pnlCost
        ' 
        pnlCost.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        pnlCost.Controls.Add(lbl11)
        pnlCost.Controls.Add(txtCost)
        pnlCost.Location = New Point(25, 273)
        pnlCost.Name = "pnlCost"
        pnlCost.Size = New Size(437, 37)
        pnlCost.TabIndex = 13
        ' 
        ' lbl11
        ' 
        lbl11.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        lbl11.Font = New Font("Bahnschrift SemiCondensed", 12F)
        lbl11.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        lbl11.Location = New Point(1, 1)
        lbl11.Name = "lbl11"
        lbl11.Size = New Size(44, 35)
        lbl11.TabIndex = 0
        lbl11.Text = "RM"
        lbl11.TextAlign = ContentAlignment.MiddleCenter
        lbl11.UseMnemonic = False
        ' 
        ' txtCost
        ' 
        txtCost.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        txtCost.BorderStyle = BorderStyle.None
        txtCost.Font = New Font("Bahnschrift SemiCondensed", 12F)
        txtCost.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        txtCost.Location = New Point(54, 8)
        txtCost.Name = "txtCost"
        txtCost.PlaceholderText = "e.g. 45.00"
        txtCost.Size = New Size(375, 20)
        txtCost.TabIndex = 1
        ' 
        ' lbl12
        ' 
        lbl12.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        lbl12.Font = New Font("Bahnschrift SemiCondensed", 12F)
        lbl12.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        lbl12.Location = New Point(479, 246)
        lbl12.Name = "lbl12"
        lbl12.Size = New Size(300, 22)
        lbl12.TabIndex = 14
        lbl12.Text = "Price / Unit (RM)"
        lbl12.TextAlign = ContentAlignment.MiddleLeft
        lbl12.UseMnemonic = False
        ' 
        ' pnlPrice
        ' 
        pnlPrice.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        pnlPrice.Controls.Add(lbl13)
        pnlPrice.Controls.Add(txtPrice)
        pnlPrice.Location = New Point(482, 273)
        pnlPrice.Name = "pnlPrice"
        pnlPrice.Size = New Size(437, 37)
        pnlPrice.TabIndex = 15
        ' 
        ' lbl13
        ' 
        lbl13.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        lbl13.Font = New Font("Bahnschrift SemiCondensed", 12F)
        lbl13.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        lbl13.Location = New Point(1, 1)
        lbl13.Name = "lbl13"
        lbl13.Size = New Size(44, 35)
        lbl13.TabIndex = 0
        lbl13.Text = "RM"
        lbl13.TextAlign = ContentAlignment.MiddleCenter
        lbl13.UseMnemonic = False
        ' 
        ' txtPrice
        ' 
        txtPrice.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        txtPrice.BorderStyle = BorderStyle.None
        txtPrice.Font = New Font("Bahnschrift SemiCondensed", 12F)
        txtPrice.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        txtPrice.Location = New Point(54, 8)
        txtPrice.Name = "txtPrice"
        txtPrice.PlaceholderText = "e.g. 85.00"
        txtPrice.Size = New Size(375, 20)
        txtPrice.TabIndex = 1
        ' 
        ' lbl14
        ' 
        lbl14.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        lbl14.Font = New Font("Bahnschrift SemiCondensed", 12F)
        lbl14.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        lbl14.Location = New Point(22, 326)
        lbl14.Name = "lbl14"
        lbl14.Size = New Size(300, 22)
        lbl14.TabIndex = 16
        lbl14.Text = "Supplier / Vendor"
        lbl14.TextAlign = ContentAlignment.MiddleLeft
        lbl14.UseMnemonic = False
        ' 
        ' pnlSupplier
        ' 
        pnlSupplier.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        pnlSupplier.Controls.Add(cboSupplier)
        pnlSupplier.Location = New Point(25, 353)
        pnlSupplier.Name = "pnlSupplier"
        pnlSupplier.Size = New Size(437, 37)
        pnlSupplier.TabIndex = 17
        ' 
        ' cboSupplier
        ' 
        cboSupplier.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        cboSupplier.DropDownStyle = ComboBoxStyle.DropDownList
        cboSupplier.FlatStyle = FlatStyle.Flat
        cboSupplier.Font = New Font("Bahnschrift SemiCondensed", 12F)
        cboSupplier.Items.AddRange(New Object() {"Select supplier...", "Supplier A", "Supplier B"})
        cboSupplier.Location = New Point(4, 6)
        cboSupplier.Name = "cboSupplier"
        cboSupplier.Size = New Size(430, 27)
        cboSupplier.TabIndex = 0
        ' 
        ' lbl15
        ' 
        lbl15.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        lbl15.Font = New Font("Bahnschrift SemiCondensed", 12F)
        lbl15.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        lbl15.Location = New Point(479, 326)
        lbl15.Name = "lbl15"
        lbl15.Size = New Size(300, 22)
        lbl15.TabIndex = 18
        lbl15.Text = "Category"
        lbl15.TextAlign = ContentAlignment.MiddleLeft
        lbl15.UseMnemonic = False
        ' 
        ' pnlCategory
        ' 
        pnlCategory.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        pnlCategory.Controls.Add(cboCategory)
        pnlCategory.Location = New Point(482, 353)
        pnlCategory.Name = "pnlCategory"
        pnlCategory.Size = New Size(437, 37)
        pnlCategory.TabIndex = 19
        ' 
        ' cboCategory
        ' 
        cboCategory.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        cboCategory.DropDownStyle = ComboBoxStyle.DropDownList
        cboCategory.FlatStyle = FlatStyle.Flat
        cboCategory.Font = New Font("Bahnschrift SemiCondensed", 12F)
        cboCategory.Items.AddRange(New Object() {"Brakes & Suspension", "Engine", "Electrical", "Fluids"})
        cboCategory.Location = New Point(4, 6)
        cboCategory.Name = "cboCategory"
        cboCategory.Size = New Size(430, 27)
        cboCategory.TabIndex = 0
        ' 
        ' btnCancel
        ' 
        btnCancel.BackColor = Color.FromArgb(CByte(223), CByte(227), CByte(235))
        btnCancel.Cursor = Cursors.Hand
        btnCancel.FlatAppearance.BorderSize = 0
        btnCancel.FlatStyle = FlatStyle.Flat
        btnCancel.Font = New Font("Bahnschrift SemiCondensed", 12.75F)
        btnCancel.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        btnCancel.Location = New Point(1016, 561)
        btnCancel.Name = "btnCancel"
        btnCancel.Size = New Size(80, 38)
        btnCancel.TabIndex = 4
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
        btnSave.Location = New Point(1107, 561)
        btnSave.Name = "btnSave"
        btnSave.Size = New Size(108, 38)
        btnSave.TabIndex = 5
        btnSave.Text = "Save Items"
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
        ' NewItemForm
        ' 
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = Color.FromArgb(CByte(248), CByte(249), CByte(251))
        ClientSize = New Size(1244, 620)
        Controls.Add(pnlSidebar)
        Controls.Add(lblTitle)
        Controls.Add(lblSubtitle)
        Controls.Add(pnlForm)
        Controls.Add(btnCancel)
        Controls.Add(btnSave)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        Name = "NewItemForm"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Tangga Terbang Workshop Sdn. Bhd. - New Items (Inventory)"
        pnlSidebar.ResumeLayout(False)
        CType(picLogo, ComponentModel.ISupportInitialize).EndInit()
        pnlForm.ResumeLayout(False)
        pnlPartId.ResumeLayout(False)
        pnlPartId.PerformLayout()
        CType(pic6, ComponentModel.ISupportInitialize).EndInit()
        pnlPartName.ResumeLayout(False)
        pnlPartName.PerformLayout()
        pnlDescription.ResumeLayout(False)
        pnlDescription.PerformLayout()
        pnlQuantity.ResumeLayout(False)
        pnlQuantity.PerformLayout()
        pnlCost.ResumeLayout(False)
        pnlCost.PerformLayout()
        pnlPrice.ResumeLayout(False)
        pnlPrice.PerformLayout()
        pnlSupplier.ResumeLayout(False)
        pnlCategory.ResumeLayout(False)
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
    Friend WithEvents pnlPartId As Panel
    Friend WithEvents pic6 As PictureBox
    Friend WithEvents txtPartId As TextBox
    Friend WithEvents lbl7 As Label
    Friend WithEvents pnlPartName As Panel
    Friend WithEvents txtPartName As TextBox
    Friend WithEvents lbl8 As Label
    Friend WithEvents pnlDescription As Panel
    Friend WithEvents txtDescription As TextBox
    Friend WithEvents lbl9 As Label
    Friend WithEvents pnlQuantity As Panel
    Friend WithEvents txtQuantity As TextBox
    Friend WithEvents btnPlus As Button
    Friend WithEvents btnMinus As Button
    Friend WithEvents lbl10 As Label
    Friend WithEvents pnlCost As Panel
    Friend WithEvents lbl11 As Label
    Friend WithEvents txtCost As TextBox
    Friend WithEvents lbl12 As Label
    Friend WithEvents pnlPrice As Panel
    Friend WithEvents lbl13 As Label
    Friend WithEvents txtPrice As TextBox
    Friend WithEvents lbl14 As Label
    Friend WithEvents pnlSupplier As Panel
    Friend WithEvents cboSupplier As ComboBox
    Friend WithEvents lbl15 As Label
    Friend WithEvents pnlCategory As Panel
    Friend WithEvents cboCategory As ComboBox
    Friend WithEvents btnCancel As Button
    Friend WithEvents btnSave As Button
    Friend WithEvents btnAttendance As Button
End Class
