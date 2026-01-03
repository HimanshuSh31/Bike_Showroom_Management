Imports System.Data.OleDb
Public Class ColorUpdate
    Private Sub Label1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Label1.Click
    End Sub

    Private Sub ColorUpdate_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim r, c As Integer
        myconnection()
        ComboBox1.Items.Clear()
        ComboBox1.Items.Add("Select")
        con.Open()
        Dim da As New DataTable()
        Dim connectionString As String = "Provider=Microsoft.ACE.OLEDB.12.0;  Data Source=" & Application.StartupPath & "\Automobile.accdb"
        Dim sqlString As String = "Select Distinct(bike_name) from Bike_Color" ' where activestate='Yes'"
        Dim dataAdapt As New OleDb.OleDbDataAdapter(sqlString, connectionString)
        dataAdapt.Fill(da)
        dataAdapt.Dispose()
        For r = 1 To da.Rows.Count
            For c = 1 To da.Columns.Count
                ComboBox1.Items.Add(da(r - 1)(c - 1))
            Next c
        Next r
        con.Close()
        ComboBox1.SelectedIndex = 0

    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim A, B As String
        A = ComboBox1.SelectedItem
        B = TextBox1.Text
        If ComboBox1.SelectedItem = "Select" Then
            MessageBox.Show("Please select bike Name !")
        ElseIf TextBox1.Text = "" Then
            MessageBox.Show("Please Enter Colour !")
        Else
            con.Open()
            cmd.CommandText = "insert into Bike_Color values('" & A & "', '" & B & "')"
            cmd.ExecuteNonQuery()
            MessageBox.Show("Colour Added Sucessfully !")
            con.Close()
        End If
        

    End Sub


   
    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Me.Close()
    End Sub
End Class