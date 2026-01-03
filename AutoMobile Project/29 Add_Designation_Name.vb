Imports System.Data.OleDb
Public Class Add_Designation_Name

    Dim Mycon As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;  Data Source=" & Application.StartupPath & "\Automobile.accdb")
    Dim Mycmd As OleDbCommand
    Dim Myda As New OleDbDataAdapter
    Dim ds As New DataSet
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click

        Mycon.Open()
        Mycmd = New OleDbCommand("insert into Emp_Designation values('" & TextBox1.Text & "')", Mycon)
        Mycmd.ExecuteNonQuery()
        MsgBox("Addition Has Completed")
        TextBox1.Text = ""
        Mycon.Close()
        Mycmd.Dispose()

        'Below Coding Denotes The Coding For Adding Employee Qualification 

        Mycon.Open()
        Mycmd = New OleDbCommand("select * from Emp_Designation", Mycon)
        Myda.SelectCommand = Mycmd
        Myda.Fill(ds, "Emp_Designation")
        frm_EnterEmployeeInfo.ComboBox1.DataSource = ds
        frm_EnterEmployeeInfo.ComboBox1.DisplayMember = "Emp_Designation.E_Designation"
        frm_EnterEmployeeInfo.ComboBox1.ValueMember = "Emp_Designation.E_Designation"
        Mycon.Close()
        Mycmd.Dispose()
    End Sub
    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Me.Close()
    End Sub

End Class