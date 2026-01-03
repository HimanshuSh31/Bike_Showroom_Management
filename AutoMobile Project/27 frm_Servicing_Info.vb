Imports System.Data.OleDb
Public Class frm_Servicing_Info
    Dim Mycon As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;  Data Source=" & Application.StartupPath & "\Automobile.accdb")
    Dim Mycmd As OleDbCommand
    Dim Myda As New OleDbDataAdapter
    Dim ch1, ch2, ch3, ch4, ch5, ch6, ch7, ch8, ch9, ch10 As String
    Dim ch11, ch12, ch13, ch14, ch15, ch16, ch17, ch18, ch19, ch20 As String
    Dim txt1, txt2, txt3, txt4, txt5, txt6, txt7, txt8, txt9, txt10 As String
    Dim txt11, txt12, txt13, txt14, txt15, txt16, txt17, txt18, txt19, txt20 As String
    Private Sub frm_Servicing_Info_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        RadioButton1.Checked = True
    End Sub
    Private Sub LinkLabel1_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked

        Service_ConditionOf_Vechile.ShowDialog()
    End Sub
    Private Sub LinkLabel2_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel2.LinkClicked

        Servicing_CustomerandMechanic_Observation.ShowDialog()
    End Sub
    Private Sub LinkLabel3_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel3.LinkClicked

        Servicing_Parts_For_Vechile.ShowDialog()
    End Sub
    Private Sub TextBox1_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox1.KeyPress
        Dim strChar As String
        strChar = e.KeyChar
        If strChar = ChrW(System.Windows.Forms.Keys.Enter) Then
            If checktext1space() = True Then
                MsgBox("Enter Value In Employee Field")
                TextBox1.Focus()
            Else
                If checktext1value() = True Then
                    TextBox1.Focus()
                Else
                    add()
                End If
            End If
        End If
    End Sub

    Function checktext1value() As Boolean
        If IsNumeric(TextBox1.Text) = False Then
            MsgBox("Enter Number Value In Employee Id Field")
            TextBox1.Text = ""
            Return True
        Else
            Return False
        End If
    End Function
    Function checktext1space() As Boolean
        If TextBox1.Text = "" Then
            Return True
        Else
            Return False
        End If
    End Function
    Function add() As Integer
        Dim Mycon As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;  Data Source=" & Application.StartupPath & "\Automobile.accdb")
        Dim ds As New DataSet
        Dim str As Integer
        Mycon.Open()
        Mycmd = New OleDbCommand("Select * from Customer_Info where Cust_Id =" & Val(TextBox1.Text) & "", Mycon)
        Myda.SelectCommand = Mycmd
        Myda.Fill(ds, "Customer_Info")
        DataGridView1.DataSource = ds.Tables("Customer_Info")
        DataGridView1.Show()
        str = DataGridView1.RowCount()
        If str = 1 Then
            MsgBox("No Data Is Present")
            TextBox1.Text = ""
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
        Else
            TextBox2.Text = DataGridView1.CurrentRow.Cells("Cust_Name").Value
            TextBox3.Text = DataGridView1.CurrentRow.Cells("Cust_Add").Value
            TextBox4.Text = DataGridView1.CurrentRow.Cells("Profession").Value
            TextBox5.Text = DataGridView1.CurrentRow.Cells("Cust_Gender").Value
            TextBox6.Text = DataGridView1.CurrentRow.Cells("Cust_Age").Value
            TextBox7.Text = DataGridView1.CurrentRow.Cells("Cust_Maritalstatus").Value
            TextBox8.Text = DataGridView1.CurrentRow.Cells("P_Office_No").Value
            TextBox9.Text = DataGridView1.CurrentRow.Cells("P_Residence_No").Value
            TextBox10.Text = DataGridView1.CurrentRow.Cells("P_Mobile_No").Value
            TextBox11.Text = DataGridView1.CurrentRow.Cells("Cust_E_Mail_Id").Value
           
        End If
        Mycon.Close()
        Mycmd.Dispose()
    End Function

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        TextBox1.Text = ""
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
        TextBox13.Text = ""
        TextBox15.Text = ""
        TextBox17.Text = ""
        TextBox18.Text = ""
        TextBox19.Text = ""
        TextBox20.Text = ""
        TextBox21.Text = ""
        TextBox22.Text = ""
        TextBox23.Text = ""
        TextBox24.Text = ""
        TextBox25.Text = ""
    End Sub

    Private Sub TextBox1_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBox1.Leave
        If checktext1value() = True Then
            TextBox1.Focus()
        Else
            add()
        End If
    End Sub
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim sertype As String
        sertype = ""
        If RadioButton1.Checked = True Then
            sertype = "Under Warranty Job"
        ElseIf RadioButton2.Checked = True Then
            sertype = "F.O.C Job"
        ElseIf RadioButton3.Checked = True Then
            sertype = "Free Service"
        ElseIf RadioButton4.Checked = True Then
            sertype = "Paid Job"
        End If
        insconditioninfo()
        If TextBox1.Text = "" Then
            MsgBox("Enter Some Value In Coustomer Field")
            TextBox1.Focus()
        ElseIf IsNumeric(TextBox1.Text) = False Then
            MsgBox("Enter Number Value In Coustomer Field")
            TextBox1.Focus()
        ElseIf TextBox13.Text = "" Then
            MsgBox("Enter Some Value In Vechile No Field")
            TextBox13.Focus()
        ElseIf IsNumeric(TextBox13.Text) = False Then
            MsgBox("Enter Number Value In Vechile No")
            TextBox13.Focus()
        ElseIf TextBox15.Text = "" Then
            MsgBox("Enter Some Value In Model Name Field")
            TextBox15.Focus()
        ElseIf IsNumeric(TextBox15.Text) = True Then
            MsgBox("Enter Character Value In Model Name Field")
            TextBox15.Focus()
        ElseIf TextBox17.Text = "" Then
            MsgBox("Enter Some Value In Engine No Field")
            TextBox17.Focus()
        ElseIf IsNumeric(TextBox17.Text) = False Then
            MsgBox("Enter Number Value In Engine No Field")
            TextBox17.Focus()
        ElseIf TextBox25.Text = "" Then
            MsgBox("Enter Some Value In Chasis No Field")
            TextBox25.Focus()
        ElseIf IsNumeric(TextBox25.Text) = False Then
            MsgBox("Enter Number Value In Chasis No Field")
            TextBox25.Focus()
        ElseIf TextBox19.Text = "" Then
            MsgBox("Enter Some Value In Key No Field")
            TextBox19.Focus()
        ElseIf IsNumeric(TextBox19.Text) = False Then
            MsgBox("Enter Number Value In Key No Field")
            TextBox19.Focus()
        ElseIf TextBox18.Text = "" Then
            MsgBox("Enter Some Value In Coupon No Field")
            TextBox18.Focus()
        ElseIf IsNumeric(TextBox18.Text) = False Then
            MsgBox("Enter Number Value In Coupon No Field")
            TextBox18.Focus()
        ElseIf TextBox20.Text = "" Then
            MsgBox("Enter Some Value In Job No Field")
            TextBox20.Focus()
        ElseIf IsNumeric(TextBox20.Text) = False Then
            MsgBox("Enter Number Value In Job No Field")
            TextBox20.Focus()
        ElseIf TextBox21.Text = "" Then
            MsgBox("Enter Some Value In Service Bill No Field")
            TextBox21.Focus()
        ElseIf IsNumeric(TextBox21.Text) = False Then
            MsgBox("Enter Number Value In Service Bill No Field")
            TextBox21.Focus()
        ElseIf TextBox22.Text = "" Then
            MsgBox("Enter Some Value In Servicing No Field")
            TextBox22.Focus()
        ElseIf IsNumeric(TextBox22.Text) = False Then
            MsgBox("Enter Number Value In Servicing No Field")
            TextBox22.Focus()
        ElseIf TextBox23.Text = "" Then
            MsgBox("Enter Some Value In Mechanic Name Field")
            TextBox23.Focus()
        ElseIf IsNumeric(TextBox23.Text) = True Then
            MsgBox("Enter Character Value In Mechanic Name Field")
            TextBox23.Focus()
        ElseIf TextBox24.Text = "" Then
            MsgBox("Enter Some Value In Servicing Amount  No Field")
            TextBox24.Focus()
        ElseIf IsNumeric(TextBox24.Text) = False Then
            MsgBox("Enter Number Value In Servicing Amount Field")
            TextBox24.Focus()
        Else
            Mycon.Open()
            Dim str, str1, str2 As String
            Dim Mycmd1, Mycmd2 As OleDbCommand
            str1 = "insert into Servicing_Condition_Of_Vechile_Info values(" & Val(TextBox1.Text) & "," & Val(TextBox21.Text) & ",'" & ch1 & "','" & txt1 & "','" & ch2 & "','" & txt2 & "','" & ch3 & "','" & txt3 & "','" & ch4 & "','" & txt4 & "','" & ch5 & "','" & txt5 & "','" & ch6 & "','" & txt6 & "','" & ch7 & "','" & txt7 & "','" & ch8 & "','" & txt8 & "','" & ch9 & "','" & txt9 & "','" & ch10 & "','" & txt10 & "','" & ch11 & "','" & txt11 & "','" & ch12 & "','" & txt12 & "','" & ch13 & "','" & txt13 & "','" & ch14 & "','" & txt14 & "','" & ch15 & "','" & txt15 & "','" & ch16 & "','" & txt16 & "','" & ch17 & "','" & txt17 & "','" & ch18 & "','" & txt18 & "','" & ch19 & "','" & txt19 & "','" & ch20 & "','" & txt20 & "')"
            str = "insert into Servicing_Info values(" & Val(TextBox1.Text) & ",'" & sertype & "'," & Val(TextBox20.Text) & "," & Val(TextBox21.Text) & ",#" & DateTimePicker2.Value & "#," & Val(TextBox22.Text) & ",'" & TextBox23.Text & "'," & Val(TextBox24.Text) & "," & Val(TextBox13.Text) & ",'" & TextBox15.Text & "'," & Val(TextBox17.Text) & "," & Val(TextBox25.Text) & "," & Val(TextBox19.Text) & ",#" & DateTimePicker1.Value & "#," & Val(TextBox18.Text) & ")"
            str2 = "insert into Servicing_Observation_Info values(" & Val(TextBox1.Text) & "," & Val(TextBox21.Text) & "," & Val(Servicing_CustomerandMechanic_Observation.TextBox1.Text) & ",'" & Servicing_CustomerandMechanic_Observation.TextBox2.Text & "','" & Servicing_CustomerandMechanic_Observation.TextBox3.Text & "'," & Val(Servicing_CustomerandMechanic_Observation.TextBox4.Text) & ")"
            Mycmd = New OleDbCommand(str, Mycon)
            Mycmd1 = New OleDbCommand(str1, Mycon)
            Mycmd2 = New OleDbCommand(str2, Mycon)
            Mycmd.ExecuteNonQuery()
            Mycmd1.ExecuteNonQuery()
            Mycmd2.ExecuteNonQuery()
            MsgBox("Data Inserted")
            Mycmd.Dispose()
            Mycmd1.Dispose()
            Mycmd2.Dispose()
            Mycon.Close()

            TextBox1.Text = ""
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
            TextBox13.Text = ""
            TextBox15.Text = ""
            TextBox17.Text = ""
            TextBox18.Text = ""
            TextBox19.Text = ""
            TextBox20.Text = ""
            TextBox21.Text = ""
            TextBox22.Text = ""
            TextBox23.Text = ""
            TextBox24.Text = ""
            TextBox25.Text = ""
        End If
        Service_ConditionOf_Vechile.Close()
        Servicing_CustomerandMechanic_Observation.Close()
        Servicing_Parts_For_Vechile.Close()

    End Sub
    Function insconditioninfo() As Integer

        If Service_ConditionOf_Vechile.CheckBox1.Checked = False And Service_ConditionOf_Vechile.CheckBox2.Checked = False Then
            ch1 = "No Condition Is Select"
        End If
        If Service_ConditionOf_Vechile.CheckBox3.Checked = False And Service_ConditionOf_Vechile.CheckBox4.Checked = False Then
            ch2 = "No Condition Is Select"
        End If
        If Service_ConditionOf_Vechile.CheckBox5.Checked = False And Service_ConditionOf_Vechile.CheckBox6.Checked = False Then
            ch3 = "No Condition Is Select"
        End If
        If Service_ConditionOf_Vechile.CheckBox7.Checked = False And Service_ConditionOf_Vechile.CheckBox8.Checked = False Then
            ch4 = "No Condition Is Select"
        End If
        If Service_ConditionOf_Vechile.CheckBox9.Checked = False And Service_ConditionOf_Vechile.CheckBox10.Checked = False Then
            ch5 = "No Condition Is Select"
        End If
        If Service_ConditionOf_Vechile.CheckBox11.Checked = False And Service_ConditionOf_Vechile.CheckBox12.Checked = False Then
            ch6 = "No Condition Is Select"
        End If
        If Service_ConditionOf_Vechile.CheckBox13.Checked = False And Service_ConditionOf_Vechile.CheckBox14.Checked = False Then
            ch7 = "No Condition Is Select"
        End If
        If Service_ConditionOf_Vechile.CheckBox15.Checked = False And Service_ConditionOf_Vechile.CheckBox16.Checked = False Then
            ch8 = "No Condition Is Select"
        End If
        If Service_ConditionOf_Vechile.CheckBox17.Checked = False And Service_ConditionOf_Vechile.CheckBox18.Checked = False Then
            ch9 = "No Condition Is Select"
        End If
        If Service_ConditionOf_Vechile.CheckBox19.Checked = False And Service_ConditionOf_Vechile.CheckBox20.Checked = False Then
            ch10 = "No Condition Is Select"
        End If
        If Service_ConditionOf_Vechile.CheckBox21.Checked = False And Service_ConditionOf_Vechile.CheckBox22.Checked = False Then
            ch11 = "No Condition Is Select"
        End If
        If Service_ConditionOf_Vechile.CheckBox23.Checked = False And Service_ConditionOf_Vechile.CheckBox24.Checked = False Then
            ch12 = "No Condition Is Select"
        End If
        If Service_ConditionOf_Vechile.CheckBox25.Checked = False And Service_ConditionOf_Vechile.CheckBox26.Checked = False Then
            ch13 = "No Condition Is Select"
        End If
        If Service_ConditionOf_Vechile.CheckBox27.Checked = False And Service_ConditionOf_Vechile.CheckBox28.Checked = False Then
            ch14 = "No Condition Is Select"
        End If
        If Service_ConditionOf_Vechile.CheckBox29.Checked = False And Service_ConditionOf_Vechile.CheckBox30.Checked = False Then
            ch15 = "No Condition Is Select"
        End If
        If Service_ConditionOf_Vechile.CheckBox31.Checked = False And Service_ConditionOf_Vechile.CheckBox32.Checked = False Then
            ch16 = "No Condition Is Select"
        End If
        If Service_ConditionOf_Vechile.CheckBox33.Checked = False And Service_ConditionOf_Vechile.CheckBox34.Checked = False Then
            ch17 = "No Condition Is Select"
        End If
        If Service_ConditionOf_Vechile.CheckBox35.Checked = False And Service_ConditionOf_Vechile.CheckBox36.Checked = False Then
            ch18 = "No Condition Is Select"
        End If
        If Service_ConditionOf_Vechile.CheckBox37.Checked = False And Service_ConditionOf_Vechile.CheckBox38.Checked = False Then
            ch19 = "No Condition Is Select"
        End If
        If Service_ConditionOf_Vechile.CheckBox39.Checked = False And Service_ConditionOf_Vechile.CheckBox40.Checked = False Then
            ch20 = "No Condition Is Select"
        End If

        'Check The Condition Of Checkbox


        If Service_ConditionOf_Vechile.CheckBox1.Checked = True Then
            ch1 = "Correct"
            txt1 = "No Data"
        End If
        If Service_ConditionOf_Vechile.CheckBox2.Checked = True Then
            ch1 = "InCorrect"
            txt1 = Service_ConditionOf_Vechile.TextBox1.Text
        End If
        If Service_ConditionOf_Vechile.CheckBox3.Checked = True Then
            ch2 = "Correct"
            txt2 = "No Data"
        End If
        If Service_ConditionOf_Vechile.CheckBox4.Checked = True Then
            ch2 = "InCorrect"
            txt2 = Service_ConditionOf_Vechile.TextBox2.Text
        End If
        If Service_ConditionOf_Vechile.CheckBox5.Checked = True Then
            ch3 = "Correct"
            txt3 = "No Data"
        End If
        If Service_ConditionOf_Vechile.CheckBox6.Checked = True Then
            ch3 = "InCorrect"
            txt3 = Service_ConditionOf_Vechile.TextBox3.Text
        End If
        If Service_ConditionOf_Vechile.CheckBox7.Checked = True Then
            ch4 = "Correct"
            txt4 = "No Data"
        End If
        If Service_ConditionOf_Vechile.CheckBox8.Checked = True Then
            ch4 = "InCorrect"
            txt4 = Service_ConditionOf_Vechile.TextBox4.Text
        End If
        If Service_ConditionOf_Vechile.CheckBox9.Checked = True Then
            ch5 = "Correct"
            txt5 = "No Data"
        End If
        If Service_ConditionOf_Vechile.CheckBox10.Checked = True Then
            ch5 = "InCorrect"
            txt5 = Service_ConditionOf_Vechile.TextBox5.Text
        End If
        If Service_ConditionOf_Vechile.CheckBox11.Checked = True Then
            ch6 = "Correct"
            txt6 = "No Data"
        End If
        If Service_ConditionOf_Vechile.CheckBox12.Checked = True Then
            ch6 = "InCoorect"
            txt6 = Service_ConditionOf_Vechile.TextBox6.Text
        End If
        If Service_ConditionOf_Vechile.CheckBox13.Checked = True Then
            ch7 = "Correct"
            txt7 = "No Data"
        End If
        If Service_ConditionOf_Vechile.CheckBox14.Checked = True Then
            ch7 = "InCorrect"
            txt7 = Service_ConditionOf_Vechile.TextBox7.Text
        End If
        If Service_ConditionOf_Vechile.CheckBox15.Checked = True Then
            ch8 = "Correct"
            txt8 = "No Data"
        End If
        If Service_ConditionOf_Vechile.CheckBox16.Checked = True Then
            ch8 = "InCorrect"
            txt8 = Service_ConditionOf_Vechile.TextBox8.Text
        End If
        If Service_ConditionOf_Vechile.CheckBox17.Checked = True Then
            ch9 = "Correct"
            txt9 = "No Data"
        End If
        If Service_ConditionOf_Vechile.CheckBox18.Checked = True Then
            ch9 = "InCorrect"
            txt9 = Service_ConditionOf_Vechile.TextBox9.Text
        End If
        If Service_ConditionOf_Vechile.CheckBox19.Checked = True Then
            ch10 = "Correct"
            txt10 = "No Data"
        End If
        If Service_ConditionOf_Vechile.CheckBox20.Checked = True Then
            ch10 = "InCorrect"
            txt10 = Service_ConditionOf_Vechile.TextBox10.Text
        End If
        If Service_ConditionOf_Vechile.CheckBox21.Checked = True Then
            ch11 = "Correct"
            txt11 = "No Data"
        End If
        If Service_ConditionOf_Vechile.CheckBox22.Checked = True Then
            ch11 = "InCorrect"
            txt11 = Service_ConditionOf_Vechile.TextBox11.Text
        End If
        If Service_ConditionOf_Vechile.CheckBox23.Checked = True Then
            ch12 = "Correct"
            txt12 = "No Data"
        End If
        If Service_ConditionOf_Vechile.CheckBox24.Checked = True Then
            ch12 = "InCorrect"
            txt12 = Service_ConditionOf_Vechile.TextBox12.Text
        End If
        If Service_ConditionOf_Vechile.CheckBox25.Checked = True Then
            ch13 = "Correct"
            txt13 = "No Data"
        End If
        If Service_ConditionOf_Vechile.CheckBox26.Checked = True Then
            ch13 = "InCorrect"
            txt13 = Service_ConditionOf_Vechile.TextBox13.Text
        End If
        If Service_ConditionOf_Vechile.CheckBox27.Checked = True Then
            ch14 = "Correct"
            txt14 = "No Data"
        End If
        If Service_ConditionOf_Vechile.CheckBox28.Checked = True Then
            ch14 = "InCorrect"
            txt14 = Service_ConditionOf_Vechile.TextBox14.Text
        End If
        If Service_ConditionOf_Vechile.CheckBox29.Checked = True Then
            ch15 = "Correct"
            txt15 = "No Data"
        End If
        If Service_ConditionOf_Vechile.CheckBox30.Checked = True Then
            ch15 = "InCorrect"
            txt15 = Service_ConditionOf_Vechile.TextBox15.Text
        End If
        If Service_ConditionOf_Vechile.CheckBox31.Checked = True Then
            ch16 = "Correct"
            txt16 = "No Data"
        End If
        If Service_ConditionOf_Vechile.CheckBox32.Checked = True Then
            ch16 = "InCorrect"
            txt16 = Service_ConditionOf_Vechile.TextBox15.Text
        End If
        If Service_ConditionOf_Vechile.CheckBox33.Checked = True Then
            ch17 = "Correct"
            txt17 = "No Data"
        End If
        If Service_ConditionOf_Vechile.CheckBox34.Checked = True Then
            ch17 = "InCorrect"
            txt17 = Service_ConditionOf_Vechile.TextBox17.Text
        End If
        If Service_ConditionOf_Vechile.CheckBox35.Checked = True Then
            ch18 = "Correct"
            txt18 = "No Data"
        End If
        If Service_ConditionOf_Vechile.CheckBox36.Checked = True Then
            ch18 = "InCorrect"
            txt18 = Service_ConditionOf_Vechile.TextBox18.Text
        End If
        If Service_ConditionOf_Vechile.CheckBox37.Checked = True Then
            ch19 = "Correct"
            txt19 = "No Data"
        End If
        If Service_ConditionOf_Vechile.CheckBox38.Checked = True Then
            ch19 = "InCorrect"
            txt19 = Service_ConditionOf_Vechile.TextBox19.Text
        End If
        If Service_ConditionOf_Vechile.CheckBox39.Checked = True Then
            ch20 = "Correct"
            txt20 = "No Data"
        End If
        If Service_ConditionOf_Vechile.CheckBox40.Checked = True Then
            ch20 = "InCorrect"
            txt20 = Service_ConditionOf_Vechile.TextBox20.Text
        End If

    End Function

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Service_ConditionOf_Vechile.Close()
        Servicing_CustomerandMechanic_Observation.Close()
        Servicing_Parts_For_Vechile.Close()
        Me.Close()
    End Sub

    Private Sub TextBox21_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBox21.LostFocus
        Dim str As String
        Dim Myrs As OleDbDataReader
        Dim i As Integer
        i = 1
        Mycon.Open()
        str = "select * from Servicing_Info where Cust_Id=" & Val(TextBox1.Text) & ""
        Mycmd = New OleDbCommand(str, Mycon)
        Myrs = Mycmd.ExecuteReader
        While (Myrs.Read)
            If (Myrs.Item(3) = Val(TextBox21.Text)) Then
                i = 2
            End If
        End While
        If i = 2 Then
            MsgBox("This Servicing No Has Used")
            TextBox21.Focus()
        End If
        Mycmd.Dispose()
        Mycon.Close()
    End Sub
End Class