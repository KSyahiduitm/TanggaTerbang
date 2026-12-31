SET NOCOUNT ON;

INSERT INTO [dbo].[Employee] (
	[EmployeeID], [EmployeeRole], [EmployeeDepartment], [EmployeeIC], [EmployeeDOB],
	[EmployeeLName], [EmployeeFName], [EmployeeStartDate], [EmployeeKPI],
	[EmployeeAddress], [EmployeeStatus], [EmployeePhone], [EmployeeEmail]
)
VALUES (
	'ADMIN0001', 'Administrator', 'Management', '000000-00-0000', '1990-01-01',
	'Admin', 'System', '2026-01-01', NULL,
	NULL, 'full-time', '0000000000', 'admin@tanggaterbang.local'
);

INSERT INTO [dbo].[EmployeeAuth] ([EmployeeID], [Username], [Password])
VALUES (
	'ADMIN0001',
	'admin',
	CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 'admin123'), 2)
);
