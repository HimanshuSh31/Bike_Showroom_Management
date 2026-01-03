Imports System.Data.OleDb
Public Class frm_Part_Purchase_Report
    Dim Mycon As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;  Data Source=" & Application.StartupPath & "\Automobile.accdb")
    Dim Mycmd As OleDbCommand
    Dim Myda As New OleDbDataAdapter
    Dim Myrs As OleDbDataReader
    Dim ds As New DataSet
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        If TextBox1.Text = "" Then
            MsgBox("Enter Some Value  In Bill No Field")
            TextBox1.Focus()
        ElseIf IsNumeric(TextBox1.Text) = False Then
            MsgBox("Enter Number Value In Bill No Field")
            TextBox1.Focus()
        Else

            Dim i As Integer
            Dim bill As String
            bill = String.Concat(TextBox1.Text, TextBox2.Text)
            Mycon.Open()
            Mycmd = New OleDbCommand("select * from Parts_Purchase_Info where Bill_No='" & bill & "'", Mycon)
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
                str = "select  *  from Parts_Purchase_Info where Bill_No='" & bill & "'"
                Mycmd1 = New OleDbCommand(str, Mycon)
                Dim da As New OleDbDataAdapter(Mycmd1)
                Dim ds As New Part_Purchase_Dataset
                da.Fill(ds, "Parts_Purchase_Info ")
                Dim sr As New Part_Purchase_CrystalReport
                sr.SetDataSource(ds)
                CrystalReportViewer1.ReportSource = sr
            End If
            Mycmd.Dispose()
            Mycon.Close()
        End If

            
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Me.Close()
    End Sub

    Private Sub CrystalReportViewer1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CrystalReportViewer1.Load

    End Sub

    Private Sub frm_Part_Purchase_Report_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub
End Class

