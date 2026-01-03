Imports System.Data.OleDb
Public Class frm_ShowSalInfo_OnBasis_Date
    Dim Mycon As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;  Data Source=" & Application.StartupPath & "\Automobile.accdb")
    Dim Mycmd As OleDbCommand
    Dim Myda As New OleDbDataAdapter

    Private Sub DateTimePicker1_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DateTimePicker1.ValueChanged
        Dim str As String
        Dim ds As New DataSet
        str = "select * from emp_salary_information where sal_paid_date between #" & DateTimePicker1.Value & "# and #" & DateTimePicker2.Value & "#"
        Mycon.Open()
        Mycmd = New OleDbCommand(str, Mycon)
        Myda.SelectCommand = Mycmd
        Myda.Fill(ds, "emp_salary_information")
        DataGridView1.DataSource = ds.Tables("emp_salary_information")
        DataGridView1.Show()
        Mycon.Close()
        Mycmd.Dispose()
    End Sub

    Private Sub DateTimePicker2_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DateTimePicker2.ValueChanged
        Dim str As String
        Dim ds As New DataSet
        str = "select * from emp_salary_information where sal_paid_date between #" & DateTimePicker2.Value & "# and #" & DateTimePicker1.Value & "#"
        Mycon.Open()
        Mycmd = New OleDbCommand(str, Mycon)
        Myda.SelectCommand = Mycmd
        Myda.Fill(ds, "emp_salary_information")
        DataGridView1.DataSource = ds.Tables("emp_salary_information")
        DataGridView1.Show()
        Mycon.Close()
        Mycmd.Dispose()
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Me.Close()
    End Sub
End Class