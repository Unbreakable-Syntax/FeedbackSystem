namespace CustomControls.ModernControls
{
    partial class ModernTextBox
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.internalTextBox = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // internalTextBox
            // 
            this.internalTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.internalTextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.internalTextBox.Location = new System.Drawing.Point(10, 7);
            this.internalTextBox.Name = "internalTextBox";
            this.internalTextBox.Size = new System.Drawing.Size(230, 15);
            this.internalTextBox.TabIndex = 0;
            this.internalTextBox.Click += new System.EventHandler(this.internalTextBox_Click);
            this.internalTextBox.TextChanged += new System.EventHandler(this.internalTextBox_TextChanged);
            this.internalTextBox.Enter += new System.EventHandler(this.internalTextBox_Enter);
            this.internalTextBox.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.internalTextBox_KeyPress);
            this.internalTextBox.Leave += new System.EventHandler(this.internalTextBox_Leave);
            this.internalTextBox.MouseEnter += new System.EventHandler(this.internalTextBox_MouseEnter);
            this.internalTextBox.MouseLeave += new System.EventHandler(this.internalTextBox_MouseLeave);
            // 
            // ModernTextBox
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.internalTextBox);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "modernTextBox";
            this.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.Size = new System.Drawing.Size(250, 30);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TextBox internalTextBox;
    }
}
