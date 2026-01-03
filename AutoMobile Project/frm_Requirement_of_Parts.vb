Imports System.Data.OleDb
Public Class frm_Requirement_of_Parts
    Dim Mycon As New OleDbConnection("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=C:\Automobile.mdb")
    Dim Mycmd As New OleDbCommand
    Dim Myda As New OleDbDataAdapter
    Private Sub frm_Requirement_of_Parts_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim ds As New DataSet
        Dim str As String
        'Mycon.Open()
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
        str = "select distinct(parts_categ) from Parts_Category where bike_name='" & name & "'"
        Mycmd = New OleDbCommand(str, Mycon)
        Myda.SelectCommand = Mycmd
        Myda.Fill(ds, "Parts_Category")
        ComboBox2.DataSource = ds
        ComboBox2.DisplayMember = "Parts_Category.parts_categ"
        ComboBox2.ValueMember = "Parts_Category.parts_categ"
        Mycmd.Dispose()
        Mycon.Close()
    End Sub

    Private Sub ComboBox2_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ComboBox2.SelectedIndexChanged
        Dim ds As New DataSet
        Dim str, name1, name As String
        name = ComboBox1.Text
        name1 = ComboBox2.Text
        'Mycon.Open()
        str = "select distinct(parts_name) from Parts_Name where parts_categ='" & name1 & "' and bike_name='" & name & "'"
        Mycmd = New OleDbCommand(str, Mycon)
        Myda.SelectCommand = Mycmd
        Myda.Fill(ds, "Parts_Name")
        ComboBox3.DataSource = ds
        ComboBox3.DisplayMember = "Parts_Name.parts_name"
        ComboBox3.ValueMember = "Parts_Name.parts_name"
        Mycmd.Dispose()
        Mycon.Close()
    End Sub
End Class