<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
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

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.Etiqueta = New System.Windows.Forms.Label()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.sorpresa = New System.Windows.Forms.PictureBox()
        CType(Me.sorpresa, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Etiqueta
        '
        Me.Etiqueta.AutoSize = True
        Me.Etiqueta.Location = New System.Drawing.Point(401, 120)
        Me.Etiqueta.Name = "Etiqueta"
        Me.Etiqueta.Size = New System.Drawing.Size(10, 13)
        Me.Etiqueta.TabIndex = 0
        Me.Etiqueta.Text = " "
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(383, 186)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(75, 23)
        Me.Button1.TabIndex = 1
        Me.Button1.Text = "click aquí"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'sorpresa
        '
        Me.sorpresa.Cursor = System.Windows.Forms.Cursors.Hand
        Me.sorpresa.Image = Global.p01_holamundo.My.Resources.Resources.la_creatura_removebg_preview
        Me.sorpresa.Location = New System.Drawing.Point(458, 81)
        Me.sorpresa.Name = "sorpresa"
        Me.sorpresa.Size = New System.Drawing.Size(103, 99)
        Me.sorpresa.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.sorpresa.TabIndex = 2
        Me.sorpresa.TabStop = False
        Me.sorpresa.Visible = False
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.sorpresa)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.Etiqueta)
        Me.Name = "Form1"
        Me.Text = "Form1"
        CType(Me.sorpresa, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Etiqueta As Label
    Friend WithEvents Button1 As Button
    Friend WithEvents sorpresa As PictureBox
End Class
