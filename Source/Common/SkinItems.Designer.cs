namespace My.Common
{
    partial class SkinItems
    {
        /// <summary> 
        /// Variabile di progettazione necessaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Liberare le risorse in uso.
        /// </summary>
        /// <param name="disposing">ha valore true se le risorse gestite devono essere eliminate, false in caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Codice generato da Progettazione componenti

        /// <summary> 
        /// Metodo necessario per il supporto della finestra di progettazione. Non modificare 
        /// il contenuto del metodo con l'editor di codice.
        /// </summary>
        private void InitializeComponent()
        {
            this.itemsTabControl = new System.Windows.Forms.TabControl();
            this.linksTabPage = new System.Windows.Forms.TabPage();
            this.skinLinksTreeView = new System.Windows.Forms.TreeView();
            this.skinTabPage = new System.Windows.Forms.TabPage();
            this.skinFilesListBox = new System.Windows.Forms.ListBox();
            this.itemsTabControl.SuspendLayout();
            this.linksTabPage.SuspendLayout();
            this.skinTabPage.SuspendLayout();
            this.SuspendLayout();
            // 
            // itemsTabControl
            // 
            this.itemsTabControl.Controls.Add(this.linksTabPage);
            this.itemsTabControl.Controls.Add(this.skinTabPage);
            this.itemsTabControl.ItemSize = new System.Drawing.Size(74, 18);
            this.itemsTabControl.Location = new System.Drawing.Point(0, 0);
            this.itemsTabControl.Name = "itemsTabControl";
            this.itemsTabControl.SelectedIndex = 0;
            this.itemsTabControl.Size = new System.Drawing.Size(247, 573);
            this.itemsTabControl.TabIndex = 1;
            this.itemsTabControl.SelectedIndexChanged += new System.EventHandler(this.itemsTabControl_SelectedIndexChanged);
            this.itemsTabControl.Click += new System.EventHandler(this.itemsTabControl_Click);
            // 
            // linksTabPage
            // 
            this.linksTabPage.Controls.Add(this.skinLinksTreeView);
            this.linksTabPage.Location = new System.Drawing.Point(4, 22);
            this.linksTabPage.Name = "linksTabPage";
            this.linksTabPage.Padding = new System.Windows.Forms.Padding(3);
            this.linksTabPage.Size = new System.Drawing.Size(239, 547);
            this.linksTabPage.TabIndex = 0;
            this.linksTabPage.Text = "Default Links";
            this.linksTabPage.UseVisualStyleBackColor = true;
            // 
            // skinLinksTreeView
            // 
            this.skinLinksTreeView.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(220)))), ((int)(((byte)(227)))));
            this.skinLinksTreeView.FullRowSelect = true;
            this.skinLinksTreeView.HideSelection = false;
            this.skinLinksTreeView.Location = new System.Drawing.Point(1, 5);
            this.skinLinksTreeView.Name = "skinLinksTreeView";
            this.skinLinksTreeView.Size = new System.Drawing.Size(235, 538);
            this.skinLinksTreeView.TabIndex = 1;
            this.skinLinksTreeView.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.skinLinksTreeView_AfterSelect);
            this.skinLinksTreeView.DoubleClick += new System.EventHandler(this.skinLinksTreeView_DoubleClick);
            this.skinLinksTreeView.Enter += new System.EventHandler(this.skinLinksTreeView_Enter);
            // 
            // skinTabPage
            // 
            this.skinTabPage.Controls.Add(this.skinFilesListBox);
            this.skinTabPage.Location = new System.Drawing.Point(4, 22);
            this.skinTabPage.Name = "skinTabPage";
            this.skinTabPage.Padding = new System.Windows.Forms.Padding(3);
            this.skinTabPage.Size = new System.Drawing.Size(239, 547);
            this.skinTabPage.TabIndex = 1;
            this.skinTabPage.Text = "Skin Files";
            this.skinTabPage.UseVisualStyleBackColor = true;
            // 
            // skinFilesListBox
            // 
            this.skinFilesListBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(220)))), ((int)(((byte)(227)))));
            this.skinFilesListBox.FormattingEnabled = true;
            this.skinFilesListBox.Location = new System.Drawing.Point(1, 5);
            this.skinFilesListBox.Name = "skinFilesListBox";
            this.skinFilesListBox.Size = new System.Drawing.Size(235, 537);
            this.skinFilesListBox.TabIndex = 0;
            this.skinFilesListBox.SelectedIndexChanged += new System.EventHandler(this.skinFilesListBox_SelectedIndexChanged);
            this.skinFilesListBox.DoubleClick += new System.EventHandler(this.skinFilesListBox_DoubleClick);
            this.skinFilesListBox.Enter += new System.EventHandler(this.skinFilesListBox_Enter);
            // 
            // SkinItems
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.itemsTabControl);
            this.Name = "SkinItems";
            this.Size = new System.Drawing.Size(247, 573);
            this.SizeChanged += new System.EventHandler(this.SkinItemsControl_SizeChanged);
            this.itemsTabControl.ResumeLayout(false);
            this.linksTabPage.ResumeLayout(false);
            this.skinTabPage.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl itemsTabControl;
        private System.Windows.Forms.TabPage linksTabPage;
        private System.Windows.Forms.TreeView skinLinksTreeView;
        private System.Windows.Forms.TabPage skinTabPage;
        private System.Windows.Forms.ListBox skinFilesListBox;
    }
}
