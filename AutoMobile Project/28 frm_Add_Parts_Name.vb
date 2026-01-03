Imports System.Data.OleDb
Public Class frm_Add_Parts_Name
    Dim Mycon As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;  Data Source=" & Application.StartupPath & "\Automobile.accdb")
    Dim Mycmd As OleDbCommand
    Dim Myda As New OleDbDataAdapter
    Dim Myrs As OleDbDataReader
    Dim ds As New DataSet


    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        If TextBox1.Text = "" Then
            MsgBox("Enter Some Value In Parts Name Field")
            TextBox1.Focus()
        ElseIf IsNumeric(TextBox1.Text) = True Then
            MsgBox("Enter Some Character Value In Parts Name Field")
            TextBox1.Focus()
        Else
            Dim str As String
            Str = "insert into Parts_Name values('" & ComboBox1.Text & "','" & ComboBox2.Text & "','" & TextBox1.Text & "')"
            Mycon.Open()
            Mycmd = New OleDbCommand(Str, Mycon)
            Mycmd.ExecuteNonQuery()
            MsgBox("Data Added")
            Me.TextBox1.Text = ""
            Mycon.Close()
            Mycmd.Dispose()


        

        End If
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Me.Close()
    End Sub

    Private Sub frm_Add_Parts_Name_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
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

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Me.Close()
    End Sub

    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button5.Click
        Me.Close()
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        If TextBox2.Text = "" Then
            MsgBox("Enter Some Value In Parts Name Field")
            TextBox2.Focus()
        ElseIf IsNumeric(TextBox2.Text) = True Then
            MsgBox("Enter Some Character Value In Parts Name Field")
            TextBox2.Focus()
        Else

            Dim str As String
            str = "insert into supplier_name values('" & TextBox2.Text & "')"
            Mycon.Open()
            Mycmd = New OleDbCommand(str, Mycon)
            Mycmd.ExecuteNonQuery()
            MsgBox("Data Added")
            Me.TextBox2.Text = ""
            Mycon.Close()
            Mycmd.Dispose()

            Mycon.Open()
            Mycmd = New OleDbCommand("select * from supplier_name", Mycon)
            Myda = New OleDbDataAdapter
            Myda.SelectCommand = Mycmd
            Myda.Fill(ds, "supplier_name")
            frm_PartPurchaseinfo.ComboBox1.DataSource = ds
            frm_PartPurchaseinfo.ComboBox1.DisplayMember = "supplier_name.supp_name"
            frm_PartPurchaseinfo.ComboBox1.ValueMember = "supplier_name.supp_name"
            Mycon.Close()
            Mycmd.Dispose()
        End If
    End Sub

    Private Sub Button6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button6.Click

        If TextBox3.Text = "" Then
            MsgBox("Enter Some Value In Parts Name Field")
            TextBox3.Focus()
        ElseIf IsNumeric(TextBox3.Text) = True Then
            MsgBox("Enter Some Character Value In Parts Name Field")
            TextBox3.Focus()
        Else
            Dim str As String
            str = "insert into Name_Of_Tax values('" & TextBox3.Text & "')"
            Mycon.Open()
            Mycmd = New OleDbCommand(str, Mycon)
            Mycmd.ExecuteNonQuery()
            MsgBox("Data Added")
            Me.TextBox3.Text = ""
            Mycon.Close()
            Mycmd.Dispose()

            Mycon.Open()
            Mycmd = New OleDbCommand("select * from Name_Of_Tax", Mycon)
            Myda = New OleDbDataAdapter
            Myda.SelectCommand = Mycmd
            Myda.Fill(ds, "Name_Of_Tax")
            frm_PartPurchaseinfo.ComboBox2.DataSource = ds
            frm_PartPurchaseinfo.ComboBox2.DisplayMember = "Name_Of_Tax.Name_Of_Tax"
            frm_PartPurchaseinfo.ComboBox2.ValueMember = "Name_Of_Tax.Name_Of_Tax"
            Mycon.Close()
            Mycmd.Dispose()
        End If
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ComboBox1.SelectedIndexChanged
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
End Class