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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.btnFormClientes = New System.Windows.Forms.Button()
        Me.btnFormVentas = New System.Windows.Forms.Button()
        Me.btnFormProductos = New System.Windows.Forms.Button()
        Me.btnSalir1 = New System.Windows.Forms.Button()
        Me.pbLogo1 = New System.Windows.Forms.PictureBox()
        CType(Me.pbLogo1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'btnFormClientes
        '
        Me.btnFormClientes.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnFormClientes.Location = New System.Drawing.Point(99, 125)
        Me.btnFormClientes.Name = "btnFormClientes"
        Me.btnFormClientes.Size = New System.Drawing.Size(134, 31)
        Me.btnFormClientes.TabIndex = 0
        Me.btnFormClientes.Text = "CLIENTES"
        Me.btnFormClientes.UseVisualStyleBackColor = True
        '
        'btnFormVentas
        '
        Me.btnFormVentas.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnFormVentas.Location = New System.Drawing.Point(99, 208)
        Me.btnFormVentas.Name = "btnFormVentas"
        Me.btnFormVentas.Size = New System.Drawing.Size(134, 31)
        Me.btnFormVentas.TabIndex = 1
        Me.btnFormVentas.Text = "VENTAS"
        Me.btnFormVentas.UseVisualStyleBackColor = True
        '
        'btnFormProductos
        '
        Me.btnFormProductos.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnFormProductos.Location = New System.Drawing.Point(99, 290)
        Me.btnFormProductos.Name = "btnFormProductos"
        Me.btnFormProductos.Size = New System.Drawing.Size(145, 31)
        Me.btnFormProductos.TabIndex = 2
        Me.btnFormProductos.Text = "PRODUCTOS"
        Me.btnFormProductos.UseVisualStyleBackColor = True
        '
        'btnSalir1
        '
        Me.btnSalir1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSalir1.Location = New System.Drawing.Point(715, 407)
        Me.btnSalir1.Name = "btnSalir1"
        Me.btnSalir1.Size = New System.Drawing.Size(73, 31)
        Me.btnSalir1.TabIndex = 3
        Me.btnSalir1.Text = "SALIR"
        Me.btnSalir1.UseVisualStyleBackColor = True
        '
        'pbLogo1
        '
        Me.pbLogo1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.pbLogo1.Image = CType(resources.GetObject("pbLogo1.Image"), System.Drawing.Image)
        Me.pbLogo1.Location = New System.Drawing.Point(330, 125)
        Me.pbLogo1.Name = "pbLogo1"
        Me.pbLogo1.Size = New System.Drawing.Size(397, 196)
        Me.pbLogo1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pbLogo1.TabIndex = 4
        Me.pbLogo1.TabStop = False
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.pbLogo1)
        Me.Controls.Add(Me.btnSalir1)
        Me.Controls.Add(Me.btnFormProductos)
        Me.Controls.Add(Me.btnFormVentas)
        Me.Controls.Add(Me.btnFormClientes)
        Me.Name = "Form1"
        Me.Text = "Form1"
        CType(Me.pbLogo1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents btnFormClientes As Button
    Friend WithEvents btnFormVentas As Button
    Friend WithEvents btnFormProductos As Button
    Friend WithEvents btnSalir1 As Button
    Friend WithEvents pbLogo1 As PictureBox
End Class
