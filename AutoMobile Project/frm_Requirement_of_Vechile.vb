Imports System.Data.OleDb
Public Class frm_Requirement_of_Vechile
    Dim Mycon As New OleDbConnection("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=C:\Automobile.mdb")
    Dim Mycmd As New OleDbCommand
    Dim Myda As New OleDbDataAdapter

    Private Sub frm_Requirement_of_Vechile_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim ds As New DataSet
        Dim str As String
        Mycon.Open()
        str = "select * from Bike_Name"
        Mycmd = New OleDbCommand(str, Mycon)
        Myda.SelectCommand = Mycmd
        Myda.Fill(ds, "Bike_Name")
        ComboBox1.DataSource = ds
        ComboBox1.DisplayMember = "Bike_Name.bike_name"
        ComboBox1.ValueMember = "Bike_Name.bike_name"
        Mycmd.Dispose()
        Mycon.Close()
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ComboBox1.SelectedIndexChanged
        Dim ds As New DataSet
        Dim str, name As String
        name = ComboBox1.Text
        'Mycon.Open()
        str = "select distinct(bike_color) from Bike_Color where bike_name='" & name & "'"
        Mycmd = New OleDbCommand(str, Mycon)
        Myda.SelectCommand = Mycmd
        Myda.Fill(ds, "Bike_Color")
        ComboBox2.DataSource = ds
        ComboBox2.DisplayMember = "Bike_Color.bike_color"
        ComboBox2.ValueMember = "Bike_Color.bike_color"
        Mycmd.Dispose()
        Mycon.Close()
    End Sub

    Private Sub ComboBox2_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ComboBox2.SelectedIndexChanged

    End Sub
End Class