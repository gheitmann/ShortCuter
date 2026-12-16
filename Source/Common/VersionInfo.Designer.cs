namespace My.Common
{
    partial class VersionInfo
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(VersionInfo));
            this.okPictureBox = new System.Windows.Forms.PictureBox();
            this.logoPictureBox = new System.Windows.Forms.PictureBox();
            this.headerLabel = new System.Windows.Forms.Label();
            this.infoGroupBox = new System.Windows.Forms.GroupBox();
            this.buildDateLabel = new System.Windows.Forms.Label();
            this.authorLabel = new System.Windows.Forms.Label();
            this.descriptionLabel = new System.Windows.Forms.Label();
            this.titleLabel = new System.Windows.Forms.Label();
            this.fileLabel = new System.Windows.Forms.Label();
            this.versionLabel = new System.Windows.Forms.Label();
            this.versionHeaderLabel = new System.Windows.Forms.Label();
            this.buildDateHeaderLabel = new System.Windows.Forms.Label();
            this.authorHeaderLabel = new System.Windows.Forms.Label();
            this.descriptionHeaderLabel = new System.Windows.Forms.Label();
            this.titleHeaderLabel = new System.Windows.Forms.Label();
            this.fileHeaderLabel = new System.Windows.Forms.Label();
            this.forumLinkLabel = new System.Windows.Forms.LinkLabel();
            this.wikiLinkLabel = new System.Windows.Forms.LinkLabel();
            this.internetPictureBox = new System.Windows.Forms.PictureBox();
            this.commentLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.okPictureBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.logoPictureBox)).BeginInit();
            this.infoGroupBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.internetPictureBox)).BeginInit();
            this.SuspendLayout();
            // 
            // okPictureBox
            // 
            this.okPictureBox.BackColor = System.Drawing.Color.Transparent;
            this.okPictureBox.Image = ((System.Drawing.Image)(resources.GetObject("okPictureBox.Image")));
            this.okPictureBox.Location = new System.Drawing.Point(450, 2);
            this.okPictureBox.Name = "okPictureBox";
            this.okPictureBox.Size = new System.Drawing.Size(32, 32);
            this.okPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.okPictureBox.TabIndex = 0;
            this.okPictureBox.TabStop = false;
            this.okPictureBox.Click += new System.EventHandler(this.okPictureBox_Click);
            // 
            // logoPictureBox
            // 
            this.logoPictureBox.BackColor = System.Drawing.Color.Transparent;
            this.logoPictureBox.Location = new System.Drawing.Point(12, 86);
            this.logoPictureBox.Name = "logoPictureBox";
            this.logoPictureBox.Size = new System.Drawing.Size(128, 128);
            this.logoPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.logoPictureBox.TabIndex = 1;
            this.logoPictureBox.TabStop = false;
            this.logoPictureBox.MouseDown += new System.Windows.Forms.MouseEventHandler(this.VersionInfo_MouseDown);
            this.logoPictureBox.MouseMove += new System.Windows.Forms.MouseEventHandler(this.VersionInfo_MouseMove);
            this.logoPictureBox.MouseUp += new System.Windows.Forms.MouseEventHandler(this.VersionInfo_MouseUp);
            // 
            // headerLabel
            // 
            this.headerLabel.BackColor = System.Drawing.Color.Transparent;
            this.headerLabel.Font = new System.Drawing.Font("Vineta BT", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.headerLabel.ForeColor = System.Drawing.Color.White;
            this.headerLabel.Location = new System.Drawing.Point(0, 0);
            this.headerLabel.Name = "headerLabel";
            this.headerLabel.Size = new System.Drawing.Size(500, 36);
            this.headerLabel.TabIndex = 2;
            this.headerLabel.Text = "Version Information";
            this.headerLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.headerLabel.MouseDown += new System.Windows.Forms.MouseEventHandler(this.VersionInfo_MouseDown);
            this.headerLabel.MouseMove += new System.Windows.Forms.MouseEventHandler(this.VersionInfo_MouseMove);
            this.headerLabel.MouseUp += new System.Windows.Forms.MouseEventHandler(this.VersionInfo_MouseUp);
            // 
            // infoGroupBox
            // 
            this.infoGroupBox.BackColor = System.Drawing.Color.Transparent;
            this.infoGroupBox.Controls.Add(this.buildDateLabel);
            this.infoGroupBox.Controls.Add(this.authorLabel);
            this.infoGroupBox.Controls.Add(this.descriptionLabel);
            this.infoGroupBox.Controls.Add(this.titleLabel);
            this.infoGroupBox.Controls.Add(this.fileLabel);
            this.infoGroupBox.Controls.Add(this.versionLabel);
            this.infoGroupBox.Controls.Add(this.versionHeaderLabel);
            this.infoGroupBox.Controls.Add(this.buildDateHeaderLabel);
            this.infoGroupBox.Controls.Add(this.authorHeaderLabel);
            this.infoGroupBox.Controls.Add(this.descriptionHeaderLabel);
            this.infoGroupBox.Controls.Add(this.titleHeaderLabel);
            this.infoGroupBox.Controls.Add(this.fileHeaderLabel);
            this.infoGroupBox.Location = new System.Drawing.Point(164, 56);
            this.infoGroupBox.Name = "infoGroupBox";
            this.infoGroupBox.Size = new System.Drawing.Size(317, 188);
            this.infoGroupBox.TabIndex = 3;
            this.infoGroupBox.TabStop = false;
            // 
            // buildDateLabel
            // 
            this.buildDateLabel.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buildDateLabel.ForeColor = System.Drawing.Color.Navy;
            this.buildDateLabel.Location = new System.Drawing.Point(109, 152);
            this.buildDateLabel.Name = "buildDateLabel";
            this.buildDateLabel.Size = new System.Drawing.Size(202, 16);
            this.buildDateLabel.TabIndex = 11;
            this.buildDateLabel.Text = "build date";
            this.buildDateLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // authorLabel
            // 
            this.authorLabel.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.authorLabel.ForeColor = System.Drawing.Color.Navy;
            this.authorLabel.Location = new System.Drawing.Point(109, 125);
            this.authorLabel.Name = "authorLabel";
            this.authorLabel.Size = new System.Drawing.Size(202, 16);
            this.authorLabel.TabIndex = 10;
            this.authorLabel.Text = "author";
            this.authorLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // descriptionLabel
            // 
            this.descriptionLabel.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.descriptionLabel.ForeColor = System.Drawing.Color.Navy;
            this.descriptionLabel.Location = new System.Drawing.Point(109, 88);
            this.descriptionLabel.Name = "descriptionLabel";
            this.descriptionLabel.Size = new System.Drawing.Size(202, 36);
            this.descriptionLabel.TabIndex = 9;
            this.descriptionLabel.Text = "description";
            this.descriptionLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // titleLabel
            // 
            this.titleLabel.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.titleLabel.ForeColor = System.Drawing.Color.Navy;
            this.titleLabel.Location = new System.Drawing.Point(109, 71);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(202, 16);
            this.titleLabel.TabIndex = 8;
            this.titleLabel.Text = "title";
            this.titleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // fileLabel
            // 
            this.fileLabel.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.fileLabel.ForeColor = System.Drawing.Color.Navy;
            this.fileLabel.Location = new System.Drawing.Point(109, 44);
            this.fileLabel.Name = "fileLabel";
            this.fileLabel.Size = new System.Drawing.Size(202, 16);
            this.fileLabel.TabIndex = 7;
            this.fileLabel.Text = "file";
            this.fileLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // versionLabel
            // 
            this.versionLabel.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.versionLabel.ForeColor = System.Drawing.Color.Navy;
            this.versionLabel.Location = new System.Drawing.Point(109, 17);
            this.versionLabel.Name = "versionLabel";
            this.versionLabel.Size = new System.Drawing.Size(202, 16);
            this.versionLabel.TabIndex = 6;
            this.versionLabel.Text = "version";
            this.versionLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // versionHeaderLabel
            // 
            this.versionHeaderLabel.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.versionHeaderLabel.ForeColor = System.Drawing.Color.Navy;
            this.versionHeaderLabel.Location = new System.Drawing.Point(16, 16);
            this.versionHeaderLabel.Name = "versionHeaderLabel";
            this.versionHeaderLabel.Size = new System.Drawing.Size(87, 19);
            this.versionHeaderLabel.TabIndex = 5;
            this.versionHeaderLabel.Text = "Version:";
            this.versionHeaderLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // buildDateHeaderLabel
            // 
            this.buildDateHeaderLabel.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buildDateHeaderLabel.ForeColor = System.Drawing.Color.Navy;
            this.buildDateHeaderLabel.Location = new System.Drawing.Point(16, 151);
            this.buildDateHeaderLabel.Name = "buildDateHeaderLabel";
            this.buildDateHeaderLabel.Size = new System.Drawing.Size(87, 19);
            this.buildDateHeaderLabel.TabIndex = 4;
            this.buildDateHeaderLabel.Text = "Build Date:";
            this.buildDateHeaderLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // authorHeaderLabel
            // 
            this.authorHeaderLabel.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.authorHeaderLabel.ForeColor = System.Drawing.Color.Navy;
            this.authorHeaderLabel.Location = new System.Drawing.Point(16, 124);
            this.authorHeaderLabel.Name = "authorHeaderLabel";
            this.authorHeaderLabel.Size = new System.Drawing.Size(87, 19);
            this.authorHeaderLabel.TabIndex = 3;
            this.authorHeaderLabel.Text = "Author:";
            this.authorHeaderLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // descriptionHeaderLabel
            // 
            this.descriptionHeaderLabel.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.descriptionHeaderLabel.ForeColor = System.Drawing.Color.Navy;
            this.descriptionHeaderLabel.Location = new System.Drawing.Point(16, 97);
            this.descriptionHeaderLabel.Name = "descriptionHeaderLabel";
            this.descriptionHeaderLabel.Size = new System.Drawing.Size(87, 19);
            this.descriptionHeaderLabel.TabIndex = 2;
            this.descriptionHeaderLabel.Text = "Description:";
            this.descriptionHeaderLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // titleHeaderLabel
            // 
            this.titleHeaderLabel.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.titleHeaderLabel.ForeColor = System.Drawing.Color.Navy;
            this.titleHeaderLabel.Location = new System.Drawing.Point(16, 70);
            this.titleHeaderLabel.Name = "titleHeaderLabel";
            this.titleHeaderLabel.Size = new System.Drawing.Size(87, 19);
            this.titleHeaderLabel.TabIndex = 1;
            this.titleHeaderLabel.Text = "Title:";
            this.titleHeaderLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // fileHeaderLabel
            // 
            this.fileHeaderLabel.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.fileHeaderLabel.ForeColor = System.Drawing.Color.Navy;
            this.fileHeaderLabel.Location = new System.Drawing.Point(16, 43);
            this.fileHeaderLabel.Name = "fileHeaderLabel";
            this.fileHeaderLabel.Size = new System.Drawing.Size(87, 19);
            this.fileHeaderLabel.TabIndex = 0;
            this.fileHeaderLabel.Text = "File:";
            this.fileHeaderLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // forumLinkLabel
            // 
            this.forumLinkLabel.BackColor = System.Drawing.Color.Transparent;
            this.forumLinkLabel.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.forumLinkLabel.LinkColor = System.Drawing.Color.Blue;
            this.forumLinkLabel.Location = new System.Drawing.Point(410, 280);
            this.forumLinkLabel.Name = "forumLinkLabel";
            this.forumLinkLabel.Size = new System.Drawing.Size(40, 15);
            this.forumLinkLabel.TabIndex = 4;
            this.forumLinkLabel.TabStop = true;
            this.forumLinkLabel.Text = "forum";
            this.forumLinkLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.forumLinkLabel.Visible = false;
            this.forumLinkLabel.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.forumLinkLabel_LinkClicked);
            // 
            // wikiLinkLabel
            // 
            this.wikiLinkLabel.BackColor = System.Drawing.Color.Transparent;
            this.wikiLinkLabel.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.wikiLinkLabel.LinkColor = System.Drawing.Color.Blue;
            this.wikiLinkLabel.Location = new System.Drawing.Point(380, 280);
            this.wikiLinkLabel.Name = "wikiLinkLabel";
            this.wikiLinkLabel.Size = new System.Drawing.Size(31, 15);
            this.wikiLinkLabel.TabIndex = 5;
            this.wikiLinkLabel.TabStop = true;
            this.wikiLinkLabel.Text = "wiki";
            this.wikiLinkLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.wikiLinkLabel.Visible = false;
            this.wikiLinkLabel.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.wikiLinkLabel_LinkClicked);
            // 
            // internetPictureBox
            // 
            this.internetPictureBox.BackColor = System.Drawing.Color.Transparent;
            this.internetPictureBox.Image = ((System.Drawing.Image)(resources.GetObject("internetPictureBox.Image")));
            this.internetPictureBox.Location = new System.Drawing.Point(450, 265);
            this.internetPictureBox.Name = "internetPictureBox";
            this.internetPictureBox.Size = new System.Drawing.Size(32, 32);
            this.internetPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.internetPictureBox.TabIndex = 6;
            this.internetPictureBox.TabStop = false;
            this.internetPictureBox.Visible = false;
            // 
            // commentLabel
            // 
            this.commentLabel.BackColor = System.Drawing.Color.Transparent;
            this.commentLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.commentLabel.ForeColor = System.Drawing.Color.DarkViolet;
            this.commentLabel.Location = new System.Drawing.Point(161, 247);
            this.commentLabel.Name = "commentLabel";
            this.commentLabel.Size = new System.Drawing.Size(320, 15);
            this.commentLabel.TabIndex = 7;
            this.commentLabel.Text = "comment";
            this.commentLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.commentLabel.Visible = false;
            // 
            // VersionInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(500, 300);
            this.Controls.Add(this.commentLabel);
            this.Controls.Add(this.internetPictureBox);
            this.Controls.Add(this.wikiLinkLabel);
            this.Controls.Add(this.forumLinkLabel);
            this.Controls.Add(this.infoGroupBox);
            this.Controls.Add(this.okPictureBox);
            this.Controls.Add(this.headerLabel);
            this.Controls.Add(this.logoPictureBox);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "VersionInfo";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.VersionInfo_Paint);
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.VersionInfo_MouseDown);
            this.MouseMove += new System.Windows.Forms.MouseEventHandler(this.VersionInfo_MouseMove);
            this.MouseUp += new System.Windows.Forms.MouseEventHandler(this.VersionInfo_MouseUp);
            ((System.ComponentModel.ISupportInitialize)(this.okPictureBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.logoPictureBox)).EndInit();
            this.infoGroupBox.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.internetPictureBox)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox okPictureBox;
        private System.Windows.Forms.PictureBox logoPictureBox;
        private System.Windows.Forms.Label headerLabel;
        private System.Windows.Forms.GroupBox infoGroupBox;
        private System.Windows.Forms.LinkLabel forumLinkLabel;
        private System.Windows.Forms.LinkLabel wikiLinkLabel;
        private System.Windows.Forms.PictureBox internetPictureBox;
        private System.Windows.Forms.Label fileHeaderLabel;
        private System.Windows.Forms.Label authorHeaderLabel;
        private System.Windows.Forms.Label descriptionHeaderLabel;
        private System.Windows.Forms.Label titleHeaderLabel;
        private System.Windows.Forms.Label buildDateLabel;
        private System.Windows.Forms.Label authorLabel;
        private System.Windows.Forms.Label descriptionLabel;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label fileLabel;
        private System.Windows.Forms.Label versionLabel;
        private System.Windows.Forms.Label versionHeaderLabel;
        private System.Windows.Forms.Label buildDateHeaderLabel;
        private System.Windows.Forms.Label commentLabel;
    }
}