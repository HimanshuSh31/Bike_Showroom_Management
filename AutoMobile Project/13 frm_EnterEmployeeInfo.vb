Imports System.Data
Imports System.Data.OleDb
Public Class frm_EnterEmployeeInfo
    Inherits System.Windows.Forms.Form
    Dim Mycon As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;  Data Source=" & Application.StartupPath & "\Automobile.accdb")
    Dim Mycmd As New OleDbCommand
    Dim Myda As New OleDbDataAdapter
    Dim ds As New DataSet
    Dim picpath As String = "C:\Documents and Settings\All Users\Documents\My Pictures\Sample Pictures\Sunset.jpg"

    Private Sub frm_EnterEmployeeInfo_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        TextBox5.Enabled = False
        GroupBox2.Enabled = False
        GroupBox4.Enabled = False
        RadioButton2.Checked = True
        TextBox4.Enabled = False
        TextBox9.Enabled = False

        'Below Coding Denotes The Coding For Employee Designation 

        Mycon.Open()
        Mycmd = New OleDbCommand("select * from Emp_Designation", Mycon)
        Myda = New OleDbDataAdapter
        Myda.SelectCommand = Mycmd
        Myda.Fill(ds, "Emp_Designation")
        ComboBox1.DataSource = ds
        ComboBox1.DisplayMember = "Emp_Designation.E_Designation"
        ComboBox1.ValueMember = "Emp_Designation.E_Designation"
        Mycon.Close()
        Mycmd.Dispose()

        'Below coding denotes the coding for Employee Qualification
        Mycon.Open()
        Mycmd = New OleDbCommand("select * from Employee_Qualification", Mycon)
        Myda = New OleDbDataAdapter
        Myda.SelectCommand = Mycmd
        Myda.Fill(ds, "Employee_Qualification")
        ComboBox2.DataSource = ds
        ComboBox2.DisplayMember = "Employee_Qualification.Emp_Quali"
        ComboBox2.ValueMember = "Employee_Qualification.Emp_Quali"
        Mycon.Close()
        Mycmd.Dispose()
    End Sub

    Private Sub OpenFileDialog1_FileOk(ByVal sender As System.Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles OpenFileDialog1.FileOk
        Dim width As Integer = 100
        Dim height As Integer = 100
        picpath = OpenFileDialog1.FileName.ToString
        PictureBox2.Image = Image.FromFile(OpenFileDialog1.FileName)
    End Sub
    Private Sub CheckBox1_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckBox1.CheckedChanged
        If CheckBox1.Checked Then
            GroupBox2.Enabled = True
        Else
            GroupBox2.Enabled = False
        End If
    End Sub
    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        MsgBox("The Image should not be greater than " + PictureBox2.Width.ToString + " X" + PictureBox2.Height.ToString, MsgBoxStyle.Information, "LIS Version 1.00")
        OpenFileDialog1.Filter = "Picture Files|*.jpg|*.bmp|*.gif"
        OpenFileDialog1.ShowDialog()
    End Sub
    Private Sub RadioButton1_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RadioButton1.CheckedChanged
        If RadioButton1.Checked = True Then
            GroupBox4.Enabled = True
            TextBox8.Text = ""
            TextBox8.Focus()
        Else
            GroupBox4.Enabled = False
        End If
    End Sub
    Private Sub RadioButton2_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RadioButton2.CheckedChanged
        If RadioButton2.Checked = True Then
            GroupBox4.Enabled = False
            'TextBox8.Text = "No Experience In This Field"
        Else
            GroupBox4.Enabled = True
        End If
    End Sub
    Private Sub CheckBox2_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckBox2.CheckedChanged
        If CheckBox2.Checked = True Then
            TextBox4.Enabled = True
            TextBox4.Text = ""
            TextBox4.Focus()
        Else
            TextBox4.Enabled = False
        End If
    End Sub
    Private Sub CheckBox3_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckBox3.CheckedChanged
        If CheckBox3.Checked = True Then
            TextBox9.Enabled = True
            TextBox9.Text = ""
            TextBox9.Focus()
        Else
            TextBox9.Enabled = False
        End If
    End Sub
    Function checktext1space() As Boolean
        If TextBox1.Text = "" Then
            Return True
        Else
            Return False
        End If
    End Function
    Function checktext2space() As Boolean
        If TextBox2.Text = "" Then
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
    Function checktext4space() As Boolean
        If CheckBox2.Checked = True Then
            If TextBox4.Text = "" Then
                Return True
            Else
                Return False
            End If
        Else

            Return False
        End If
    End Function
    Function checktext5space() As Boolean
        If CheckBox4.Checked = True Then
            If TextBox5.Text = "" Then
                Return True
            Else
                Return False
            End If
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
    Function checktext8space() As Boolean
        If RadioButton1.Checked = True Then
            If TextBox8.Text = "" Then
                Return True
            Else
                Return False
            End If
        Else
            Return False
        End If
    End Function
    Function checktext9space() As Boolean
        If CheckBox3.Checked Then
            If TextBox9.Text = "" Then
                Return True
            Else
                Return False
            End If
        Else

            Return False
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
    Function checktext2value() As Boolean
        If IsNumeric(TextBox2.Text) = True Then
            MsgBox(" Enter valid Name In Employee Name Field")
            TextBox2.Text = ""
            Return True
        Else
            Return False
        End If
    End Function
    Function checktext4value() As Boolean
        If CheckBox2.Checked = True Then
            If IsNumeric(TextBox4.Text) = False Then
                MsgBox(" Enter Number In Employee Phone Number Field")
                TextBox4.Text = ""
                Return True
            Else
                Return False
            End If
        Else
            Return False
        End If
    End Function
    Function checktext7value() As Boolean
        If IsNumeric(TextBox7.Text) = False Then
            MsgBox(" Enter Number  In Employee Salary Field")
            TextBox7.Text = ""
            Return True
        Else
            Return False
        End If
    End Function
   
    Function checktext9value() As Boolean
        If CheckBox3.Checked = True Then
            If IsNumeric(TextBox9.Text) = False Then
                MsgBox(" Enter Number In Employee Phone Number Field")
                TextBox9.Text = ""
                Return True
            Else
                Return False
            End If
        Else
            Return False
        End If
    End Function



    Private Sub CheckBox4_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckBox4.CheckedChanged
        If CheckBox4.Checked = True Then
            TextBox5.Enabled = True
            TextBox5.Focus()
        Else
            TextBox5.Enabled = False
            TextBox5.Text = ""
        End If
    End Sub

    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button5.Click
        Dim Myfrm
        Myfrm = New Add_Emp_QualiFication
        Myfrm.show()
    End Sub

    Private Sub Button6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button6.Click
        Dim Myfrm
        Myfrm = New Add_Designation_Name
        Myfrm.show()
    End Sub
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim str As String
        'Below coding INSERT The DATA In Database
        If checktext1value() = True Or checktext2value() = True Or checktext4value() = True Or checktext7value() = True Or checktext9value() = True Then
            MsgBox(" Enter Valid Value In  Empty Field In Employee Information")
        Else
            If checktext1space() = True Or checktext2space() = True Or checktext3space() = True Or checktext4space() = True Or checktext5space() = True Or checktext7space() = True Or checktext8space() = True Or checktext9space() = True Then
                MsgBox("Please Enter Value In Some Empty Field In Employee Information")
            Else
                Dim a, b, c, d As String
                a = TextBox4.Text
                b = TextBox9.Text
                c = TextBox5.Text
                d = TextBox8.Text
                If CheckBox2.Checked = False Then
                    a = "No Phone Number Is Avilable"
                End If
                If CheckBox3.Checked = False Then
                    b = "No Phone Number Is Avilable"
                End If
                If CheckBox4.Checked = False Then
                    c = "No Email Address"
                End If
                If RadioButton1.Checked = False Then
                    d = "No Shop Address"
                End If
                Mycon.Open()
                str = "insert into Emp_Information values(" & Val(TextBox1.Text) & ",'" & TextBox2.Text & "','" & ComboBox2.Text & "',#" & DateTimePicker1.Value & "#,'" & TextBox3.Text & "','" & a & "','" & b & "','" & c & "','" & d & "',#" & DateTimePicker2.Value & "#,'" & ComboBox1.Text & "'," & Val(TextBox7.Text) & ",'" & picpath & "')"
                Mycmd = New OleDbCommand(str, Mycon)
                Mycmd.ExecuteNonQuery()
                MsgBox("Employee Information Inserted")


                'Below Code doing empty work for all textbox

                TextBox1.Text = ""
                TextBox2.Text = ""
                TextBox3.Text = ""
                TextBox7.Text = ""
                If CheckBox2.Checked = True Then
                    CheckBox2.Checked = False
                    TextBox4.Text = ""
                End If
                If CheckBox3.Checked = True Then
                    CheckBox3.Checked = False
                    TextBox9.Text = ""
                End If
                If CheckBox4.Checked = True Then
                    CheckBox4.Checked = False
                    TextBox5.Text = ""
                End If
                If RadioButton1.Checked = True Then
                    RadioButton2.Checked = True
                    TextBox8.Text = ""
                End If

                TextBox1.Focus()
                PictureBox2.Image = Image.FromFile("C:\Documents and Settings\All Users\Documents\My Pictures\Sample Pictures\Sunset.jpg")

                Mycon.Close()
                Mycmd.Dispose()
                End If
            End If
    End Sub
    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Me.Close()
    End Sub
    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        TextBox1.Text = ""
        TextBox2.Text = ""
        TextBox3.Text = ""
        TextBox7.Text = ""
        If CheckBox2.Checked = True Then
            CheckBox2.Checked = False
            TextBox4.Text = ""
        End If
        If CheckBox3.Checked = True Then
            CheckBox3.Checked = False
            TextBox9.Text = ""
        End If
        If CheckBox4.Checked = True Then
            CheckBox4.Checked = False
            TextBox5.Text = ""
        End If
        If RadioButton1.Checked = True Then
            RadioButton2.Checked = True
            TextBox8.Text = ""
        End If
    End Sub

    Private Sub GroupBox1_Enter(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GroupBox1.Enter

    End Sub

    Private Sub Panel1_Paint(ByVal sender As System.Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles Panel1.Paint

    End Sub
End Class
