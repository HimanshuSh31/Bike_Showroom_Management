Imports System.Data.OleDb
Public Class frm_Update_EmpSalRecord
    Dim Mycon As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;  Data Source=" & Application.StartupPath & "\Automobile.accdb")
    Dim Mycmd As OleDbCommand
    Dim Myda As New OleDbDataAdapter
    Dim no As String


    Private Sub CheckBox1_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckBox1.CheckedChanged
        If CheckBox1.Checked = True Then
            CheckBox2.Checked = False
        End If

    End Sub

    Private Sub CheckBox2_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckBox2.CheckedChanged
        If CheckBox2.Checked = True Then
            CheckBox1.Checked = False
        End If

    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim ds As New DataSet
        no = TextBox1.Text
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
    Function checktext3space() As Boolean
        If TextBox3.Text = "" Then
            Return True
        Else
            Return False
        End If
    End Function
    Function checktext3value() As Boolean
        If IsNumeric(TextBox3.Text) = False Then
            Return True
        Else
            Return False
        End If
    End Function

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        If checktext3space() = True Then
            MsgBox("Enter Value In Emp Monthly Salary Field")
            TextBox3.Text = ""
            TextBox3.Focus()
        ElseIf checktext3value() = True Then
            MsgBox("Enter Number Value In Emp Monthly Salary Field")
            TextBox3.Text = ""
            TextBox3.Focus()
        Else
            Dim str As String
            Dim ds As New DataSet
            Mycon.Open()
            str = "update emp_salary_information set sal_Paid_date=#" & DateTimePicker1.Value & "#, emp_monthly_sal='" & TextBox3.Text & "' where emp_id='" & DataGridView1.CurrentRow.Cells("emp_id").Value & "'  and emp_name='" & DataGridView1.CurrentRow.Cells("emp_name").Value & "' and emp_quali='" & DataGridView1.CurrentRow.Cells("emp_quali").Value & "' and emp_D_O_B=#" & DataGridView1.CurrentRow.Cells("emp_D_O_B").Value & "# and emp_add='" & DataGridView1.CurrentRow.Cells("emp_add").Value & "' and emp_phon_home='" & DataGridView1.CurrentRow.Cells("emp_phon_home").Value & "' and emp_phon_mob='" & DataGridView1.CurrentRow.Cells("emp_phon_mob").Value & "' and emp_e_mail='" & DataGridView1.CurrentRow.Cells("emp_e_mail").Value & "' and e_experien_shop_add='" & DataGridView1.CurrentRow.Cells("e_experien_shop_add").Value & "' and emp_hiredate=#" & DataGridView1.CurrentRow.Cells("emp_hiredate").Value & "# and emp_designation='" & DataGridView1.CurrentRow.Cells("emp_designation").Value & "' and emp_prefered_salary='" & DataGridView1.CurrentRow.Cells("emp_prefered_salary").Value & "' and sal_Paid_date=#" & DataGridView1.CurrentRow.Cells("sal_Paid_date").Value & "# and emp_monthly_sal='" & DataGridView1.CurrentRow.Cells("emp_monthly_sal").Value & "'"
            Mycmd = New OleDbCommand(str, Mycon)
            Mycmd.ExecuteNonQuery()
            MsgBox("Employee Salary Information Has Updated")
            Mycon.Close()
            Mycmd.Dispose()

            TextBox2.Text = ""
            TextBox3.Text = ""

            ds.Clear()
            Mycon.Open()
            Mycmd = New OleDbCommand("Select * from emp_salary_information where emp_id='" & no & "'", Mycon)
            Myda = New OleDbDataAdapter
            Myda.SelectCommand = Mycmd
            Myda.Fill(ds, "emp_salary_information")
            DataGridView1.DataSource = ds.Tables("emp_salary_information")
            DataGridView1.Show()
            Mycon.Close()
            Mycmd.Dispose()
        End If

    End Sub

    Private Sub frm_Update_EmpSalRecord_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Button3.Enabled = False
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        Me.Close()
    End Sub

    Private Sub DataGridView1_CellMouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellMouseEventArgs) Handles DataGridView1.CellMouseClick
        Dim cr As DataGridViewRow
        cr = DataGridView1.CurrentRow
        If IsDBNull(cr.Cells(0).Value) = True Then
            MsgBox("There Is No Data For Updation")
            Button3.Enabled = False
            TextBox2.Text = ""
            TextBox3.Text = ""
        Else
            Button3.Enabled = True
            TextBox2.Text = cr.Cells(12).Value
            TextBox3.Text = cr.Cells(13).Value
        End If
    End Sub
End Class