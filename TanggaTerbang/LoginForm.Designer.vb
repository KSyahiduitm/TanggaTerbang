<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class LoginForm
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
        pnlCard = New Panel()
        picLogo = New PictureBox()
        lblName1 = New Label()
        lblName2 = New Label()
        lblSystem = New Label()
        lblUsername = New Label()
        lblPassword = New Label()
        pnlUser = New Panel()
        picUser = New PictureBox()
        txtUsername = New TextBox()
        pnlPass = New Panel()
        picLock = New PictureBox()
        PasswordTextBox = New TextBox()
        btnLogin = New Button()
        lblForgot = New Label()
        lblContact = New Label()
        pnlCard.SuspendLayout()
        CType(picLogo, ComponentModel.ISupportInitialize).BeginInit()
        pnlUser.SuspendLayout()
        CType(picUser, ComponentModel.ISupportInitialize).BeginInit()
        pnlPass.SuspendLayout()
        CType(picLock, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' pnlCard
        ' 
        pnlCard.BackColor = Color.FromArgb(CByte(254), CByte(254), CByte(254))
        pnlCard.Controls.Add(picLogo)
        pnlCard.Controls.Add(lblName1)
        pnlCard.Controls.Add(lblName2)
        pnlCard.Controls.Add(lblSystem)
        pnlCard.Controls.Add(lblUsername)
        pnlCard.Controls.Add(lblPassword)
        pnlCard.Controls.Add(pnlUser)
        pnlCard.Controls.Add(pnlPass)
        pnlCard.Controls.Add(btnLogin)
        pnlCard.Controls.Add(lblForgot)
        pnlCard.Controls.Add(lblContact)
        pnlCard.Location = New Point(263, 28)
        pnlCard.Name = "pnlCard"
        pnlCard.Size = New Size(456, 600)
        pnlCard.TabIndex = 0
        ' 
        ' picLogo
        ' 
        picLogo.Location = New Point(162, 40)
        picLogo.Name = "picLogo"
        picLogo.Size = New Size(131, 95)
        picLogo.SizeMode = PictureBoxSizeMode.Zoom
        picLogo.TabIndex = 0
        picLogo.TabStop = False
        ' 
        ' lblName1
        ' 
        lblName1.BackColor = Color.FromArgb(CByte(254), CByte(254), CByte(254))
        lblName1.Font = New Font("Bahnschrift SemiCondensed", 24.86F, FontStyle.Bold)
        lblName1.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        lblName1.Location = New Point(8, 156)
        lblName1.Name = "lblName1"
        lblName1.Size = New Size(439, 46)
        lblName1.TabIndex = 1
        lblName1.Text = "Tangga Terbang Workshop"
        lblName1.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblName2
        ' 
        lblName2.BackColor = Color.FromArgb(CByte(254), CByte(254), CByte(254))
        lblName2.Font = New Font("Bahnschrift SemiCondensed", 24.86F, FontStyle.Bold)
        lblName2.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        lblName2.Location = New Point(8, 201)
        lblName2.Name = "lblName2"
        lblName2.Size = New Size(439, 46)
        lblName2.TabIndex = 2
        lblName2.Text = "Sdn. Bhd."
        lblName2.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblSystem
        ' 
        lblSystem.BackColor = Color.FromArgb(CByte(254), CByte(254), CByte(254))
        lblSystem.Font = New Font("Segoe UI", 12.75F)
        lblSystem.ForeColor = Color.FromArgb(CByte(75), CByte(83), CByte(98))
        lblSystem.Location = New Point(8, 248)
        lblSystem.Name = "lblSystem"
        lblSystem.Size = New Size(439, 26)
        lblSystem.TabIndex = 3
        lblSystem.Text = "Internal Recording System"
        lblSystem.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblUsername
        ' 
        lblUsername.BackColor = Color.FromArgb(CByte(254), CByte(254), CByte(254))
        lblUsername.Font = New Font("Segoe UI", 11.47F, FontStyle.Bold)
        lblUsername.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        lblUsername.Location = New Point(24, 298)
        lblUsername.Name = "lblUsername"
        lblUsername.Size = New Size(170, 22)
        lblUsername.TabIndex = 4
        lblUsername.Text = "Username"
        lblUsername.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblPassword
        ' 
        lblPassword.BackColor = Color.FromArgb(CByte(254), CByte(254), CByte(254))
        lblPassword.Font = New Font("Segoe UI", 11.47F, FontStyle.Bold)
        lblPassword.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        lblPassword.Location = New Point(24, 381)
        lblPassword.Name = "lblPassword"
        lblPassword.Size = New Size(170, 22)
        lblPassword.TabIndex = 5
        lblPassword.Text = "Password"
        lblPassword.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' pnlUser
        ' 
        pnlUser.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        pnlUser.Controls.Add(picUser)
        pnlUser.Controls.Add(txtUsername)
        pnlUser.Location = New Point(26, 325)
        pnlUser.Name = "pnlUser"
        pnlUser.Size = New Size(403, 38)
        pnlUser.TabIndex = 6
        ' 
        ' picUser
        ' 
        picUser.Location = New Point(14, 9)
        picUser.Name = "picUser"
        picUser.Size = New Size(20, 20)
        picUser.SizeMode = PictureBoxSizeMode.Zoom
        picUser.TabIndex = 0
        picUser.TabStop = False
        ' 
        ' txtUsername
        ' 
        txtUsername.BorderStyle = BorderStyle.None
        txtUsername.Font = New Font("Segoe UI", 11.47F)
        txtUsername.Location = New Point(43, 8)
        txtUsername.Name = "txtUsername"
        txtUsername.PlaceholderText = "Enter username"
        txtUsername.Size = New Size(353, 21)
        txtUsername.TabIndex = 1
        ' 
        ' pnlPass
        ' 
        pnlPass.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(255))
        pnlPass.Controls.Add(picLock)
        pnlPass.Controls.Add(PasswordTextBox)
        pnlPass.Location = New Point(26, 407)
        pnlPass.Name = "pnlPass"
        pnlPass.Size = New Size(403, 38)
        pnlPass.TabIndex = 7
        ' 
        ' picLock
        ' 
        picLock.Location = New Point(14, 9)
        picLock.Name = "picLock"
        picLock.Size = New Size(20, 20)
        picLock.SizeMode = PictureBoxSizeMode.Zoom
        picLock.TabIndex = 0
        picLock.TabStop = False
        ' 
        ' PasswordTextBox
        ' 
        PasswordTextBox.BorderStyle = BorderStyle.None
        PasswordTextBox.Font = New Font("Segoe UI", 11.47F)
        PasswordTextBox.Location = New Point(43, 8)
        PasswordTextBox.Name = "PasswordTextBox"
        PasswordTextBox.PlaceholderText = "Enter password"
        PasswordTextBox.Size = New Size(272, 21)
        PasswordTextBox.TabIndex = 1
        PasswordTextBox.UseSystemPasswordChar = True
        ' 
        ' btnLogin
        ' 
        btnLogin.BackColor = Color.FromArgb(CByte(253), CByte(185), CByte(39))
        btnLogin.Cursor = Cursors.Hand
        btnLogin.FlatAppearance.BorderSize = 0
        btnLogin.FlatStyle = FlatStyle.Flat
        btnLogin.Font = New Font("Segoe UI", 11.47F, FontStyle.Bold)
        btnLogin.ForeColor = Color.FromArgb(CByte(27), CByte(36), CByte(48))
        btnLogin.Location = New Point(26, 472)
        btnLogin.Name = "btnLogin"
        btnLogin.Size = New Size(403, 38)
        btnLogin.TabIndex = 8
        btnLogin.Text = "  Log In"
        btnLogin.TextImageRelation = TextImageRelation.ImageBeforeText
        btnLogin.UseVisualStyleBackColor = False
        ' 
        ' lblForgot
        ' 
        lblForgot.BackColor = Color.FromArgb(CByte(254), CByte(254), CByte(254))
        lblForgot.Font = New Font("Segoe UI", 10.2F)
        lblForgot.ForeColor = Color.FromArgb(CByte(75), CByte(83), CByte(98))
        lblForgot.Location = New Point(24, 513)
        lblForgot.Name = "lblForgot"
        lblForgot.Size = New Size(153, 24)
        lblForgot.TabIndex = 9
        lblForgot.Text = "Forgot Password?"
        lblForgot.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblContact
        ' 
        lblContact.BackColor = Color.FromArgb(CByte(254), CByte(254), CByte(254))
        lblContact.Font = New Font("Segoe UI", 10.2F)
        lblContact.ForeColor = Color.FromArgb(CByte(75), CByte(83), CByte(98))
        lblContact.Location = New Point(8, 552)
        lblContact.Name = "lblContact"
        lblContact.Size = New Size(439, 26)
        lblContact.TabIndex = 11
        lblContact.Text = "- Contact Management If You Lost Log In Info -"
        lblContact.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' LoginForm
        ' 
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        ClientSize = New Size(981, 656)
        Controls.Add(pnlCard)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        Name = "LoginForm"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Log In"
        pnlCard.ResumeLayout(False)
        CType(picLogo, ComponentModel.ISupportInitialize).EndInit()
        pnlUser.ResumeLayout(False)
        pnlUser.PerformLayout()
        CType(picUser, ComponentModel.ISupportInitialize).EndInit()
        pnlPass.ResumeLayout(False)
        pnlPass.PerformLayout()
        CType(picLock, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlCard As Panel
    Friend WithEvents picLogo As PictureBox
    Friend WithEvents lblName1 As Label
    Friend WithEvents lblName2 As Label
    Friend WithEvents lblSystem As Label
    Friend WithEvents lblUsername As Label
    Friend WithEvents lblPassword As Label
    Friend WithEvents pnlUser As Panel
    Friend WithEvents picUser As PictureBox
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents pnlPass As Panel
    Friend WithEvents picLock As PictureBox
    Friend WithEvents PasswordTextBox As TextBox
    Friend WithEvents btnLogin As Button
    Friend WithEvents lblForgot As Label
    Friend WithEvents lblContact As Label
End Class
