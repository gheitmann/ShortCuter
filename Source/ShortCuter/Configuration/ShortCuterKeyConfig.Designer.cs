namespace ShortCuter.Configuration
{
    partial class ShortCuterKeyConfig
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.keyGroupBox = new System.Windows.Forms.GroupBox();
            this.keyLabel = new System.Windows.Forms.Label();
            this.okPictureBox = new System.Windows.Forms.PictureBox();
            this.keyGroupBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.okPictureBox)).BeginInit();
            this.SuspendLayout();
            // 
            // keyGroupBox
            // 
            this.keyGroupBox.Controls.Add(this.keyLabel);
            this.keyGroupBox.Location = new System.Drawing.Point(1, 1);
            this.keyGroupBox.Name = "keyGroupBox";
            this.keyGroupBox.Size = new System.Drawing.Size(175, 55);
            this.keyGroupBox.TabIndex = 0;
            this.keyGroupBox.TabStop = false;
            this.keyGroupBox.Text = " Key [KeyCode]";
            // 
            // keyLabel
            // 
            this.keyLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.keyLabel.Location = new System.Drawing.Point(6, 24);
            this.keyLabel.Name = "keyLabel";
            this.keyLabel.Size = new System.Drawing.Size(163, 23);
            this.keyLabel.TabIndex = 0;
            this.keyLabel.Text = "?";
            this.keyLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // okPictureBox
            // 
            this.okPictureBox.Image = global::ShortCuter.Properties.Resources.Ok;
            this.okPictureBox.Location = new System.Drawing.Point(193, 15);
            this.okPictureBox.Name = "okPictureBox";
            this.okPictureBox.Size = new System.Drawing.Size(32, 32);
            this.okPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.okPictureBox.TabIndex = 1;
            this.okPictureBox.TabStop = false;
            this.okPictureBox.Click += new System.EventHandler(this.okPictureBox_Click);
            // 
            // ShortCuterKeyConfig
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(239, 57);
            this.Controls.Add(this.okPictureBox);
            this.Controls.Add(this.keyGroupBox);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ShortCuterKeyConfig";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "ShortCut\'s Key";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.ShortCuterKeyConfig_FormClosing);
            this.Load += new System.EventHandler(this.ShortCuterKeyConfig_Load);
            this.keyGroupBox.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.okPictureBox)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox keyGroupBox;
        private System.Windows.Forms.Label keyLabel;
        private System.Windows.Forms.PictureBox okPictureBox;
    }
}