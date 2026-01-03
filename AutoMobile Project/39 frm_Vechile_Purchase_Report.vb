Imports System.Data.OleDb
Public Class frm_Vechile_Purchase_Report
    Dim Mycon As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;  Data Source=" & Application.StartupPath & "\Automobile.accdb")
    Dim Mycmd As OleDbCommand
    Dim Myda As New OleDbDataAdapter
    Dim Myrs As OleDbDataReader
    Dim ds As New DataSet
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim i As Integer
        Dim bill As String
        bill = String.Concat(TextBox1.Text, TextBox2.Text)
        Mycon.Open()
        Mycmd = New OleDbCommand("select * from Vechile_Purchase_Info where Bill_No='" & bill & "'", Mycon)
        Myrs = Mycmd.ExecuteReader()
        i = 1
        While (Myrs.Read())
            If (Myrs.Item(4) = bill) Then
                i = 2
            End If
        End While

        If i = 1 Then
            MsgBox("This bill not exist")
            TextBox1.Text = ""
            TextBox1.Focus()
        Else

            Dim str As String
            Dim Mycmd1 As OleDbCommand
            str = "select  *  from Vechile_Purchase_Info where Bill_No='" & bill & "'"
            Mycmd1 = New OleDbCommand(str, Mycon)
            Dim da As New OleDbDataAdapter(Mycmd1)
            Dim ds As New Vechile_Purchase_DataSet
            da.Fill(ds, "Vechile_Purchase_Info")
            Dim sr As New Vechile_Purchase_CrystalReport
            sr.SetDataSource(ds)
            CrystalReportViewer1.ReportSource = sr
        End If

        Mycmd.Dispose()
        Mycon.Close()
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Me.Close()
    End Sub
End Class