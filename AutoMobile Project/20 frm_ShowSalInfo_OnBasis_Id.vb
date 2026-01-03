Imports System.Data.OleDb
Public Class frm_ShowSalInfo_OnBasis_Id
    Dim Mycmd As OleDbCommand
    Dim Myda As New OleDbDataAdapter


    Private Sub frm_ShowSalInfo_OnBasis_Id_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'AutomobileDataSet1.emp_salary_information' table. You can move, or remove it, as needed.
        Me.Emp_salary_informationTableAdapter.Fill(Me.AutomobileDataSet1.emp_salary_information)
        Dim Mycon As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;  Data Source=" & Application.StartupPath & "\Automobile.accdb")
        Dim str As String
        Dim ds As New DataSet
        Mycon.Open()
        str = "select distinct(emp_id) from emp_salary_information"
        Mycmd = New OleDbCommand(str, Mycon)
        Myda.SelectCommand = Mycmd
        Myda.Fill(ds, "emp_salary_information")
        ComboBox1.DataSource = ds
        ComboBox1.DisplayMember = "emp_salary_information.emp_id"
        ComboBox1.ValueMember = "emp_salary_information.emp_id"
        Mycon.Close()
        Mycmd.Dispose()

    End Sub
    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Me.Close()
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ComboBox1.SelectedIndexChanged
        Dim Mycon As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;  Data Source=" & Application.StartupPath & "\Automobile.accdb")
        Dim ds As New DataSet
        Mycon.Open()
        Mycmd = New OleDbCommand("Select * from emp_salary_information where emp_id='" & ComboBox1.Text & "'", Mycon)
        Myda.SelectCommand = Mycmd
        Myda.Fill(ds, "emp_salary_information")
        DataGridView1.DataSource = ds.Tables("emp_salary_information")
        DataGridView1.Show()
        Mycon.Close()
        Mycmd.Dispose()
    End Sub
End Class