<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.lbl1 = New System.Windows.Forms.Label()
        Me.lbl2 = New System.Windows.Forms.Label()
        Me.txtNombre1 = New System.Windows.Forms.TextBox()
        Me.txtNombre2 = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.cboOperation = New System.Windows.Forms.ComboBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtResultat = New System.Windows.Forms.TextBox()
        Me.btnCalculer = New System.Windows.Forms.Button()
        Me.btnEffacer = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'lbl1
        '
        Me.lbl1.Location = New System.Drawing.Point(50, 120)
        Me.lbl1.Name = "lbl1"
        Me.lbl1.Size = New System.Drawing.Size(100, 23)
        Me.lbl1.TabIndex = 0
        Me.lbl1.Text = "Nomber1"
        Me.lbl1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lbl2
        '
        Me.lbl2.Location = New System.Drawing.Point(50, 182)
        Me.lbl2.Name = "lbl2"
        Me.lbl2.Size = New System.Drawing.Size(100, 31)
        Me.lbl2.TabIndex = 2
        Me.lbl2.Text = "Nomer 2"
        Me.lbl2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'txtNombre1
        '
        Me.txtNombre1.Location = New System.Drawing.Point(180, 121)
        Me.txtNombre1.Name = "txtNombre1"
        Me.txtNombre1.Size = New System.Drawing.Size(124, 22)
        Me.txtNombre1.TabIndex = 3
        '
        'txtNombre2
        '
        Me.txtNombre2.Location = New System.Drawing.Point(180, 186)
        Me.txtNombre2.Name = "txtNombre2"
        Me.txtNombre2.Size = New System.Drawing.Size(124, 22)
        Me.txtNombre2.TabIndex = 4
        '
        'Label2
        '
        Me.Label2.BackColor = System.Drawing.Color.White
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.Red
        Me.Label2.Location = New System.Drawing.Point(144, 13)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(440, 59)
        Me.Label2.TabIndex = 5
        Me.Label2.Text = "calculatrice"
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'cboOperation
        '
        Me.cboOperation.FormattingEnabled = True
        Me.cboOperation.Items.AddRange(New Object() {"+", "-", "*", "/"})
        Me.cboOperation.Location = New System.Drawing.Point(180, 262)
        Me.cboOperation.Name = "cboOperation"
        Me.cboOperation.Size = New System.Drawing.Size(121, 24)
        Me.cboOperation.TabIndex = 6
        '
        'Label4
        '
        Me.Label4.Location = New System.Drawing.Point(53, 262)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(97, 23)
        Me.Label4.TabIndex = 7
        Me.Label4.Text = "opération"
        '
        'txtResultat
        '
        Me.txtResultat.Location = New System.Drawing.Point(240, 363)
        Me.txtResultat.Name = "txtResultat"
        Me.txtResultat.Size = New System.Drawing.Size(163, 22)
        Me.txtResultat.TabIndex = 8
        '
        'btnCalculer
        '
        Me.btnCalculer.Location = New System.Drawing.Point(537, 120)
        Me.btnCalculer.Name = "btnCalculer"
        Me.btnCalculer.Size = New System.Drawing.Size(98, 42)
        Me.btnCalculer.TabIndex = 9
        Me.btnCalculer.Text = "Calculer"
        Me.btnCalculer.UseVisualStyleBackColor = True
        '
        'btnEffacer
        '
        Me.btnEffacer.Location = New System.Drawing.Point(537, 239)
        Me.btnEffacer.Name = "btnEffacer"
        Me.btnEffacer.Size = New System.Drawing.Size(98, 46)
        Me.btnEffacer.TabIndex = 10
        Me.btnEffacer.Text = "Effacer"
        Me.btnEffacer.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(91, 368)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(56, 16)
        Me.Label1.TabIndex = 11
        Me.Label1.Text = "Résultat"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.btnEffacer)
        Me.Controls.Add(Me.btnCalculer)
        Me.Controls.Add(Me.txtResultat)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.cboOperation)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.txtNombre2)
        Me.Controls.Add(Me.txtNombre1)
        Me.Controls.Add(Me.lbl2)
        Me.Controls.Add(Me.lbl1)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lbl1 As Label
    Friend WithEvents lbl2 As Label
    Friend WithEvents txtNombre1 As TextBox
    Friend WithEvents txtNombre2 As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents cboOperation As ComboBox
    Friend WithEvents Label4 As Label
    Friend WithEvents txtResultat As TextBox
    Friend WithEvents btnCalculer As Button
    Friend WithEvents btnEffacer As Button
    Friend WithEvents Label1 As Label
End Class
