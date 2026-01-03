Public Class frm_Msg_first

    Private Sub frm_Msg_first_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        frm_PartPurchaseinfo.TextBox3.Enabled = False
        Me.Close()
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        frm_PartPurchaseinfo.TextBox3.Enabled = True
        frm_PartPurchaseinfo.TextBox1.Text = ""
        frm_PartPurchaseinfo.RichTextBox1.Text = ""
        frm_PartPurchaseinfo.TextBox3.Text = ""
        frm_PartPurchaseinfo.TextBox5.Text = ""
        frm_PartPurchaseinfo.TextBox2.Text = ""
        frm_PartPurchaseinfo.TextBox6.Text = ""
        frm_PartPurchaseinfo.TextBox7.Text = ""
        frm_PartPurchaseinfo.TextBox9.Text = 0
        frm_PartPurchaseinfo.TextBox10.Text = 0
        frm_PartPurchaseinfo.TextBox12.Text = 0
        Me.Close()
    End Sub
End Class