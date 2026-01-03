Imports System.Data.OleDb
Public Class frm_Delete_EmpSalRecord
    Dim Mycon As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;  Data Source=" & Application.StartupPath & "\Automobile.accdb")
    Dim Mycmd As OleDbCommand
    Dim Myda As New OleDbDataAdapter
    Dim ds As New DataSet
    Dim ename, equali, eadd, ehphoneno, emphoneno, email, epsadd, edesig, epd, t1, esal, empid, ems As String
    Dim edob, ehdate As Date
    Private Sub CheckBox1_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckBox1.CheckedChanged
        If CheckBox1.Checked = True Then
            CheckBox2.Checked = False
        End If
    End Sub

    Private Sub frm_Delete_Record_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Button3.Enabled = False
    End Sub

    Private Sub CheckBox2_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckBox2.CheckedChanged
        If CheckBox2.Checked = True Then
            CheckBox1.Checked = False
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

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        t1 = TextBox1.Text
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
                    Mycmd = New OleDbCommand("Select * from emp_salary_information where emp_id ='" & TextBox1.Text & "'", Mycon)
                    Myda.SelectCommand = Mycmd
                    Myda.Fill(ds, "emp_salary_information")
                    DataGridView1.DataSource = ds.Tables("emp_salary_information")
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
                        Mycmd = New OleDbCommand("Select * from emp_salary_information where emp_name like '" & TextBox1.Text & "%'", Mycon)
                        Myda.SelectCommand = Mycmd
                        Myda.Fill(ds, "emp_salary_information")
                        DataGridView1.DataSource = ds.Tables("emp_salary_information")
                        DataGridView1.Show()
                        TextBox1.Text = ""
                        Mycon.Close()
                        Mycmd.Dispose()
                    End If
                End If
            End If
        End If
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Dim str As String
        Mycon.Open()
        str = "delete from emp_salary_information where emp_id='" & empid & "' and emp_name='" & ename & "'and emp_quali='" & equali & "' and emp_D_O_B=#" & edob & "# and emp_add='" & eadd & "' and emp_phon_home='" & ehphoneno & "' and emp_phon_mob='" & emphoneno & "' and emp_e_mail='" & email & "' and e_experien_shop_add='" & epsadd & "' and emp_hiredate=#" & ehdate & "# and emp_designation='" & edesig & "' and emp_prefered_salary='" & esal & "' and sal_Paid_date=#" & epd & "# and emp_monthly_sal='" & ems & "'"
        Mycmd = New OleDbCommand(str, Mycon)
        Mycmd.ExecuteNonQuery()
        MsgBox("Employee Salary Infromation Has Deleted")
        Mycon.Close()
        Mycmd.Dispose()


        ds.Clear()
        Dim ds1 As New DataSet
        Mycon.Open()
        Mycmd = New OleDbCommand("Select * from emp_salary_information where emp_name='" & t1 & "'", Mycon)
        Myda = New OleDbDataAdapter
        Myda.SelectCommand = Mycmd
        Myda.Fill(ds1, "emp_salary_information")
        DataGridView1.DataSource = ds1.Tables("emp_salary_information")
        DataGridView1.Show()
        Mycon.Close()
        Mycmd.Dispose()

        TextBox1.Text = ""
    End Sub
    Private Sub DataGridView1_CellMouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellMouseEventArgs) Handles DataGridView1.CellMouseClick
        Dim cr As DataGridViewRow
        cr = DataGridView1.CurrentRow
        If IsDBNull(cr.Cells(0).Value) = True Then
            MsgBox("There Is No Data For Deletion")
            Button3.Enabled = False
        Else
            Button3.Enabled = True
            empid = cr.Cells(0).Value           'employee empid
            ename = cr.Cells(1).Value           'employee name
            equali = cr.Cells(2).Value          'employee Qualification
            edob = cr.Cells(3).Value            'employee Date Of Birth
            eadd = cr.Cells(4).Value            'employee Address
            ehphoneno = cr.Cells(5).Value        'employee Home Phone Number
            emphoneno = cr.Cells(6).Value        'employee Mobile Phone Number
            email = cr.Cells(7).Value           'employee E-Mail Address
            epsadd = cr.Cells(8).Value          'employee Previous Shop Address
            ehdate = cr.Cells(9).Value          'employee Hire Date
            edesig = cr.Cells(10).Value         'employee Designation
            esal = cr.Cells(11).Value           'employee Salary
            epd = cr.Cells(12).Value            'employee Paid date
            ems = cr.Cells(13).Value            'employee Monthly salary
        End If
    End Sub
    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        TextBox1.Text = ""
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        Me.Close()
    End Sub
End Class