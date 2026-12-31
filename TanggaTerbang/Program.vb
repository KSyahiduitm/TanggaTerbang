Friend Module Program

    <STAThread()>
    Friend Sub Main()
        Application.SetHighDpiMode(HighDpiMode.SystemAware)
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)

        Try
            StartDatabase()
            Application.Run(New LoginForm())

        Catch ex As Exception
            MessageBox.Show($"Could not initialize the application database: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End Try

    End Sub

End Module
