Imports System.Drawing.Drawing2D
Imports System.Drawing.Text
Imports System.IO

' Shared drawing and navigation code used by all the screens
Friend Module Ui

    Friend NextPage As Form

    Private Function S(c As Control, value As Integer) As Integer
        If c Is Nothing Then Return value
        Return CInt(value * c.DeviceDpi / 96.0)
    End Function

    Friend Sub GoToPage(current As Form, page As Form)
        NextPage = page
        current.Close()
    End Sub

    ' Shows the dashboard, then whichever page is chosen next
    Friend Sub RunPages()
        Dim page As Form = New MainForm()
        While page IsNot Nothing
            NextPage = Nothing
            Using page
                page.ShowDialog()
            End Using
            page = NextPage
        End While
    End Sub

    Friend Sub SetupSidebar(form As Form)
        Dim side = form.Controls("pnlSidebar")
        If side Is Nothing Then Return

        ' Tambah button Attendance kalau skrin ni belum ada
        Dim tracker = TryCast(side.Controls("btnTracker"), Button)
        Dim finance = side.Controls("btnFinance")
        If side.Controls("btnAttendance") Is Nothing AndAlso tracker IsNot Nothing AndAlso finance IsNot Nothing Then
            Dim extra As New Button With {
            .Name = "btnAttendance", .Text = "Attendance", .Size = tracker.Size,
            .Location = New Point(tracker.Left, 2 * tracker.Top - finance.Top),
            .Font = finance.Font, .TextAlign = ContentAlignment.MiddleLeft,
            .BackColor = side.BackColor, .ForeColor = Color.FromArgb(232, 235, 240),
            .FlatStyle = FlatStyle.Flat, .Cursor = Cursors.Hand}
            extra.FlatAppearance.BorderSize = 0
            side.Controls.Add(extra)
        End If

        Dim logoPath = Path.Combine(Application.StartupPath, "Resources", "logo.png")
        If File.Exists(logoPath) Then DirectCast(side.Controls("picLogo"), PictureBox).Image = Image.FromFile(logoPath)

        Dim names = {"btnDashboard", "btnJob", "btnStock", "btnFinance", "btnTracker", "btnAttendance", "btnLogout"}
        Dim icons = {&HE80A, &HE90F, &HE7B8, &HE9D2, &HE916, &HE787, &HE7E8}
        For i = 0 To names.Length - 1
            Dim btn = TryCast(side.Controls(names(i)), Button)
            If btn Is Nothing Then Continue For
            btn.Visible = CanAccessPage(names(i))
            SetIcon(btn, icons(i), btn.ForeColor)
            btn.Padding = New Padding(S(btn, 10), 0, 0, 0)
            RoundCorners(btn, 8)
            Dim target = names(i)
            AddHandler btn.Click, Sub(o, a) OpenMenu(form, target)
        Next
    End Sub

    Private Function CanAccessPage(name As String) As Boolean
        Dim employee = Session.CurrentEmployee
        If employee Is Nothing Then Return name <> "btnJob" AndAlso name <> "btnStock" AndAlso name <> "btnFinance" AndAlso name <> "btnTracker"

        Dim role = If(employee.EmployeeRole, String.Empty)
        Dim department = If(employee.EmployeeDepartment, String.Empty)
        If String.Equals(role, "Administrator", StringComparison.OrdinalIgnoreCase) Then Return True

        Dim isSupervisor = String.Equals(role, "Supervisor", StringComparison.OrdinalIgnoreCase) OrElse
                           String.Equals(role, "Assistant Supervisor", StringComparison.OrdinalIgnoreCase)

        Select Case name
            Case "btnTracker"
                Return isSupervisor OrElse role.IndexOf("HR", StringComparison.OrdinalIgnoreCase) >= 0
            Case "btnFinance"
                Return isSupervisor OrElse role.IndexOf("Finance", StringComparison.OrdinalIgnoreCase) >= 0
            Case "btnJob"
                Return isSupervisor OrElse role.IndexOf("Mechanic", StringComparison.OrdinalIgnoreCase) >= 0
            Case "btnStock"
                Return isSupervisor OrElse
                       String.Equals(department, "Inventory", StringComparison.OrdinalIgnoreCase) OrElse
                       role.IndexOf("Inventory", StringComparison.OrdinalIgnoreCase) >= 0 OrElse
                       role.IndexOf("Finance", StringComparison.OrdinalIgnoreCase) >= 0
            Case Else
                Return True
        End Select
    End Function

    Private Sub OpenMenu(current As Form, name As String)
        If Not CanAccessPage(name) Then
            MessageBox.Show("You do not have permission to access this page.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Select Case name
            Case "btnDashboard" : GoToPage(current, New MainForm())
            Case "btnJob" : GoToPage(current, New JobListForm())
            Case "btnStock" : GoToPage(current, New StockForm())
            Case "btnFinance" : GoToPage(current, New FinanceForm())
            Case "btnTracker" : GoToPage(current, New StaffTrackerForm())
            Case "btnAttendance" : GoToPage(current, New AttendanceForm())
            Case "btnLogout"
                If MessageBox.Show("Log out of the system?", "Log Out", MessageBoxButtons.YesNo,
                               MessageBoxIcon.Question) = DialogResult.Yes Then current.Close()
        End Select
    End Sub

    Friend Function Glyph(owner As Control, code As Integer, colour As Color) As Bitmap
        Dim bmp As New Bitmap(S(owner, 20), S(owner, 20))
        Using g = Graphics.FromImage(bmp),
              f As New Font("Segoe MDL2 Assets", S(owner, 17), GraphicsUnit.Pixel),
              b As New SolidBrush(colour),
              fmt As New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit
            g.DrawString(ChrW(code).ToString(), f, b, New RectangleF(0, 0, bmp.Width, bmp.Height), fmt)
        End Using
        Return bmp
    End Function

    Friend Sub SetIcon(btn As Button, code As Integer, colour As Color)
        If btn Is Nothing Then Return
        btn.Image = Glyph(btn, code, colour)
        btn.ImageAlign = If(btn.TextAlign = ContentAlignment.MiddleLeft, ContentAlignment.MiddleLeft, ContentAlignment.MiddleCenter)
        btn.TextImageRelation = TextImageRelation.ImageBeforeText
        btn.Text = " " & btn.Text
    End Sub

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

    Friend Sub RoundCorners(c As Control, radius As Integer)
        Using p = RoundedPath(New Rectangle(0, 0, c.Width, c.Height), S(c, radius))
            c.Region = New Region(p)
        End Using
    End Sub

    ' Rounded border for cards and input boxes
    Friend Sub DrawCard(panel As Panel)
        AddHandler panel.Paint,
            Sub(o, e)
                e.Graphics.Clear(panel.Parent.BackColor)
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
                Using p = RoundedPath(New Rectangle(0, 0, panel.Width - 1, panel.Height - 1), S(panel, 7)),
                      b As New SolidBrush(panel.BackColor),
                      pen As New Pen(Color.FromArgb(210, 215, 223))
                    e.Graphics.FillPath(b, p)
                    e.Graphics.DrawPath(pen, p)
                End Using
            End Sub
    End Sub

    Friend Sub UpdateGridPage(grid As DataGridView, summary As Label, previousButton As Button, nextButton As Button,
                              ByRef pageIndex As Integer, pageSize As Integer, itemLabel As String)
        Dim rowCount = grid.Rows.Cast(Of DataGridViewRow)().Count(Function(row) Not row.IsNewRow)
        Dim pageCount = Math.Max(1, CInt(Math.Ceiling(rowCount / CDbl(pageSize))))
        pageIndex = Math.Max(0, Math.Min(pageIndex, pageCount - 1))

        grid.CurrentCell = Nothing
        For Each row As DataGridViewRow In grid.Rows
            If Not row.IsNewRow Then
                row.Visible = row.Index >= pageIndex * pageSize AndAlso row.Index < Math.Min((pageIndex + 1) * pageSize, rowCount)
            End If
        Next
        grid.ClearSelection()

        Dim firstItem = If(rowCount = 0, 0, pageIndex * pageSize + 1)
        Dim lastItem = Math.Min((pageIndex + 1) * pageSize, rowCount)
        summary.Text = $"Showing {firstItem} to {lastItem} of {rowCount} {itemLabel}  •  Page {pageIndex + 1} of {pageCount}"
        previousButton.Enabled = pageIndex > 0
        nextButton.Enabled = pageIndex < pageCount - 1
    End Sub

    Friend Sub StyleGrid(grid As DataGridView, headerHeight As Integer, rowHeight As Integer, statusColumn As Integer)
        grid.RowHeadersVisible = False
        grid.AllowUserToAddRows = False
        grid.AllowUserToResizeRows = False
        grid.AllowUserToResizeColumns = False
        grid.ReadOnly = True
        grid.MultiSelect = False
        grid.ScrollBars = ScrollBars.None
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        grid.EnableHeadersVisualStyles = False
        grid.GridColor = Color.FromArgb(227, 230, 235)
        grid.ColumnHeadersHeight = S(grid, headerHeight)
        grid.RowTemplate.Height = S(grid, rowHeight)

        With grid.ColumnHeadersDefaultCellStyle
            .Font = grid.Font
            .BackColor = Color.FromArgb(242, 244, 247)
            .ForeColor = Color.FromArgb(58, 66, 82)
            .SelectionBackColor = .BackColor
            .SelectionForeColor = .ForeColor
            .Padding = New Padding(S(grid, 8), 0, 0, 0)
        End With
        With grid.DefaultCellStyle
            .Font = grid.Font
            .BackColor = Color.White
            .ForeColor = Color.FromArgb(27, 36, 48)
            .SelectionBackColor = Color.FromArgb(255, 248, 230)
            .SelectionForeColor = .ForeColor
            .Padding = New Padding(S(grid, 8), 0, 0, 0)
        End With

        If statusColumn >= 0 Then
            AddHandler grid.CellPainting, Sub(o, e) PaintBadge(grid, statusColumn, e)
        End If
    End Sub

    Private Sub PaintBadge(grid As DataGridView, column As Integer, e As DataGridViewCellPaintingEventArgs)
        If e.RowIndex < 0 OrElse e.ColumnIndex <> column Then Return

        Dim status = CStr(e.Value)
        Dim back = Color.FromArgb(223, 227, 235)
        Dim fore = Color.FromArgb(58, 66, 82)
        If status.StartsWith("Late") Then
            back = Color.FromArgb(254, 226, 226)   ' merah
            fore = Color.FromArgb(185, 28, 28)
        ElseIf status = "In Progress" OrElse status = "Low Stock" OrElse status = "On Leave" Then
            back = Color.FromArgb(255, 241, 204)   ' kuning
            fore = Color.FromArgb(176, 112, 0)
        ElseIf status = "Present" OrElse status = "Done" OrElse
       status = "Active" OrElse status = "In Stock" Then
            back = Color.FromArgb(218, 245, 227)   ' hijau
            fore = Color.FromArgb(30, 132, 73)
        ElseIf status = "Medical Leave" Then
            back = Color.FromArgb(219, 234, 254)   ' biru
            fore = Color.FromArgb(29, 78, 216)
        End If

        e.Paint(e.CellBounds, DataGridViewPaintParts.Background Or DataGridViewPaintParts.Border Or DataGridViewPaintParts.SelectionBackground)

        Dim size = TextRenderer.MeasureText(status, grid.Font)
        Dim badge As New Rectangle(e.CellBounds.X + S(grid, 8), e.CellBounds.Y + (e.CellBounds.Height - S(grid, 28)) \ 2,
                                   size.Width + S(grid, 12), S(grid, 28))
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
        Using p = RoundedPath(badge, S(grid, 6)), b As New SolidBrush(back)
            e.Graphics.FillPath(b, p)
        End Using
        TextRenderer.DrawText(e.Graphics, status, grid.Font, badge, fore,
                              TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter)
        e.Handled = True
    End Sub

End Module
