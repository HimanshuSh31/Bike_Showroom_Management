Imports System.Data.OleDb
Public Class frm_Delete_CustRecord
    Dim Mycon As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;  Data Source=" & Application.StartupPath & "\Automobile.accdb")
    Dim Mycmd As OleDbCommand
    Dim Myda As New OleDbDataAdapter
    Dim ds As New DataSet
    Dim t1 As String
    Dim cr As DataGridViewRow

    Private Sub CheckBox1_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckBox1.CheckedChanged
        If CheckBox1.Checked = True Then
            CheckBox2.Checked = False
            TextBox1.Focus()
            ds.Clear()
        End If
    End Sub
    Private Sub CheckBox2_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckBox2.CheckedChanged
        If CheckBox2.Checked = True Then
            CheckBox1.Checked = False
            TextBox1.Focus()
            ds.Clear()
        End If
    End Sub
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
        cr = DataGridView1.CurrentRow
        If IsDBNull(cr.Cells(0).Value) = True Then
            MsgBox("There Is No Data For Deletion")
            Button3.Enabled = False
        Else
            Button3.Enabled = True
        End If
    End Sub
    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Dim str As String
        Mycon.Open()
        str = "delete from Customer_Info where Cust_Id=" & cr.Cells(0).Value & " and Cust_Name='" & cr.Cells(1).Value & "'and Cust_Add='" & cr.Cells(2).Value & "' and Cust_D_O_B=#" & cr.Cells(3).Value & "# and Cust_Age=" & cr.Cells(4).Value & " and Cust_Gender='" & cr.Cells(5).Value & "' and Cust_Maritalstatus='" & cr.Cells(6).Value & "' and P_Office_No='" & cr.Cells(7).Value & "' and P_Residence_No='" & cr.Cells(8).Value & "' and P_Mobile_No='" & cr.Cells(9).Value & "' and Cust_E_Mail_Id='" & cr.Cells(10).Value & "' and Profession='" & cr.Cells(11).Value & "' and Orga_Name='" & cr.Cells(12).Value & "' and Orga_Add='" & cr.Cells(13).Value & "' and Desig_Orga='" & cr.Cells(14).Value & "' and Salary=" & cr.Cells(15).Value & ""
        Mycmd = New OleDbCommand(str, Mycon)
        Mycmd.ExecuteNonQuery()
        MsgBox("Employee Infromation Has Deleted")
        Mycon.Close()
        Mycmd.Dispose()
        Button3.Enabled = False

        ds.Clear()
        Dim ds1 As New DataSet
        Mycon.Open()
        If CheckBox1.Checked = True Then
            Mycmd = New OleDbCommand("Select * from Customer_Info where Cust_Id=" & Val(t1) & "", Mycon)
        Else
            Mycmd = New OleDbCommand("Select * from Customer_Info where Cust_Name='" & t1 & "'", Mycon)
        End If
        Myda = New OleDbDataAdapter
        Myda.SelectCommand = Mycmd
        Myda.Fill(ds1, "Customer_Info")
        DataGridView1.DataSource = ds1.Tables("Customer_Info")
        DataGridView1.Show()
        Mycon.Close()
        Mycmd.Dispose()

        TextBox1.Text = ""
    End Sub

    Private Sub frm_Delete_Record_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Button3.Enabled = False
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        Me.Close()
    End Sub
End Class