Imports System.Data
Imports System.Data.OleDb

Public Class frm_Customer_Info
    Inherits System.Windows.Forms.Form
    Dim Mycon As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;  Data Source=" & Application.StartupPath & "\Automobile.accdb")
    Dim Mycmd As New OleDbCommand
    Dim Myda As New OleDbDataAdapter
    Dim ds As New DataSet
    Private Sub frm_Customer_Info_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        TextBox9.Enabled = False
        Mycon.Open()
        Mycmd = New OleDbCommand("select * from Gender", Mycon)
        Myda = New OleDbDataAdapter
        Myda.SelectCommand = Mycmd
        Myda.Fill(ds, "Gender")
        ComboBox1.DataSource = ds
        ComboBox1.DisplayMember = "Gender.Gender"
        ComboBox1.ValueMember = "Gender.Gender"
        Mycon.Close()
        Mycmd.Dispose()

        Mycon.Open()
        Mycmd = New OleDbCommand("select * from MaritalStatus", Mycon)
        Myda = New OleDbDataAdapter
        Myda.SelectCommand = Mycmd
        Myda.Fill(ds, "MaritalStatus")
        ComboBox2.DataSource = ds
        ComboBox2.DisplayMember = "MaritalStatus.Marital_Status"
        ComboBox2.ValueMember = "MaritalStatus.Marital_Status"
        Mycon.Close()
        Mycmd.Dispose()

        Mycon.Open()
        Mycmd = New OleDbCommand("select * from Profession", Mycon)
        Myda = New OleDbDataAdapter
        Myda.SelectCommand = Mycmd
        Myda.Fill(ds, "Profession")
        ComboBox4.DataSource = ds
        ComboBox4.DisplayMember = "Profession.Profession"
        ComboBox4.ValueMember = "Profession.Profession"
        Mycon.Close()
        Mycmd.Dispose()
    End Sub
    Private Sub ComboBox4_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ComboBox4.SelectedIndexChanged
        Dim str As String
        str = ComboBox4.Text
        If str = "Bussiness" Or str = "Other" Then
            TextBox18.Text = "No Data"
            TextBox19.Text = "No Data"
            TextBox20.Text = "No Data"
            TextBox18.Enabled = False
            TextBox19.Enabled = False
            TextBox20.Enabled = False
        Else
            TextBox18.Text = ""
            TextBox19.Text = ""
            TextBox20.Text = ""
            TextBox18.Enabled = True
            TextBox19.Enabled = True
            TextBox20.Enabled = True
        End If
    End Sub
    Function checktext1space() As Boolean
        If TextBox1.Text = "" Then
            Return True
        Else
            Return False
        End If
    End Function
    Function checktext1value() As Boolean
        If IsNumeric(TextBox1.Text) = True Then
            Return False
        Else
            Return True
        End If
    End Function
    Function checktext2space() As Boolean
        If TextBox2.Text = "" Then
            Return True
        Else
            Return False
        End If
    End Function
    Function checktext2value() As Boolean
        If IsNumeric(TextBox2.Text) = True Then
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
        If TextBox4.Text = "" Then
            Return True
        Else
            Return False
        End If
    End Function
    Function checktext4value() As Boolean
        If IsNumeric(TextBox4.Text) = True Then
            Return False
        Else
            Return True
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
        If IsNumeric(TextBox16.Text) = True Then
            Return False
        Else
            Return True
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
            Return False
        Else
            Return True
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
        If IsNumeric(TextBox14.Text) = True Then
            Return False
        Else
            Return True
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
    Function checktext20space() As Boolean
        If TextBox20.Text = "" Then
            Return True
        Else
            Return False
        End If
    End Function
    Function checktext20value() As Boolean
        If IsNumeric(TextBox20.Text) = True Then
            Return True
        Else
            Return False
        End If
    End Function
    Function checktext19space() As Boolean
        If TextBox19.Text = "" Then
            Return True
        Else
            Return False
        End If
    End Function
    Function checktext18space() As Boolean
        If TextBox18.Text = "" Then
            Return True
        Else
            Return False
        End If
    End Function
    Function checktext18value() As Boolean
        If IsNumeric(TextBox18.Text) = True Then
            Return True
        Else
            Return False
        End If
    End Function
    Function checktext17space() As Boolean
        If TextBox17.Text = "" Then
            Return True
        Else
            Return False
        End If
    End Function
    Function checktext17value() As Boolean
        If IsNumeric(TextBox17.Text) = True Then
            Return False
        Else
            Return True
        End If
    End Function

    

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        If checktext1space() = True Then
            MsgBox("Enter Value In Customer Id")
            TextBox1.Focus()
        ElseIf checktext1value() = True Then
            MsgBox("Enter Text Value In Customer Id")
            TextBox1.Text = ""
            TextBox1.Focus()
        ElseIf checktext2space() = True Then
            MsgBox("Enter Value In Customer Name")
            TextBox2.Focus()
        ElseIf checktext2value() = True Then
            MsgBox("Enter Value In Customer Name")
            TextBox2.Text = ""
            TextBox2.Focus()
        ElseIf checktext3space() = True Then
            MsgBox("Enter Value In Customer Address")
            TextBox3.Focus()
        ElseIf checktext4space() = True Then
            MsgBox("Enter Value In Customer Age")
            TextBox4.Focus()
        ElseIf checktext4value() = True Then
            MsgBox("Enter Value In Customer Age")
            TextBox4.Text = ""
            TextBox4.Focus()
        ElseIf checktext16space() = True Then
            MsgBox("Enter Value In Customer Office No")
            TextBox16.Focus()
        ElseIf checktext16value() = True Then
            MsgBox("Enter Value In Customer Office No")
            TextBox16.Text = ""
            TextBox16.Focus()
        ElseIf checktext15space() = True Then
            MsgBox("Enter Value In Customer Resident No")
            TextBox15.Focus()
        ElseIf checktext15value() = True Then
            MsgBox("Enter Value In Customer Resident No")
            TextBox15.Text = ""
            TextBox15.Focus()
        ElseIf checktext14space() = True Then
            MsgBox("Enter Value In Customer Mobile No")
            TextBox14.Focus()
        ElseIf checktext14value() = True Then
            MsgBox("Enter Value In Customer Mobile No")
            TextBox14.Text = ""
            TextBox14.Focus()
        ElseIf checktext9space() = True Then
            MsgBox("Enter Value In Customer E-Mail Id")
            TextBox9.Focus()
        ElseIf checktext20space() = True Then
            MsgBox("Enter Value In Customer Organization Name")
            TextBox20.Focus()
        ElseIf checktext20value() = True Then
            MsgBox("Enter Value In Customer Organization Name")
            TextBox20.Text = ""
            TextBox20.Focus()
        ElseIf checktext19space() = True Then
            MsgBox("Enter Value In Customer Organization Address")
            TextBox19.Focus()
        ElseIf checktext18space() = True Then
            MsgBox("Enter Value In Customer Desigantion in Organization")
            TextBox18.Focus()
        ElseIf checktext18value() = True Then
            MsgBox("Enter Value In Customer Desigantion in Organization")
            TextBox18.Text = ""
            TextBox18.Focus()
        ElseIf checktext17space() = True Then
            MsgBox("Enter Value In Customer Salary")
            TextBox17.Focus()
        ElseIf checktext17value() = True Then
            MsgBox("Enter Value In Customer Salary")
            TextBox17.Text = ""
            TextBox17.Focus()
        Else
            Dim str As String
            Mycon.Open()
            str = "insert into Customer_Info values(" & Val(TextBox1.Text) & ",'" & TextBox2.Text & "','" & TextBox3.Text & "',#" & DateTimePicker1.Value & "#," & Val(TextBox4.Text) & ",'" & ComboBox1.Text & "','" & ComboBox2.Text & "','" & TextBox16.Text & "','" & TextBox15.Text & "','" & TextBox14.Text & "','" & TextBox9.Text & "','" & ComboBox4.Text & "','" & TextBox20.Text & "','" & TextBox19.Text & "','" & TextBox18.Text & "'," & Val(TextBox17.Text) & ")"
            Mycmd = New OleDbCommand(str, Mycon)
            Mycmd.ExecuteNonQuery()
            MsgBox("Data Inserted")
            Mycon.Close()
            Mycmd.Dispose()
            ComboBox4.SelectedIndex = 0
            TextBox1.Text = ""
            TextBox2.Text = ""
            TextBox3.Text = ""
            TextBox4.Text = ""
            TextBox16.Text = ""
            TextBox15.Text = ""
            TextBox14.Text = ""
            TextBox9.Text = ""
            TextBox20.Text = ""
            TextBox19.Text = ""
            TextBox18.Text = ""
            TextBox17.Text = ""
        End If
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        TextBox1.Text = ""
        TextBox2.Text = ""
        TextBox3.Text = ""
        TextBox4.Text = ""
        TextBox16.Text = ""
        TextBox15.Text = ""
        TextBox14.Text = ""
        TextBox9.Text = ""
        TextBox20.Text = ""
        TextBox19.Text = ""
        TextBox18.Text = ""
        TextBox17.Text = ""
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Me.Close()
    End Sub

    Private Sub CheckBox1_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckBox1.CheckedChanged
        If CheckBox1.Checked = False Then
            TextBox9.Text = "No Data"
            TextBox9.Enabled = False
        Else
            TextBox9.Enabled = True
            TextBox9.Focus()
            TextBox9.Text = ""
        End If
    End Sub
End Class