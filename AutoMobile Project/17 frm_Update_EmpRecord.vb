Imports System.Data.OleDb
Public Class frm_Update_EmpRecord
    Dim Mycon As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;  Data Source=" & Application.StartupPath & "\Automobile.accdb")
    Dim Mycmd As OleDbCommand
    Dim Myda As New OleDbDataAdapter
    Dim ds As New DataSet
    Dim z As String

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        z = TextBox1.Text
        If CheckBox1.Checked = False And CheckBox2.Checked = False Then
            If TextBox1.Text <> "" Then
                MsgBox("Choose Any One Option")
            Else
                MsgBox("Choose Any One Option And Enter Value")
            End If
        End If
        If CheckBox1.Checked = True Then
            If checkTextspace(TextBox1) = True Then
                MsgBox("Enter Value In Search Field")
                TextBox1.Focus()
            Else
                If checktextvalue(TextBox1) = False Then
                    MsgBox("Enter Number Value In Search Field")
                    TextBox1.Text = ""
                    TextBox1.Focus()
                Else
                    ds.Clear()
                    Mycon.Open()
                    Mycmd = New OleDbCommand("Select * from Emp_Information where emp_id =" & Val(TextBox1.Text) & "", Mycon)
                    Myda.SelectCommand = Mycmd
                    Myda.Fill(ds, "Emp_Information")
                    DataGridView1.DataSource = ds.Tables("Emp_Information")
                    DataGridView1.Show()
                    TextBox1.Text = ""
                    Mycon.Close()
                    Mycmd.Dispose()
                End If
            End If
        Else
            If CheckBox2.Checked = True Then
                If checkTextspace(TextBox1) = True Then
                    MsgBox("Enter Value In Search Field")
                    TextBox1.Focus()
                Else
                    If checktextvalue(TextBox1) = True Then
                        MsgBox("Enter Text Value In Search Field")
                        TextBox1.Text = ""
                        TextBox1.Focus()
                    Else
                        ds.Clear()
                        Mycon.Open()
                        Mycmd = New OleDbCommand("Select * from Emp_Information where emp_name like '" & TextBox1.Text & "%'", Mycon)
                        Myda.SelectCommand = Mycmd
                        Myda.Fill(ds, "Emp_Information")
                        DataGridView1.DataSource = ds.Tables("Emp_Information")
                        DataGridView1.Show()
                        TextBox1.Text = ""
                        Mycon.Close()
                        Mycmd.Dispose()
                    End If
                End If
            End If
        End If
    End Sub
    Function checkTextspace(ByVal t As TextBox) As Boolean
        If t.Text = "" Then
            Return True
        Else
            Return False
        End If
    End Function
    Function checktextvalue(ByVal t As TextBox) As Boolean
        If IsNumeric(t.Text) = True Then
            Return True
        Else
            Return False
        End If
    End Function

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        TextBox1.Text = ""
    End Sub

    Private Sub DataGridView1_CellMouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellMouseEventArgs) Handles DataGridView1.CellMouseClick
        Dim cr As DataGridViewRow
        cr = DataGridView1.CurrentRow
        If IsDBNull(cr.Cells(0).Value) = True Then
            MsgBox("There Is No Data For Deletion")
            Button3.Enabled = False
            TextBox2.Text = ""
            TextBox3.Text = ""
            TextBox4.Text = ""
            TextBox11.Text = ""
            TextBox6.Text = ""
            TextBox7.Text = ""
            TextBox12.Text = ""
            TextBox13.Text = ""
            TextBox9.Text = ""
            TextBox10.Text = ""
            TextBox14.Text = ""
        Else
            Button3.Enabled = True
            TextBox2.Text = cr.Cells(0).Value       'employee Id
            TextBox3.Text = cr.Cells(1).Value       'employee name
            TextBox4.Text = cr.Cells(2).Value       'employee Qualification
            TextBox11.Text = cr.Cells(4).Value      'employee Address
            TextBox6.Text = cr.Cells(5).Value       'employee Home Phone Number
            TextBox7.Text = cr.Cells(6).Value       'employee Mobile Phone Number
            TextBox12.Text = cr.Cells(7).Value      'employee E-Mail Address
            TextBox13.Text = cr.Cells(8).Value      'employee Previous Shop Address
            TextBox9.Text = cr.Cells(10).Value      'employee Designation
            TextBox10.Text = cr.Cells(11).Value     'employee Salary
            TextBox14.Text = cr.Cells(12).Value     'employee Photo Path
            Button3.Enabled = True
        End If
    End Sub
    Private Sub frm_Update_EmpRecord_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Button3.Enabled = False
    End Sub

    Private Sub CheckBox1_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckBox1.CheckedChanged
        If CheckBox1.Checked = True Then
            CheckBox2.Checked = False
            TextBox1.Focus()
            TextBox1.Text = ""
            ds.Clear()
            TextBox2.Text = ""
            TextBox3.Text = ""
            TextBox4.Text = ""
            TextBox11.Text = ""
            TextBox6.Text = ""
            TextBox7.Text = ""
            TextBox12.Text = ""
            TextBox13.Text = ""
            TextBox9.Text = ""
            TextBox10.Text = ""
            TextBox14.Text = ""
        End If

    End Sub

    Private Sub CheckBox2_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckBox2.CheckedChanged
        If CheckBox2.Checked = True Then
            CheckBox1.Checked = False
            TextBox1.Focus()
            TextBox1.Text = ""
            ds.Clear()
            TextBox2.Text = ""
            TextBox3.Text = ""
            TextBox4.Text = ""
            TextBox11.Text = ""
            TextBox6.Text = ""
            TextBox7.Text = ""
            TextBox12.Text = ""
            TextBox13.Text = ""
            TextBox9.Text = ""
            TextBox10.Text = ""
            TextBox14.Text = ""
        End If

    End Sub
    Function checktext3space() As Boolean
        If TextBox3.Text = "" Then
            Return True
        Else
            Return False
        End If
    End Function
    Function checktext3value() As Boolean
        If IsNumeric(TextBox3.Text) = True Then
            Return True
        Else
            Return False
        End If
    End Function
    Function checktext4space() As Boolean
        If TextBox4.Text = "" Then
            Return True
        Else
            Return False
        End If
    End Function
    Function checktext4value() As Boolean
        If IsNumeric(TextBox4.Text) = True Then
            Return True
        Else
            Return False
        End If
    End Function
    Function checktext6space() As Boolean
        If TextBox6.Text = "" Then
            Return True
        Else
            Return False
        End If
    End Function
    Function checktext6value() As Boolean
        If IsNumeric(TextBox6.Text) = False Then
            Return True
        Else
            Return False
        End If
    End Function
    Function checktext7space() As Boolean
        If TextBox7.Text = "" Then
            Return True
        Else
            Return False
        End If
    End Function
    Function checktext7value() As Boolean
        If IsNumeric(TextBox7.Text) = False Then
            Return True
        Else
            Return False
        End If
    End Function
    Function checktext9space() As Boolean
        If TextBox9.Text = "" Then
            Return True
        Else
            Return False
        End If
    End Function
    Function checktext9value() As Boolean
        If IsNumeric(TextBox9.Text) = True Then
            Return True
        Else
            Return False
        End If
    End Function
    Function checktext10space() As Boolean
        If TextBox10.Text = "" Then
            Return True
        Else
            Return False
        End If
    End Function
    Function checktext10value() As Boolean
        If IsNumeric(TextBox10.Text) = False Then
            Return True
        Else
            Return False
        End If
    End Function
    Function checktext11space() As Boolean
        If TextBox11.Text = "" Then
            Return True
        Else
            Return False
        End If
    End Function
    Function checktext12space() As Boolean
        If TextBox12.Text = "" Then
            Return True
        Else
            Return False
        End If
    End Function
    Function checktext13space() As Boolean
        If TextBox13.Text = "" Then
            Return True
        Else
            Return False
        End If
    End Function
    Function checktext14space() As Boolean
        If TextBox14.Text = "" Then
            Return True
        Else
            Return False
        End If
    End Function
    Function checktext14value() As Boolean
        If IsNumeric(TextBox14.Text) = False Then
            Return True
        Else
            Return False
        End If
    End Function

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        If checktext3space() = True Then
            MsgBox("Enter Value In Emp Name")
            TextBox3.Focus()
        ElseIf checktext3value() = True Then
            MsgBox("Enter Text Value In Emp Name")
            TextBox3.Focus()
        ElseIf checktext4space() = True Then
            MsgBox("Enter Value In Emp Qualification")
            TextBox4.Focus()
        ElseIf checktext4value() = True Then
            MsgBox("Enter Text Value In Emp Qualification")
            TextBox4.Focus()
        ElseIf checktext6space() = True Then
            MsgBox("Enter Value In Emp Home Phone No")
            TextBox6.Focus()
        ElseIf checktext6value() = True Then
            MsgBox("Enter Number Value In Emp Home Phone No")
            TextBox6.Focus()
        ElseIf checktext7space() = True Then
            MsgBox("Enter Value In Emp Mobile Phone No")
            TextBox7.Focus()
        ElseIf checktext7value() = True Then
            MsgBox("Enter Number Value In Emp Mobile Phone No")
            TextBox7.Focus()
        ElseIf checktext9space() = True Then
            MsgBox("Enter Value In Emp Designation")
            TextBox9.Focus()
        ElseIf checktext9value() = True Then
            MsgBox("Enter Text Value In Emp Designation")
            TextBox9.Focus()
        ElseIf checktext10space() = True Then
            MsgBox("Enter Value In Emp Salary")
            TextBox10.Focus()
        ElseIf checktext10value() = True Then
            MsgBox("Enter Number Value In Emp Salary")
            TextBox10.Focus()
        ElseIf checktext11space() = True Then
            MsgBox("Enter Value In Emp Address")
            TextBox11.Focus()
        ElseIf checktext12space() = True Then
            MsgBox("Enter Value In Emp E-Mail Address")
            TextBox12.Focus()
        ElseIf checktext13space() = True Then
            MsgBox("Enter Value In Emp Previous Shop Address")
            TextBox13.Focus()
        ElseIf checktext14space() = True Then
            MsgBox("Enter Value In Emp Photo Path")
            TextBox14.Focus()
        Else
            Dim str As String

            'Below Coding Update The Employee Infromation

            Mycon.Open()
            str = "update Emp_Information set emp_id=" & Val(TextBox2.Text) & ", emp_name='" & TextBox3.Text & "', emp_quali='" & TextBox4.Text & "', emp_D_O_B=#" & DateTimePicker1.Value & "#, emp_add='" & TextBox11.Text & "',emp_phon_home='" & TextBox6.Text & "',emp_phon_mob='" & TextBox7.Text & "',emp_e_mail='" & TextBox12.Text & "',e_experien_shop_add='" & TextBox13.Text & "',emp_hiredate=#" & DateTimePicker1.Value & "#,emp_designation='" & TextBox9.Text & "',emp_salary=" & Val(TextBox10.Text) & ",ephoto='" & TextBox14.Text & "' where emp_id=" & DataGridView1.CurrentRow.Cells("emp_id").Value & "  and emp_name='" & DataGridView1.CurrentRow.Cells("emp_name").Value & "' and emp_quali='" & DataGridView1.CurrentRow.Cells("emp_quali").Value & "' and emp_D_O_B=#" & DataGridView1.CurrentRow.Cells("emp_D_O_B").Value & "# and emp_add='" & DataGridView1.CurrentRow.Cells("emp_add").Value & "' and emp_phon_home='" & DataGridView1.CurrentRow.Cells("emp_phon_home").Value & "' and emp_phon_mob='" & DataGridView1.CurrentRow.Cells("emp_phon_mob").Value & "' and emp_e_mail='" & DataGridView1.CurrentRow.Cells("emp_e_mail").Value & "' and e_experien_shop_add='" & DataGridView1.CurrentRow.Cells("e_experien_shop_add").Value & "' and emp_hiredate=#" & DataGridView1.CurrentRow.Cells("emp_hiredate").Value & "# and emp_designation='" & DataGridView1.CurrentRow.Cells("emp_designation").Value & "' and emp_salary=" & DataGridView1.CurrentRow.Cells("emp_salary").Value & " and ephoto='" & DataGridView1.CurrentRow.Cells("ephoto").Value & "'"
            Mycmd = New OleDbCommand(str, Mycon)
            Mycmd.ExecuteNonQuery()
            MsgBox("Employee Information Has Updated")
            Mycon.Close()
            Mycmd.Dispose()

            'Below Coding Display The Employee Record
            If CheckBox1.Checked = True Then
                ds.Clear()
                Mycon.Open()
                Mycmd = New OleDbCommand("Select * from Emp_Information where emp_id =" & Val(z) & "", Mycon)
                Myda.SelectCommand = Mycmd
                Myda.Fill(ds, "Emp_Information")
                DataGridView1.DataSource = ds.Tables("Emp_Information")
                DataGridView1.Show()
                TextBox1.Text = ""
                Mycon.Close()
                Mycmd.Dispose()
            Else
                If CheckBox2.Checked = True Then
                    ds.Clear()
                    Mycon.Open()
                    Mycmd = New OleDbCommand("Select * from Emp_Information where emp_name like '" & z & "%'", Mycon)
                    Myda.SelectCommand = Mycmd
                    Myda.Fill(ds, "Emp_Information")
                    DataGridView1.DataSource = ds.Tables("Emp_Information")
                    DataGridView1.Show()
                    TextBox1.Text = ""
                    Mycon.Close()
                    Mycmd.Dispose()
                End If
            End If
            TextBox2.Text = ""
            TextBox3.Text = ""
            TextBox4.Text = ""
            TextBox11.Text = ""
            TextBox6.Text = ""
            TextBox7.Text = ""
            TextBox12.Text = ""
            TextBox13.Text = ""
            TextBox9.Text = ""
            TextBox10.Text = ""
            TextBox14.Text = ""
        End If
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        Me.Close()
    End Sub
End Class