' Design only: the data shown is sample data.
Public Class AttendanceForm

    Private Sub AttendanceForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Ui.SetupSidebar(Me)
        Ui.SetIcon(btnClock, &HE928, Color.FromArgb(27, 36, 48))
        Ui.RoundCorners(btnClock, 7)
        Ui.DrawCard(pnlPresent)
        pic5.Image = Ui.Glyph(Me, &HE930, Color.FromArgb(30, 142, 78))
        Ui.DrawCard(pnlLate)
        pic8.Image = Ui.Glyph(Me, &HE7BA, Color.FromArgb(212, 136, 6))
        Ui.SetIcon(btnRefresh, &HE72C, Color.FromArgb(27, 36, 48))
        Ui.DrawCard(pnlGrid)
        Ui.StyleGrid(dgvAttendance, 35, 35, 7)
        dgvAttendance.Rows.Add("ST-0042", "Ahmad Zaki", "Mechanic (Engine)", "09:12 AM", "06:00 PM", "7.8 hrs", "0.0 hrs", "Late (12m)", "Traffic congestion")
        dgvAttendance.Rows.Add("ST-0045", "Siti Nurhaliza", "Service Advisor", "08:45 AM", "06:15 PM", "8.0 hrs", "0.25 hrs", "Present", "On Time")
        dgvAttendance.Rows.Add("ST-0047", "Mohd Faiz", "Junior Technician", "08:50 AM", "08:30 PM", "8.0 hrs", "2.5 hrs", "Present", "OT: Brake Job Completed")
        dgvAttendance.Rows.Add("ST-0051", "Tan Wei Sheng", "Senior Mechanic", "08:38 AM", "08:45 PM", "8.0 hrs", "2.75 hrs", "Present", "OT: Engine Overhaul")
        dgvAttendance.Rows.Add("ST-0053", "Kumar Subramaniam", "Electrical Specialist", "--:--", "--:--", "0.0 hrs", "0.0 hrs", "Medical Leave", "MC submitted")
        dgvAttendance.Rows.Add("ST-0058", "Azlan Shah", "Apprentice", "08:52 AM", "06:00 PM", "8.0 hrs", "0.0 hrs", "Present", "On Time")
        dgvAttendance.ClearSelection()
        dgvAttendance.DefaultCellStyle.Padding = New Padding(0)
    End Sub

End Class
