<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormClientes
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
        Me.btnBuscarCliente = New System.Windows.Forms.Button()
        Me.btnActualizarCliente = New System.Windows.Forms.Button()
        Me.btnBajaCliente = New System.Windows.Forms.Button()
        Me.btnAltaCliente = New System.Windows.Forms.Button()
        Me.dgvClientes = New System.Windows.Forms.DataGridView()
        Me.txtBuscarCliente = New System.Windows.Forms.TextBox()
        CType(Me.dgvClientes, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'btnBuscarCliente
        '
        Me.btnBuscarCliente.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!)
        Me.btnBuscarCliente.Location = New System.Drawing.Point(621, 322)
        Me.btnBuscarCliente.Name = "btnBuscarCliente"
        Me.btnBuscarCliente.Size = New System.Drawing.Size(138, 27)
        Me.btnBuscarCliente.TabIndex = 11
        Me.btnBuscarCliente.Text = "Buscar Cliente"
        Me.btnBuscarCliente.UseVisualStyleBackColor = True
        '
        'btnActualizarCliente
        '
        Me.btnActualizarCliente.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!)
        Me.btnActualizarCliente.Location = New System.Drawing.Point(411, 322)
        Me.btnActualizarCliente.Name = "btnActualizarCliente"
        Me.btnActualizarCliente.Size = New System.Drawing.Size(168, 27)
        Me.btnActualizarCliente.TabIndex = 10
        Me.btnActualizarCliente.Text = "Actualizar Cliente"
        Me.btnActualizarCliente.UseVisualStyleBackColor = True
        '
        'btnBajaCliente
        '
        Me.btnBajaCliente.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!)
        Me.btnBajaCliente.Location = New System.Drawing.Point(227, 322)
        Me.btnBajaCliente.Name = "btnBajaCliente"
        Me.btnBajaCliente.Size = New System.Drawing.Size(121, 27)
        Me.btnBajaCliente.TabIndex = 9
        Me.btnBajaCliente.Text = "Baja Cliente"
        Me.btnBajaCliente.UseVisualStyleBackColor = True
        '
        'btnAltaCliente
        '
        Me.btnAltaCliente.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!)
        Me.btnAltaCliente.Location = New System.Drawing.Point(40, 322)
        Me.btnAltaCliente.Name = "btnAltaCliente"
        Me.btnAltaCliente.Size = New System.Drawing.Size(117, 27)
        Me.btnAltaCliente.TabIndex = 8
        Me.btnAltaCliente.Text = "Alta Cliente"
        Me.btnAltaCliente.UseVisualStyleBackColor = True
        '
        'dgvClientes
        '
        Me.dgvClientes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvClientes.Location = New System.Drawing.Point(59, 74)
        Me.dgvClientes.Name = "dgvClientes"
        Me.dgvClientes.Size = New System.Drawing.Size(664, 194)
        Me.dgvClientes.TabIndex = 7
        '
        'txtBuscarCliente
        '
        Me.txtBuscarCliente.Location = New System.Drawing.Point(622, 368)
        Me.txtBuscarCliente.Name = "txtBuscarCliente"
        Me.txtBuscarCliente.Size = New System.Drawing.Size(136, 20)
        Me.txtBuscarCliente.TabIndex = 12
        '
        'FormClientes
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.txtBuscarCliente)
        Me.Controls.Add(Me.btnBuscarCliente)
        Me.Controls.Add(Me.btnActualizarCliente)
        Me.Controls.Add(Me.btnBajaCliente)
        Me.Controls.Add(Me.btnAltaCliente)
        Me.Controls.Add(Me.dgvClientes)
        Me.Name = "FormClientes"
        Me.Text = "FormClientes"
        CType(Me.dgvClientes, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btnBuscarCliente As Button
    Friend WithEvents btnActualizarCliente As Button
    Friend WithEvents btnBajaCliente As Button
    Friend WithEvents btnAltaCliente As Button
    Friend WithEvents dgvClientes As DataGridView
    Friend WithEvents txtBuscarCliente As TextBox
End Class
