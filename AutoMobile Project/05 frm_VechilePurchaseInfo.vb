Imports System.Data.OleDb
Public Class frm_VechilePurchaseInfo
    Dim Mycon As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;  Data Source=" & Application.StartupPath & "\Automobile.accdb")
    Dim Mycmd As New OleDbCommand
    Dim Myda As New OleDbDataAdapter
    Dim Myrs As OleDbDataReader
    Dim ds As New DataSet
    Dim tex As Int64
    Dim namtex As String
    Private Sub frm_VechilePurchaseInfo_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Mycon.Open()
        Mycmd = New OleDbCommand("select * from supplier_name", Mycon)
        Myda = New OleDbDataAdapter
        Myda.SelectCommand = Mycmd
        Myda.Fill(ds, "supplier_name")
        ComboBox1.DataSource = ds
        ComboBox1.DisplayMember = "supplier_name.supp_name"
        ComboBox1.ValueMember = "supplier_name.supp_name"
        Mycon.Close()
        Mycmd.Dispose()

        Mycon.Open()
        Mycmd = New OleDbCommand("select * from Name_Of_Tax", Mycon)
        Myda = New OleDbDataAdapter
        Myda.SelectCommand = Mycmd
        Myda.Fill(ds, "Name_Of_Tax")
        ComboBox2.DataSource = ds
        ComboBox2.DisplayMember = "Name_Of_Tax.Name_Of_Tax"
        ComboBox2.ValueMember = "Name_Of_Tax.Name_Of_Tax"
        Mycon.Close()
        Mycmd.Dispose()

        Mycon.Open()
        Mycmd = New OleDbCommand("select * from Bike_Name", Mycon)
        Myda = New OleDbDataAdapter
        Myda.SelectCommand = Mycmd
        Myda.Fill(ds, "Bike_Name")
        ComboBox5.DataSource = ds
        ComboBox5.DisplayMember = "Bike_Name.bike_name"
        ComboBox5.ValueMember = "Bike_Name.bike_name"
        Mycon.Close()
        Mycmd.Dispose()
    End Sub

    Private Sub TextBox3_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBox3.LostFocus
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
        str1 = "select * from Vechile_Purchase_Info "
        Mycmd = New OleDbCommand(str1, Mycon)
        Myrs = Mycmd.ExecuteReader()
        While (Myrs.Read())
            If (Myrs.Item(4) = bill1) Then
                n = n + 1
            End If
        End While
        If n > "0" Then
            MsgBox("This No Is Used")
            TextBox3.Text = ""
            TextBox3.Focus()
        End If
        Mycon.Close()
        Mycmd.Dispose()
    End Sub

 
    Private Sub TextBox3_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextBox3.TextChanged
       
    End Sub
    Private Sub TextBox9_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextBox9.TextChanged
        If TextBox10.Text = "" Then
            TextBox8.Text = CStr((Val(TextBox10.Text)))
        Else
            TextBox8.Text = CStr((Val(TextBox9.Text)) * (Val(TextBox10.Text)))
        End If
        If ComboBox3.Text = "P" Then
            TextBox11.Text = CStr((Val(TextBox10.Text) * Val(TextBox9.Text)))
        End If
    End Sub

    Private Sub TextBox10_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextBox10.TextChanged
        If TextBox9.Text = "" Then
            TextBox8.Text = CStr(Val(TextBox9.Text))
        ElseIf TextBox9.Text <> "" And TextBox10.Text <> "" Then
            TextBox8.Text = CStr((Val(TextBox10.Text) * Val(TextBox9.Text)))
        End If
        If ComboBox3.Text = "P" Then
            TextBox11.Text = CStr((Val(TextBox10.Text) * Val(TextBox9.Text)))
        End If
    End Sub
    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Dim Mycmd1 As OleDbCommand
        Dim no1, no2 As Integer
        Dim bill, str, ptype As String
        Dim col As String
       
        col = CStr(ListBox1.SelectedItem)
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
                MsgBox("Enter Some Value In Order No Field")
                TextBox2.Focus()
            ElseIf IsNumeric(TextBox2.Text) = False Then
                MsgBox("Enter Some Number Value In Order No Field")
                TextBox2.Focus()
            End If
        End If

        If RadioButton3.Checked = True And RadioButton4.Checked = False Then
            no1 = Val(TextBox5.Text)
            no2 = 0
        Else
            no2 = Val(TextBox2.Text)
            no1 = 0
        End If
        If RadioButton1.Checked = True Then
            ptype = "Cash"
        Else
            ptype = "Credit"
        End If
        bill = String.Concat(TextBox3.Text, TextBox4.Text)

        If ListBox1.SelectedItem() = "" Then
            MsgBox("Select Any One Value In Color List")
            ListBox1.Focus()
        ElseIf TextBox1.Text = "" Then
            MsgBox("Enter Some Value In Supplier Bill No")
            TextBox1.Focus()
        ElseIf IsNumeric(TextBox1.Text) = False Then
            MsgBox("Enter Some Number Value In Supplier Bill No")
            TextBox1.Focus()
        ElseIf RichTextBox1.Text = "" Then
            MsgBox("Enter Some Value In Address Field")
            RichTextBox1.Focus()
        ElseIf TextBox3.Text = "" Then
            MsgBox("Enter Some Value In Bill No Field")
            TextBox3.Focus()
        ElseIf IsNumeric(TextBox3.Text) = False Then
            MsgBox("Enter Some Number Value In Bill No Field")
            TextBox3.Focus()
        ElseIf TextBox6.Text = "" Then
            MsgBox("Enter Some Value In Serial No Field")
            TextBox6.Focus()
        ElseIf IsNumeric(TextBox6.Text) = False Then
            MsgBox("Enter Some Number Value In Serial No Field")
            TextBox6.Focus()
        ElseIf TextBox9.Text = "" Then
            MsgBox("Enter Some Value In Quantity Field")
            TextBox9.Focus()
        ElseIf IsNumeric(TextBox9.Text) = False Then
            MsgBox("Enter Some Number Value In Quantity Field")
            TextBox9.Focus()
        ElseIf TextBox9.Text = "0" Or TextBox9.Text < "0" Then
            MsgBox("Enter Valid Value In Quantity Field")
            TextBox9.Focus()
        ElseIf TextBox10.Text = "" Then
            MsgBox("Enter Some Value In Rate(Per) Field")
            TextBox10.Focus()
        ElseIf IsNumeric(TextBox10.Text) = False Then
            MsgBox("Enter some Number value In Rate(Per) Field")
            TextBox10.Focus()
        ElseIf TextBox12.Text = "" Then
            MsgBox("Enter Some Value In Tex Value")
            TextBox12.Focus()
        ElseIf IsNumeric(TextBox12.Text) = False Then
            MsgBox("Enter Some Number Value In Tax Value Field")
            TextBox12.Focus()
        ElseIf TextBox14.Text = "" Then
            MsgBox("Enter Some Value In Model Field")
            TextBox14.Focus()
        ElseIf IsNumeric(TextBox14.Text) = True Then
            MsgBox("Enter Character Value In Model Field")
            TextBox14.Focus()
        ElseIf TextBox15.Text = "" Then
            MsgBox("Enter Value In Engine No Field")
            TextBox15.Focus()
        ElseIf IsNumeric(TextBox15.Text) = False Then
            MsgBox("Enter Some Number Value In Engin No Field")
            TextBox15.Focus()
        ElseIf TextBox18.Text = "" Then
            MsgBox("Enter Value In Chasis No Field")
            TextBox18.Focus()
        ElseIf IsNumeric(TextBox18.Text) = False Then
            MsgBox("Enter Number Value In Chasis No Field")
            TextBox18.Focus()
        ElseIf TextBox17.Text = "" Then
            MsgBox("Enter Value In Chasis No Field")
            TextBox17.Focus()
        ElseIf IsNumeric(TextBox17.Text) = False Then
            MsgBox("Enter Number Value In Key No Field")
            TextBox17.Focus()
        Else
            Dim str1 As String
            Mycon.Open()
            str = "insert into Vechile_Purchase_Info values(#" & DateTimePicker1.Value & "#," & Val(TextBox1.Text) & ",'" & ComboBox1.Text & "','" & RichTextBox1.Text & "','" & bill & "'," & no1 & "," & no2 & ",'" & ptype & "'," & Val(TextBox6.Text) & ",'" & ComboBox5.Text & "'," & Val(TextBox14.Text) & "," & Val(TextBox15.Text) & "," & Val(TextBox18.Text) & ",#" & DateTimePicker2.Value & "#,'" & col & "'," & Val(TextBox17.Text) & "," & Val(TextBox9.Text) & "," & Val(TextBox10.Text) & "," & Val(TextBox8.Text) & ",'" & namtex & "','" & ComboBox3.Text & "'," & Val(TextBox12.Text) & ",'" & ComboBox4.Text & "'," & Val(TextBox11.Text) & ")"
            str1 = "insert into Vechile_Purchase_Stock values(#" & DateTimePicker1.Value & "#,'" & ComboBox1.Text & "','" & bill & "'," & no1 & "," & no2 & "," & Val(TextBox6.Text) & ",'" & ComboBox5.Text & "','" & col & "','" & TextBox14.Text & "','" & ptype & "'," & Val(TextBox9.Text) & "," & Val(TextBox10.Text) & "," & Val(TextBox8.Text) & ",'" & namtex & "'," & Val(TextBox12.Text) & "," & Val(TextBox11.Text) & ")"
            Mycmd = New OleDbCommand(str, Mycon)
            Mycmd1 = New OleDbCommand(str1, Mycon)
            Mycmd.ExecuteNonQuery()
            Mycmd1.ExecuteNonQuery()
            MsgBox("Data Entered")
            namtex = ""
            'frm_Msg_first.ShowDialog()
            TextBox1.Text = ""
            RichTextBox1.Text = ""
            TextBox2.Text = ""
            TextBox7.Text = ""
            TextBox9.Text = ""
            TextBox10.Text = ""
            TextBox12.Text = ""
            TextBox14.Text = ""
            TextBox14.Text = ""
            TextBox15.Text = ""
            TextBox17.Text = ""
            TextBox18.Text = ""

            Mycmd.Dispose()
            Mycmd1.Dispose()
            Mycon.Close()
        End If

    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        RichTextBox1.Text = ""
        TextBox3.Text = ""
        TextBox5.Text = ""
        TextBox2.Text = ""
        TextBox6.Text = ""
        TextBox9.Text = ""
        TextBox10.Text = ""
        TextBox12.Text = ""
        TextBox1.Text = ""
        TextBox7.Text = ""
        TextBox14.Text = ""
        TextBox14.Text = ""
        TextBox15.Text = ""
        TextBox17.Text = ""
    End Sub
    Private Sub TextBox7_MouseClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs)

    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        frm_Add_Vechile_Name.GroupBox1.Enabled = False
        frm_Add_Vechile_Name.GroupBox3.Enabled = False
        frm_Add_Vechile_Name.GroupBox2.Enabled = True
        frm_Add_Vechile_Name.ShowDialog()
    End Sub

    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
       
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
    Private Sub ComboBox3_SelectedIndexChanged_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ComboBox3.SelectedIndexChanged
        If ComboBox3.Text = "P" Then
            ComboBox2.Enabled = False
            ComboBox4.Enabled = False
            ComboBox7.Enabled = False
            TextBox7.Enabled = False
            TextBox12.Enabled = False
            Button6.Enabled = False
            Button7.Enabled = False
            Button8.Enabled = False
            TextBox8.Text = 0
            TextBox12.Text = 0
            TextBox11.Text = TextBox8.Text
            MsgBox("Tax Has Been Included In Total Amount")
            Label6.Text = "Amount(With Tex)"
        ElseIf ComboBox3.Text = "F" Then
            ComboBox2.Enabled = True
            ComboBox4.Enabled = True
            ComboBox7.Enabled = True
            TextBox7.Enabled = True
            TextBox12.Enabled = True
            Button6.Enabled = True
            Button7.Enabled = True
            Button8.Enabled = True
            TextBox9.Text = ""
            TextBox10.Text = ""
            TextBox11.Text = ""
            TextBox8.Text = ""
            Label6.Text = "Amount(Without Tex)"
        End If
    End Sub

    Private Sub Button6_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button6.Click
        frm_Add_Vechile_Name.GroupBox1.Enabled = False
        frm_Add_Vechile_Name.GroupBox2.Enabled = False
        frm_Add_Vechile_Name.GroupBox3.Enabled = True
        frm_Add_Vechile_Name.ShowDialog()
    End Sub

    Private Sub Button8_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button8.Click
        If TextBox7.Text = "" Then
            MsgBox("Enter Some Value In Tex Value Field")
            TextBox7.Focus()
        ElseIf IsNumeric(TextBox7.Text) = False Then
            MsgBox("Enter Number Value In Tex Value Field")
            TextBox7.Focus()
        Else
            If ComboBox7.Text = "+" Then
                namtex = namtex + ComboBox7.Text + ComboBox2.Text + CStr(TextBox7.Text)
                TextBox12.Text = CStr(Val(TextBox12.Text) + Val(TextBox7.Text))
                TextBox7.Text = ""
                TextBox7.Focus()
            ElseIf ComboBox7.Text = "-" Then
                namtex = namtex + ComboBox7.Text + ComboBox2.Text + CStr(TextBox7.Text)
                TextBox12.Text = CStr(Val(TextBox12.Text) - Val(TextBox7.Text))
                TextBox7.Text = ""
                TextBox7.Focus()
            End If
        End If
    End Sub

    Private Sub Button7_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button7.Click
        tex = Val((Val(TextBox8.Text) * Val(TextBox12.Text)) / 100)
        If ComboBox4.Text = "+" Then
            TextBox11.Text = CStr((Val(TextBox9.Text)) * (Val(TextBox10.Text)) + tex)
        ElseIf ComboBox4.Text = "-" Then
            TextBox11.Text = CStr((Val(TextBox9.Text) * Val(TextBox10.Text)) - tex)
        End If
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        Me.Close()
    End Sub
    Private Sub Button5_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button5.Click
        frm_Add_Vechile_Name.GroupBox1.Enabled = True
        frm_Add_Vechile_Name.GroupBox3.Enabled = False
        frm_Add_Vechile_Name.GroupBox2.Enabled = False
        frm_Add_Vechile_Name.ShowDialog()
    End Sub

    Private Sub TextBox6_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBox6.LostFocus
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
        str1 = "select * from Vechile_Purchase_Info where Bill_No='" & bill1 & "'"
        Mycmd = New OleDbCommand(str1, Mycon)
        Myrs = Mycmd.ExecuteReader()
        While (Myrs.Read())
            If (Myrs.Item(5) = Val(TextBox6.Text)) Then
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
        str1 = "select * from Vechile_Purchase_Info where Bill_No='" & bill1 & "'"
        Mycmd = New OleDbCommand(str1, Mycon)
        Myrs = Mycmd.ExecuteReader()
        While (Myrs.Read())
            If (Myrs.Item(5) = Val(TextBox5.Text)) Then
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
        str1 = "select * from  Vechile_Purchase_Info where Bill_No='" & bill1 & "'"
        Mycmd = New OleDbCommand(str1, Mycon)
        Myrs = Mycmd.ExecuteReader()
        While (Myrs.Read())
            If (Myrs.Item(6) = Val(TextBox2.Text)) Then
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
    Private Sub ComboBox5_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ComboBox5.SelectedIndexChanged
        ListBox1.Items.Clear()
        Dim Mycon As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;  Data Source=" & Application.StartupPath & "\Automobile.accdb")
        Dim Mycmd As New OleDbCommand
        Dim Myda As New OleDbDataAdapter
        Dim Myrs As OleDbDataReader
        Dim col As String
        col = ComboBox5.Text
        Mycon.Open()
        Mycmd = New OleDbCommand("select * from Bike_Color", Mycon)
        Myda = New OleDbDataAdapter
        Myda.SelectCommand = Mycmd
        Myrs = Mycmd.ExecuteReader
        While (Myrs.Read)
            If (Myrs.Item(0) = col) Then
                ListBox1.Items.Add(Myrs.Item(1))
            End If
        End While
        Mycon.Close()
        Mycmd.Dispose()
    End Sub

    Private Sub Label18_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Label18.Click

    End Sub
End Class