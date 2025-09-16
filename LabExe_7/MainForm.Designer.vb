<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class MainForm
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.opnUserInputValidator = New System.Windows.Forms.Button()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.Button3 = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'opnUserInputValidator
        '
        Me.opnUserInputValidator.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.opnUserInputValidator.Location = New System.Drawing.Point(0, 427)
        Me.opnUserInputValidator.Name = "opnUserInputValidator"
        Me.opnUserInputValidator.Size = New System.Drawing.Size(800, 23)
        Me.opnUserInputValidator.TabIndex = 0
        Me.opnUserInputValidator.Text = "User Input Validator"
        Me.opnUserInputValidator.UseVisualStyleBackColor = True
        '
        'Button2
        '
        Me.Button2.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Button2.Location = New System.Drawing.Point(0, 404)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(800, 23)
        Me.Button2.TabIndex = 1
        Me.Button2.Text = "Login System"
        Me.Button2.UseVisualStyleBackColor = True
        '
        'Button3
        '
        Me.Button3.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Button3.Location = New System.Drawing.Point(0, 381)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(800, 23)
        Me.Button3.TabIndex = 2
        Me.Button3.Text = "Number Converter"
        Me.Button3.UseVisualStyleBackColor = True
        '
        'MainForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.Button3)
        Me.Controls.Add(Me.Button2)
        Me.Controls.Add(Me.opnUserInputValidator)
        Me.Name = "MainForm"
        Me.Text = "Form1"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents opnUserInputValidator As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents Button3 As Button
End Class
