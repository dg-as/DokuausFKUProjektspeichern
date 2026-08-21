<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class HauptForm
    Inherits MetroFramework.Forms.MetroForm

    'Form overrides dispose to clean up the component list.
    '<System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            'If disposing AndAlso components IsNot Nothing Then
            '    components.Dispose()
            'End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    'Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    '<System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        FKUProjekt = New ListBox()
        Button1 = New Button()
        SuspendLayout()
        ' 
        ' FKUProjekt
        ' 
        FKUProjekt.FormattingEnabled = True
        FKUProjekt.ItemHeight = 15
        FKUProjekt.Location = New Point(418, 107)
        FKUProjekt.Name = "FKUProjekt"
        FKUProjekt.Size = New Size(327, 94)
        FKUProjekt.TabIndex = 0
        ' 
        ' Button1
        ' 
        Button1.Location = New Point(627, 388)
        Button1.Name = "Button1"
        Button1.Size = New Size(75, 23)
        Button1.TabIndex = 1
        Button1.Text = "Button1"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' HauptForm
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(Button1)
        Controls.Add(FKUProjekt)
        Name = "HauptForm"
        Text = "Dokumente Abfragen"
        ResumeLayout(False)
    End Sub

    Friend WithEvents FKUProjekt As ListBox
    Friend WithEvents Button1 As Button

End Class
