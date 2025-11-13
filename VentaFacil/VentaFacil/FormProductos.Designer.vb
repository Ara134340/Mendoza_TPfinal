<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormProductos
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
        Me.btnBuscarProducto = New System.Windows.Forms.Button()
        Me.btnActualizarProducto = New System.Windows.Forms.Button()
        Me.btnBajaProducto = New System.Windows.Forms.Button()
        Me.btnAltaProducto = New System.Windows.Forms.Button()
        Me.dgvProductos = New System.Windows.Forms.DataGridView()
        Me.txtBuscarProducto = New System.Windows.Forms.TextBox()
        CType(Me.dgvProductos, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'btnBuscarProducto
        '
        Me.btnBuscarProducto.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!)
        Me.btnBuscarProducto.Location = New System.Drawing.Point(607, 336)
        Me.btnBuscarProducto.Name = "btnBuscarProducto"
        Me.btnBuscarProducto.Size = New System.Drawing.Size(157, 27)
        Me.btnBuscarProducto.TabIndex = 16
        Me.btnBuscarProducto.Text = "Buscar Producto"
        Me.btnBuscarProducto.UseVisualStyleBackColor = True
        '
        'btnActualizarProducto
        '
        Me.btnActualizarProducto.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!)
        Me.btnActualizarProducto.Location = New System.Drawing.Point(392, 336)
        Me.btnActualizarProducto.Name = "btnActualizarProducto"
        Me.btnActualizarProducto.Size = New System.Drawing.Size(178, 27)
        Me.btnActualizarProducto.TabIndex = 15
        Me.btnActualizarProducto.Text = "Actualizar Producto"
        Me.btnActualizarProducto.UseVisualStyleBackColor = True
        '
        'btnBajaProducto
        '
        Me.btnBajaProducto.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!)
        Me.btnBajaProducto.Location = New System.Drawing.Point(211, 336)
        Me.btnBajaProducto.Name = "btnBajaProducto"
        Me.btnBajaProducto.Size = New System.Drawing.Size(137, 27)
        Me.btnBajaProducto.TabIndex = 14
        Me.btnBajaProducto.Text = "Baja Producto"
        Me.btnBajaProducto.UseVisualStyleBackColor = True
        '
        'btnAltaProducto
        '
        Me.btnAltaProducto.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!)
        Me.btnAltaProducto.Location = New System.Drawing.Point(40, 336)
        Me.btnAltaProducto.Name = "btnAltaProducto"
        Me.btnAltaProducto.Size = New System.Drawing.Size(130, 27)
        Me.btnAltaProducto.TabIndex = 13
        Me.btnAltaProducto.Text = "Alta Producto"
        Me.btnAltaProducto.UseVisualStyleBackColor = True
        '
        'dgvProductos
        '
        Me.dgvProductos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvProductos.Location = New System.Drawing.Point(68, 88)
        Me.dgvProductos.Name = "dgvProductos"
        Me.dgvProductos.Size = New System.Drawing.Size(664, 194)
        Me.dgvProductos.TabIndex = 12
        '
        'txtBuscarProducto
        '
        Me.txtBuscarProducto.Location = New System.Drawing.Point(607, 384)
        Me.txtBuscarProducto.Name = "txtBuscarProducto"
        Me.txtBuscarProducto.Size = New System.Drawing.Size(157, 20)
        Me.txtBuscarProducto.TabIndex = 17
        '
        'FormProductos
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.txtBuscarProducto)
        Me.Controls.Add(Me.btnBuscarProducto)
        Me.Controls.Add(Me.btnActualizarProducto)
        Me.Controls.Add(Me.btnBajaProducto)
        Me.Controls.Add(Me.btnAltaProducto)
        Me.Controls.Add(Me.dgvProductos)
        Me.Name = "FormProductos"
        Me.Text = "Form"
        CType(Me.dgvProductos, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btnBuscarProducto As Button
    Friend WithEvents btnActualizarProducto As Button
    Friend WithEvents btnBajaProducto As Button
    Friend WithEvents btnAltaProducto As Button
    Friend WithEvents dgvProductos As DataGridView
    Friend WithEvents txtBuscarProducto As TextBox
End Class
