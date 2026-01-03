Public Class Servicing_CustomerandMechanic_Observation
    Dim sno, lamt As Integer
    Dim inscmo, wshop As String
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        sno = Val(TextBox1.Text)
        inscmo = TextBox2.Text
        wshop = TextBox3.Text
        lamt = Val(TextBox4.Text)
        If TextBox1.Text = "" Then
            MsgBox("Enter Value In Serial Number Field")
            TextBox1.Focus()
        ElseIf IsNumeric(TextBox1.Text) = False Then
            MsgBox("Enter Number Value In Serial Number Field")
            TextBox1.Focus()
        ElseIf TextBox2.Text = "" Then
            MsgBox("Enter Value In Information Coustomer And Mechanic Field")
            TextBox2.Focus()
        ElseIf IsNumeric(TextBox2.Text) = True Then
            MsgBox("Enter Text Value In Information Customer And Mechanic Field")
            TextBox2.Focus()
        ElseIf TextBox3.Text = "" Then
            MsgBox("Enter Value In Workshop Result Field")
            TextBox3.Focus()
        ElseIf IsNumeric(TextBox3.Text) = True Then
            MsgBox("Enter Text Value In Workshop Result Field")
            TextBox3.Focus()
        ElseIf TextBox4.Text = "" Then
            MsgBox("Enter Value In Labour Ammount")
            TextBox4.Focus()
        ElseIf IsNumeric(TextBox4.Text) = False Then
            MsgBox("Enter Number Value In Labour Ammount")
            TextBox4.Focus()
        Else
            Me.Hide()
        End If
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        TextBox1.Text = ""
        TextBox2.Text = ""
        TextBox3.Text = ""
        TextBox4.Text = ""
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Me.Close()
    End Sub

    Private Sub Servicing_CustomerandMechanic_Observation_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub
End Class