<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        btnChangeOpacity = New Button()
        btnReset = New Button()
        SuspendLayout()
        ' 
        ' btnChangeOpacity
        ' 
        btnChangeOpacity.Location = New Point(165, 149)
        btnChangeOpacity.Name = "btnChangeOpacity"
        btnChangeOpacity.Size = New Size(191, 95)
        btnChangeOpacity.TabIndex = 0
        btnChangeOpacity.Text = "Change Opacity"
        btnChangeOpacity.UseVisualStyleBackColor = True
        ' 
        ' btnReset
        ' 
        btnReset.Location = New Point(420, 149)
        btnReset.Name = "btnReset"
        btnReset.Size = New Size(223, 95)
        btnReset.TabIndex = 1
        btnReset.Text = "Reset Opacity to 100%"
        btnReset.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(btnReset)
        Controls.Add(btnChangeOpacity)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
    End Sub

    Friend WithEvents btnChangeOpacity As Button
    Friend WithEvents btnReset As Button

End Class
