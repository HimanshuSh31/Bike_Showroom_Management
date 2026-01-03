Imports System.Data.OleDb
Public Class frm_EnterSal_Of_Empl

    Dim Mycmd As OleDbCommand
    Dim Myda As New OleDbDataAdapter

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
    Function add() As Integer
        Dim Mycon As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;  Data Source=" & Application.StartupPath & "\Automobile.accdb")
        Dim ds As New DataSet
        Dim str As Integer
        Dim ename, equali, eadd, epno, epmno, eesa, edesig, email As String
        Dim esal As Integer
        Dim ehire, edob As Date
        Mycon.Open()
        Mycmd = New OleDbCommand("Select * from Emp_Information where emp_id =" & Val(TextBox1.Text) & "", Mycon)
        Myda.SelectCommand = Mycmd
        Myda.Fill(ds, "Emp_Information")
        DataGridView1.DataSource = ds.Tables("Emp_Information")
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
            TextBox12.Text = ""
            TextBox13.Text = ""
        Else
            ename = DataGridView1.CurrentRow.Cells("emp_name").Value
            equali = DataGridView1.CurrentRow.Cells("emp_quali").Value
            edob = DataGridView1.CurrentRow.Cells("emp_D_O_B").Value
            eadd = DataGridView1.CurrentRow.Cells("emp_add").Value
            epno = DataGridView1.CurrentRow.Cells("emp_phon_home").Value
            epmno = DataGridView1.CurrentRow.Cells("emp_phon_mob").Value
            email = DataGridView1.CurrentRow.Cells("emp_e_mail").Value
            eesa = DataGridView1.CurrentRow.Cells("e_experien_shop_add").Value
            ehire = DataGridView1.CurrentRow.Cells("emp_hiredate").Value
            edesig = DataGridView1.CurrentRow.Cells("emp_designation").Value
            esal = DataGridView1.CurrentRow.Cells("emp_salary").Value
            TextBox2.Text = ename
            TextBox3.Text = equali
            TextBox4.Text = CStr(edob)
            TextBox5.Text = eadd
            TextBox6.Text = epno
            TextBox7.Text = epmno
            TextBox8.Text = email
            TextBox9.Text = eesa
            TextBox10.Text = CStr(ehire)
            TextBox11.Text = edesig
            TextBox12.Text = esal
            Mycon.Close()
            Mycmd.Dispose()
        End If
    End Function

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

    Private Sub TextBox13_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles TextBox13.MouseClick
        If checktext1space() = True Then
            TextBox1.Focus()
            MsgBox("Enter Value In Employee Field")

        Else
            If checktext1value() = True Then
                TextBox1.Focus()
            Else
                add()
            End If
        End If
    End Sub
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim Mycon As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;  Data Source=" & Application.StartupPath & "\Automobile.accdb")
        If checktext1space() = True Then
            TextBox1.Focus()
            MsgBox("Enter Value In Employee Field")
        Else
            If checktext1value() = True Then
                TextBox1.Focus()
            Else
                add()
            End If
        End If
        If TextBox2.Text <> "" And TextBox3.Text <> "" And TextBox4.Text <> "" And TextBox5.Text <> "" Then
            If TextBox13.Text = "" Then
                MsgBox("Enter Value In Monthly Salary Field")
                TextBox13.Focus()
            Else
                If IsNumeric(TextBox13.Text) = True Then
                    Dim str As String
                    Mycon.Open()
                    str = "insert into emp_salary_information values('" & TextBox1.Text & "','" & TextBox2.Text & "','" & TextBox3.Text & "','" & TextBox4.Text & "','" & TextBox5.Text & "','" & TextBox6.Text & "','" & TextBox7.Text & "','" & TextBox8.Text & "','" & TextBox9.Text & "','" & TextBox10.Text & "','" & TextBox11.Text & "','" & TextBox12.Text & "',#" & DateTimePicker1.Value & "#,'" & TextBox13.Text & "')"
                    Mycmd = New OleDbCommand(str, Mycon)
                    Mycmd.ExecuteNonQuery()
                    MsgBox("Employee Salary Information Inserted")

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
                    TextBox12.Text = ""
                    TextBox13.Text = ""
                Else
                    MsgBox("Enter Number value In Monthly Salary Field")
                    TextBox13.Text = ""
                    TextBox13.Focus()
                End If
            End If
        End If
    End Sub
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
        TextBox12.Text = ""
        TextBox13.Text = ""
        TextBox1.Focus()
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Me.Close()
    End Sub

    Private Sub frm_EnterSal_Of_Empl_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub
End Class
