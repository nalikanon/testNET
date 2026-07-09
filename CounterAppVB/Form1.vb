Imports System
Imports System.Drawing
Imports System.Windows.Forms

Namespace CounterAppVB
    Public Class Form1
        Inherits Form

        Private WithEvents btnClick As Button
        Private lblCount As Label
        Private count As Integer = 0

        Public Sub New()
            InitializeComponent()
        End Sub

        Private Sub InitializeComponent()
            Me.btnClick = New Button()
            Me.lblCount = New Label()
            Me.SuspendLayout()
            
            'btnClick
            Me.btnClick.Location = New Point(85, 80)
            Me.btnClick.Name = "btnClick"
            Me.btnClick.Size = New Size(100, 40)
            Me.btnClick.TabIndex = 0
            Me.btnClick.Text = "Click Me!"
            Me.btnClick.UseVisualStyleBackColor = True
            
            'lblCount
            Me.lblCount.AutoSize = True
            Me.lblCount.Font = New Font("Microsoft Sans Serif", 16.0!, FontStyle.Bold, GraphicsUnit.Point, CType(0, Byte))
            Me.lblCount.Location = New Point(125, 30)
            Me.lblCount.Name = "lblCount"
            Me.lblCount.Size = New Size(25, 26)
            Me.lblCount.TabIndex = 1
            Me.lblCount.Text = "0"
            
            'Form1
            Me.AutoScaleDimensions = New SizeF(6.0!, 13.0!)
            Me.AutoScaleMode = AutoScaleMode.Font
            Me.ClientSize = New Size(284, 161)
            Me.Controls.Add(Me.lblCount)
            Me.Controls.Add(Me.btnClick)
            Me.Name = "Form1"
            Me.Text = "Counter App"
            Me.StartPosition = FormStartPosition.CenterScreen
            Me.ResumeLayout(False)
            Me.PerformLayout()
        End Sub

        Private Sub btnClick_Click(sender As Object, e As EventArgs) Handles btnClick.Click
            count += 1
            lblCount.Text = count.ToString()
        End Sub
    End Class
End Namespace
