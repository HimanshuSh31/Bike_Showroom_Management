Imports System.Data.OleDb
Public Class frm_ShowRecord_OnBasis_Designation
  
    Dim Mycon As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;  Data Source=" & Application.StartupPath & "\Automobile.accdb")
    Dim Mycmd As OleDbCommand
    Dim Myda As OleDbDataAdapter
    Dim ds1 As New DataSet

    Private Sub frm_ShowRecord_OnBasis_Designation_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim ds As New DataSet
        Dim str As String
        Mycon.Open()
        str = "Select * from Emp_Designation "
        Mycmd = New OleDbCommand(str, Mycon)
        Myda = New OleDbDataAdapter
        Myda.SelectCommand = Mycmd
        Myda.Fill(ds, "Emp_Designation")
        ComboBox1.DataSource = ds
        ComboBox1.ValueMember = "Emp_Designation.E_Designation"
        ComboBox1.DisplayMember = "Emp_Designation.E_Designation"
        Mycon.Close()
        Mycmd.Dispose()
    End Sub
    Private Sub ComboBox1_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ComboBox1.SelectedIndexChanged
        Dim ds As New DataSet
        ds.Clear()
        'Mycon.Open()
        Mycmd = New OleDbCommand("Select * from Emp_Information where emp_designation ='" & ComboBox1.Text & "'", Mycon)
        Myda = New OleDbDataAdapter
        Myda.SelectCommand = Mycmd
        Myda.Fill(ds, "Emp_Information")
        Myda.Fill(ds1, "Emp_Information")
        DataGridView1.DataSource = ds.Tables("Emp_Information")
        DataGridView1.Show()
        Mycon.Close()
        Mycmd.Dispose()
    End Sub
    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Me.Close()
    End Sub
End Class