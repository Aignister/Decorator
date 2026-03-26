namespace Patron_de_diseno_Decorator_Equipos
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
            cmbArmas = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            chkScope = new CheckBox();
            chkHandle = new CheckBox();
            chkExtendedMag = new CheckBox();
            chkSilencer = new CheckBox();
            btnPedir = new Button();
            textResultado = new TextBox();
            SuspendLayout();
            // 
            // cmbArmas
            // 
            cmbArmas.FormattingEnabled = true;
            cmbArmas.Location = new Point(130, 88);
            cmbArmas.Name = "cmbArmas";
            cmbArmas.Size = new Size(172, 28);
            cmbArmas.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(130, 52);
            label1.Name = "label1";
            label1.Size = new Size(51, 20);
            label1.TabIndex = 1;
            label1.Text = "Armas";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(130, 154);
            label2.Name = "label2";
            label2.Size = new Size(80, 20);
            label2.TabIndex = 2;
            label2.Text = "Accesorios";
            // 
            // chkScope
            // 
            chkScope.AutoSize = true;
            chkScope.Location = new Point(134, 200);
            chkScope.Name = "chkScope";
            chkScope.Size = new Size(61, 24);
            chkScope.TabIndex = 3;
            chkScope.Text = "Mira";
            chkScope.UseVisualStyleBackColor = true;
            // 
            // chkHandle
            // 
            chkHandle.AutoSize = true;
            chkHandle.Location = new Point(134, 240);
            chkHandle.Name = "chkHandle";
            chkHandle.Size = new Size(110, 24);
            chkHandle.TabIndex = 4;
            chkHandle.Text = "Enpuñadura";
            chkHandle.UseVisualStyleBackColor = true;
            // 
            // chkExtendedMag
            // 
            chkExtendedMag.AutoSize = true;
            chkExtendedMag.Location = new Point(134, 283);
            chkExtendedMag.Name = "chkExtendedMag";
            chkExtendedMag.Size = new Size(168, 24);
            chkExtendedMag.TabIndex = 5;
            chkExtendedMag.Text = "Cargador extendidio";
            chkExtendedMag.UseVisualStyleBackColor = true;
            // 
            // chkSilencer
            // 
            chkSilencer.AutoSize = true;
            chkSilencer.Location = new Point(134, 322);
            chkSilencer.Name = "chkSilencer";
            chkSilencer.Size = new Size(105, 24);
            chkSilencer.TabIndex = 6;
            chkSilencer.Text = "Silenciador";
            chkSilencer.UseVisualStyleBackColor = true;
            // 
            // btnPedir
            // 
            btnPedir.Location = new Point(562, 88);
            btnPedir.Name = "btnPedir";
            btnPedir.Size = new Size(94, 29);
            btnPedir.TabIndex = 7;
            btnPedir.Text = "Ordenar";
            btnPedir.UseVisualStyleBackColor = true;
            btnPedir.Click += button1_Click;
            // 
            // textResultado
            // 
            textResultado.Location = new Point(442, 142);
            textResultado.Multiline = true;
            textResultado.Name = "textResultado";
            textResultado.ReadOnly = true;
            textResultado.ScrollBars = ScrollBars.Vertical;
            textResultado.Size = new Size(335, 227);
            textResultado.TabIndex = 8;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(textResultado);
            Controls.Add(btnPedir);
            Controls.Add(chkSilencer);
            Controls.Add(chkExtendedMag);
            Controls.Add(chkHandle);
            Controls.Add(chkScope);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(cmbArmas);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbArmas;
        private Label label1;
        private Label label2;
        private CheckBox chkScope;
        private CheckBox chkHandle;
        private CheckBox chkExtendedMag;
        private CheckBox chkSilencer;
        private Button btnPedir;
        private TextBox textResultado;
    }
}
