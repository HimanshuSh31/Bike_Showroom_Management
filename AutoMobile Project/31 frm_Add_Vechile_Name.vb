Imports System.Data.OleDb
Public Class frm_Add_Vechile_Name
    Dim Mycon As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;  Data Source=" & Application.StartupPath & "\Automobile.accdb")
    Dim Mycmd As OleDbCommand
    Dim Myda As New OleDbDataAdapter
    Dim Myrs As OleDbDataReader
    Dim ds As New DataSet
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

    Private Sub frm_Add_Vechile_Name_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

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

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        If TextBox1.Text = "" Then
            MsgBox("Enter Some Value In Vechile Name Field")
            TextBox1.Focus()
        ElseIf IsNumeric(TextBox1.Text) = True Then
            MsgBox("Enter Some Character Value In Vechile Name Field")
            TextBox1.Focus()
        ElseIf TextBox4.Text = "" Then
            MsgBox("Enter Some Value In Color Field")
            TextBox4.Focus()
        ElseIf IsNumeric(TextBox4.Text) = True Then
            MsgBox("Enter Some Character Value In Color Field")
            TextBox4.Focus()
        Else
            Dim Mycmd1 As OleDbCommand
            Dim str, str1 As String
            str = "insert into Bike_Name values('" & TextBox1.Text & "')"
            str1 = "insert into Bike_Color values('" & TextBox1.Text & "','" & TextBox4.Text & "')"
            Mycon.Open()
            Mycmd = New OleDbCommand(str, Mycon)
            Mycmd1 = New OleDbCommand(str1, Mycon)
            Mycmd.ExecuteNonQuery()
            Mycmd1.ExecuteNonQuery()
            MsgBox("Data Added")
            Me.TextBox1.Text = ""
            Me.TextBox4.Text = ""
            Mycon.Close()
            Mycmd.Dispose()
            Mycmd1.Dispose()

            Mycon.Open()
            Mycmd = New OleDbCommand("select * from Bike_Name", Mycon)
            Myda = New OleDbDataAdapter
            Myda.SelectCommand = Mycmd
            Myda.Fill(ds, "Bike_Name")
            frm_VechilePurchaseInfo.ComboBox5.DataSource = ds
            frm_VechilePurchaseInfo.ComboBox5.DisplayMember = "Bike_Name.bike_name"
            frm_VechilePurchaseInfo.ComboBox5.ValueMember = "Bike_Name.bike_name"
            Mycon.Close()
            Mycmd.Dispose()
        End If
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Me.Close()
    End Sub
    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button5.Click
        Me.Close()
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Me.Close()
    End Sub
End Class