Imports System.Data.OleDb
Public Class frm_ShowRecord_OnBasis_Id

    Dim Mycon As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;  Data Source=" & Application.StartupPath & "\Automobile.accdb")
    Dim Mycmd As OleDbCommand
    Dim Myda As New OleDbDataAdapter
    Dim ds As New DataSet
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        If checkTextspace(TextBox1) = True Then
            MsgBox("Enter Value In Employee Id Fied")
            TextBox1.Focus()
        Else
            If checktextvalue(TextBox1) = False Then
                MsgBox("Enter Number Value In Employee Id Field")
                TextBox1.Text = ""
                TextBox1.Focus()
            Else
                ds.Clear()
                Mycon.Open()
                Mycmd = New OleDbCommand("Select * from Emp_Information where emp_id=" & Val(TextBox1.Text) & "", Mycon)
                Myda.SelectCommand = Mycmd
                Myda.Fill(ds, "Emp_Information")
                DataGridView1.DataSource = ds.Tables("Emp_Information")
                DataGridView1.Show()
                TextBox1.Text = ""
                Mycon.Close()
                Mycmd.Dispose()
            End If
        End If
    End Sub

    Private Sub frm_ShowRecord_OnBasis_Id_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        TextBox1.Focus()
    End Sub
    Function checkTextspace(ByVal t As TextBox) As Boolean
        If t.Text = "" Then
            Return True
        Else
            Return False
        End If
    End Function
    Function checktextvalue(ByVal t As TextBox) As Boolean
        If IsNumeric(t.Text) = True Then
            Return True
        Else
            Return False
        End If
    End Function

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Me.Close()
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        TextBox1.Text = ""
        ds.Clear()
    End Sub
End Class