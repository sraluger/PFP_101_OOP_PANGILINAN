<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Week1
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Week1))
        Label1 = New Label()
        RichTextBox1 = New RichTextBox()
        Label2 = New Label()
        Label3 = New Label()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(12, 10)
        Label1.Name = "Label1"
        Label1.Size = New Size(82, 19)
        Label1.TabIndex = 0
        Label1.Text = "Orientation:"
        ' 
        ' RichTextBox1
        ' 
        RichTextBox1.Location = New Point(12, 31)
        RichTextBox1.Name = "RichTextBox1"
        RichTextBox1.Size = New Size(378, 379)
        RichTextBox1.TabIndex = 1
        RichTextBox1.Text = ""
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(12, 34)
        Label2.Name = "Label2"
        Label2.Size = New Size(150, 19)
        Label2.TabIndex = 3
        Label2.Text = "Quezon City University"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(15, 66)
        Label3.Name = "Label3"
        Label3.Size = New Size(435, 171)
        Label3.TabIndex = 4
        Label3.Text = resources.GetString("Label3.Text")
        ' 
        ' Week1
        ' 
        AutoScaleDimensions = New SizeF(7F, 17F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(244), CByte(246), CByte(250))
        ClientSize = New Size(800, 510)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(RichTextBox1)
        Controls.Add(Label1)
        Font = New Font("Segoe UI", 10F)
        MaximizeBox = False
        Name = "Week1"
        ShowIcon = False
        StartPosition = FormStartPosition.CenterParent
        Text = "Week 1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents RichTextBox1 As RichTextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
End Class
