namespace ShortCuter.Configuration
{
    partial class ShortCuterConfig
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ShortCuterConfig));
            this.shortCutsDataGridView = new System.Windows.Forms.DataGridView();
            this.linkPropertiesGroupBox = new System.Windows.Forms.GroupBox();
            this.loadParameterGroupBox = new System.Windows.Forms.GroupBox();
            this.loadParameterTextBox = new System.Windows.Forms.TextBox();
            this.windowIdGroupBox = new System.Windows.Forms.GroupBox();
            this.windowIdLabel = new System.Windows.Forms.Label();
            this.skinFileGroupBox = new System.Windows.Forms.GroupBox();
            this.skinFileLabel = new System.Windows.Forms.Label();
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.updateButton = new System.Windows.Forms.Button();
            this.resetButton = new System.Windows.Forms.Button();
            this.rowDownButton = new System.Windows.Forms.Button();
            this.rowUpButton = new System.Windows.Forms.Button();
            this.infoPictureBox = new System.Windows.Forms.PictureBox();
            this.rowRemoveButton = new System.Windows.Forms.Button();
            this.rowAddButton = new System.Windows.Forms.Button();
            this.propLeftPictureBox = new System.Windows.Forms.PictureBox();
            this.saveButton = new System.Windows.Forms.Button();
            this.overridesGroupBox = new System.Windows.Forms.GroupBox();
            this.restoreOvrCheckBox = new System.Windows.Forms.CheckBox();
            this.numLockGroupBox = new System.Windows.Forms.GroupBox();
            this.numLockComboBox = new System.Windows.Forms.ComboBox();
            this.capsLockGroupBox = new System.Windows.Forms.GroupBox();
            this.capsLockComboBox = new System.Windows.Forms.ComboBox();
            this.rowCopyButton = new System.Windows.Forms.Button();
            this.skinNavAddButton = new System.Windows.Forms.Button();
            this.skinNavConfigButton = new System.Windows.Forms.Button();
            this.skinItems = new My.Common.SkinItems();
            ((System.ComponentModel.ISupportInitialize)(this.shortCutsDataGridView)).BeginInit();
            this.linkPropertiesGroupBox.SuspendLayout();
            this.loadParameterGroupBox.SuspendLayout();
            this.windowIdGroupBox.SuspendLayout();
            this.skinFileGroupBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.infoPictureBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.propLeftPictureBox)).BeginInit();
            this.overridesGroupBox.SuspendLayout();
            this.numLockGroupBox.SuspendLayout();
            this.capsLockGroupBox.SuspendLayout();
            this.SuspendLayout();
            // 
            // shortCutsDataGridView
            // 
            this.shortCutsDataGridView.AllowUserToAddRows = false;
            this.shortCutsDataGridView.AllowUserToDeleteRows = false;
            this.shortCutsDataGridView.AllowUserToResizeRows = false;
            this.shortCutsDataGridView.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(220)))), ((int)(((byte)(227)))));
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.shortCutsDataGridView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.shortCutsDataGridView.ColumnHeadersHeight = 30;
            this.shortCutsDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.shortCutsDataGridView.Location = new System.Drawing.Point(6, 304);
            this.shortCutsDataGridView.MultiSelect = false;
            this.shortCutsDataGridView.Name = "shortCutsDataGridView";
            this.shortCutsDataGridView.RowHeadersWidth = 20;
            this.shortCutsDataGridView.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.shortCutsDataGridView.Size = new System.Drawing.Size(1006, 429);
            this.shortCutsDataGridView.TabIndex = 0;
            this.shortCutsDataGridView.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.shortCutsDataGridView_CellDoubleClick);
            this.shortCutsDataGridView.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.shortCutsDataGridView_CellEndEdit);
            this.shortCutsDataGridView.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.shortCutsDataGridView_CellFormatting);
            this.shortCutsDataGridView.CurrentCellChanged += new System.EventHandler(this.shortCutsDataGridView_CurrentCellChanged);
            this.shortCutsDataGridView.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.shortCutsDataGridView_DataError);
            this.shortCutsDataGridView.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(this.shortCutsDataGridView_EditingControlShowing);
            this.shortCutsDataGridView.Enter += new System.EventHandler(this.shortCutsDataGridView_Enter);
            // 
            // linkPropertiesGroupBox
            // 
            this.linkPropertiesGroupBox.Controls.Add(this.loadParameterGroupBox);
            this.linkPropertiesGroupBox.Controls.Add(this.windowIdGroupBox);
            this.linkPropertiesGroupBox.Controls.Add(this.skinFileGroupBox);
            this.linkPropertiesGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.linkPropertiesGroupBox.Location = new System.Drawing.Point(602, 30);
            this.linkPropertiesGroupBox.Name = "linkPropertiesGroupBox";
            this.linkPropertiesGroupBox.Size = new System.Drawing.Size(320, 175);
            this.linkPropertiesGroupBox.TabIndex = 31;
            this.linkPropertiesGroupBox.TabStop = false;
            this.linkPropertiesGroupBox.Text = "Link Properties";
            // 
            // loadParameterGroupBox
            // 
            this.loadParameterGroupBox.Controls.Add(this.loadParameterTextBox);
            this.loadParameterGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.loadParameterGroupBox.Location = new System.Drawing.Point(4, 103);
            this.loadParameterGroupBox.Name = "loadParameterGroupBox";
            this.loadParameterGroupBox.Size = new System.Drawing.Size(312, 68);
            this.loadParameterGroupBox.TabIndex = 37;
            this.loadParameterGroupBox.TabStop = false;
            this.loadParameterGroupBox.Text = "Load Parameter:";
            // 
            // loadParameterTextBox
            // 
            this.loadParameterTextBox.BackColor = System.Drawing.SystemColors.Control;
            this.loadParameterTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.loadParameterTextBox.ForeColor = System.Drawing.Color.Blue;
            this.loadParameterTextBox.Location = new System.Drawing.Point(6, 19);
            this.loadParameterTextBox.Multiline = true;
            this.loadParameterTextBox.Name = "loadParameterTextBox";
            this.loadParameterTextBox.ReadOnly = true;
            this.loadParameterTextBox.Size = new System.Drawing.Size(300, 43);
            this.loadParameterTextBox.TabIndex = 39;
            this.loadParameterTextBox.Text = "-";
            this.loadParameterTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // windowIdGroupBox
            // 
            this.windowIdGroupBox.Controls.Add(this.windowIdLabel);
            this.windowIdGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.windowIdGroupBox.Location = new System.Drawing.Point(4, 63);
            this.windowIdGroupBox.Name = "windowIdGroupBox";
            this.windowIdGroupBox.Size = new System.Drawing.Size(312, 34);
            this.windowIdGroupBox.TabIndex = 36;
            this.windowIdGroupBox.TabStop = false;
            this.windowIdGroupBox.Text = "Window ID:";
            // 
            // windowIdLabel
            // 
            this.windowIdLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.windowIdLabel.ForeColor = System.Drawing.Color.Blue;
            this.windowIdLabel.Location = new System.Drawing.Point(6, 16);
            this.windowIdLabel.Name = "windowIdLabel";
            this.windowIdLabel.Size = new System.Drawing.Size(300, 13);
            this.windowIdLabel.TabIndex = 6;
            this.windowIdLabel.Text = "-";
            this.windowIdLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // skinFileGroupBox
            // 
            this.skinFileGroupBox.Controls.Add(this.skinFileLabel);
            this.skinFileGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.skinFileGroupBox.Location = new System.Drawing.Point(4, 23);
            this.skinFileGroupBox.Name = "skinFileGroupBox";
            this.skinFileGroupBox.Size = new System.Drawing.Size(312, 34);
            this.skinFileGroupBox.TabIndex = 6;
            this.skinFileGroupBox.TabStop = false;
            this.skinFileGroupBox.Text = "Skin File:";
            // 
            // skinFileLabel
            // 
            this.skinFileLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.skinFileLabel.ForeColor = System.Drawing.Color.Blue;
            this.skinFileLabel.Location = new System.Drawing.Point(6, 16);
            this.skinFileLabel.Name = "skinFileLabel";
            this.skinFileLabel.Size = new System.Drawing.Size(300, 13);
            this.skinFileLabel.TabIndex = 2;
            this.skinFileLabel.Text = "-";
            this.skinFileLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // toolTip
            // 
            this.toolTip.ShowAlways = true;
            // 
            // updateButton
            // 
            this.updateButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.updateButton.Location = new System.Drawing.Point(67, 69);
            this.updateButton.Name = "updateButton";
            this.updateButton.Size = new System.Drawing.Size(135, 38);
            this.updateButton.TabIndex = 11;
            this.updateButton.Text = "Save and Close";
            this.updateButton.UseVisualStyleBackColor = false;
            this.updateButton.Click += new System.EventHandler(this.updateButton_Click);
            // 
            // resetButton
            // 
            this.resetButton.Location = new System.Drawing.Point(67, 8);
            this.resetButton.Name = "resetButton";
            this.resetButton.Size = new System.Drawing.Size(133, 23);
            this.resetButton.TabIndex = 9;
            this.resetButton.Text = "Reset Configuration";
            this.resetButton.UseVisualStyleBackColor = true;
            this.resetButton.Click += new System.EventHandler(this.resetButton_Click);
            // 
            // rowDownButton
            // 
            this.rowDownButton.AutoSize = true;
            this.rowDownButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.rowDownButton.Image = global::ShortCuter.Properties.Resources.RowDown;
            this.rowDownButton.Location = new System.Drawing.Point(226, 264);
            this.rowDownButton.Name = "rowDownButton";
            this.rowDownButton.Size = new System.Drawing.Size(38, 38);
            this.rowDownButton.TabIndex = 6;
            this.rowDownButton.UseVisualStyleBackColor = true;
            this.rowDownButton.Click += new System.EventHandler(this.rowDownButton_Click);
            // 
            // rowUpButton
            // 
            this.rowUpButton.AutoSize = true;
            this.rowUpButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.rowUpButton.Image = global::ShortCuter.Properties.Resources.RowUp;
            this.rowUpButton.Location = new System.Drawing.Point(186, 264);
            this.rowUpButton.Name = "rowUpButton";
            this.rowUpButton.Size = new System.Drawing.Size(38, 38);
            this.rowUpButton.TabIndex = 5;
            this.rowUpButton.UseVisualStyleBackColor = true;
            this.rowUpButton.Click += new System.EventHandler(this.rowUpButton_Click);
            // 
            // infoPictureBox
            // 
            this.infoPictureBox.Image = global::ShortCuter.Properties.Resources.Info;
            this.infoPictureBox.Location = new System.Drawing.Point(990, 5);
            this.infoPictureBox.Name = "infoPictureBox";
            this.infoPictureBox.Size = new System.Drawing.Size(24, 24);
            this.infoPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.infoPictureBox.TabIndex = 30;
            this.infoPictureBox.TabStop = false;
            this.infoPictureBox.Click += new System.EventHandler(this.infoPictureBox_Click);
            // 
            // rowRemoveButton
            // 
            this.rowRemoveButton.AutoSize = true;
            this.rowRemoveButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.rowRemoveButton.Image = global::ShortCuter.Properties.Resources.RowRemove;
            this.rowRemoveButton.Location = new System.Drawing.Point(46, 264);
            this.rowRemoveButton.Name = "rowRemoveButton";
            this.rowRemoveButton.Size = new System.Drawing.Size(38, 38);
            this.rowRemoveButton.TabIndex = 2;
            this.rowRemoveButton.UseVisualStyleBackColor = true;
            this.rowRemoveButton.Click += new System.EventHandler(this.rowRemoveButton_Click);
            // 
            // rowAddButton
            // 
            this.rowAddButton.AutoSize = true;
            this.rowAddButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.rowAddButton.Image = global::ShortCuter.Properties.Resources.RowAdd;
            this.rowAddButton.Location = new System.Drawing.Point(6, 264);
            this.rowAddButton.Name = "rowAddButton";
            this.rowAddButton.Size = new System.Drawing.Size(38, 38);
            this.rowAddButton.TabIndex = 1;
            this.rowAddButton.UseVisualStyleBackColor = true;
            this.rowAddButton.Click += new System.EventHandler(this.rowAddButton_Click);
            // 
            // propLeftPictureBox
            // 
            this.propLeftPictureBox.Enabled = false;
            this.propLeftPictureBox.Image = global::ShortCuter.Properties.Resources.ArrowDown;
            this.propLeftPictureBox.Location = new System.Drawing.Point(360, 257);
            this.propLeftPictureBox.Name = "propLeftPictureBox";
            this.propLeftPictureBox.Size = new System.Drawing.Size(131, 56);
            this.propLeftPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.propLeftPictureBox.TabIndex = 23;
            this.propLeftPictureBox.TabStop = false;
            this.propLeftPictureBox.Visible = false;
            // 
            // saveButton
            // 
            this.saveButton.Location = new System.Drawing.Point(67, 35);
            this.saveButton.Name = "saveButton";
            this.saveButton.Size = new System.Drawing.Size(133, 23);
            this.saveButton.TabIndex = 10;
            this.saveButton.Text = "Save Configuration";
            this.saveButton.UseVisualStyleBackColor = true;
            this.saveButton.Click += new System.EventHandler(this.saveButton_Click);
            // 
            // overridesGroupBox
            // 
            this.overridesGroupBox.Controls.Add(this.restoreOvrCheckBox);
            this.overridesGroupBox.Controls.Add(this.numLockGroupBox);
            this.overridesGroupBox.Controls.Add(this.capsLockGroupBox);
            this.overridesGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.overridesGroupBox.Location = new System.Drawing.Point(50, 118);
            this.overridesGroupBox.Name = "overridesGroupBox";
            this.overridesGroupBox.Size = new System.Drawing.Size(165, 135);
            this.overridesGroupBox.TabIndex = 12;
            this.overridesGroupBox.TabStop = false;
            this.overridesGroupBox.Text = "Overrides at Start-Up";
            // 
            // restoreOvrCheckBox
            // 
            this.restoreOvrCheckBox.AutoSize = true;
            this.restoreOvrCheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.restoreOvrCheckBox.Location = new System.Drawing.Point(6, 111);
            this.restoreOvrCheckBox.Name = "restoreOvrCheckBox";
            this.restoreOvrCheckBox.Size = new System.Drawing.Size(151, 17);
            this.restoreOvrCheckBox.TabIndex = 14;
            this.restoreOvrCheckBox.Text = "Restore states when close";
            this.restoreOvrCheckBox.UseVisualStyleBackColor = true;
            // 
            // numLockGroupBox
            // 
            this.numLockGroupBox.Controls.Add(this.numLockComboBox);
            this.numLockGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numLockGroupBox.Location = new System.Drawing.Point(6, 63);
            this.numLockGroupBox.Name = "numLockGroupBox";
            this.numLockGroupBox.Size = new System.Drawing.Size(152, 42);
            this.numLockGroupBox.TabIndex = 13;
            this.numLockGroupBox.TabStop = false;
            this.numLockGroupBox.Text = "Num-Lock Forcing:";
            // 
            // numLockComboBox
            // 
            this.numLockComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.numLockComboBox.FormattingEnabled = true;
            this.numLockComboBox.Location = new System.Drawing.Point(9, 15);
            this.numLockComboBox.Name = "numLockComboBox";
            this.numLockComboBox.Size = new System.Drawing.Size(133, 21);
            this.numLockComboBox.TabIndex = 13;
            // 
            // capsLockGroupBox
            // 
            this.capsLockGroupBox.Controls.Add(this.capsLockComboBox);
            this.capsLockGroupBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.capsLockGroupBox.Location = new System.Drawing.Point(6, 15);
            this.capsLockGroupBox.Name = "capsLockGroupBox";
            this.capsLockGroupBox.Size = new System.Drawing.Size(152, 42);
            this.capsLockGroupBox.TabIndex = 12;
            this.capsLockGroupBox.TabStop = false;
            this.capsLockGroupBox.Text = "Caps-Lock Forcing:";
            // 
            // capsLockComboBox
            // 
            this.capsLockComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.capsLockComboBox.FormattingEnabled = true;
            this.capsLockComboBox.Location = new System.Drawing.Point(9, 15);
            this.capsLockComboBox.Name = "capsLockComboBox";
            this.capsLockComboBox.Size = new System.Drawing.Size(133, 21);
            this.capsLockComboBox.TabIndex = 12;
            // 
            // rowCopyButton
            // 
            this.rowCopyButton.AutoSize = true;
            this.rowCopyButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.rowCopyButton.Image = global::ShortCuter.Properties.Resources.RowCopy;
            this.rowCopyButton.Location = new System.Drawing.Point(96, 264);
            this.rowCopyButton.Name = "rowCopyButton";
            this.rowCopyButton.Size = new System.Drawing.Size(38, 38);
            this.rowCopyButton.TabIndex = 3;
            this.rowCopyButton.UseVisualStyleBackColor = true;
            this.rowCopyButton.Click += new System.EventHandler(this.rowCopyButton_Click);
            // 
            // skinNavAddButton
            // 
            this.skinNavAddButton.AutoSize = true;
            this.skinNavAddButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.skinNavAddButton.Image = global::ShortCuter.Properties.Resources.SkinNavAdd;
            this.skinNavAddButton.Location = new System.Drawing.Point(136, 264);
            this.skinNavAddButton.Name = "skinNavAddButton";
            this.skinNavAddButton.Size = new System.Drawing.Size(38, 38);
            this.skinNavAddButton.TabIndex = 4;
            this.skinNavAddButton.UseVisualStyleBackColor = true;
            this.skinNavAddButton.Click += new System.EventHandler(this.skinNavAddButton_Click);
            // 
            // skinNavConfigButton
            // 
            this.skinNavConfigButton.BackgroundImage = global::ShortCuter.Properties.Resources.SkinNavigator;
            this.skinNavConfigButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.skinNavConfigButton.Location = new System.Drawing.Point(726, 220);
            this.skinNavConfigButton.Name = "skinNavConfigButton";
            this.skinNavConfigButton.Size = new System.Drawing.Size(70, 70);
            this.skinNavConfigButton.TabIndex = 7;
            this.skinNavConfigButton.UseVisualStyleBackColor = true;
            this.skinNavConfigButton.Click += new System.EventHandler(this.skinNavConfigButton_Click);
            // 
            // skinItems
            // 
            this.skinItems.Location = new System.Drawing.Point(266, 8);
            this.skinItems.Name = "skinItems";
            this.skinItems.SelectedIndex = -1;
            this.skinItems.SelectedTab = My.Common.SkinItems.SkinItemsType.Links;
            this.skinItems.Size = new System.Drawing.Size(330, 260);
            this.skinItems.TabIndex = 8;
            this.skinItems.Enter += new System.EventHandler(this.skinItems_Enter);
            this.skinItems.DoubleClick += new System.EventHandler(this.skinItems_DoubleClick);
            this.skinItems.SelectedIndexChanged += new System.EventHandler(this.skinItems_SelectedIndexChanged);
            // 
            // ShortCuterConfig
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1018, 740);
            this.Controls.Add(this.skinNavConfigButton);
            this.Controls.Add(this.skinNavAddButton);
            this.Controls.Add(this.skinItems);
            this.Controls.Add(this.rowCopyButton);
            this.Controls.Add(this.overridesGroupBox);
            this.Controls.Add(this.saveButton);
            this.Controls.Add(this.rowDownButton);
            this.Controls.Add(this.linkPropertiesGroupBox);
            this.Controls.Add(this.rowUpButton);
            this.Controls.Add(this.resetButton);
            this.Controls.Add(this.updateButton);
            this.Controls.Add(this.infoPictureBox);
            this.Controls.Add(this.rowRemoveButton);
            this.Controls.Add(this.rowAddButton);
            this.Controls.Add(this.shortCutsDataGridView);
            this.Controls.Add(this.propLeftPictureBox);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "ShortCuterConfig";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ShortCut\'er Plugin Configuration";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.ShortCuterConfig_FormClosing);
            this.Load += new System.EventHandler(this.ShortCuterConfig_Load);
            this.Shown += new System.EventHandler(this.ShortCuterConfig_Shown);
            ((System.ComponentModel.ISupportInitialize)(this.shortCutsDataGridView)).EndInit();
            this.linkPropertiesGroupBox.ResumeLayout(false);
            this.loadParameterGroupBox.ResumeLayout(false);
            this.loadParameterGroupBox.PerformLayout();
            this.windowIdGroupBox.ResumeLayout(false);
            this.skinFileGroupBox.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.infoPictureBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.propLeftPictureBox)).EndInit();
            this.overridesGroupBox.ResumeLayout(false);
            this.overridesGroupBox.PerformLayout();
            this.numLockGroupBox.ResumeLayout(false);
            this.capsLockGroupBox.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView shortCutsDataGridView;
        private System.Windows.Forms.PictureBox propLeftPictureBox;
        private System.Windows.Forms.Button rowAddButton;
        private System.Windows.Forms.Button rowRemoveButton;
        private System.Windows.Forms.PictureBox infoPictureBox;
        private System.Windows.Forms.GroupBox linkPropertiesGroupBox;
        private System.Windows.Forms.ToolTip toolTip;
        private System.Windows.Forms.Button updateButton;
        private System.Windows.Forms.Button resetButton;
        private System.Windows.Forms.Button rowDownButton;
        private System.Windows.Forms.Button rowUpButton;
        private System.Windows.Forms.GroupBox windowIdGroupBox;
        private System.Windows.Forms.Label windowIdLabel;
        private System.Windows.Forms.GroupBox skinFileGroupBox;
        private System.Windows.Forms.Label skinFileLabel;
        private System.Windows.Forms.GroupBox loadParameterGroupBox;
        private System.Windows.Forms.Button saveButton;
        private System.Windows.Forms.TextBox loadParameterTextBox;
        private System.Windows.Forms.GroupBox overridesGroupBox;
        private System.Windows.Forms.GroupBox capsLockGroupBox;
        private System.Windows.Forms.GroupBox numLockGroupBox;
        private System.Windows.Forms.ComboBox capsLockComboBox;
        private System.Windows.Forms.ComboBox numLockComboBox;
        private System.Windows.Forms.Button rowCopyButton;
        private My.Common.SkinItems skinItems;
        private System.Windows.Forms.Button skinNavAddButton;
        private System.Windows.Forms.Button skinNavConfigButton;
        private System.Windows.Forms.CheckBox restoreOvrCheckBox;

    }
}