Imports System.Data.OleDb
Public Class Add_Emp_QualiFication

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim Mycon As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;  Data Source=" & Application.StartupPath & "\Automobile.accdb")
        Mycon.Open()
        Dim Mycmd As New OleDbCommand("insert into Employee_Qualification values('" & TextBox1.Text & "')", Mycon)
        Mycmd.ExecuteNonQuery()
        MsgBox("Name Of Qualification")
        TextBox1.Text = ""
        Mycon.Close()
        Mycmd.Dispose()

        'Below Coding Denotes The Coding For Adding Employee Qualification 

        Mycon.Open()
        Mycmd = New OleDbCommand("select * from Employee_Qualification", Mycon)
        Dim Myda As New OleDbDataAdapter
        Dim ds As New DataSet
        Myda.SelectCommand = Mycmd
        Myda.Fill(ds, "Employee_Qualification")
        frm_EnterEmployeeInfo.ComboBox2.DataSource = ds
        frm_EnterEmployeeInfo.ComboBox2.DisplayMember = "Employee_Qualification.Emp_Quali"
        frm_EnterEmployeeInfo.ComboBox2.ValueMember = "Employee_Qualification.Emp_Quali"
        Mycon.Close()
        Mycmd.Dispose()
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Me.Close()
    End Sub
End Class