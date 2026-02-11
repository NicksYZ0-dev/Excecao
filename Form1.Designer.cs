namespace Excecao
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
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            txtNumero1 = new TextBox();
            txtNumero2 = new TextBox();
            btnDividir = new Button();
            lblResultado = new Label();
            lstLog = new ListBox();
            SuspendLayout();
            // 
            // txtNumero1
            // 
            txtNumero1.Location = new Point(52, 44);
            txtNumero1.Name = "txtNumero1";
            txtNumero1.Size = new Size(89, 23);
            txtNumero1.TabIndex = 0;
            // 
            // txtNumero2
            // 
            txtNumero2.Location = new Point(162, 44);
            txtNumero2.Name = "txtNumero2";
            txtNumero2.Size = new Size(96, 23);
            txtNumero2.TabIndex = 1;
            // 
            // btnDividir
            // 
            btnDividir.Location = new Point(280, 44);
            btnDividir.Name = "btnDividir";
            btnDividir.Size = new Size(75, 23);
            btnDividir.TabIndex = 2;
            btnDividir.Text = "button1";
            btnDividir.UseVisualStyleBackColor = true;
            btnDividir.Click += btnDividir_Click_1;
            // 
            // lblResultado
            // 
            lblResultado.AutoSize = true;
            lblResultado.BackColor = SystemColors.ButtonHighlight;
            lblResultado.Location = new Point(52, 93);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(38, 15);
            lblResultado.TabIndex = 3;
            lblResultado.Text = "label1";
            // 
            // lstLog
            // 
            lstLog.FormattingEnabled = true;
            lstLog.Location = new Point(52, 145);
            lstLog.Name = "lstLog";
            lstLog.Size = new Size(432, 94);
            lstLog.TabIndex = 4;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(538, 355);
            Controls.Add(lstLog);
            Controls.Add(lblResultado);
            Controls.Add(btnDividir);
            Controls.Add(txtNumero2);
            Controls.Add(txtNumero1);
            Name = "Form1";
            Text = "Excesion";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private TextBox txtNumero1;
        private TextBox txtNumero2;
        private Button btnDividir;
        private Label lblResultado;
        private ListBox lstLog;
    }
}
