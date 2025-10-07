<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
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
        Me.lstStudents = New System.Windows.Forms.ListBox()
        Me.btnMarkPresent = New System.Windows.Forms.Button()
        Me.btnMarkAbsent = New System.Windows.Forms.Button()
        Me.btnViewAttendance = New System.Windows.Forms.Button()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'lstStudents
        '
        Me.lstStudents.FormattingEnabled = True
        Me.lstStudents.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.lstStudents.Location = New System.Drawing.Point(29, 29)
        Me.lstStudents.Name = "lstStudents"
        Me.lstStudents.Size = New System.Drawing.Size(263, 199)
        Me.lstStudents.TabIndex = 0
        '
        'btnMarkPresent
        '
        Me.btnMarkPresent.Location = New System.Drawing.Point(313, 29)
        Me.btnMarkPresent.Name = "btnMarkPresent"
        Me.btnMarkPresent.Size = New System.Drawing.Size(111, 60)
        Me.btnMarkPresent.TabIndex = 1
        Me.btnMarkPresent.Text = "Present"
        Me.btnMarkPresent.UseVisualStyleBackColor = True
        '
        'btnMarkAbsent
        '
        Me.btnMarkAbsent.Location = New System.Drawing.Point(313, 95)
        Me.btnMarkAbsent.Name = "btnMarkAbsent"
        Me.btnMarkAbsent.Size = New System.Drawing.Size(111, 60)
        Me.btnMarkAbsent.TabIndex = 2
        Me.btnMarkAbsent.Text = "Absent"
        Me.btnMarkAbsent.UseVisualStyleBackColor = True
        '
        'btnViewAttendance
        '
        Me.btnViewAttendance.Location = New System.Drawing.Point(313, 203)
        Me.btnViewAttendance.Name = "btnViewAttendance"
        Me.btnViewAttendance.Size = New System.Drawing.Size(104, 25)
        Me.btnViewAttendance.TabIndex = 3
        Me.btnViewAttendance.Text = "View Records"
        Me.btnViewAttendance.UseVisualStyleBackColor = True
        '
        'lblStatus
        '
        Me.lblStatus.AutoSize = True
        Me.lblStatus.Location = New System.Drawing.Point(26, 231)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New System.Drawing.Size(0, 13)
        Me.lblStatus.TabIndex = 4
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(442, 280)
        Me.Controls.Add(Me.lblStatus)
        Me.Controls.Add(Me.btnViewAttendance)
        Me.Controls.Add(Me.btnMarkAbsent)
        Me.Controls.Add(Me.btnMarkPresent)
        Me.Controls.Add(Me.lstStudents)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lstStudents As ListBox
    Friend WithEvents btnMarkPresent As Button
    Friend WithEvents btnMarkAbsent As Button
    Friend WithEvents btnViewAttendance As Button
    Friend WithEvents lblStatus As Label
End Class
