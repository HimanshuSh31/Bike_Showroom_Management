<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm_ShowSalInfo_OnBasis_Id
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then
            components.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Me.Label1 = New System.Windows.Forms.Label
        Me.Button3 = New System.Windows.Forms.Button
        Me.DataGridView1 = New System.Windows.Forms.DataGridView
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.ComboBox1 = New System.Windows.Forms.ComboBox
        Me.AutomobileDataSet1 = New AutoMobile_Project.AutomobileDataSet1
        Me.EmpsalaryinformationBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.Emp_salary_informationTableAdapter = New AutoMobile_Project.AutomobileDataSet1TableAdapters.emp_salary_informationTableAdapter
        Me.EmpidDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.EmpnameDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.EmpqualiDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.EmpDOBDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.EmpaddDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.EmpphonhomeDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.EmpphonmobDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.EmpemailDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.EmphiredateDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.EmpdesignationDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.SalPaiddateDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.EmpmonthlysalDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        CType(Me.AutomobileDataSet1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpsalaryinformationBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Arial", 12.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1.Location = New System.Drawing.Point(146, 18)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(471, 19)
        Me.Label1.TabIndex = 6
        Me.Label1.Text = "PLEASE ENTER THE EMPLOYEE IDENTIFICATION NUMBER"
        '
        'Button3
        '
        Me.Button3.BackColor = System.Drawing.SystemColors.ButtonShadow
        Me.Button3.Font = New System.Drawing.Font("Arial Black", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button3.ForeColor = System.Drawing.Color.Maroon
        Me.Button3.Location = New System.Drawing.Point(21, 12)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(96, 28)
        Me.Button3.TabIndex = 11
        Me.Button3.Text = "CLOSE"
        Me.Button3.UseVisualStyleBackColor = False
        '
        'DataGridView1
        '
        Me.DataGridView1.AllowUserToAddRows = False
        Me.DataGridView1.AllowUserToDeleteRows = False
        Me.DataGridView1.AllowUserToResizeColumns = False
        Me.DataGridView1.AllowUserToResizeRows = False
        Me.DataGridView1.AutoGenerateColumns = False
        Me.DataGridView1.BackgroundColor = System.Drawing.SystemColors.ControlLightLight
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.EmpidDataGridViewTextBoxColumn, Me.EmpnameDataGridViewTextBoxColumn, Me.EmpqualiDataGridViewTextBoxColumn, Me.EmpDOBDataGridViewTextBoxColumn, Me.EmpaddDataGridViewTextBoxColumn, Me.EmpphonhomeDataGridViewTextBoxColumn, Me.EmpphonmobDataGridViewTextBoxColumn, Me.EmpemailDataGridViewTextBoxColumn, Me.EmphiredateDataGridViewTextBoxColumn, Me.EmpdesignationDataGridViewTextBoxColumn, Me.SalPaiddateDataGridViewTextBoxColumn, Me.EmpmonthlysalDataGridViewTextBoxColumn})
        Me.DataGridView1.DataSource = Me.EmpsalaryinformationBindingSource
        Me.DataGridView1.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically
        Me.DataGridView1.Location = New System.Drawing.Point(6, 19)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.ReadOnly = True
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DataGridView1.RowsDefaultCellStyle = DataGridViewCellStyle1
        Me.DataGridView1.Size = New System.Drawing.Size(1011, 222)
        Me.DataGridView1.TabIndex = 2
        '
        'GroupBox1
        '
        Me.GroupBox1.BackColor = System.Drawing.Color.Transparent
        Me.GroupBox1.Controls.Add(Me.DataGridView1)
        Me.GroupBox1.Font = New System.Drawing.Font("Arial", 11.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.Location = New System.Drawing.Point(3, 46)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(1023, 247)
        Me.GroupBox1.TabIndex = 10
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "SALARY INFORMATION ON BASIS ID NO"
        '
        'ComboBox1
        '
        Me.ComboBox1.FormattingEnabled = True
        Me.ComboBox1.Location = New System.Drawing.Point(658, 19)
        Me.ComboBox1.Name = "ComboBox1"
        Me.ComboBox1.Size = New System.Drawing.Size(301, 21)
        Me.ComboBox1.TabIndex = 12
        '
        'AutomobileDataSet1
        '
        Me.AutomobileDataSet1.DataSetName = "AutomobileDataSet1"
        Me.AutomobileDataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'EmpsalaryinformationBindingSource
        '
        Me.EmpsalaryinformationBindingSource.DataMember = "emp_salary_information"
        Me.EmpsalaryinformationBindingSource.DataSource = Me.AutomobileDataSet1
        '
        'Emp_salary_informationTableAdapter
        '
        Me.Emp_salary_informationTableAdapter.ClearBeforeFill = True
        '
        'EmpidDataGridViewTextBoxColumn
        '
        Me.EmpidDataGridViewTextBoxColumn.DataPropertyName = "emp_id"
        Me.EmpidDataGridViewTextBoxColumn.HeaderText = "emp_id"
        Me.EmpidDataGridViewTextBoxColumn.Name = "EmpidDataGridViewTextBoxColumn"
        Me.EmpidDataGridViewTextBoxColumn.ReadOnly = True
        '
        'EmpnameDataGridViewTextBoxColumn
        '
        Me.EmpnameDataGridViewTextBoxColumn.DataPropertyName = "emp_name"
        Me.EmpnameDataGridViewTextBoxColumn.HeaderText = "emp_name"
        Me.EmpnameDataGridViewTextBoxColumn.Name = "EmpnameDataGridViewTextBoxColumn"
        Me.EmpnameDataGridViewTextBoxColumn.ReadOnly = True
        '
        'EmpqualiDataGridViewTextBoxColumn
        '
        Me.EmpqualiDataGridViewTextBoxColumn.DataPropertyName = "emp_quali"
        Me.EmpqualiDataGridViewTextBoxColumn.HeaderText = "emp_quali"
        Me.EmpqualiDataGridViewTextBoxColumn.Name = "EmpqualiDataGridViewTextBoxColumn"
        Me.EmpqualiDataGridViewTextBoxColumn.ReadOnly = True
        '
        'EmpDOBDataGridViewTextBoxColumn
        '
        Me.EmpDOBDataGridViewTextBoxColumn.DataPropertyName = "emp_D_O_B"
        Me.EmpDOBDataGridViewTextBoxColumn.HeaderText = "emp_D_O_B"
        Me.EmpDOBDataGridViewTextBoxColumn.Name = "EmpDOBDataGridViewTextBoxColumn"
        Me.EmpDOBDataGridViewTextBoxColumn.ReadOnly = True
        '
        'EmpaddDataGridViewTextBoxColumn
        '
        Me.EmpaddDataGridViewTextBoxColumn.DataPropertyName = "emp_add"
        Me.EmpaddDataGridViewTextBoxColumn.HeaderText = "emp_add"
        Me.EmpaddDataGridViewTextBoxColumn.Name = "EmpaddDataGridViewTextBoxColumn"
        Me.EmpaddDataGridViewTextBoxColumn.ReadOnly = True
        '
        'EmpphonhomeDataGridViewTextBoxColumn
        '
        Me.EmpphonhomeDataGridViewTextBoxColumn.DataPropertyName = "emp_phon_home"
        Me.EmpphonhomeDataGridViewTextBoxColumn.HeaderText = "emp_phon_home"
        Me.EmpphonhomeDataGridViewTextBoxColumn.Name = "EmpphonhomeDataGridViewTextBoxColumn"
        Me.EmpphonhomeDataGridViewTextBoxColumn.ReadOnly = True
        '
        'EmpphonmobDataGridViewTextBoxColumn
        '
        Me.EmpphonmobDataGridViewTextBoxColumn.DataPropertyName = "emp_phon_mob"
        Me.EmpphonmobDataGridViewTextBoxColumn.HeaderText = "emp_phon_mob"
        Me.EmpphonmobDataGridViewTextBoxColumn.Name = "EmpphonmobDataGridViewTextBoxColumn"
        Me.EmpphonmobDataGridViewTextBoxColumn.ReadOnly = True
        '
        'EmpemailDataGridViewTextBoxColumn
        '
        Me.EmpemailDataGridViewTextBoxColumn.DataPropertyName = "emp_e_mail"
        Me.EmpemailDataGridViewTextBoxColumn.HeaderText = "emp_e_mail"
        Me.EmpemailDataGridViewTextBoxColumn.Name = "EmpemailDataGridViewTextBoxColumn"
        Me.EmpemailDataGridViewTextBoxColumn.ReadOnly = True
        '
        'EmphiredateDataGridViewTextBoxColumn
        '
        Me.EmphiredateDataGridViewTextBoxColumn.DataPropertyName = "emp_hiredate"
        Me.EmphiredateDataGridViewTextBoxColumn.HeaderText = "emp_hiredate"
        Me.EmphiredateDataGridViewTextBoxColumn.Name = "EmphiredateDataGridViewTextBoxColumn"
        Me.EmphiredateDataGridViewTextBoxColumn.ReadOnly = True
        '
        'EmpdesignationDataGridViewTextBoxColumn
        '
        Me.EmpdesignationDataGridViewTextBoxColumn.DataPropertyName = "emp_designation"
        Me.EmpdesignationDataGridViewTextBoxColumn.HeaderText = "emp_designation"
        Me.EmpdesignationDataGridViewTextBoxColumn.Name = "EmpdesignationDataGridViewTextBoxColumn"
        Me.EmpdesignationDataGridViewTextBoxColumn.ReadOnly = True
        '
        'SalPaiddateDataGridViewTextBoxColumn
        '
        Me.SalPaiddateDataGridViewTextBoxColumn.DataPropertyName = "sal_Paid_date"
        Me.SalPaiddateDataGridViewTextBoxColumn.HeaderText = "sal_Paid_date"
        Me.SalPaiddateDataGridViewTextBoxColumn.Name = "SalPaiddateDataGridViewTextBoxColumn"
        Me.SalPaiddateDataGridViewTextBoxColumn.ReadOnly = True
        '
        'EmpmonthlysalDataGridViewTextBoxColumn
        '
        Me.EmpmonthlysalDataGridViewTextBoxColumn.DataPropertyName = "emp_monthly_sal"
        Me.EmpmonthlysalDataGridViewTextBoxColumn.HeaderText = "emp_monthly_sal"
        Me.EmpmonthlysalDataGridViewTextBoxColumn.Name = "EmpmonthlysalDataGridViewTextBoxColumn"
        Me.EmpmonthlysalDataGridViewTextBoxColumn.ReadOnly = True
        '
        'frm_ShowSalInfo_OnBasis_Id
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Thistle
        Me.ClientSize = New System.Drawing.Size(1028, 298)
        Me.Controls.Add(Me.ComboBox1)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Button3)
        Me.Controls.Add(Me.GroupBox1)
        Me.Name = "frm_ShowSalInfo_OnBasis_Id"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "SALARY INFO BASIS ID NO                                                          " & _
            "   PROJECT BY HIMANSHU SHARMA@KALINGA UNIVERSITY"
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        CType(Me.AutomobileDataSet1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpsalaryinformationBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Button3 As System.Windows.Forms.Button
    Friend WithEvents DataGridView1 As System.Windows.Forms.DataGridView
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents ComboBox1 As System.Windows.Forms.ComboBox
    Friend WithEvents AutomobileDataSet1 As AutoMobile_Project.AutomobileDataSet1
    Friend WithEvents EmpsalaryinformationBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents Emp_salary_informationTableAdapter As AutoMobile_Project.AutomobileDataSet1TableAdapters.emp_salary_informationTableAdapter
    Friend WithEvents EmpidDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents EmpnameDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents EmpqualiDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents EmpDOBDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents EmpaddDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents EmpphonhomeDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents EmpphonmobDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents EmpemailDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents EmphiredateDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents EmpdesignationDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SalPaiddateDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents EmpmonthlysalDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
