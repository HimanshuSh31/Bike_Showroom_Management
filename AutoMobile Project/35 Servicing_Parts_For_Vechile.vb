Imports System.Data.OleDb
Public Class Servicing_Parts_For_Vechile
    Dim Mycon As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;  Data Source=" & Application.StartupPath & "\Automobile.accdb")
    Dim Mycmd As New OleDbCommand
    Dim pno, pamt, pqun, rpp, qun, tv As Integer
    Dim pname, pnam As String



    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim a As String
        Dim q, t, awt, awwt As Int64
        q = qun - Val(TextBox3.Text)
        t = ((q * rpp) * tv) / 100
        awt = (q * rpp) + t
        awwt = q * rpp
        pno = Val(TextBox1.Text)
        pname = TextBox2.Text
        pqun = Val(TextBox3.Text)
        pamt = Val(TextBox4.Text)
        a = frm_Servicing_Info.TextBox1.Text
        If frm_Servicing_Info.TextBox1.Text = "" Then
            MsgBox("First Enter Customer Id In Main Form(Servicing Form)")
        ElseIf IsNumeric(frm_Servicing_Info.TextBox1.Text) = False Then
            MsgBox("Enter Number Value In Customer Id Value In Main Form")
        ElseIf frm_Servicing_Info.TextBox21.Text = "" Then
            MsgBox("First Enter Servicing Bill No In Main Form(Servicing Form)")
        ElseIf IsNumeric(frm_Servicing_Info.TextBox21.Text) = False Then
            MsgBox("Enter Number Value In Servicing No Value In Main Form")
        ElseIf TextBox1.Text = "" Then
            MsgBox("Enter Value In Part Number Field")
            TextBox1.Focus()
        ElseIf IsNumeric(TextBox1.Text) = False Then
            MsgBox("Enter Number Value In Part Number Field")
            TextBox1.Focus()
        ElseIf TextBox2.Text = "" Then
            MsgBox("Enter Value In Part Name Field")
            TextBox2.Focus()
        ElseIf IsNumeric(TextBox2.Text) = True Then
            MsgBox("Enter Text Value In Part Name Field")
            TextBox2.Focus()
        ElseIf TextBox3.Text = "" Then
            MsgBox("Enter Value In Quantity Field")
            TextBox3.Focus()
        ElseIf IsNumeric(TextBox3.Text) = False Then
            MsgBox("Enter Number Value In Quantity Field")
            TextBox3.Focus()
        ElseIf TextBox4.Text = "" Then
            MsgBox("Enter Value In Part Ammount")
            TextBox4.Focus()
        ElseIf IsNumeric(TextBox4.Text) = False Then
            MsgBox("Enter Number Value In Part Ammount")
            TextBox4.Focus()
        Else
            Dim str, str1, str2, str3 As String
            Dim Mycmd1, Mycmd2, Mycmd3 As OleDbCommand
            str = "insert into Servicing_Part_Issued_Info values(" & a & " ," & Val(frm_Servicing_Info.TextBox21.Text) & "," & pno & ",'" & pname & "'," & pqun & "," & pamt & ")"
            str1 = "update Parts_Purchase_Stock set qunatity=qunatity - " & Val(TextBox3.Text) & " where  Bill_No='" & DataGridView1.CurrentRow.Cells("Bill_No").Value & "' and Order_No=" & DataGridView1.CurrentRow.Cells("Order_No").Value & " and Challen_No=" & DataGridView1.CurrentRow.Cells("Challen_No").Value & " and Serial_No=" & DataGridView1.CurrentRow.Cells("Serial_No").Value & ""
            str2 = "update Parts_Purchase_Stock set Amount_Without_Tex=" & awwt & " where  Bill_No='" & DataGridView1.CurrentRow.Cells("Bill_No").Value & "' and Order_No=" & DataGridView1.CurrentRow.Cells("Order_No").Value & " and Challen_No=" & DataGridView1.CurrentRow.Cells("Challen_No").Value & " and Serial_No=" & DataGridView1.CurrentRow.Cells("Serial_No").Value & ""
            str3 = "update Parts_Purchase_Stock set Amount_With_Tex=" & awt & " where  Bill_No='" & DataGridView1.CurrentRow.Cells("Bill_No").Value & "' and Order_No=" & DataGridView1.CurrentRow.Cells("Order_No").Value & " and Challen_No=" & DataGridView1.CurrentRow.Cells("Challen_No").Value & " and Serial_No=" & DataGridView1.CurrentRow.Cells("Serial_No").Value & ""
            Mycon.Open()
            Mycmd = New OleDbCommand(str, Mycon)
            Mycmd1 = New OleDbCommand(str1, Mycon)
            Mycmd2 = New OleDbCommand(str2, Mycon)
            Mycmd3 = New OleDbCommand(str3, Mycon)
            Mycmd.ExecuteNonQuery()
            Mycmd1.ExecuteNonQuery()
            Mycmd2.ExecuteNonQuery()
            Mycmd3.ExecuteNonQuery()
            MsgBox("Data Inserted")
            Mycon.Close()
            Mycmd.Dispose()
            TextBox1.Text = ""
            TextBox2.Text = ""
            TextBox3.Text = ""
            TextBox4.Text = ""

            Dim Mycon5 As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;  Data Source=" & Application.StartupPath & "\Automobile.accdb")
            Dim Mycmd5 As New OleDbCommand
            Dim Myda5 As New OleDbDataAdapter
            Dim ds5 As New DataSet
            Mycon5.Open()
            Mycmd5 = New OleDbCommand("select * from Parts_Purchase_Stock where Part_Categ='" & ComboBox2.Text & "' and Vechile_Name='" & ComboBox3.Text & "'", Mycon5)
            Myda5 = New OleDbDataAdapter
            Myda5.SelectCommand = Mycmd5
            Myda5.Fill(ds5, "Parts_Purchase_Stock")
            DataGridView1.DataSource = ds5.Tables("Parts_Purchase_Stock")
            Mycon5.Close()
            Mycmd5.Dispose()
        End If

       
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        TextBox1.Text = ""
        TextBox2.Text = ""
        TextBox3.Text = ""
        TextBox4.Text = ""
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Me.Close()
    End Sub

    Private Sub Servicing_Parts_For_Vechile_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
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
        ComboBox3.DataSource = ds
        ComboBox3.DisplayMember = "Bike_Name.bike_name"
        ComboBox3.ValueMember = "Bike_Name.bike_name"
        Mycmd.Dispose()
        Mycon.Close()
    End Sub

    Private Sub ComboBox3_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ComboBox3.SelectedIndexChanged
        Dim Mycon As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;  Data Source=" & Application.StartupPath & "\Automobile.accdb")
        Dim Mycmd As OleDbCommand
        Dim Myda As New OleDbDataAdapter
        Dim ds As New DataSet
        Dim str, name As String
        name = ComboBox3.Text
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
        Dim Mycon As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;  Data Source=" & Application.StartupPath & "\Automobile.accdb")
        Dim Mycmd As New OleDbCommand
        Dim Myda As New OleDbDataAdapter
        Dim ds As New DataSet
        Mycon.Open()
        Mycmd = New OleDbCommand("select * from Parts_Purchase_Stock where Part_Categ='" & ComboBox2.Text & "' and Vechile_Name='" & ComboBox3.Text & "'", Mycon)
        Myda = New OleDbDataAdapter
        Myda.SelectCommand = Mycmd
        Myda.Fill(ds, "Parts_Purchase_Stock")
        DataGridView1.DataSource = ds.Tables("Parts_Purchase_Stock")
        Mycon.Close()
        Mycmd.Dispose()
    End Sub

    Private Sub DataGridView1_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        Dim cr As DataGridViewRow

        cr = DataGridView1.CurrentRow
        If IsDBNull(cr.Cells(0).Value) = True Then
            MsgBox("There Is No Data For Selection")
        Else
            If cr.Cells(10).Value = 0 Then
                MsgBox("Part Is Not Avilable In Stock ")
            Else
                pnam = cr.Cells(8).Value
                qun = cr.Cells(10).Value
                rpp = cr.Cells(11).Value
                tv = cr.Cells(14).Value
                TextBox2.Text = CStr(cr.Cells(8).Value)
            End If
        End If
    End Sub
End Class