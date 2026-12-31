Imports System.Drawing.Drawing2D
Imports System.Drawing.Text
Imports System.IO

' Design only: no username or password checking yet.
Public Class LoginForm
    Private picEye As Object

    Private Function S(value As Integer) As Integer
        Return CInt(value * DeviceDpi / 96.0)
    End Function

    Private Sub LoginForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim folder = Path.Combine(Application.StartupPath, "Resources")
        BackgroundImage = Image.FromFile(Path.Combine(folder, "login-bg.png"))
        BackgroundImageLayout = ImageLayout.Stretch
        picLogo.Image = Image.FromFile(Path.Combine(folder, "login-logo.png"))

        Dim grey = Color.FromArgb(75, 83, 98)
        picUser.Image = Glyph(&HE77B, grey)
        picLock.Image = Glyph(&HE72E, grey)
        'picEye.Image = Glyph(&HE7B3, grey)
        btnLogin.Image = Nothing
        btnLogin.Text = "Log In"
        btnLogin.TextAlign = ContentAlignment.MiddleCenter
        btnLogin.Padding = New Padding(0)

        Dim lockIcon = Glyph(&HE72E, Color.FromArgb(27, 36, 48))
        AddHandler btnLogin.Paint,
            Sub(o, a)
                Dim textWidth = TextRenderer.MeasureText("Log In", btnLogin.Font).Width
                Dim x = (btnLogin.Width - textWidth) \ 2 - lockIcon.Width - S(6)
                Dim y = (btnLogin.Height - lockIcon.Height) \ 2
                a.Graphics.DrawImage(lockIcon, x, y, lockIcon.Width, lockIcon.Height)
            End Sub


        RoundCorners(btnLogin, 7)
        AddHandler pnlCard.Paint, Sub(o, a) DrawBorder(pnlCard, a.Graphics, 14)
        AddHandler pnlUser.Paint, Sub(o, a) DrawBorder(pnlUser, a.Graphics, 7)
        AddHandler pnlPass.Paint, Sub(o, a) DrawBorder(pnlPass, a.Graphics, 7)

        ActiveControl = btnLogin
    End Sub

    Private Function Glyph(code As Integer, colour As Color) As Bitmap
        Dim bmp As New Bitmap(S(20), S(20))
        Using g = Graphics.FromImage(bmp),
              f As New Font("Segoe MDL2 Assets", S(17), GraphicsUnit.Pixel),
              b As New SolidBrush(colour),
              fmt As New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit
            g.DrawString(ChrW(code).ToString(), f, b, New RectangleF(0, 0, bmp.Width, bmp.Height), fmt)
        End Using
        Return bmp
    End Function

    Private Function RoundedPath(r As Rectangle, radius As Integer) As GraphicsPath
        Dim d = radius * 2
        Dim p As New GraphicsPath()
        p.AddArc(r.X, r.Y, d, d, 180, 90)
        p.AddArc(r.Right - d, r.Y, d, d, 270, 90)
        p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90)
        p.AddArc(r.X, r.Bottom - d, d, d, 90, 90)
        p.CloseFigure()
        Return p
    End Function

    Private Sub RoundCorners(c As Control, radius As Integer)
        Using p = RoundedPath(New Rectangle(0, 0, c.Width, c.Height), S(radius))
            c.Region = New Region(p)
        End Using
    End Sub

    Private Sub DrawBorder(c As Control, g As Graphics, radius As Integer)
        g.SmoothingMode = SmoothingMode.AntiAlias
        Using p = RoundedPath(New Rectangle(0, 0, c.Width - 1, c.Height - 1), S(radius)),
              pen As New Pen(Color.FromArgb(205, 210, 218))
            g.DrawPath(pen, p)
        End Using
    End Sub

    ' Opens the dashboard so both screens can be previewed
    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        StartDatabase()
        Dim inputUsername = txtUsername.Text
        Dim inputPassword = PasswordTextBox.Text

        If String.IsNullOrWhiteSpace(inputUsername) OrElse String.IsNullOrWhiteSpace(inputPassword) Then
            MessageBox.Show("Please enter your password and username", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim emp = ValidateUser(inputUsername, inputPassword)
        If emp Is Nothing Then
            MessageBox.Show("Incorrect user or password", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Else
            Session.CurrentEmployee = emp
            Hide()
            Ui.RunPages()
            Close()
        End If
    End Sub

    Private Sub pnlCard_Paint(sender As Object, e As PaintEventArgs) Handles pnlCard.Paint

    End Sub
End Class
