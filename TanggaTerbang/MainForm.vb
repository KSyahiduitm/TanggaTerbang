Imports System.Drawing.Drawing2D
Imports System.Drawing.Text
Imports System.Data

Public Class MainForm
    Private Const PageSize As Integer = 6
    Private currentPage As Integer

    ' Scales a pixel value for high-DPI screens
    Private Function S(value As Integer) As Integer
        Return CInt(value * DeviceDpi / 96.0)
    End Function

    Private Sub MainForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Ui.SetupSidebar(Me)
        Ui.SetIcon(btnRefresh, &HE72C, Color.FromArgb(27, 36, 48))
        Ui.RoundCorners(btnRefresh, 7)
        Dim grey = Color.FromArgb(58, 66, 82)

        picToday.Image = Glyph(&HE787, grey)
        picProgress.Image = Glyph(&HE895, grey)
        picDone.Image = Glyph(&HE930, grey)

        For Each card In {pnlToday, pnlProgress, pnlDone}
            RoundCorners(card, 10)
            AddHandler card.Paint, AddressOf Card_Paint
        Next
        RoundCorners(btnNewJobs, 8)
        RoundCorners(btnPrev, 7)
        RoundCorners(btnNext, 7)

        StyleGrid()
        LoadDashboardData()
    End Sub

    Private Function Glyph(code As Integer, colour As Color) As Bitmap
        Dim bmp As New Bitmap(S(22), S(22))
        Using g = Graphics.FromImage(bmp),
              f As New Font("Segoe MDL2 Assets", S(18), GraphicsUnit.Pixel),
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

    Private Sub Card_Paint(sender As Object, e As PaintEventArgs)
        Dim card = DirectCast(sender, Panel)
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
        Using p = RoundedPath(New Rectangle(0, 0, card.Width - 1, card.Height - 1), S(10)),
              pen As New Pen(Color.FromArgb(218, 222, 229))
            e.Graphics.DrawPath(pen, p)
        End Using
    End Sub

    Private Sub StyleGrid()
        With dgvJobs.ColumnHeadersDefaultCellStyle
            .Font = dgvJobs.Font
            .BackColor = Color.FromArgb(240, 242, 245)
            .ForeColor = Color.FromArgb(95, 103, 117)
            .SelectionBackColor = .BackColor
            .SelectionForeColor = .ForeColor
            .Padding = New Padding(S(8), 0, 0, 0)
        End With
        With dgvJobs.DefaultCellStyle
            .Font = dgvJobs.Font
            .BackColor = Color.White
            .ForeColor = Color.FromArgb(27, 36, 48)
            .SelectionBackColor = Color.FromArgb(255, 248, 230)
            .SelectionForeColor = .ForeColor
            .Padding = New Padding(S(8), 0, 0, 0)
        End With
        dgvJobs.ColumnHeadersHeight = S(56)
        dgvJobs.RowTemplate.Height = S(35)
    End Sub

    ' Draws the coloured status badges
    Private Sub dgvJobs_CellPainting(sender As Object, e As DataGridViewCellPaintingEventArgs) Handles dgvJobs.CellPainting
        If e.RowIndex < 0 OrElse e.ColumnIndex <> colStatus.Index Then Return

        Dim status = CStr(e.Value)
        Dim back, fore As Color
        Select Case status
            Case "In Progress"
                back = Color.FromArgb(255, 241, 204) : fore = Color.FromArgb(176, 112, 0)
            Case "Done"
                back = Color.FromArgb(218, 245, 227) : fore = Color.FromArgb(30, 132, 73)
            Case Else
                back = Color.FromArgb(223, 227, 235) : fore = Color.FromArgb(58, 66, 82)
        End Select

        e.Paint(e.CellBounds, DataGridViewPaintParts.Background Or DataGridViewPaintParts.Border Or DataGridViewPaintParts.SelectionBackground)

        Dim size = TextRenderer.MeasureText(status, dgvJobs.Font)
        Dim badge As New Rectangle(e.CellBounds.X + S(8), e.CellBounds.Y + (e.CellBounds.Height - S(28)) \ 2,
                                   size.Width + S(12), S(28))
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
        Using p = RoundedPath(badge, S(6)), b As New SolidBrush(back)
            e.Graphics.FillPath(b, p)
        End Using
        TextRenderer.DrawText(e.Graphics, status, dgvJobs.Font, badge, fore,
                              TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter)
        e.Handled = True
    End Sub

    Private Sub LoadDashboardData()
        Try
            Dim dashboard = DatabaseManager.GetDashboardData()
            lblTodayCount.Text = dashboard.Tables(0).Rows(0)("TodayCount").ToString()
            lblProgressCount.Text = dashboard.Tables(1).Rows(0)("ProgressCount").ToString()
            lblDoneCount.Text = dashboard.Tables(2).Rows(0)("DoneCount").ToString()

            dgvJobs.Rows.Clear()
            currentPage = 0
            For Each job As DataRow In dashboard.Tables(3).Rows
                Dim status = NormalizeStatus(job("Status").ToString())
                dgvJobs.Rows.Add(job("JobID").ToString(), job("CustomerName").ToString(), status)
            Next
        Catch ex As Exception
            MessageBox.Show("Unable to load dashboard data: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Ui.UpdateGridPage(dgvJobs, lbl5, btnPrev, btnNext, currentPage, PageSize, "jobs")
    End Sub

    Private Sub btnPrev_Click(sender As Object, e As EventArgs) Handles btnPrev.Click
        currentPage -= 1
        Ui.UpdateGridPage(dgvJobs, lbl5, btnPrev, btnNext, currentPage, PageSize, "jobs")
    End Sub

    Private Sub btnNext_Click(sender As Object, e As EventArgs) Handles btnNext.Click
        currentPage += 1
        Ui.UpdateGridPage(dgvJobs, lbl5, btnPrev, btnNext, currentPage, PageSize, "jobs")
    End Sub

    Private Function NormalizeStatus(status As String) As String
        Select Case status
            Case "In-Progress" : Return "In Progress"
            Case "Completed" : Return "Done"
            Case Else : Return status
        End Select
    End Function

    Private Sub btnNewJobs_Click(sender As Object, e As EventArgs) Handles btnNewJobs.Click
        Ui.GoToPage(Me, New NewJobForm())
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        LoadDashboardData()
    End Sub

End Class
