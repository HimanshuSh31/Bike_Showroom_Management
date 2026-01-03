Imports System.Data.OleDb
Public Class frm_Show_PartsName_List

    Private Sub TextBox1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextBox1.TextChanged
        Dim i As Integer
        Dim first As String
        first = ListBox1.Items.Item(0)
        i = ListBox1.Items.IndexOf(TextBox1.Text)
        If ListBox1.Items.Contains(TextBox1.Text) Then
            ListBox1.Items.Insert(0, TextBox1.Text)
            ListBox1.Items.RemoveAt(i + 1)
        End If
    End Sub

    Private Sub frm_Show_PartsName_List_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        TextBox1.Focus()
        Dim Mycon As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;  Data Source=" & Application.StartupPath & "\Automobile.accdb")
        Dim Mycmd As OleDbCommand
        Dim Myda As New OleDbDataAdapter
        Dim ds As New DataSet
        TextBox1.Text = frm_PartPurchaseinfo.TextBox7.Text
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
    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button5.Click
        frm_Add_Parts_Name.GroupBox1.Enabled = True
        frm_Add_Parts_Name.GroupBox3.Enabled = False
        frm_Add_Parts_Name.GroupBox2.Enabled = False
        frm_Add_Parts_Name.ShowDialog()
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ComboBox1.SelectedIndexChanged
        ListBox1.Items.Clear()
        Dim Mycon As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;  Data Source=" & Application.StartupPath & "\Automobile.accdb")
        Dim Mycmd As OleDbCommand
        Dim Myda As New OleDbDataAdapter
        Dim ds As New DataSet
        Dim str, name As String
        name = ComboBox1.Text
        Mycon.Open()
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
        ListBox1.Items.Clear()
        Dim Mycon As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;  Data Source=" & Application.StartupPath & "\Automobile.accdb")
        Dim Mycmd As OleDbCommand
        Dim Myda As New OleDbDataAdapter
        Dim Myrs As OleDbDataReader
        Dim str, name1, name As String
        name = ComboBox1.Text
        name1 = ComboBox2.Text
        Mycon.Open()
        str = "select * from Parts_Name "
        Mycmd = New OleDbCommand(str, Mycon)
        Myrs = Mycmd.ExecuteReader()
        While (Myrs.Read())
            If (Myrs.Item(0) = name And Myrs.Item(1) = name1) Then
                ListBox1.Items.Add(Myrs.Item(2))
            End If
        End While
        Mycmd.Dispose()
        Mycon.Close()
    End Sub



    Private Sub frm_Show_PartsName_List_MouseEnter(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.MouseEnter
        Dim Mycon As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;  Data Source=" & Application.StartupPath & "\Automobile.accdb")
        Dim Mycmd As OleDbCommand
        Dim Myda As New OleDbDataAdapter
        Dim Myrs As OleDbDataReader
        ListBox1.Items.Clear()

        Dim str1, name1, name As String
        name = ComboBox1.Text
        name1 = ComboBox2.Text
        Mycon.Open()
        str1 = "select * from Parts_Name "
        Mycmd = New OleDbCommand(str1, Mycon)
        Myrs = Mycmd.ExecuteReader()
        While (Myrs.Read())
            If (Myrs.Item(0) = name And Myrs.Item(1) = name1) Then
                ListBox1.Items.Add(Myrs.Item(2))
            End If
        End While
        Mycmd.Dispose()
        Mycon.Close()
    End Sub
    Private Sub ListBox1_SelectedValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ListBox1.SelectedValueChanged
        frm_PartPurchaseinfo.TextBox7.Text = CStr(ListBox1.SelectedItem)
        'MsgBox(frm_PartPurchaseinfo.TextBox7.Text)
        frm_PartSalesinfo.TextBox7.Text = CStr(ListBox1.SelectedItem)
        Me.Close()
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Me.Close()
    End Sub
End Class