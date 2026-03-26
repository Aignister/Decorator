namespace Decorator_Bridge
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            materialLabel1 = new MaterialSkin.Controls.MaterialLabel();
            cmbArmas = new MaterialSkin.Controls.MaterialComboBox();
            materialLabel2 = new MaterialSkin.Controls.MaterialLabel();
            chkScope = new MaterialSkin.Controls.MaterialCheckbox();
            chkHandle = new MaterialSkin.Controls.MaterialCheckbox();
            chkExtendedMag = new MaterialSkin.Controls.MaterialCheckbox();
            chkSilencer = new MaterialSkin.Controls.MaterialCheckbox();
            materialLabel3 = new MaterialSkin.Controls.MaterialLabel();
            btnPedir = new MaterialSkin.Controls.MaterialButton();
            textResultado = new MaterialSkin.Controls.MaterialMultiLineTextBox();
            materialLabel4 = new MaterialSkin.Controls.MaterialLabel();
            textDisparar = new MaterialSkin.Controls.MaterialMultiLineTextBox();
            chkFire = new MaterialSkin.Controls.MaterialCheckbox();
            chkInspect = new MaterialSkin.Controls.MaterialCheckbox();
            chkReload = new MaterialSkin.Controls.MaterialCheckbox();
            textInspeccionar = new MaterialSkin.Controls.MaterialMultiLineTextBox();
            textRecargar = new MaterialSkin.Controls.MaterialMultiLineTextBox();
            SuspendLayout();
            // 
            // materialLabel1
            // 
            materialLabel1.AutoSize = true;
            materialLabel1.Depth = 0;
            materialLabel1.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel1.Location = new Point(30, 46);
            materialLabel1.MouseState = MaterialSkin.MouseState.HOVER;
            materialLabel1.Name = "materialLabel1";
            materialLabel1.Size = new Size(134, 19);
            materialLabel1.TabIndex = 0;
            materialLabel1.Text = "Armas Disponibles";
            materialLabel1.Click += materialLabel1_Click;
            // 
            // cmbArmas
            // 
            cmbArmas.AutoResize = false;
            cmbArmas.BackColor = Color.FromArgb(255, 255, 255);
            cmbArmas.Depth = 0;
            cmbArmas.DrawMode = DrawMode.OwnerDrawVariable;
            cmbArmas.DropDownHeight = 174;
            cmbArmas.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbArmas.DropDownWidth = 121;
            cmbArmas.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold, GraphicsUnit.Pixel);
            cmbArmas.ForeColor = Color.FromArgb(222, 0, 0, 0);
            cmbArmas.FormattingEnabled = true;
            cmbArmas.IntegralHeight = false;
            cmbArmas.ItemHeight = 43;
            cmbArmas.Location = new Point(30, 79);
            cmbArmas.MaxDropDownItems = 4;
            cmbArmas.MouseState = MaterialSkin.MouseState.OUT;
            cmbArmas.Name = "cmbArmas";
            cmbArmas.Size = new Size(151, 49);
            cmbArmas.StartIndex = 0;
            cmbArmas.TabIndex = 1;
            // 
            // materialLabel2
            // 
            materialLabel2.AutoSize = true;
            materialLabel2.Depth = 0;
            materialLabel2.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel2.Location = new Point(30, 156);
            materialLabel2.MouseState = MaterialSkin.MouseState.HOVER;
            materialLabel2.Name = "materialLabel2";
            materialLabel2.Size = new Size(165, 19);
            materialLabel2.TabIndex = 2;
            materialLabel2.Text = "Accesorios Disponibles";
            // 
            // chkScope
            // 
            chkScope.AutoSize = true;
            chkScope.Depth = 0;
            chkScope.Location = new Point(30, 190);
            chkScope.Margin = new Padding(0);
            chkScope.MouseLocation = new Point(-1, -1);
            chkScope.MouseState = MaterialSkin.MouseState.HOVER;
            chkScope.Name = "chkScope";
            chkScope.ReadOnly = false;
            chkScope.Ripple = true;
            chkScope.Size = new Size(67, 37);
            chkScope.TabIndex = 3;
            chkScope.Text = "Mira";
            chkScope.UseVisualStyleBackColor = true;
            // 
            // chkHandle
            // 
            chkHandle.AutoSize = true;
            chkHandle.Depth = 0;
            chkHandle.Location = new Point(29, 227);
            chkHandle.Margin = new Padding(0);
            chkHandle.MouseLocation = new Point(-1, -1);
            chkHandle.MouseState = MaterialSkin.MouseState.HOVER;
            chkHandle.Name = "chkHandle";
            chkHandle.ReadOnly = false;
            chkHandle.Ripple = true;
            chkHandle.Size = new Size(126, 37);
            chkHandle.TabIndex = 4;
            chkHandle.Text = "Empuñadura";
            chkHandle.UseVisualStyleBackColor = true;
            // 
            // chkExtendedMag
            // 
            chkExtendedMag.AutoSize = true;
            chkExtendedMag.Depth = 0;
            chkExtendedMag.Location = new Point(29, 264);
            chkExtendedMag.Margin = new Padding(0);
            chkExtendedMag.MouseLocation = new Point(-1, -1);
            chkExtendedMag.MouseState = MaterialSkin.MouseState.HOVER;
            chkExtendedMag.Name = "chkExtendedMag";
            chkExtendedMag.ReadOnly = false;
            chkExtendedMag.Ripple = true;
            chkExtendedMag.Size = new Size(174, 37);
            chkExtendedMag.TabIndex = 5;
            chkExtendedMag.Text = "Cargador Extendido";
            chkExtendedMag.UseVisualStyleBackColor = true;
            // 
            // chkSilencer
            // 
            chkSilencer.AutoSize = true;
            chkSilencer.Depth = 0;
            chkSilencer.Location = new Point(29, 302);
            chkSilencer.Margin = new Padding(0);
            chkSilencer.MouseLocation = new Point(-1, -1);
            chkSilencer.MouseState = MaterialSkin.MouseState.HOVER;
            chkSilencer.Name = "chkSilencer";
            chkSilencer.ReadOnly = false;
            chkSilencer.Ripple = true;
            chkSilencer.Size = new Size(114, 37);
            chkSilencer.TabIndex = 6;
            chkSilencer.Text = "Silenciador";
            chkSilencer.UseVisualStyleBackColor = true;
            // 
            // materialLabel3
            // 
            materialLabel3.AutoSize = true;
            materialLabel3.Depth = 0;
            materialLabel3.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel3.Location = new Point(494, 34);
            materialLabel3.MouseState = MaterialSkin.MouseState.HOVER;
            materialLabel3.Name = "materialLabel3";
            materialLabel3.Size = new Size(1, 0);
            materialLabel3.TabIndex = 8;
            // 
            // btnPedir
            // 
            btnPedir.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnPedir.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnPedir.Depth = 0;
            btnPedir.HighEmphasis = true;
            btnPedir.Icon = null;
            btnPedir.Location = new Point(517, 51);
            btnPedir.Margin = new Padding(4, 6, 4, 6);
            btnPedir.MouseState = MaterialSkin.MouseState.HOVER;
            btnPedir.Name = "btnPedir";
            btnPedir.NoAccentTextColor = Color.Empty;
            btnPedir.Size = new Size(88, 36);
            btnPedir.TabIndex = 9;
            btnPedir.Text = "Ordenar";
            btnPedir.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            btnPedir.UseAccentColor = false;
            btnPedir.UseVisualStyleBackColor = true;
            btnPedir.Click += btnPedir_Click;
            // 
            // textResultado
            // 
            textResultado.BackColor = Color.FromArgb(255, 255, 255);
            textResultado.BorderStyle = BorderStyle.None;
            textResultado.Depth = 0;
            textResultado.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            textResultado.ForeColor = Color.FromArgb(222, 0, 0, 0);
            textResultado.Location = new Point(422, 108);
            textResultado.MouseState = MaterialSkin.MouseState.HOVER;
            textResultado.Name = "textResultado";
            textResultado.Size = new Size(312, 247);
            textResultado.TabIndex = 10;
            textResultado.Text = "";
            // 
            // materialLabel4
            // 
            materialLabel4.AutoSize = true;
            materialLabel4.Depth = 0;
            materialLabel4.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel4.Location = new Point(972, 15);
            materialLabel4.MouseState = MaterialSkin.MouseState.HOVER;
            materialLabel4.Name = "materialLabel4";
            materialLabel4.Size = new Size(65, 19);
            materialLabel4.TabIndex = 11;
            materialLabel4.Text = "Acciones";
            // 
            // textDisparar
            // 
            textDisparar.BackColor = Color.FromArgb(255, 255, 255);
            textDisparar.BorderStyle = BorderStyle.None;
            textDisparar.Depth = 0;
            textDisparar.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            textDisparar.ForeColor = Color.FromArgb(222, 0, 0, 0);
            textDisparar.Location = new Point(854, 79);
            textDisparar.MouseState = MaterialSkin.MouseState.HOVER;
            textDisparar.Name = "textDisparar";
            textDisparar.Size = new Size(300, 96);
            textDisparar.TabIndex = 12;
            textDisparar.Text = "";
            // 
            // chkFire
            // 
            chkFire.AutoSize = true;
            chkFire.Depth = 0;
            chkFire.Location = new Point(854, 36);
            chkFire.Margin = new Padding(0);
            chkFire.MouseLocation = new Point(-1, -1);
            chkFire.MouseState = MaterialSkin.MouseState.HOVER;
            chkFire.Name = "chkFire";
            chkFire.ReadOnly = false;
            chkFire.Ripple = true;
            chkFire.Size = new Size(95, 37);
            chkFire.TabIndex = 13;
            chkFire.Text = "Disparar";
            chkFire.UseVisualStyleBackColor = true;
            chkFire.CheckedChanged += chkFire_CheckedChanged;
            // 
            // chkInspect
            // 
            chkInspect.AutoSize = true;
            chkInspect.Depth = 0;
            chkInspect.Location = new Point(854, 178);
            chkInspect.Margin = new Padding(0);
            chkInspect.MouseLocation = new Point(-1, -1);
            chkInspect.MouseState = MaterialSkin.MouseState.HOVER;
            chkInspect.Name = "chkInspect";
            chkInspect.ReadOnly = false;
            chkInspect.Ripple = true;
            chkInspect.Size = new Size(125, 37);
            chkInspect.TabIndex = 14;
            chkInspect.Text = "Inspeccionar";
            chkInspect.UseVisualStyleBackColor = true;
            chkInspect.CheckedChanged += chkInspect_CheckedChanged;
            // 
            // chkReload
            // 
            chkReload.AutoSize = true;
            chkReload.Depth = 0;
            chkReload.Location = new Point(851, 318);
            chkReload.Margin = new Padding(0);
            chkReload.MouseLocation = new Point(-1, -1);
            chkReload.MouseState = MaterialSkin.MouseState.HOVER;
            chkReload.Name = "chkReload";
            chkReload.ReadOnly = false;
            chkReload.Ripple = true;
            chkReload.Size = new Size(98, 37);
            chkReload.TabIndex = 15;
            chkReload.Text = "Recargar";
            chkReload.UseVisualStyleBackColor = true;
            chkReload.CheckedChanged += chkReload_CheckedChanged;
            // 
            // textInspeccionar
            // 
            textInspeccionar.BackColor = Color.FromArgb(255, 255, 255);
            textInspeccionar.BorderStyle = BorderStyle.None;
            textInspeccionar.Depth = 0;
            textInspeccionar.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            textInspeccionar.ForeColor = Color.FromArgb(222, 0, 0, 0);
            textInspeccionar.Location = new Point(854, 218);
            textInspeccionar.MouseState = MaterialSkin.MouseState.HOVER;
            textInspeccionar.Name = "textInspeccionar";
            textInspeccionar.Size = new Size(300, 96);
            textInspeccionar.TabIndex = 16;
            textInspeccionar.Text = "";
            // 
            // textRecargar
            // 
            textRecargar.BackColor = Color.FromArgb(255, 255, 255);
            textRecargar.BorderStyle = BorderStyle.None;
            textRecargar.Depth = 0;
            textRecargar.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            textRecargar.ForeColor = Color.FromArgb(222, 0, 0, 0);
            textRecargar.Location = new Point(854, 358);
            textRecargar.MouseState = MaterialSkin.MouseState.HOVER;
            textRecargar.Name = "textRecargar";
            textRecargar.Size = new Size(300, 97);
            textRecargar.TabIndex = 17;
            textRecargar.Text = "";
            textRecargar.TextChanged += textRecargar_TextChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1243, 538);
            Controls.Add(textRecargar);
            Controls.Add(textInspeccionar);
            Controls.Add(chkReload);
            Controls.Add(chkInspect);
            Controls.Add(chkFire);
            Controls.Add(textDisparar);
            Controls.Add(materialLabel4);
            Controls.Add(textResultado);
            Controls.Add(btnPedir);
            Controls.Add(materialLabel3);
            Controls.Add(chkSilencer);
            Controls.Add(chkExtendedMag);
            Controls.Add(chkHandle);
            Controls.Add(chkScope);
            Controls.Add(materialLabel2);
            Controls.Add(cmbArmas);
            Controls.Add(materialLabel1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MaterialSkin.Controls.MaterialLabel materialLabel1;
        private MaterialSkin.Controls.MaterialComboBox cmbArmas;
        private MaterialSkin.Controls.MaterialLabel materialLabel2;
        private MaterialSkin.Controls.MaterialCheckbox chkScope;
        private MaterialSkin.Controls.MaterialCheckbox chkHandle;
        private MaterialSkin.Controls.MaterialCheckbox chkExtendedMag;
        private MaterialSkin.Controls.MaterialCheckbox chkSilencer;
        private MaterialSkin.Controls.MaterialLabel materialLabel3;
        private MaterialSkin.Controls.MaterialButton btnPedir;
        private MaterialSkin.Controls.MaterialMultiLineTextBox textResultado;
        private MaterialSkin.Controls.MaterialLabel materialLabel4;
        private MaterialSkin.Controls.MaterialMultiLineTextBox textDisparar;
        private MaterialSkin.Controls.MaterialCheckbox chkFire;
        private MaterialSkin.Controls.MaterialCheckbox chkInspect;
        private MaterialSkin.Controls.MaterialCheckbox chkReload;
        private MaterialSkin.Controls.MaterialMultiLineTextBox textInspeccionar;
        private MaterialSkin.Controls.MaterialMultiLineTextBox textRecargar;
    }
}
