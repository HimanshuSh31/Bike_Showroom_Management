Imports System.Data.OleDb
Public Class frm_Custinfo_OnBasis_Name
    Dim Mycon As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;  Data Source=" & Application.StartupPath & "\Automobile.accdb")
    Dim Mycmd As OleDbCommand
    Dim Myda As New OleDbDataAdapter
    Dim ds As New DataSet
    Private Sub frm_Custinfo_OnBasis_Name_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        If checkTextspace(TextBox1) = True Then
            MsgBox("Enter Value In Customer Name Field")
            TextBox1.Focus()
        Else
            If checktextvalue(TextBox1) = True Then
                MsgBox("Enter Text Value In Customer Name Field")
                TextBox1.Text = ""
                TextBox1.Focus()
            Else
                ds.Clear()
                Mycon.Open()
                Mycmd = New OleDbCommand("Select * from Customer_Info where Cust_Name like '" & TextBox1.Text & "%'", Mycon)
                Myda.SelectCommand = Mycmd
                Myda.Fill(ds, "Customer_Info")
                DataGridView1.DataSource = ds.Tables("Customer_Info")
                DataGridView1.Show()
                TextBox1.Text = ""
                Mycon.Close()
                Mycmd.Dispose()
            End If
        End If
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

    Private Sub TextBox1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextBox1.TextChanged

    End Sub
End Class