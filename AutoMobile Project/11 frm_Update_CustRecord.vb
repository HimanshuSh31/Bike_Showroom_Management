Imports System.Data.OleDb
Public Class frm_Update_CustRecord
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
                    Mycmd = New OleDbCommand("Select * from Customer_Info where Cust_Id =" & Val(TextBox1.Text) & "", Mycon)
                    Myda.SelectCommand = Mycmd
                    Myda.Fill(ds, "Customer_Info")
                    DataGridView1.DataSource = ds.Tables("Customer_Info")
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
                        Mycmd = New OleDbCommand("Select * from Customer_Info where Cust_Name like '" & TextBox1.Text & "%'", Mycon)
                        Myda.SelectCommand = Mycmd
                        Myda.Fill(ds, "Customer_Info")
                        DataGridView1.DataSource = ds.Tables("Customer_Info")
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
            TextBox5.Text = ""
            TextBox6.Text = ""
            TextBox7.Text = ""
            TextBox8.Text = ""
            TextBox9.Text = ""
            TextBox10.Text = ""
            TextBox11.Text = ""
            TextBox12.Text = ""
            TextBox13.Text = ""
            TextBox14.Text = ""
            TextBox15.Text = ""
            TextBox16.Text = ""
        Else
            Button3.Enabled = True
            TextBox2.Text = cr.Cells(0).Value       'Customer Id
            TextBox3.Text = cr.Cells(1).Value       'Customer name
            TextBox4.Text = cr.Cells(2).Value       'Customer Address
            TextBox5.Text = cr.Cells(4).Value       'Customer Age
            TextBox6.Text = cr.Cells(5).Value       'Customer Gender
            TextBox7.Text = cr.Cells(6).Value       'Customer Marital Status
            TextBox8.Text = cr.Cells(7).Value       'Customer Office Phone Number
            TextBox9.Text = cr.Cells(8).Value       'Customer Residence Phone Number 
            TextBox10.Text = cr.Cells(9).Value      'Customer Mobile Phone Number
            TextBox11.Text = cr.Cells(10).Value      'Customer E-Mail Id 
            TextBox12.Text = cr.Cells(11).Value     'Customer Profession 
            TextBox13.Text = cr.Cells(12).Value     'Customer Organization Name
            TextBox14.Text = cr.Cells(13).Value     'Customer Organization Address
            TextBox15.Text = cr.Cells(14).Value     'Customer Designation In Organization
            TextBox16.Text = cr.Cells(15).Value     'Customer Monthly Salary

            Button3.Enabled = True
        End If
    End Sub
    Private Sub frm_Update_EmpRecord_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Button3.Enabled = False
    End Sub

    Private Sub CheckBox1_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckBox1.CheckedChanged
        If CheckBox1.Checked = True Then
            CheckBox2.Checked = False
            TextBox1.Text = ""
            ds.Clear()
            TextBox2.Text = ""
            TextBox3.Text = ""
            TextBox4.Text = ""
            TextBox5.Text = ""
            TextBox6.Text = ""
            TextBox7.Text = ""
            TextBox8.Text = ""
            TextBox9.Text = ""
            TextBox10.Text = ""
            TextBox11.Text = ""
            TextBox12.Text = ""
            TextBox13.Text = ""
            TextBox14.Text = ""
            TextBox15.Text = ""
            TextBox16.Text = ""
        End If
    End Sub

    Private Sub CheckBox2_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckBox2.CheckedChanged
        If CheckBox2.Checked = True Then
            CheckBox1.Checked = False
            TextBox1.Text = ""
            ds.Clear()
            TextBox2.Text = ""
            TextBox3.Text = ""
            TextBox4.Text = ""
            TextBox5.Text = ""
            TextBox6.Text = ""
            TextBox7.Text = ""
            TextBox8.Text = ""
            TextBox9.Text = ""
            TextBox10.Text = ""
            TextBox11.Text = ""
            TextBox12.Text = ""
            TextBox13.Text = ""
            TextBox14.Text = ""
            TextBox15.Text = ""
            TextBox16.Text = ""
        End If

    End Sub
    Function checktext2space() As Boolean
        If TextBox2.Text = "" Then
            Return True
        Else
            Return False
        End If
    End Function
    Function checktext2value() As Boolean
        If IsNumeric(TextBox2.Text) = False Then
            Return True
        Else
            Return False
        End If
    End Function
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
    Function checktext5space() As Boolean
        If TextBox5.Text = "" Then
            Return True
        Else
            Return False
        End If
    End Function
    Function checktext5value() As Boolean
        If IsNumeric(TextBox5.Text) = False Then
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
        If IsNumeric(TextBox6.Text) = True Then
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
        If IsNumeric(TextBox7.Text) = True Then
            Return True
        Else
            Return False
        End If
    End Function
    Function checktext8space() As Boolean
        If TextBox8.Text = "" Then
            Return True
        Else
            Return False
        End If
    End Function
    Function checktext8value() As Boolean
        If IsNumeric(TextBox8.Text) = False Then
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
        If IsNumeric(TextBox9.Text) = False Then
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
    Function checktext12value() As Boolean
        If IsNumeric(TextBox12.Text) = True Then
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
    Function checktext13value() As Boolean
        If IsNumeric(TextBox13.Text) = True Then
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
    Function checktext15space() As Boolean
        If TextBox15.Text = "" Then
            Return True
        Else
            Return False
        End If
    End Function
    Function checktext15value() As Boolean
        If IsNumeric(TextBox15.Text) = True Then
            Return True
        Else
            Return False
        End If
    End Function
    Function checktext16space() As Boolean
        If TextBox16.Text = "" Then
            Return True
        Else
            Return False
        End If
    End Function
    Function checktext16value() As Boolean
        If IsNumeric(TextBox16.Text) = False Then
            Return True
        Else
            Return False
        End If
    End Function
    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        If checktext2space() = True Then
            MsgBox("Enter Value In Customer Id Field")
            TextBox2.Focus()
        ElseIf checktext2value() = True Then
            MsgBox("Enter Text Value In Customer Id Field")
            TextBox2.Text = ""
            TextBox2.Focus()
        ElseIf checktext3space() = True Then
            MsgBox("Enter Value In Customer Name Field")
            TextBox3.Focus()
        ElseIf checktext3value() = True Then
            MsgBox("Enter Value In Customer Name Field")
            TextBox3.Text = ""
            TextBox3.Focus()
        ElseIf checktext4space() = True Then
            MsgBox("Enter Value In Customer Address Field")
            TextBox4.Focus()
        ElseIf checktext5space() = True Then
            MsgBox("Enter Value In Customer Age Field")
            TextBox5.Focus()
        ElseIf checktext5value() = True Then
            MsgBox("Enter Value In Customer Age Field")
            TextBox5.Focus()
        ElseIf checktext6space() = True Then
            MsgBox("Enter Value In Customer Gender Field")
            TextBox6.Focus()
        ElseIf checktext6value() = True Then
            MsgBox("Enter Value In Customer Gender Field")
            TextBox6.Text = ""
            TextBox6.Focus()
        ElseIf checktext7space() = True Then
            MsgBox("Enter Value In Customer Marital Status Field")
            TextBox7.Focus()
        ElseIf checktext7value() = True Then
            MsgBox("Enter Value In Customer Marital Status Field")
            TextBox7.Text = ""
            TextBox7.Focus()
        ElseIf checktext8space() = True Then
            MsgBox("Enter Value In Customer Office Phone No Field")
            TextBox8.Focus()
        ElseIf checktext8value() = True Then
            MsgBox("Enter Value In Customer Office Phone No Field")
            TextBox8.Text = ""
            TextBox8.Focus()
        ElseIf checktext9space() = True Then
            MsgBox("Enter Value In Customer Residence Phone No Field")
            TextBox9.Focus()
        ElseIf checktext9value() = True Then
            MsgBox("Enter Value In Customer Residence Phone No Field")
            TextBox9.Text = ""
            TextBox9.Focus()
        ElseIf checktext10space() = True Then
            MsgBox("Enter Value In Customer Mobile Phone No Field")
            TextBox10.Focus()
        ElseIf checktext10value() = True Then
            MsgBox("Enter Value In Customer Mobile No Field")
            TextBox10.Text = ""
            TextBox10.Focus()
        ElseIf checktext11space() = True Then
            MsgBox("Enter Value In Customer E-Mail Id Field")
            TextBox11.Focus()
        ElseIf checktext12space() = True Then
            MsgBox("Enter Value In Profession Field")
            TextBox12.Focus()
        ElseIf checktext12value() = True Then
            MsgBox("Enter Value In Profession Field")
            TextBox12.Text = ""
            TextBox12.Focus()
        ElseIf checktext13space() = True Then
            MsgBox("Enter Value In Organization Name Field")
            TextBox13.Focus()
        ElseIf checktext13value() = True Then
            MsgBox("Enter Value In Organization Name Field")
            TextBox13.Text = ""
            TextBox13.Focus()
        ElseIf checktext14space() = True Then
            MsgBox("Enter Value In Customer Organaization Address Field")
            TextBox14.Focus()
        ElseIf checktext15space() = True Then
            MsgBox("Enter Value In Designation In Organization Field")
            TextBox15.Focus()
        ElseIf checktext15value() = True Then
            MsgBox("Enter Value In Designation In Organization Field")
            TextBox15.Text = ""
            TextBox15.Focus()
        ElseIf checktext16space() = True Then
            MsgBox("Enter Value In Customer Salary Field")
            TextBox16.Focus()
        ElseIf checktext16value() = True Then
            MsgBox("Enter Value In Customer Salary Field")
            TextBox16.Text = ""
            TextBox16.Focus()
        Else
            Dim str As String
            'Below Coding Update The Employee Infromation

            Mycon.Open()
            str = "update Customer_Info set Cust_Id=" & Val(TextBox2.Text) & ", Cust_Name='" & TextBox3.Text & "', Cust_Add='" & TextBox4.Text & "', Cust_D_O_B=#" & DateTimePicker1.Value & "#, Cust_Age=" & Val(TextBox5.Text) & ",Cust_Gender='" & TextBox6.Text & "',Cust_Maritalstatus='" & TextBox7.Text & "',P_Office_No='" & TextBox8.Text & "',P_Residence_No='" & TextBox9.Text & "',P_Mobile_No='" & TextBox10.Text & "',Cust_E_Mail_Id='" & TextBox11.Text & "',Profession='" & TextBox12.Text & "',Orga_Name='" & TextBox13.Text & "',Orga_Add='" & TextBox14.Text & "',Desig_Orga='" & TextBox15.Text & "',Salary=" & TextBox16.Text & " where Cust_Id=" & DataGridView1.CurrentRow.Cells("Cust_Id").Value & "  and Cust_Name='" & DataGridView1.CurrentRow.Cells("Cust_Name").Value & "' and Cust_Add='" & DataGridView1.CurrentRow.Cells("Cust_Add").Value & "' and Cust_D_O_B=#" & DataGridView1.CurrentRow.Cells("Cust_D_O_B").Value & "# and Cust_Age=" & DataGridView1.CurrentRow.Cells("Cust_Age").Value & " and Cust_Gender='" & DataGridView1.CurrentRow.Cells("Cust_Gender").Value & "' and Cust_Maritalstatus='" & DataGridView1.CurrentRow.Cells("Cust_Maritalstatus").Value & "' and P_Office_No='" & DataGridView1.CurrentRow.Cells("P_Office_No").Value & "' and P_Residence_No='" & DataGridView1.CurrentRow.Cells("P_Residence_No").Value & "' and P_Mobile_No='" & DataGridView1.CurrentRow.Cells("P_Mobile_No").Value & "' and Cust_E_Mail_Id='" & DataGridView1.CurrentRow.Cells("Cust_E_Mail_Id").Value & "' and Profession='" & DataGridView1.CurrentRow.Cells("Profession").Value & "' and Orga_Name='" & DataGridView1.CurrentRow.Cells("Orga_Name").Value & "' and Orga_Add='" & DataGridView1.CurrentRow.Cells("Orga_Add").Value & "' and Desig_Orga='" & DataGridView1.CurrentRow.Cells("Desig_Orga").Value & "' and Salary=" & DataGridView1.CurrentRow.Cells("Salary").Value & ""
            Mycmd = New OleDbCommand(str, Mycon)
            Mycmd.ExecuteNonQuery()
            MsgBox("Customer Information Has Updated")
            Mycon.Close()
            Mycmd.Dispose()

            'Below Coding Display The Employee Record

            If CheckBox1.Checked = True Then
                ds.Clear()
                Mycon.Open()
                Mycmd = New OleDbCommand("Select * from Customer_Info where Cust_Id =" & Val(z) & "", Mycon)
                Myda.SelectCommand = Mycmd
                Myda.Fill(ds, "Customer_Info")
                DataGridView1.DataSource = ds.Tables("Customer_Info")
                DataGridView1.Show()
                TextBox1.Text = ""
                Mycon.Close()
                Mycmd.Dispose()
            Else
                If CheckBox2.Checked = True Then
                    ds.Clear()
                    Mycon.Open()
                    Mycmd = New OleDbCommand("Select * from Customer_Info where Cust_Name like '" & z & "%'", Mycon)
                    Myda.SelectCommand = Mycmd
                    Myda.Fill(ds, "Customer_Info")
                    DataGridView1.DataSource = ds.Tables("Customer_Info")
                    DataGridView1.Show()
                    TextBox1.Text = ""
                    Mycon.Close()
                    Mycmd.Dispose()
                End If
            End If
            TextBox2.Text = ""
            TextBox3.Text = ""
            TextBox4.Text = ""
            TextBox5.Text = ""
            TextBox6.Text = ""
            TextBox7.Text = ""
            TextBox8.Text = ""
            TextBox9.Text = ""
            TextBox10.Text = ""
            TextBox11.Text = ""
            TextBox12.Text = ""
            TextBox13.Text = ""
            TextBox14.Text = ""
            TextBox15.Text = ""
            TextBox16.Text = ""
        End If
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        Me.Close()
    End Sub

    Private Sub GroupBox2_Enter(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GroupBox2.Enter

    End Sub
End Class