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
        TabControl1 = New TabControl()
        TabPage2 = New TabPage()
        Button2 = New Button()
        ComboBox2 = New ComboBox()
        Label2 = New Label()
        TabPage1 = New TabPage()
        TabPage3 = New TabPage()
        Button1 = New Button()
        CheckBox1 = New CheckBox()
        Label1 = New Label()
        ComboBox1 = New ComboBox()
        TabPage4 = New TabPage()
        MenuStrip1 = New MenuStrip()
        AplicaciónToolStripMenuItem = New ToolStripMenuItem()
        ToolStripMenuItem1 = New ToolStripMenuItem()
        ToolStripSeparator1 = New ToolStripSeparator()
        ConfiguraciónToolStripMenuItem = New ToolStripMenuItem()
        InfoToolStripMenuItem = New ToolStripMenuItem()
        DocumentaciónToolStripMenuItem = New ToolStripMenuItem()
        ReportarErrorToolStripMenuItem = New ToolStripMenuItem()
        ActualizarToolStripMenuItem = New ToolStripMenuItem()
        ToolStripSeparator2 = New ToolStripSeparator()
        SalirToolStripMenuItem = New ToolStripMenuItem()
        StatusStrip1 = New StatusStrip()
        TabControl1.SuspendLayout()
        TabPage2.SuspendLayout()
        TabPage3.SuspendLayout()
        MenuStrip1.SuspendLayout()
        SuspendLayout()
        ' 
        ' TabControl1
        ' 
        TabControl1.Controls.Add(TabPage1)
        TabControl1.Controls.Add(TabPage2)
        TabControl1.Controls.Add(TabPage3)
        TabControl1.Controls.Add(TabPage4)
        TabControl1.Dock = DockStyle.Fill
        TabControl1.Location = New Point(0, 40)
        TabControl1.Name = "TabControl1"
        TabControl1.SelectedIndex = 0
        TabControl1.Size = New Size(1036, 225)
        TabControl1.TabIndex = 0
        ' 
        ' TabPage2
        ' 
        TabPage2.Controls.Add(Button2)
        TabPage2.Controls.Add(ComboBox2)
        TabPage2.Controls.Add(Label2)
        TabPage2.Location = New Point(8, 46)
        TabPage2.Name = "TabPage2"
        TabPage2.Padding = New Padding(3)
        TabPage2.Size = New Size(1020, 171)
        TabPage2.TabIndex = 0
        TabPage2.Text = "Ventana"
        TabPage2.UseVisualStyleBackColor = True
        ' 
        ' Button2
        ' 
        Button2.Location = New Point(869, 70)
        Button2.Name = "Button2"
        Button2.Size = New Size(134, 40)
        Button2.TabIndex = 2
        Button2.Text = "Actualizar"
        Button2.UseVisualStyleBackColor = True
        ' 
        ' ComboBox2
        ' 
        ComboBox2.FormattingEnabled = True
        ComboBox2.Location = New Point(19, 71)
        ComboBox2.Name = "ComboBox2"
        ComboBox2.Size = New Size(832, 40)
        ComboBox2.TabIndex = 1
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(19, 36)
        Label2.Name = "Label2"
        Label2.Size = New Size(227, 32)
        Label2.TabIndex = 0
        Label2.Text = "Seleccionar ventana"
        ' 
        ' TabPage1
        ' 
        TabPage1.Location = New Point(8, 46)
        TabPage1.Name = "TabPage1"
        TabPage1.Padding = New Padding(3)
        TabPage1.Size = New Size(1020, 171)
        TabPage1.TabIndex = 1
        TabPage1.Text = "Pantalla"
        TabPage1.UseVisualStyleBackColor = True
        ' 
        ' TabPage3
        ' 
        TabPage3.Controls.Add(Button1)
        TabPage3.Controls.Add(CheckBox1)
        TabPage3.Controls.Add(Label1)
        TabPage3.Controls.Add(ComboBox1)
        TabPage3.Location = New Point(8, 46)
        TabPage3.Name = "TabPage3"
        TabPage3.Size = New Size(1020, 171)
        TabPage3.TabIndex = 2
        TabPage3.Text = "Recuadro"
        TabPage3.UseVisualStyleBackColor = True
        ' 
        ' Button1
        ' 
        Button1.Location = New Point(720, 31)
        Button1.Name = "Button1"
        Button1.Size = New Size(275, 98)
        Button1.TabIndex = 3
        Button1.Text = "Comenzar"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' CheckBox1
        ' 
        CheckBox1.AutoSize = True
        CheckBox1.Location = New Point(306, 82)
        CheckBox1.Name = "CheckBox1"
        CheckBox1.Size = New Size(319, 36)
        CheckBox1.TabIndex = 2
        CheckBox1.Text = "Selección manual de área"
        CheckBox1.UseVisualStyleBackColor = True
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(30, 31)
        Label1.Name = "Label1"
        Label1.Size = New Size(228, 32)
        Label1.TabIndex = 1
        Label1.Text = "Tamaño predefinído"
        ' 
        ' ComboBox1
        ' 
        ComboBox1.FormattingEnabled = True
        ComboBox1.Location = New Point(30, 78)
        ComboBox1.Name = "ComboBox1"
        ComboBox1.Size = New Size(242, 40)
        ComboBox1.TabIndex = 0
        ' 
        ' TabPage4
        ' 
        TabPage4.Location = New Point(8, 46)
        TabPage4.Name = "TabPage4"
        TabPage4.Size = New Size(1020, 171)
        TabPage4.TabIndex = 3
        TabPage4.Text = "Libre"
        TabPage4.UseVisualStyleBackColor = True
        ' 
        ' MenuStrip1
        ' 
        MenuStrip1.ImageScalingSize = New Size(32, 32)
        MenuStrip1.Items.AddRange(New ToolStripItem() {AplicaciónToolStripMenuItem})
        MenuStrip1.Location = New Point(0, 0)
        MenuStrip1.Name = "MenuStrip1"
        MenuStrip1.Size = New Size(1036, 40)
        MenuStrip1.TabIndex = 1
        MenuStrip1.Text = "MenuStrip1"
        ' 
        ' AplicaciónToolStripMenuItem
        ' 
        AplicaciónToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {ToolStripMenuItem1, ToolStripSeparator1, ConfiguraciónToolStripMenuItem, InfoToolStripMenuItem, ActualizarToolStripMenuItem, ToolStripSeparator2, SalirToolStripMenuItem})
        AplicaciónToolStripMenuItem.Name = "AplicaciónToolStripMenuItem"
        AplicaciónToolStripMenuItem.Size = New Size(143, 36)
        AplicaciónToolStripMenuItem.Text = "&Aplicación"
        ' 
        ' ToolStripMenuItem1
        ' 
        ToolStripMenuItem1.Name = "ToolStripMenuItem1"
        ToolStripMenuItem1.ShortcutKeys = Keys.Control Or Keys.Down
        ToolStripMenuItem1.Size = New Size(382, 44)
        ToolStripMenuItem1.Text = "&Minimizar"
        ' 
        ' ToolStripSeparator1
        ' 
        ToolStripSeparator1.Name = "ToolStripSeparator1"
        ToolStripSeparator1.Size = New Size(379, 6)
        ' 
        ' ConfiguraciónToolStripMenuItem
        ' 
        ConfiguraciónToolStripMenuItem.Name = "ConfiguraciónToolStripMenuItem"
        ConfiguraciónToolStripMenuItem.ShortcutKeys = Keys.Control Or Keys.O
        ConfiguraciónToolStripMenuItem.Size = New Size(382, 44)
        ConfiguraciónToolStripMenuItem.Text = "&Configuración"
        ' 
        ' InfoToolStripMenuItem
        ' 
        InfoToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {DocumentaciónToolStripMenuItem, ReportarErrorToolStripMenuItem})
        InfoToolStripMenuItem.Name = "InfoToolStripMenuItem"
        InfoToolStripMenuItem.Size = New Size(382, 44)
        InfoToolStripMenuItem.Text = "Info"
        ' 
        ' DocumentaciónToolStripMenuItem
        ' 
        DocumentaciónToolStripMenuItem.Name = "DocumentaciónToolStripMenuItem"
        DocumentaciónToolStripMenuItem.ShortcutKeys = Keys.F1
        DocumentaciónToolStripMenuItem.Size = New Size(355, 44)
        DocumentaciónToolStripMenuItem.Text = "Documentación"
        ' 
        ' ReportarErrorToolStripMenuItem
        ' 
        ReportarErrorToolStripMenuItem.Name = "ReportarErrorToolStripMenuItem"
        ReportarErrorToolStripMenuItem.ShortcutKeys = Keys.F2
        ReportarErrorToolStripMenuItem.Size = New Size(355, 44)
        ReportarErrorToolStripMenuItem.Text = "&Reportar error"
        ' 
        ' ActualizarToolStripMenuItem
        ' 
        ActualizarToolStripMenuItem.Name = "ActualizarToolStripMenuItem"
        ActualizarToolStripMenuItem.ShortcutKeys = Keys.F5
        ActualizarToolStripMenuItem.Size = New Size(382, 44)
        ActualizarToolStripMenuItem.Text = "Act&ualizar"
        ' 
        ' ToolStripSeparator2
        ' 
        ToolStripSeparator2.Name = "ToolStripSeparator2"
        ToolStripSeparator2.Size = New Size(379, 6)
        ' 
        ' SalirToolStripMenuItem
        ' 
        SalirToolStripMenuItem.Name = "SalirToolStripMenuItem"
        SalirToolStripMenuItem.ShortcutKeys = Keys.Alt Or Keys.F4
        SalirToolStripMenuItem.Size = New Size(382, 44)
        SalirToolStripMenuItem.Text = "Sal&ir"
        ' 
        ' StatusStrip1
        ' 
        StatusStrip1.ImageScalingSize = New Size(32, 32)
        StatusStrip1.Location = New Point(0, 265)
        StatusStrip1.Name = "StatusStrip1"
        StatusStrip1.Size = New Size(1036, 22)
        StatusStrip1.TabIndex = 2
        StatusStrip1.Text = "StatusStrip1"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(13F, 32F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1036, 287)
        Controls.Add(TabControl1)
        Controls.Add(StatusStrip1)
        Controls.Add(MenuStrip1)
        MainMenuStrip = MenuStrip1
        Name = "Form1"
        Text = "Tallazo | Capturar pantalla"
        TabControl1.ResumeLayout(False)
        TabPage2.ResumeLayout(False)
        TabPage2.PerformLayout()
        TabPage3.ResumeLayout(False)
        TabPage3.PerformLayout()
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents TabControl1 As TabControl
    Friend WithEvents TabPage2 As TabPage
    Friend WithEvents TabPage1 As TabPage
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents AplicaciónToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ToolStripMenuItem1 As ToolStripMenuItem
    Friend WithEvents ToolStripSeparator1 As ToolStripSeparator
    Friend WithEvents ConfiguraciónToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ActualizarToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ToolStripSeparator2 As ToolStripSeparator
    Friend WithEvents StatusStrip1 As StatusStrip
    Friend WithEvents TabPage3 As TabPage
    Friend WithEvents CheckBox1 As CheckBox
    Friend WithEvents Label1 As Label
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents TabPage4 As TabPage
    Friend WithEvents InfoToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents DocumentaciónToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ReportarErrorToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SalirToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents Button1 As Button
    Friend WithEvents ComboBox2 As ComboBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Button2 As Button

End Class
