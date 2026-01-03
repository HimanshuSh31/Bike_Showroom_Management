Imports System.Data.OleDb
Public Class frm_VechileSalesinfo
    Dim Mycon As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;  Data Source=" & Application.StartupPath & "\Automobile.accdb")
    Dim Mycmd As New OleDbCommand
    Dim Myda As New OleDbDataAdapter
    Dim Myrs As OleDbDataReader
    Dim ds As New DataSet
    Dim tex, qun, no1, no2, rpv, tv As Int64
    Dim vname, mode, col, chk1, chk2, chk3 As String
    Private Sub frm_VechileSalesinfo_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        TextBox1.Enabled = False
        TextBox3.Enabled = False
        TextBox16.Enabled = False

        Mycon.Open()
        Mycmd = New OleDbCommand("select * from Bike_Name", Mycon)
        Myda = New OleDbDataAdapter
        Myda.SelectCommand = Mycmd
        Myda.Fill(ds, "Bike_Name")
        ComboBox3.DataSource = ds
        ComboBox3.DisplayMember = "Bike_Name.bike_name"
        ComboBox3.ValueMember = "Bike_Name.bike_name"
        Mycon.Close()
        Mycmd.Dispose()
    End Sub

    Private Sub ComboBox3_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles ComboBox3.MouseClick
       
    End Sub
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        frm_Add_Vechile_Name.GroupBox1.Enabled = True
        frm_Add_Vechile_Name.GroupBox3.Enabled = False
        frm_Add_Vechile_Name.GroupBox2.Enabled = False
        frm_Add_Vechile_Name.ShowDialog()
    End Sub

    Private Sub TextBox13_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextBox13.TextChanged
        Dim tot As Int64
        If TextBox19.Text <> "" And TextBox22.Text <> "" Then
            tot = Val(Val(TextBox19.Text) * Val(TextBox22.Text))
            tex = Val(tot * Val(TextBox13.Text) / 100)
            TextBox21.Text = CStr(tot + tex)
        End If
    End Sub

    Private Sub TextBox19_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextBox19.TextChanged
        Dim tot As Int64
        If TextBox13.Text <> "" And TextBox22.Text <> "" Then
            tot = Val((Val(TextBox19.Text) * Val(TextBox22.Text)))
            tex = CStr((tot * Val(TextBox13.Text)) / 100)
            TextBox21.Text = CStr(tot + tex)
        ElseIf TextBox22.Text = "" Then
            TextBox21.Text = 0
        End If
    End Sub

    Private Sub TextBox22_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextBox22.TextChanged
        If TextBox22.Text = "" Then
            TextBox21.Text = ""
        End If
        If TextBox19.Text <= "0" Then
            MsgBox("Enter Valid Quantity In Quantity Field")
        End If
        If TextBox19.Text <> "" And TextBox22.Text <> "" Then
            TextBox21.Text = CStr(Val(TextBox19.Text) * Val(TextBox22.Text))
        End If
        Dim tot As Int64
        If TextBox19.Text <> "" And TextBox13.Text <> "" Then
            tot = Val((Val(TextBox19.Text) * Val(TextBox22.Text)))
            tex = CStr((tot * Val(TextBox13.Text)) / 100)
            TextBox21.Text = CStr(tot + tex)
        End If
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

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Dim bill, str, str1, str2, str3, ptype As String
        Dim q, t, awt, awwt As Int64
        q = qun - Val(TextBox19.Text)
        t = ((q * rpv) * tv) / 100
        awt = (q * tv) + t
        awwt = q * rpv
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
                MsgBox("Enter Number Value In Order No Field")
                TextBox5.Focus()
            End If
        End If

        If RadioButton4.Checked = True Then
            If TextBox2.Text = "" Then
                MsgBox("Enter Some Value In Challen No Field")
                TextBox2.Focus()
            ElseIf IsNumeric(TextBox2.Text) = False Then
                MsgBox("Enter Number Value In Challen No Field")
                TextBox2.Focus()
            End If
        End If

        If CheckBox2.Checked = True Then
            If TextBox16.Text = "" Then
                MsgBox("Enter Some Value In Financer Field")
                TextBox16.Focus()
            ElseIf IsNumeric(TextBox16.Text) = True Then
                MsgBox("Enter Number Value In Financer Field")
                TextBox16.Focus()
            End If
        End If
        If CheckBox1.Checked = True Then
            If TextBox1.Text = "" Then
                MsgBox("Enter Some Value In Salesmen Field")
                TextBox1.Focus()
            ElseIf IsNumeric(TextBox1.Text) = True Then
                MsgBox("Enter Number Value In Salesmen Field")
                TextBox1.Focus()
            End If
        End If
        If CheckBox3.Checked = True Then
            If TextBox3.Text = "" Then
                MsgBox("Enter Some Value In Agent Field")
                TextBox3.Focus()
            ElseIf IsNumeric(TextBox3.Text) = True Then
                MsgBox("Enter Character Value In Agent Field")
                TextBox3.Focus()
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
        ElseIf TextBox14.Text = "" Then
            MsgBox("Enter Some Value In Serial No Field")
            TextBox14.Focus()
        ElseIf IsNumeric(TextBox14.Text) = False Then
            MsgBox("Enter Some Number Value In Serial No Field")
            TextBox14.Focus()
        ElseIf TextBox17.Text = "" Then
            MsgBox("Enter Some Value In Key No Field")
            TextBox17.Focus()
        ElseIf IsNumeric(TextBox17.Text) = False Then
            MsgBox("Enter Some Number Value In Key No Field")
            TextBox17.Focus()
        ElseIf TextBox18.Text = "" Then
            MsgBox("Enter Some Value In chasis No Field")
            TextBox18.Focus()
        ElseIf IsNumeric(TextBox18.Text) = False Then
            MsgBox("Enter Some Number Value In Chasis No Field")
            TextBox18.Focus()
        ElseIf TextBox20.Text = "" Then
            MsgBox("Enter Some Value In Engine` No Field")
            TextBox20.Focus()
        ElseIf IsNumeric(TextBox20.Text) = False Then
            MsgBox("Enter Some Number Value In Engine No Field")
            TextBox20.Focus()
        ElseIf TextBox13.Text = "" Then
            MsgBox("Enter Some Value In Engine` No Field")
            TextBox13.Focus()
        ElseIf IsNumeric(TextBox13.Text) = False Then
            MsgBox("Enter Some Number Value In Engine No Field")
            TextBox13.Focus()
        ElseIf TextBox19.Text = "" Then
            MsgBox("Enter Some Value In Engine` No Field")
            TextBox19.Focus()
        ElseIf IsNumeric(TextBox19.Text) = False Then
            MsgBox("Enter Some Number Value In Engine No Field")
            TextBox19.Focus()

        Else
            Dim Mycmd1, Mycmd4, Mycmd3 As OleDbCommand
            Mycon.Open()
            str = "insert into Vechile_Sales_info values(#" & DateTimePicker2.Value & "#,'" & TextBox10.Text & "','" & bill & "','" & RichTextBox2.Text & "'," & no1 & "," & no2 & ",'" & ptype & "'," & Val(TextBox14.Text) & ",'" & ComboBox3.Text & "','" & mode & "','" & col & "'," & Val(TextBox20.Text) & "," & Val(TextBox18.Text) & "," & Val(TextBox17.Text) & ",'" & ComboBox2.Text & "'," & Val(TextBox13.Text) & ",'" & chk1 & "','" & chk2 & "','" & chk3 & "'," & Val(TextBox19.Text) & "," & Val(TextBox22.Text) & "," & Val(TextBox21.Text) & ")"
            str1 = "update Vechile_Purchase_Stock set quantity=quantity - " & Val(TextBox19.Text) & " where Bill_No='" & DataGridView1.CurrentRow.Cells("Bill_No").Value & "' and Order_No=" & DataGridView1.CurrentRow.Cells("Order_No").Value & " and Challen_No=" & DataGridView1.CurrentRow.Cells("Challen_No").Value & "and Serial_No=" & DataGridView1.CurrentRow.Cells("Serial_No").Value & ""
            str2 = "update Vechile_Purchase_Stock set Amount_Without_Tex=" & awwt & " where Bill_No='" & DataGridView1.CurrentRow.Cells("Bill_No").Value & "' and Order_No=" & DataGridView1.CurrentRow.Cells("Order_No").Value & " and Challen_No=" & DataGridView1.CurrentRow.Cells("Challen_No").Value & "and Serial_No=" & DataGridView1.CurrentRow.Cells("Serial_No").Value & ""
            str3 = "update Vechile_Purchase_Stock set Amount_With_Tex=" & awt & " where Bill_No='" & DataGridView1.CurrentRow.Cells("Bill_No").Value & "' and Order_No=" & DataGridView1.CurrentRow.Cells("Order_No").Value & " and Challen_No=" & DataGridView1.CurrentRow.Cells("Challen_No").Value & "and Serial_No=" & DataGridView1.CurrentRow.Cells("Serial_No").Value & ""
            Mycmd = New OleDbCommand(str, Mycon)
            Mycmd1 = New OleDbCommand(str1, Mycon)
            Mycmd4 = New OleDbCommand(str2, Mycon)
            Mycmd3 = New OleDbCommand(str3, Mycon)
            Mycmd.ExecuteNonQuery()
            Mycmd1.ExecuteNonQuery()
            Mycmd4.ExecuteNonQuery()
            Mycmd3.ExecuteNonQuery()
            MsgBox("Data Enterd")
            Mycmd.Dispose()
            Mycmd1.Dispose()
            Mycmd3.Dispose()
            Mycmd4.Dispose()
            Mycon.Close()
            TextBox14.Text = ""
            TextBox17.Text = ""
            TextBox18.Text = ""
            TextBox20.Text = ""
            TextBox13.Text = ""
            TextBox19.Text = ""
            TextBox16.Text = ""
            TextBox1.Text = ""
            TextBox3.Text = ""
        End If



        Dim Mycon1 As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;  Data Source=" & Application.StartupPath & "\Automobile.accdb")
        Dim Mycmd2 As New OleDbCommand
        Dim Myda1 As New OleDbDataAdapter
        Dim ds1 As New DataSet
        Mycon1.Open()
        Mycmd2 = New OleDbCommand("select * from Vechile_Purchase_Stock where Vechiles_Name='" & ComboBox3.Text & "'", Mycon1)
        Myda1 = New OleDbDataAdapter
        Myda1.SelectCommand = Mycmd2
        Myda1.Fill(ds1, "Vechile_Purchase_Stock")
        DataGridView1.DataSource = ds1.Tables("Vechile_Purchase_Stock")
        Mycon1.Close()
        Mycmd2.Dispose()

    End Sub
    Private Sub DataGridView1_CellMouseClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellMouseEventArgs)
       
    End Sub

    Private Sub CheckBox2_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckBox2.CheckedChanged
        If CheckBox2.Checked = False Then
            TextBox16.Enabled = False
            TextBox16.Text = ""
            chk1 = "No Data"
        Else
            TextBox16.Enabled = True
            TextBox16.Focus()
            chk1 = TextBox16.Text
        End If
    End Sub

    Private Sub CheckBox1_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckBox1.CheckedChanged
        If CheckBox1.Checked = False Then
            TextBox1.Enabled = False
            TextBox1.Text = ""
            chk2 = "No Data"
        Else
            TextBox1.Enabled = True
            TextBox1.Focus()
            chk2 = TextBox1.Text
        End If
    End Sub

    Private Sub CheckBox3_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckBox3.CheckedChanged
        If CheckBox3.Checked = False Then
            TextBox3.Enabled = False
            TextBox3.Text = ""
            chk3 = "No Data"
        Else
            TextBox3.Enabled = True
            TextBox3.Focus()
            chk3 = TextBox3.Text
        End If
    End Sub
    Private Sub DataGridView1_CellClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        Dim cr As DataGridViewRow
        cr = DataGridView1.CurrentRow
        If IsDBNull(cr.Cells(0).Value) = True Then
            MsgBox("There Is No Data For Selection")
        Else
            vname = cr.Cells(6).Value
            mode = cr.Cells(8).Value
            col = cr.Cells(7).Value
            qun = cr.Cells(10).Value
            rpv = cr.Cells(11).Value
            tv = cr.Cells(14).Value
            Dim Mycon As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;  Data Source=" & Application.StartupPath & "\Automobile.accdb")
            Dim Mycmd As New OleDbCommand
            Dim Myda As New OleDbDataAdapter
            Dim Myrs As OleDbDataReader
            Dim str1 As String
            Mycon.Open()
            str1 = "select sum(quantity) from Vechile_Purchase_Stock where Vechiles_Name='" & vname & "' and Model='" & mode & "' and Color='" & col & "'"
            Mycmd = New OleDbCommand(str1, Mycon)
            Myrs = Mycmd.ExecuteReader()
            While (Myrs.Read())
                TextBox6.Text = Myrs.Item(0)
            End While
            Mycon.Close()
            Mycmd.Dispose()
        End If

    End Sub

    Private Sub ComboBox3_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ComboBox3.SelectedIndexChanged
        Dim Mycon As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;  Data Source=" & Application.StartupPath & "\Automobile.accdb")
        Dim Mycmd As New OleDbCommand
        Dim Myda As New OleDbDataAdapter
        Dim ds As New DataSet
        Mycon.Open()
        Mycmd = New OleDbCommand("select * from Vechile_Purchase_Stock where Vechiles_Name='" & ComboBox3.Text & "'", Mycon)
        Myda = New OleDbDataAdapter
        Myda.SelectCommand = Mycmd
        Myda.Fill(ds, "Vechile_Purchase_Stock")
        DataGridView1.DataSource = ds.Tables("Vechile_Purchase_Stock")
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
        str1 = "select * from Vechile_Sales_info"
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


    Private Sub TextBox5_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBox5.LostFocus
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
        str1 = "select * from Vechile_Sales_Info where Bill_No='" & bill1 & "'"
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
        str1 = "select * from Vechile_Sales_Info where Bill_No='" & bill1 & "'"
        Mycmd = New OleDbCommand(str1, Mycon)
        Myrs = Mycmd.ExecuteReader()
        While (Myrs.Read())
            If (Myrs.Item(5) = TextBox2.Text) Then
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


    Private Sub TextBox14_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBox14.LostFocus
        If RadioButton3.Checked = True Then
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
            str1 = "select * from Vechile_Sales_Info where Bill_No='" & bill1 & "' and Order_No=" & no1 & ""
            Mycmd = New OleDbCommand(str1, Mycon)
            Myrs = Mycmd.ExecuteReader()
            While (Myrs.Read())
                If (Myrs.Item(7) = Val(TextBox14.Text)) Then
                    n = n + 1
                End If
            End While
            If n > "0" Then
                MsgBox("This No Has Used")
                TextBox14.Text = ""
                TextBox14.Focus()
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
            bill1 = String.Concat(TextBox4.Text, TextBox8.Text)
            Mycon.Open()
            str1 = "select * from Vechile_Sales_Info where Bill_No='" & bill1 & "' and Challen_No=" & no2 & ""
            Mycmd = New OleDbCommand(str1, Mycon)
            Myrs = Mycmd.ExecuteReader()
            While (Myrs.Read())
                If (Myrs.Item(7) = Val(TextBox14.Text)) Then
                    n = n + 1
                End If
            End While
            If n > "0" Then
                MsgBox("This No Has Used")
                TextBox14.Text = ""
                TextBox14.Focus()
            End If
            Mycon.Close()
            Mycmd.Dispose()
        End If
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        Me.Close()
    End Sub

    Private Sub GroupBox1_Enter(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GroupBox1.Enter

    End Sub

    Private Sub GroupBox6_Enter(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GroupBox6.Enter

    End Sub

    Private Sub RadioButton8_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RadioButton8.CheckedChanged

    End Sub
End Class
