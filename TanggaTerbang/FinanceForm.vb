Imports System.Data
Imports System.Drawing.Printing
Imports System.IO
Imports System.Text
Imports Microsoft.Data.SqlClient

Public Class FinanceForm
    Private ReadOnly printDocument As New PrintDocument()
    Private chartValues As Integer() = {0, 0, 0, 0, 0, 0, 0, 0}

    Private Sub FinanceForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Ui.SetupSidebar(Me)
        Ui.DrawCard(pnlMonth)
        cboMonth.SelectedIndex = 0
        Ui.SetIcon(btnPdf, &HEA90, Color.FromArgb(27, 36, 48))
        Ui.SetIcon(btnExcel, &HE9F9, Color.FromArgb(27, 36, 48))
        Ui.SetIcon(btnPrint, &HE749, Color.FromArgb(27, 36, 48))
        Ui.DrawCard(pnlSales)
        pic4.Image = Ui.Glyph(Me, &HE8C7, Color.FromArgb(95, 103, 117))
        Ui.DrawCard(pnlJobs)
        pic7.Image = Ui.Glyph(Me, &HE90F, Color.FromArgb(95, 103, 117))
        Ui.DrawCard(pnlCost)
        pic10.Image = Ui.Glyph(Me, &HE8EF, Color.FromArgb(95, 103, 117))
        Ui.DrawCard(pnlTrend)
        AddHandler pnlChart.Paint, AddressOf DrawChart
        AddHandler printDocument.PrintPage, AddressOf PrintReport
        Ui.DrawCard(pnlLatest)
        Ui.StyleGrid(dgvCompleted, 44, 45, -1)
        LoadFinance()
    End Sub

    Private Sub LoadFinance()
        dgvCompleted.Rows.Clear()
        Try
            Dim monthDate = GetSelectedMonth()
            Dim monthEnd = monthDate.AddMonths(1)
            Dim sql = "SELECT COUNT(*) AS JobCount, ISNULL(SUM(Price),0) AS Sales, ISNULL(SUM(Cost),0) AS Cost " &
                      "FROM dbo.Job WHERE Status='Completed' AND EndDate >= @MonthStart AND EndDate < @MonthEnd; " &
                      "SELECT TOP 8 JobID, CustomerName, Price FROM dbo.Job " &
                      "WHERE Status='Completed' AND EndDate >= @MonthStart AND EndDate < @MonthEnd " &
                      "ORDER BY EndDate DESC, JobID DESC; " &
                      "SELECT ISNULL(DAY(EndDate),0) AS JobDay, ISNULL(SUM(Price),0) AS Sales FROM dbo.Job " &
                      "WHERE Status='Completed' AND EndDate >= @MonthStart AND EndDate < @MonthEnd GROUP BY DAY(EndDate); " &
                      "SELECT ISNULL(SUM(Price),0) AS PreviousSales FROM dbo.Job " &
                      "WHERE Status='Completed' AND EndDate >= @PreviousMonthStart AND EndDate < @MonthStart;"
            Using conn As New SqlConnection(DatabaseManager.ConnStr)
                conn.Open()
                Using cmd As New SqlCommand(sql, conn)
                    cmd.Parameters.Add("@MonthStart", SqlDbType.Date).Value = monthDate
                    cmd.Parameters.Add("@MonthEnd", SqlDbType.Date).Value = monthEnd
                    cmd.Parameters.Add("@PreviousMonthStart", SqlDbType.Date).Value = monthDate.AddMonths(-1)
                    Using reader = cmd.ExecuteReader()
                        Dim currentSales = 0D
                        If reader.Read() Then
                            currentSales = Convert.ToDecimal(reader("Sales"))
                            lblJobsValue.Text = reader("JobCount").ToString()
                            lblSalesValue.Text = "RM " & currentSales.ToString("N2")
                            lblCostValue.Text = "RM " & Convert.ToDecimal(reader("Cost")).ToString("N2")
                        End If
                        If reader.NextResult() Then
                            While reader.Read()
                                dgvCompleted.Rows.Add(reader("JobID").ToString(), reader("CustomerName").ToString(), "RM " & Convert.ToDecimal(reader("Price")).ToString("N2"))
                            End While
                        End If
                        Array.Clear(chartValues, 0, chartValues.Length)
                        If reader.NextResult() Then
                            While reader.Read()
                                Dim day = CInt(reader("JobDay"))
                                Dim bucket = Math.Min(7, (day - 1) \ 4)
                                chartValues(bucket) += CInt(Math.Min(Integer.MaxValue, Convert.ToDecimal(reader("Sales"))))
                            End While
                        End If
                        If reader.NextResult() AndAlso reader.Read() Then
                            Dim previousSales = Convert.ToDecimal(reader("PreviousSales"))
                            If previousSales = 0D Then
                                lbl6.Text = If(currentSales = 0D, "0% vs last month", "New this month")
                                lbl6.ForeColor = If(currentSales = 0D, Color.FromArgb(95, 103, 117), Color.FromArgb(30, 132, 73))
                            Else
                                Dim changePercentage = (currentSales - previousSales) / previousSales * 100D
                                lbl6.Text = changePercentage.ToString("+0.##;-0.##;0", Globalization.CultureInfo.InvariantCulture) & "% vs last month"
                                lbl6.ForeColor = If(changePercentage > 0D, Color.FromArgb(30, 132, 73),
                                                    If(changePercentage < 0D, Color.FromArgb(185, 28, 28), Color.FromArgb(95, 103, 117)))
                            End If
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Unable to load finance data: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        dgvCompleted.ClearSelection()
        pnlChart.Invalidate()
    End Sub

    Private Function GetSelectedMonth() As Date
        Dim text = If(cboMonth.SelectedItem?.ToString(), "")
        Dim parsed As Date
        If Date.TryParseExact(text, "MMMM yyyy", Globalization.CultureInfo.InvariantCulture, Globalization.DateTimeStyles.None, parsed) Then Return parsed
        Return New Date(Date.Today.Year, Date.Today.Month, 1)
    End Function

    Private Sub cboMonth_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboMonth.SelectedIndexChanged
        LoadFinance()
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        LoadFinance()
    End Sub

    Private Sub DrawChart(sender As Object, e As PaintEventArgs)
        Dim values = chartValues
        Dim g = e.Graphics
        Dim k = DeviceDpi / 96.0F
        Dim left = 46 * k, top = 15 * k, bottom = pnlChart.Height - 33 * k
        Dim slot = (pnlChart.Width - left - 16 * k) / values.Length

        Using f As New Font("Bahnschrift SemiCondensed", 10.5F),
              grid As New Pen(Color.FromArgb(218, 222, 229)),
              bar As New SolidBrush(Color.FromArgb(59, 130, 246))
            Dim maxValue = If(values.Any(Function(v) v > 0), values.Max(), 100)
            For v = 0 To 100 Step 20
                Dim y = bottom - (bottom - top) * v / 100.0F
                g.DrawLine(grid, left, y, pnlChart.Width - 10 * k, y)
                g.DrawString(v.ToString(), f, Brushes.Black, 8 * k, y - 8 * k)
            Next
            For i = 0 To values.Length - 1
                Dim h = If(maxValue = 0, 0.0F, (bottom - top) * values(i) / CSng(maxValue))
                g.FillRectangle(bar, left + slot * i + slot * 0.12F, bottom - h, slot * 0.76F, h)
                g.DrawString((i + 1).ToString(), f, Brushes.Black, left + slot * i + slot * 0.38F, bottom + 8 * k)
            Next
        End Using
    End Sub

    Private Sub btnExcel_Click(sender As Object, e As EventArgs) Handles btnExcel.Click
        Dim dialog As New SaveFileDialog With {
            .Filter = "CSV/Excel (*.csv)|*.csv",
            .FileName = "FinanceReport_" & GetSelectedMonth().ToString("yyyyMM") & ".csv"
        }
        If dialog.ShowDialog() <> DialogResult.OK Then Return

        Try
            Dim report As New StringBuilder()
            report.AppendLine("""Job ID"",""Customer"",""Price""")
            For Each row As DataGridViewRow In dgvCompleted.Rows
                If Not row.IsNewRow Then
                    report.AppendLine("""" & row.Cells(0).Value.ToString().Replace("""", """""") & """,""" & row.Cells(1).Value.ToString().Replace("""", """""") & """,""" & row.Cells(2).Value.ToString().Replace("""", """""") & """")
                End If
            Next
            File.WriteAllText(dialog.FileName, report.ToString(), New UTF8Encoding(False))
            MessageBox.Show("Finance report exported successfully.", "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Unable to export report: " & ex.Message, "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        Using dialog As New PrintDialog With {.Document = printDocument}
            If dialog.ShowDialog() = DialogResult.OK Then printDocument.Print()
        End Using
    End Sub

    Private Sub btnPdf_Click(sender As Object, e As EventArgs) Handles btnPdf.Click
        Dim dialog As New SaveFileDialog With {
            .Filter = "PDF (*.pdf)|*.pdf",
            .FileName = "FinanceReport_" & GetSelectedMonth().ToString("yyyyMM") & ".pdf"
        }
        If dialog.ShowDialog() <> DialogResult.OK Then Return

        Try
            printDocument.PrinterSettings.PrinterName = "Microsoft Print to PDF"
            printDocument.PrinterSettings.PrintToFile = True
            printDocument.PrinterSettings.PrintFileName = dialog.FileName
            printDocument.Print()
            MessageBox.Show("PDF report saved successfully.", "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Unable to save PDF: " & ex.Message, "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub PrintReport(sender As Object, e As PrintPageEventArgs)
        Dim y = 40
        Dim titleFont As New Font("Segoe UI", 16, FontStyle.Bold)
        Dim normalFont As New Font("Segoe UI", 10)
        e.Graphics.DrawString("Tangga Terbang Workshop - Finance Report", titleFont, Brushes.Black, 40, y)
        y += 45
        e.Graphics.DrawString("Month: " & GetSelectedMonth().ToString("MMMM yyyy"), normalFont, Brushes.Black, 40, y)
        y += 25
        e.Graphics.DrawString("Total Sales: " & lblSalesValue.Text, normalFont, Brushes.Black, 40, y)
        y += 22
        e.Graphics.DrawString("Jobs Completed: " & lblJobsValue.Text, normalFont, Brushes.Black, 40, y)
        y += 22
        e.Graphics.DrawString("Total Cost: " & lblCostValue.Text, normalFont, Brushes.Black, 40, y)
        y += 35

        e.Graphics.DrawString("Job ID", normalFont, Brushes.Black, 40, y)
        e.Graphics.DrawString("Customer", normalFont, Brushes.Black, 150, y)
        e.Graphics.DrawString("Price", normalFont, Brushes.Black, 430, y)
        y += 22
        For Each row As DataGridViewRow In dgvCompleted.Rows
            If Not row.IsNewRow Then
                e.Graphics.DrawString(row.Cells(0).Value?.ToString(), normalFont, Brushes.Black, 40, y)
                e.Graphics.DrawString(row.Cells(1).Value?.ToString(), normalFont, Brushes.Black, 150, y)
                e.Graphics.DrawString(row.Cells(2).Value?.ToString(), normalFont, Brushes.Black, 430, y)
                y += 22
            End If
        Next
    End Sub

End Class
