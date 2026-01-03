Imports System.Data.OleDb
Public Class frm_PartSalesinfo
    Dim Mycon As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;  Data Source=" & Application.StartupPath & "\Automobile.accdb")
    Dim Mycmd As New OleDbCommand
    Dim Myda As New OleDbDataAdapter
    Dim Myrs As OleDbDataReader
    Dim ds As DataSet
    Dim tex, no1, no2, qun, rpp, tv As Int64
    Dim aname, pnam, vnam, pc As String
    Private Sub frm_PartSalesinfo_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        CheckBox1.Checked = True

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

    Private Sub RadioButton3_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RadioButton3.CheckedChanged
        If RadioButton3.Checked = True Then
            TextBox5.Text = ""
            TextBox5.Enabled = True
            TextBox5.Focus()
            TextBox2.Enabled = False
            TextBox2.Text = ""
        End If
    End Sub

    Private Sub RadioButton4_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RadioButton4.CheckedChanged
        If RadioButton4.Checked = True Then
            TextBox2.Text = ""
            TextBox2.Enabled = True
            TextBox2.Focus()
            TextBox5.Enabled = False
            TextBox5.Text = ""
        End If
    End Sub


    Private Sub TextBox9_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextBox9.TextChanged
        Dim tot As Int64
        If TextBox3.Text <> "" And TextBox12.Text <> "" Then
            tot = Val((Val(TextBox9.Text) * Val(TextBox3.Text)))
            tex = CStr((tot * Val(TextBox12.Text)) / 100)
            TextBox1.Text = CStr(tot + tex)
        ElseIf TextBox3.Text = "" Then
            TextBox1.Text = 0
        End If

    End Sub

    Private Sub TextBox3_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextBox3.TextChanged
        If TextBox3.Text = "" Then
            TextBox1.Text = ""
        End If
        If TextBox9.Text <= "0" Then
            MsgBox("Enter Valid Quantity In Quantity Field")
        End If
        If TextBox9.Text <> "" And TextBox3.Text <> "" Then
            TextBox1.Text = CStr(Val(TextBox9.Text) * Val(TextBox3.Text))
        End If
        Dim tot As Int64
        If TextBox9.Text <> "" And TextBox12.Text <> "" Then
            tot = Val((Val(TextBox9.Text) * Val(TextBox3.Text)))
            tex = CStr((tot * Val(TextBox12.Text)) / 100)
            TextBox1.Text = CStr(tot + tex)
        End If
    End Sub

    Private Sub TextBox12_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextBox12.TextChanged
        Dim tot As Int64
        If TextBox9.Text <> "" And TextBox3.Text <> "" Then
            tot = Val(Val(TextBox9.Text) * Val(TextBox3.Text))
            tex = Val(tot * Val(TextBox12.Text) / 100)
            TextBox1.Text = CStr(tot + tex)
        End If
    End Sub
    Private Sub TextBox7_MouseClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs)
        Dim myfrm
        myfrm = New frm_Show_PartsName_List
        myfrm.showdialog()
    End Sub
    Private Sub CheckBox1_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckBox1.CheckedChanged
        If CheckBox1.Checked = True Then
            TextBox11.Enabled = False
            TextBox11.Focus()
            aname = "No Data"
        Else
            TextBox11.Enabled = True
            TextBox11.Focus()
        End If
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Dim bill, str, str1, str2, str3, ptype As String
        Dim q, t, awt, awwt As Int64
        q = qun - Val(TextBox9.Text)
        t = ((q * rpp) * tv) / 100
        awt = (q * rpp) + t
        awwt = q * rpp
        bill = String.Concat(TextBox4.Text, TextBox8.Text)
        If RadioButton3.Checked = True And RadioButton4.Checked = False Then
            no1 = Val(TextBox5.Text)
            no2 = 0
        Else
            no2 = Val(TextBox2.Text)
            no1 = 0
        End If
        If RadioButton8.Checked = True Then
            ptype = "Cash"
        Else
            ptype = "Credit"
        End If

        If RadioButton3.Checked = True Then
            If TextBox5.Text = "" Then
                MsgBox("Enter Some Value In Order No Field")
                TextBox5.Focus()
            ElseIf IsNumeric(TextBox5.Text) = False Then
                MsgBox("Enter Some Number Value In Order No Field")
                TextBox5.Focus()
            End If
        End If
        If RadioButton4.Checked = True Then
            If TextBox2.Text = "" Then
                MsgBox("Enter Some Value In Challen No Field")
                TextBox2.Focus()
            ElseIf IsNumeric(TextBox2.Text) = False Then
                MsgBox("Enter Some Number Value In Challen No Field")
                TextBox2.Focus()
            End If
        End If

        If CheckBox1.Checked = True Then
            If TextBox11.Text = "" Then
                MsgBox("Enter Some Value In Agent Name Field")
                TextBox11.Focus()
            ElseIf IsNumeric(TextBox11.Text) = True Then
                MsgBox("Enter Number Value In Agent Name Field")
                TextBox11.Focus()
            End If
        End If

        If TextBox4.Text = "" Then
            MsgBox("Enter Some Value In Bill No Field")
            TextBox4.Focus()
        ElseIf IsNumeric(TextBox4.Text) = False Then
            MsgBox("Enter Some Number Value In Bill No Field")
            TextBox4.Focus()
        ElseIf RichTextBox2.Text = "" Then
            MsgBox("Enter Some Value In Address Field")
            RichTextBox2.Focus()
        ElseIf TextBox6.Text = "" Then
            MsgBox("Enter Some Value In Serial No Field")
            TextBox6.Focus()
        ElseIf IsNumeric(TextBox6.Text) = False Then
            MsgBox("Enter Some Number Value In Serial No Field")
            TextBox6.Focus()
        ElseIf TextBox12.Text = "" Then
            MsgBox("Enter Some Value In Sales Tex Field")
            TextBox12.Focus()
        ElseIf IsNumeric(TextBox12.Text) = False Then
            MsgBox("Enter Some Number Value In Sales Tex Field")
            TextBox12.Focus()
        ElseIf TextBox9.Text = "" Then
            MsgBox("Enter Some Value In Quantity Field")
            TextBox9.Focus()
        ElseIf IsNumeric(TextBox9.Text) = False Then
            MsgBox("Enter Some Number Value In Quantity Field")
            TextBox9.Focus()
        ElseIf TextBox3.Text = "" Then
            MsgBox("Enter Some Value In Rate Per Field")
            TextBox3.Focus()
        ElseIf IsNumeric(TextBox3.Text) = False Then
            MsgBox("Enter Some Number Value In Rate Per Field")
            TextBox3.Focus()
        Else
            Dim Mycmd1, Mycmd3, Mycmd4 As OleDbCommand
            Mycon.Open()
            str = "insert into Parts_Sales_info values(#" & DateTimePicker2.Value & "#,'" & TextBox10.Text & "','" & bill & "','" & RichTextBox2.Text & "'," & no1 & "," & no2 & ",'" & ptype & "'," & Val(TextBox6.Text) & ",'" & pnam & "','" & ComboBox1.Text & "'," & Val(TextBox12.Text) & "," & Val(TextBox9.Text) & "," & Val(TextBox3.Text) & "," & Val(TextBox1.Text) & ")"
            str1 = "update Parts_Purchase_Stock set qunatity=qunatity - " & Val(TextBox9.Text) & " where  Bill_No='" & DataGridView1.CurrentRow.Cells("Bill_No").Value & "' and Order_No=" & DataGridView1.CurrentRow.Cells("Order_No").Value & " and Challen_No=" & DataGridView1.CurrentRow.Cells("Challen_No").Value & " and Serial_No=" & DataGridView1.CurrentRow.Cells("Serial_No").Value & ""
            str2 = "update Parts_Purchase_Stock set Amount_Without_Tex=" & awwt & " where  Bill_No='" & DataGridView1.CurrentRow.Cells("Bill_No").Value & "' and Order_No=" & DataGridView1.CurrentRow.Cells("Order_No").Value & " and Challen_No=" & DataGridView1.CurrentRow.Cells("Challen_No").Value & " and Serial_No=" & DataGridView1.CurrentRow.Cells("Serial_No").Value & ""
            str3 = "update Parts_Purchase_Stock set Amount_With_Tex=" & awt & " where  Bill_No='" & DataGridView1.CurrentRow.Cells("Bill_No").Value & "' and Order_No=" & DataGridView1.CurrentRow.Cells("Order_No").Value & " and Challen_No=" & DataGridView1.CurrentRow.Cells("Challen_No").Value & " and Serial_No=" & DataGridView1.CurrentRow.Cells("Serial_No").Value & ""
            Mycmd = New OleDbCommand(str, Mycon)
            Mycmd1 = New OleDbCommand(str1, Mycon)
            Mycmd3 = New OleDbCommand(str2, Mycon)
            Mycmd4 = New OleDbCommand(str3, Mycon)
            Mycmd.ExecuteNonQuery()
            Mycmd1.ExecuteNonQuery()
            Mycmd3.ExecuteNonQuery()
            Mycmd4.ExecuteNonQuery()
            MsgBox("Data Enterd")
            Mycmd.Dispose()
            Mycon.Close()
            TextBox6.Text = ""
            TextBox12.Text = ""
            TextBox11.Text = ""
            TextBox9.Text = ""


            Dim Mycon1 As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;  Data Source=" & Application.StartupPath & "\Automobile.accdb")
            Dim Mycmd2 As New OleDbCommand
            Dim Myda1 As New OleDbDataAdapter
            Dim ds1 As New DataSet
            Mycon1.Open()
            Mycmd2 = New OleDbCommand("select * from Parts_Purchase_Stock where Vechile_Name='" & ComboBox3.Text & "' and Part_Categ='" & ComboBox2.Text & "'", Mycon1)
            Myda1 = New OleDbDataAdapter
            Myda1.SelectCommand = Mycmd2
            Myda1.Fill(ds1, "Parts_Purchase_Stock")
            DataGridView1.DataSource = ds1.Tables("Part_Purchase_Stock")
            Mycon1.Close()
            Mycmd2.Dispose()
        End If

    End Sub

    Private Sub TextBox5_CursorChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBox5.CursorChanged
      
    End Sub
    Private Sub TextBox2_CursorChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBox2.CursorChanged
       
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

    Private Sub DataGridView1_CellClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        Dim cr As DataGridViewRow
        cr = DataGridView1.CurrentRow
        If IsDBNull(cr.Cells(0).Value) = True Then
            MsgBox("There Is No Data For Selection")
        Else
            vnam = cr.Cells(6).Value
            pc = cr.Cells(7).Value
            pnam = cr.Cells(8).Value
            qun = cr.Cells(10).Value
            rpp = cr.Cells(11).Value
            tv = cr.Cells(14).Value
            Dim Mycon As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;  Data Source=" & Application.StartupPath & "\Automobile.accdb")
            Dim Mycmd As New OleDbCommand
            Dim Myda As New OleDbDataAdapter
            Dim Myrs As OleDbDataReader
            Dim str1 As String
            Mycon.Open()
            str1 = "select sum(qunatity) from Parts_Purchase_Stock where Vechile_Name='" & vnam & "' and Part_Categ='" & pc & "' and Parts_Name='" & pnam & "'"
            Mycmd = New OleDbCommand(str1, Mycon)
            Myrs = Mycmd.ExecuteReader()
            While (Myrs.Read())
                TextBox7.Text = Myrs.Item(0)
            End While
            Mycon.Close()
            Mycmd.Dispose()
        End If

    End Sub
    Private Sub TextBox5_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBox5.LostFocus
        Dim Mycon As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;  Data Source=" & Application.StartupPath & "\Automobile.accdb")
        Dim Mycmd As New OleDbCommand
        Dim Myda As New OleDbDataAdapter
        Dim Myrs As OleDbDataReader
        Dim str1 As String
        Dim bill1 As String
        Dim n As Integer
        n = 0
        bill1 = String.Concat(TextBox3.Text, TextBox4.Text)
        Mycon.Open()
        str1 = "select * from Parts_Sales_Info where Bill_No='" & bill1 & "'"
        Mycmd = New OleDbCommand(str1, Mycon)
        Myrs = Mycmd.ExecuteReader()
        While (Myrs.Read())
            If (Myrs.Item(4) = Val(TextBox5.Text)) Then
                n = n + 1
            End If
        End While
        If TextBox5.Text = "" Then
        Else
            If n > "0" Then
                MsgBox("This No Has Used")
                TextBox5.Text = ""
                TextBox5.Focus()
            End If
        End If
        Mycon.Close()
        Mycmd.Dispose()
    End Sub

    Private Sub TextBox4_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBox4.LostFocus
        Dim Mycon As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;  Data Source=" & Application.StartupPath & "\Automobile.accdb")
        Dim Mycmd As New OleDbCommand
        Dim Myda As New OleDbDataAdapter
        Dim Myrs As OleDbDataReader
        Dim str1 As String
        Dim bill1 As String
        Dim n As Integer
        n = 0
        bill1 = String.Concat(TextBox4.Text, TextBox8.Text)
        Mycon.Open()
        str1 = "select * from Parts_Sales_info"
        Mycmd = New OleDbCommand(str1, Mycon)
        Myrs = Mycmd.ExecuteReader()
        While (Myrs.Read())
            If (Myrs.Item(2) = bill1) Then
                n = n + 1
            End If
        End While
        If n > "0" Then
            MsgBox("This No Is Used")
            TextBox4.Text = ""
            TextBox4.Focus()
        End If
        Mycon.Close()
        Mycmd.Dispose()
    End Sub

    Private Sub TextBox6_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBox6.LostFocus
        If RadioButton3.Checked = True Then
            Dim Mycon As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;  Data Source=" & Application.StartupPath & "\Automobile.accdb")
            Dim Mycmd As New OleDbCommand
            Dim Myda As New OleDbDataAdapter
            Dim Myrs As OleDbDataReader
            Dim str1 As String
            Dim bill1 As String
            Dim n As Integer
            n = 0
            bill1 = String.Concat(TextBox3.Text, TextBox4.Text)
            Mycon.Open()
            str1 = "select * from Parts_Sales_Info where Bill_No='" & bill1 & "' and Order_No=" & no1 & ""
            Mycmd = New OleDbCommand(str1, Mycon)
            Myrs = Mycmd.ExecuteReader()
            While (Myrs.Read())
                If (Myrs.Item(7) = Val(TextBox6.Text)) Then
                    n = n + 1
                End If
            End While
            If n > "0" Then
                MsgBox("This No Has Used")
                TextBox6.Text = ""
                TextBox6.Focus()
            End If
            Mycon.Close()
            Mycmd.Dispose()
        End If

        If RadioButton4.Checked = True Then
            Dim Mycon As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;  Data Source=" & Application.StartupPath & "\Automobile.accdb")
            Dim Mycmd As New OleDbCommand
            Dim Myda As New OleDbDataAdapter
            Dim Myrs As OleDbDataReader
            Dim str1 As String
            Dim bill1 As String
            Dim n As Integer
            n = 0
            bill1 = String.Concat(TextBox3.Text, TextBox4.Text)
            Mycon.Open()
            str1 = "select * from Parts_Sales_Info where Bill_No='" & bill1 & "' and Challen_No=" & no2 & ""
            Mycmd = New OleDbCommand(str1, Mycon)
            Myrs = Mycmd.ExecuteReader()
            While (Myrs.Read())
                If (Myrs.Item(8) = Val(TextBox6.Text)) Then
                    n = n + 1
                End If
            End While
            If n > "0" Then
                MsgBox("This No Has Used")
                TextBox6.Text = ""
                TextBox6.Focus()
            End If
            Mycon.Close()
            Mycmd.Dispose()
        End If
    End Sub

   

    Private Sub TextBox2_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBox2.LostFocus
        Dim Mycon As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;  Data Source=" & Application.StartupPath & "\Automobile.accdb")
        Dim Mycmd As New OleDbCommand
        Dim Myda As New OleDbDataAdapter
        Dim Myrs As OleDbDataReader
        Dim str1 As String
        Dim bill1 As String
        Dim n As Integer
        n = 0
        bill1 = String.Concat(TextBox3.Text, TextBox4.Text)
        Mycon.Open()
        str1 = "select * from Parts_Sales_Info where Bill_No='" & bill1 & "'"
        Mycmd = New OleDbCommand(str1, Mycon)
        Myrs = Mycmd.ExecuteReader()
        While (Myrs.Read())
            If (Myrs.Item(5) = Val(TextBox2.Text)) Then
                n = n + 1
            End If
        End While
        If TextBox2.Text = "" Then
        Else
            If n > "0" Then
                MsgBox("This No Has Used")
                TextBox2.Text = ""
                TextBox2.Focus()
            End If
        End If
        Mycon.Close()
        Mycmd.Dispose()
    End Sub

    Private Sub TextBox6_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextBox6.TextChanged

    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        Me.Close()
    End Sub

    Private Sub Label11_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Label11.Click

    End Sub
End Class