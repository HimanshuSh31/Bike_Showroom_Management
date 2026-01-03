Public Class frm_automobile_shop
    Inherits System.Windows.Forms.Form
    Dim myFrm

    Private Sub EnterPartsInformationToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EnterPartsInformationToolStripMenuItem.Click
        frm_PartPurchaseinfo.MdiParent = Me
        frm_PartPurchaseinfo.Show()
    End Sub

    Private Sub EnterVechileInformationToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EnterVechileInformationToolStripMenuItem.Click
        frm_VechilePurchaseInfo.MdiParent = Me
        frm_VechilePurchaseInfo.Show()
    End Sub

    Private Sub EnteryForNewEmployeeToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EnteryForNewEmployeeToolStripMenuItem.Click
        frm_EnterEmployeeInfo.MdiParent = Me
        frm_EnterEmployeeInfo.Show()
    End Sub

    Private Sub ByIdentificationNoToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ByIdentificationNoToolStripMenuItem.Click
        frm_ShowRecord_OnBasis_Id.MdiParent = Me
        frm_ShowRecord_OnBasis_Id.Show()
    End Sub

    Private Sub ByToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ByToolStripMenuItem1.Click
        frm_ShowRecord_OnBasis_Designation.MdiParent = Me
        frm_ShowRecord_OnBasis_Designation.Show()
    End Sub

    Private Sub ByToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ByToolStripMenuItem.Click
        frm_showRecord_OnBasis_Name.MdiParent = Me
        frm_showRecord_OnBasis_Name.Show()
    End Sub

    Private Sub UpdateToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UpdateToolStripMenuItem.Click
        frm_Update_EmpRecord.MdiParent = Me
        frm_Update_EmpRecord.Show()
    End Sub

    Private Sub DeleteToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeleteToolStripMenuItem.Click
        frm_Delete_Record.MdiParent = Me
        frm_Delete_Record.Show()
    End Sub
    Private Sub QuantityOfVechileInStockToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles QuantityOfVechileInStockToolStripMenuItem.Click
        frm_VechileQuantity_In_Stock.MdiParent = Me
        frm_VechileQuantity_In_Stock.Show()
    End Sub

    Private Sub QuantityOfPartsInStockToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles QuantityOfPartsInStockToolStripMenuItem.Click
        frm_Part_sQuantity_In_Stock.MdiParent = Me
        frm_Part_sQuantity_In_Stock.Show()
    End Sub

    Private Sub ForVechileToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'frm_Requirement_of_Vechile.MdiParent = Me
        'frm_Requirement_of_Vechile.Show()
    End Sub

    Private Sub ForPartsToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
       
    End Sub

    Private Sub EnterSalaryForEmployeeToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        frm_EnterSal_Of_Empl.MdiParent = Me
        frm_EnterSal_Of_Empl.Show()
    End Sub

    Private Sub OnBasisOfIdentificationIdToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OnBasisOfIdentificationIdToolStripMenuItem.Click
        frm_ShowSalInfo_OnBasis_Id.MdiParent = Me
        frm_ShowSalInfo_OnBasis_Id.Show()
    End Sub

    Private Sub OnBasisOfNameToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OnBasisOfNameToolStripMenuItem.Click
        frm_Show_SalInfo_OnBasis_Name.MdiParent = Me
        frm_Show_SalInfo_OnBasis_Name.Show()
    End Sub

    Private Sub OnBasisOfDesignationToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OnBasisOfDesignationToolStripMenuItem.Click
        frm_ShowSalInfo_OnBasis_Date.MdiParent = Me
        frm_ShowSalInfo_OnBasis_Date.Show()
    End Sub

    Private Sub UpdateToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UpdateToolStripMenuItem1.Click
        frm_Update_EmpSalRecord.MdiParent = Me
        frm_Update_EmpSalRecord.Show()
    End Sub

    Private Sub DeleToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeleToolStripMenuItem.Click
        frm_Delete_EmpSalRecord.MdiParent = Me
        frm_Delete_EmpSalRecord.Show()
    End Sub

    Private Sub EnterServicingInformationToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EnterServicingInformationToolStripMenuItem.Click
        frm_Servicing_Info.MdiParent = Me
        frm_Servicing_Info.Show()
    End Sub
    Private Sub EnterCustomerInformationToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EnterCustomerInformationToolStripMenuItem.Click
        frm_Customer_Info.MdiParent = Me
        frm_Customer_Info.Show()
    End Sub

    Private Sub OnBasisCoustomerIdToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OnBasisCoustomerIdToolStripMenuItem.Click
        frm_Custinfo_OnBasis_Id.MdiParent = Me
        frm_Custinfo_OnBasis_Id.Show()
    End Sub

    Private Sub OnBasisCustomerNameToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OnBasisCustomerNameToolStripMenuItem.Click
        frm_Custinfo_OnBasis_Name.MdiParent = Me
        frm_Custinfo_OnBasis_Name.Show()
    End Sub

    Private Sub UpdateToolStripMenuItem2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UpdateToolStripMenuItem2.Click
        frm_Update_CustRecord.MdiParent = Me
        frm_Update_CustRecord.Show()
    End Sub

    Private Sub DeleteToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeleteToolStripMenuItem1.Click
        frm_Delete_CustRecord.MdiParent = Me
        frm_Delete_CustRecord.Show()
    End Sub

    Private Sub EnterSalesInformationToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EnterSalesInformationToolStripMenuItem.Click
        frm_PartSalesinfo.MdiParent = Me
        frm_PartSalesinfo.Show()
    End Sub

    Private Sub EnterToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EnterToolStripMenuItem.Click
        frm_VechileSalesinfo.MdiParent = Me
        frm_VechileSalesinfo.Show()
    End Sub

    Private Sub ReportForPartPurchaseToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ReportForPartPurchaseToolStripMenuItem.Click
        frm_Part_Purchase_Report.MdiParent = Me
        frm_Part_Purchase_Report.Show()
    End Sub

    Private Sub ReportForPartPurchaseStockToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ReportForPartPurchaseStockToolStripMenuItem.Click
        frm_Part_Purchase_Stock_Report.MdiParent = Me
        frm_Part_Purchase_Stock_Report.Show()
    End Sub

    Private Sub ReportForPartSalesToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ReportForPartSalesToolStripMenuItem.Click
        frm_Part_Sales_Report.MdiParent = Me
        frm_Part_Sales_Report.Show()
    End Sub

    Private Sub ReportForPartPurchaseStockToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        frm_Part_Sales_Report.MdiParent = Me
        frm_Part_Sales_Report.Show()
    End Sub

    Private Sub ReportForVechilePurchaseToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ReportForVechilePurchaseToolStripMenuItem.Click
        frm_Vechile_Purchase_Report.MdiParent = Me
        frm_Vechile_Purchase_Report.Show()
    End Sub

    Private Sub ReportForVechilePurchaseStockToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ReportForVechilePurchaseStockToolStripMenuItem.Click
        frm_Vechile_Purchase_Stock_Report.MdiParent = Me
        frm_Vechile_Purchase_Stock_Report.Show()
    End Sub

    Private Sub ReportForToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ReportForToolStripMenuItem.Click
        Vechile_Sales_Report.MdiParent = Me
        Vechile_Sales_Report.Show()
    End Sub

    Private Sub ServicingToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ServicingToolStripMenuItem.Click

    End Sub

    Private Sub EXITToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EXITToolStripMenuItem.Click
        Me.Close()
    End Sub

    Private Sub frm_automobile_shop_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub

    Private Sub QUANTITYOFPARTSSTOCKToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles QUANTITYOFPARTSSTOCKToolStripMenuItem.Click
        frm_Part_sQuantity_In_Stock.MdiParent = Me
        frm_Part_sQuantity_In_Stock.Show()
    End Sub

    Private Sub FinanceToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FinanceToolStripMenuItem.Click

    End Sub

    Private Sub COLORToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles COLORToolStripMenuItem.Click
        ColorUpdate.MdiParent = Me
        ColorUpdate.Show()

    End Sub
End Class
