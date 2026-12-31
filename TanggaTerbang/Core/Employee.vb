Public Class Employee

    ' Valid values matching CK_Employee_EmployeeStatus
    Public Const STATUS_FULL_TIME As String = "full-time"
    Public Const STATUS_PART_TIME As String = "part-time"
    Public Const STATUS_INTERN As String = "intern"
    Public Const STATUS_DISMISSED As String = "dismissed"

    Public Property EmployeeID As String
    Public Property EmployeeRole As String
    Public Property EmployeeDepartment As String
    Public Property EmployeeIC As String
    Public Property EmployeeDOB As DateTime
    Public Property EmployeeLName As String
    Public Property EmployeeFName As String
    Public Property EmployeeStartDate As DateTime
    Public Property EmployeeKPI As String
    Public Property EmployeeAddress As String
    Public Property EmployeeStatus As String = STATUS_FULL_TIME
    Public Property EmployeePhone As String
    Public Property EmployeeEmail As String

    Public Sub New()
    End Sub

End Class