using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using MediaPortal.Configuration;
using MediaPortal.GUI.Library;
using MediaPortal.Profile;
using My.Common;

namespace ShortCuter.Configuration
{
    [PluginIcons("ShortCuter.Resources.Images.ShortCuterEnable.png", "ShortCuter.Resources.Images.ShortCuterDisable.png")]
    public partial class ShortCuterConfig : Form, ISetupForm                                  //Form per la configurazione del plugin, con implementazione interfaccia ISetupForm (per lancio da configurazione MediaPortal)
    {
        #region Dati
        private Skin      mySkin;                                                             //Istanza classe Skin (dati relativi alla skin di MediaPortal)
        private ShortCuts myShortCuts;                                                        //Istanza classe ShortCuts (dati relativi ai shortcuts configurati)
        private bool      unsavedChanges;                                                     //Presenza modifiche da salvare
        private bool      forceCell;                                                          //Azione di forzatura valore cella WindowID dello shortcut
        #endregion

        #region Costruttore
        public ShortCuterConfig()
        {
            InitializeComponent();
        }
        #endregion

        #region Metodi Privati
        private void InitializeGUI()                                                          //Inizializzazione interfaccia
        {
            skinItems.Populate(mySkin.SkinFiles, mySkin.SkinLinks, false, true);
            FormatShortCutsGrid();

            capsLockComboBox.DataSource   = EnumHelper.GetEnumDescriptions(typeof(LockKeys.LockKeyActions));
            capsLockComboBox.SelectedItem = EnumHelper.GetEnumDescription(myShortCuts.General.ForcingCapsLock);
            numLockComboBox.DataSource    = EnumHelper.GetEnumDescriptions(typeof(LockKeys.LockKeyActions));
            numLockComboBox.SelectedItem  = EnumHelper.GetEnumDescription(myShortCuts.General.ForcingNumLock);
            restoreOvrCheckBox.Checked    = myShortCuts.General.RestoreOvr;

            #region Enum Senza Descrizione        
            // capsLockComboBox.DataSource   = Enum.GetNames(typeof(LockKeys.LockKeyActions));
            // capsLockComboBox.SelectedItem = Enum.GetName(typeof(LockKeys.LockKeyActions), myShortCuts.General.ForcingCapsLock);
            // numLockComboBox.DataSource    = Enum.GetNames(typeof(LockKeys.LockKeyActions));
            // numLockComboBox.SelectedItem  = Enum.GetName(typeof(LockKeys.LockKeyActions), myShortCuts.General.ForcingNumLock);
            #endregion

            toolTip.SetToolTip(skinItems,           "Double click to set the link's parameter to shortcut");
            toolTip.SetToolTip(rowAddButton,        "Add shortcut to list");
            toolTip.SetToolTip(rowRemoveButton,     "Remove selected shortcut from list");
            toolTip.SetToolTip(rowCopyButton,       "Copy selected shortcut to list");
            toolTip.SetToolTip(skinNavAddButton,    "Add a shortcut to Skin Navigator in list");
            toolTip.SetToolTip(rowUpButton,         "Move up selected shortcut in list");
            toolTip.SetToolTip(rowDownButton,       "Move down selected shortcut in list");
            toolTip.SetToolTip(resetButton,         "Reset actual settings and load the default configuration");
            toolTip.SetToolTip(saveButton,          "Save actual settings");
            toolTip.SetToolTip(updateButton,        "Save actual setting and close the application");
            toolTip.SetToolTip(capsLockComboBox,    "Set forcing for Caps-Lock when MediaPortal starts (OFF is recommended)");
            toolTip.SetToolTip(numLockComboBox,     "Set forcing for Num-Lock when MediaPortal starts");
            toolTip.SetToolTip(skinNavConfigButton, "Configure Skin Navigator");
            toolTip.SetToolTip(infoPictureBox,      "Version information");

            unsavedChanges = false;                                                           //--> necessario a fine aggiornamento controlli grafici
        }
        private void FormatShortCutsGrid()                                                    //Formattazione (e popolazione) tabella shortcuts
        {
            shortCutsDataGridView.AutoGenerateColumns = false;

            DataGridViewTextBoxColumn captionColumn = new DataGridViewTextBoxColumn();
            captionColumn.DataPropertyName = "Caption";
            captionColumn.HeaderText = "Caption";
            captionColumn.Width = 155;
            captionColumn.MaxInputLength = 32;
            captionColumn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            captionColumn.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 8, FontStyle.Bold);
            captionColumn.ToolTipText = "Shortcut's title";

            DataGridViewTextBoxColumn keyColumn = new DataGridViewTextBoxColumn(); 
            keyColumn.DataPropertyName = "Key";
            keyColumn.HeaderText = "Key [KeyCode]";
            keyColumn.Width = 120;
            keyColumn.MaxInputLength = 24;
            keyColumn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            keyColumn.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 8, FontStyle.Bold);
            keyColumn.DefaultCellStyle.BackColor = Color.Yellow;
            keyColumn.ReadOnly = true;
            keyColumn.ToolTipText = "Key assigned to the shortcut (double click on the cell)";

            DataGridViewCheckBoxColumn ctrlColumn = new DataGridViewCheckBoxColumn();
            ctrlColumn.DataPropertyName = "Ctrl";
            ctrlColumn.HeaderText = "Ctrl";
            ctrlColumn.Width = 30;
            ctrlColumn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            ctrlColumn.DefaultCellStyle.BackColor = Color.LightCyan;
            ctrlColumn.ToolTipText = "Use CTRL modifier + Key assigned";

            DataGridViewCheckBoxColumn altColumn = new DataGridViewCheckBoxColumn();
            altColumn.DataPropertyName = "Alt";
            altColumn.HeaderText = "Alt";
            altColumn.Width = 30;
            altColumn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            altColumn.DefaultCellStyle.BackColor = Color.LightCyan;
            altColumn.ToolTipText = "Use ALT modifier + Key assigned";

            DataGridViewCheckBoxColumn shiftColumn = new DataGridViewCheckBoxColumn();
            shiftColumn.DataPropertyName = "Shift";
            shiftColumn.HeaderText = "Shift";
            shiftColumn.Width = 30;
            shiftColumn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            shiftColumn.DefaultCellStyle.BackColor = Color.LightCyan;
            shiftColumn.ToolTipText = "Use SHIFT modifier + Key assigned";

            DataGridViewTextBoxColumn windowIdColumn = new DataGridViewTextBoxColumn();
            windowIdColumn.DataPropertyName = "WindowID";
            windowIdColumn.HeaderText = "Window ID";
            windowIdColumn.Width = 70;
            windowIdColumn.MaxInputLength = 10;
            windowIdColumn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            windowIdColumn.ToolTipText = "MediaPortal window ID for the shortcut's destination";

            DataGridViewTextBoxColumn loadParameterColumn = new DataGridViewTextBoxColumn();
            loadParameterColumn.DataPropertyName = "LoadParameter";
            loadParameterColumn.HeaderText = "Load Parameter";
            loadParameterColumn.Width = 358;
            loadParameterColumn.MaxInputLength = 300;
            loadParameterColumn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            loadParameterColumn.ToolTipText = "Any parameter for load window (see destination plugin's documentation)";

            DataGridViewCheckBoxColumn returnColumn = new DataGridViewCheckBoxColumn();
            returnColumn.DataPropertyName = "Return";
            returnColumn.HeaderText = "Return";
            returnColumn.Width = 50;
            returnColumn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            returnColumn.ToolTipText = "If you're already on the window ID, another activation of the shortcut will display the previous window";

            DataGridViewComboBoxColumn soundEffectColumn = new DataGridViewComboBoxColumn();
            soundEffectColumn.DataPropertyName = "SoundEffect";
            soundEffectColumn.HeaderText = "Sound Effect";
            soundEffectColumn.Width = 140;
            soundEffectColumn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            soundEffectColumn.FlatStyle = FlatStyle.Flat;                                     //--> necessario con Win7 per aggiornare il colore di sfondo se selezionato
            soundEffectColumn.DataSource = mySkin.SkinSounds;
            soundEffectColumn.ToolTipText = "Sound effect played on the shortcut";

            shortCutsDataGridView.Columns.Add(captionColumn);
            shortCutsDataGridView.Columns.Add(keyColumn);
            shortCutsDataGridView.Columns.Add(ctrlColumn);
            shortCutsDataGridView.Columns.Add(altColumn);
            shortCutsDataGridView.Columns.Add(shiftColumn);
            shortCutsDataGridView.Columns.Add(windowIdColumn);
            shortCutsDataGridView.Columns.Add(loadParameterColumn);
            shortCutsDataGridView.Columns.Add(returnColumn); 
            shortCutsDataGridView.Columns.Add(soundEffectColumn);

            shortCutsDataGridView.DataSource = myShortCuts.Items;
        }
        private void ShowLinkProperties()                                                     //Visualizzazione proprietà link
        {
            if (skinItems.SelectedIndex < 0)                                                  //Se indice invalido --> reset proprietà
            {
                skinFileLabel.Text        = "-";
                windowIdLabel.Text        = "-";
                loadParameterTextBox.Text = "-";
            }
            else                                                                              //Visualizzazione proprietà elemento selezionato
            {
                switch (skinItems.SelectedTab)
                {
                    case SkinItems.SkinItemsType.Files:                                       //Lista files della skin
                        skinFileLabel.Text = mySkin.SkinFiles[skinItems.SelectedIndex].Name;
                        windowIdLabel.Text = mySkin.SkinFiles[skinItems.SelectedIndex].Id.ToString();
                        loadParameterTextBox.Text = "-";
                        break;

                    case SkinItems.SkinItemsType.Links:                                       //Lista links predefiniti della skin
                        skinFileLabel.Text = mySkin.SkinLinks[skinItems.SelectedIndex].XmlFile;
                        windowIdLabel.Text = mySkin.SkinLinks[skinItems.SelectedIndex].WindowID.ToString();
                        loadParameterTextBox.Text = mySkin.SkinLinks[skinItems.SelectedIndex].LoadParameter;
                        break;
                }
            }
        }
        private void ShowLinkItem()                                                           //Visualizzazione link corrispondente allo shortcut
        {
            if (shortCutsDataGridView.CurrentCell != null)
            {
                if (!forceCell)                                                               //Non nel caso di forzatura valore cella WindowID (doppio click da lista links)
                {
                    int showIndex;
                    int windowID = Convert.ToInt32(shortCutsDataGridView.Rows[shortCutsDataGridView.CurrentRow.Index].Cells[5].Value);

                    if (skinItems.SelectedTab == SkinItems.SkinItemsType.Links)
                    {
                        //Selezione eventuale link corrispondente a WindowID & LoadParameter
                        string loadParameter = Convert.ToString(shortCutsDataGridView.Rows[shortCutsDataGridView.CurrentRow.Index].Cells[6].Value);
                        showIndex = mySkin.SkinLinks.FindIndex(x => x.WindowID == windowID && x.LoadParameter == loadParameter);
                    }
                    else
                        //Selezione eventuale file corrispondente a WindowID
                        showIndex = mySkin.SkinFiles.FindLastIndex(x => x.Id == windowID);

                    skinItems.SelectedIndex = showIndex;
                }
            }
        }
        private void MoveItemList(bool dirUp)                                                 //Spostamento shortcut
        {
            if (shortCutsDataGridView.CurrentCell != null)
            {
                forceCell = true;
                int index = shortCutsDataGridView.CurrentRow.Index;
                shortCutsDataGridView.CurrentCell = shortCutsDataGridView[0, index];         //Importante cambiare la colonna prima di muovere la riga se posizionati su KeyCode (Hook attivo)
                ShortCut sc = myShortCuts.Items[index];
                myShortCuts.Items.RemoveAt(index);
                if (dirUp)
                    index--;
                else
                    index++;
                myShortCuts.Items.Insert(index, sc);
                shortCutsDataGridView.CurrentCell = shortCutsDataGridView[0, index];
                shortCutsDataGridView.Rows[index].Selected = true;
                shortCutsDataGridView.Focus();
                forceCell = false;
            }
        }
        private void MoveItemsListButtonsEnable()                                             //Abilitazione/disabilitazione pulsanti di spostamento shortcuts
        {
            if (shortCutsDataGridView.CurrentCell != null)
            {
                rowUpButton.Enabled   = (shortCutsDataGridView.CurrentRow.Index > 0);
                rowDownButton.Enabled = (shortCutsDataGridView.CurrentRow.Index < myShortCuts.Items.Count - 1);
            }
            else
            {
                rowUpButton.Enabled   = false;
                rowDownButton.Enabled = false;
            }
        }
        private void AddSkinNavLink()                                                         //Aggiunta shortcut a SkinNavigator 
        {
            ShortCut sc = new ShortCut(true);
            myShortCuts.Items.Add(sc);
            shortCutsDataGridView.CurrentCell = shortCutsDataGridView[0, shortCutsDataGridView.RowCount - 1];
            shortCutsDataGridView.Rows[shortCutsDataGridView.RowCount - 1].Selected = true;
        }
        private bool Save()                                                                   //Salvataggio configurazione plugin
        {
            myShortCuts.General.ForcingCapsLock = (LockKeys.LockKeyActions)EnumHelper.GetEnumFromDescription<LockKeys.LockKeyActions>(capsLockComboBox.SelectedItem.ToString());
            myShortCuts.General.ForcingNumLock  = (LockKeys.LockKeyActions)EnumHelper.GetEnumFromDescription<LockKeys.LockKeyActions>(numLockComboBox.SelectedItem.ToString());
            myShortCuts.General.RestoreOvr      = restoreOvrCheckBox.Checked;

            #region Enum Senza Descrizione  
            // myShortCuts.General.ForcingCapsLock = (LockKeys.LockKeyActions)Enum.Parse(typeof(LockKeys.LockKeyActions), capsLockComboBox.SelectedItem.ToString());
            // myShortCuts.General.ForcingNumLock  = (LockKeys.LockKeyActions)Enum.Parse(typeof(LockKeys.LockKeyActions), numLockComboBox.SelectedItem.ToString());
            #endregion

            return myShortCuts.SaveConfig();
        }
        #endregion

        #region Consumazione Eventi
        #region Eventi Form
        private void ShortCuterConfig_Load(object sender, EventArgs e)
        {
            using (Settings confReader = new MPSettings())
            {
                //Raccolta dati relativi alla skin
                mySkin = new Skin(confReader.GetValueAsString("skin", "name", "DefaultWide"), Config.GetFolder(Config.Dir.Skin) + @"\", Config.GetFolder(Config.Dir.Cache) + @"\");
            }
            if (mySkin.Initialized)
            {
                string settingsFile = Config.GetFile(Config.Dir.Config, ExecutingAssembly.Name + ".xml");

                myShortCuts = new ShortCuts(settingsFile);                                    //Creazione classe per gestione shorcuts
                myShortCuts.Log += new LogEventHandler(myShortCuts_Log);                      //Sottoscrizione evento di log shortuts
                if (myShortCuts.Initialize())                                                 //Inizializzazione & lettura impostazioni shorcuts
                {
                    //Sottoscrizione evento di modifica lista shortcuts
                    myShortCuts.Items.ListChanged += new ListChangedEventHandler(myShortCutsItems_ListChanged);

                    //Inizializzazione interfaccia grafica
                    InitializeGUI();
                }
            }
            //Se inizializzazione classi non completata
            if (!mySkin.Initialized || !myShortCuts.Initialized)
            {
                if (myShortCuts != null)
                    myShortCuts.Log -= myShortCuts_Log;                                       //--> annullamento sottoscrizione evento di log shortuts
                this.Close();
                this.Dispose();
            }
        }
        private void ShortCuterConfig_Shown(object sender, EventArgs e)
        {
            shortCutsDataGridView.Focus();
        }
        private void ShortCuterConfig_FormClosing(object sender, FormClosingEventArgs e)
        {
            //Se presenti modifiche non salvate: richiesta conferma per chiusura applicazione
            if (unsavedChanges && !DialogHelper.Question("Unsaved changes will be lost...\nDo you want to proceed?"))
            {
                e.Cancel = true;                                                              //--> annullamento chiusura form
                return;
            }
            if (myShortCuts != null)
                myShortCuts.Log -= myShortCuts_Log;                                           //--> annullamento sottoscrizione evento di log shortuts
        }
        #endregion
        #region Evento di Log Shortcuts
        private void myShortCuts_Log(object sender, LogEventArgs e)
        {
            switch (e.LogLevel)
            {
                case LogEventArgs.LogLevels.Error:
                    if (e.LogException != null)
                        DialogHelper.Error(e.LogMessage, e.LogException.Message);             //--> emissione finestra di errore (con descrizione errore)
                    else
                        DialogHelper.Error(e.LogMessage);                                     //--> emissione finestra di errore
                    break;
                case LogEventArgs.LogLevels.Info:
                    DialogHelper.Info(e.LogMessage);                                          //--> emissione finestra informativa           
                    break;
            }
        }
        #endregion
        #region Eventi Modifica Griglia
        private void shortCutsDataGridView_Enter(object sender, EventArgs e)
        {
            propLeftPictureBox.Visible = true;                                                //--> il link è collegato allo shortcut selezionato
            skinItems.BackColor = Color.FromArgb(213, 220, 227);
            ShowLinkItem();
            MoveItemsListButtonsEnable(); 
        }
        private void shortCutsDataGridView_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            e.Control.KeyPress -= idTextBox_KeyPress;

            if (e.Control is TextBox && ((DataGridView)(sender)).CurrentCell.ColumnIndex == 5)
                e.Control.KeyPress += new KeyPressEventHandler(idTextBox_KeyPress);           //--> sottoscrizione evento KeyPress per la cella WindowID
        }
        void idTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((int)shortCutsDataGridView.CurrentCell.Value <= 0)                            //Se WindowID negativo (possibile solo con Skin Navigator)
                e.Handled = true;                                                             //--> carattere inputato da ignorare
            else
            {
                if (!(char.IsDigit(e.KeyChar)))                                               //Filtro per input numerico per la cella WindowID
                {
                    Keys key = (Keys)e.KeyChar;
                    if (!(key == Keys.Back || key == Keys.Delete))
                    {
                        e.Handled = true;                                                     //--> carattere inputato da ignorare
                    }
                }
            }
        }
        private void shortCutsDataGridView_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            //Eventuale visualizzazione form per assegnazione key allo shortcut corrente
            if (shortCutsDataGridView.CurrentCell != null && shortCutsDataGridView.CurrentCell.ColumnIndex == 1)
                new ShortCuterKeyConfig(myShortCuts.Items[shortCutsDataGridView.CurrentCell.RowIndex],
                                        new Point(Location.X + shortCutsDataGridView.Location.X + 305,
                                                  Location.Y + shortCutsDataGridView.Location.Y + shortCutsDataGridView.CurrentRow.Height * shortCutsDataGridView.CurrentCell.RowIndex)
                                        ).ShowDialog();
        }
        private void shortCutsDataGridView_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            ShowLinkItem();
        }
        private void shortCutsDataGridView_CurrentCellChanged(object sender, EventArgs e)
        {
            ShowLinkItem();
            MoveItemsListButtonsEnable();
        }
        private void shortCutsDataGridView_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            shortCutsDataGridView.Rows[e.RowIndex].Cells[e.ColumnIndex].ToolTipText = shortCutsDataGridView.Columns[e.ColumnIndex].ToolTipText;
        }
        private void shortCutsDataGridView_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            //Gestione evento per evitare messaggi di errore (esempio se file effetto sonoro non disponibile nella skin)    
        }
        #endregion
        #region Eventi Modifica Impostazioni Plugin & Shortcuts
        private void myShortCutsItems_ListChanged(object sender, EventArgs e)
        {
            unsavedChanges = true;
            rowRemoveButton.Enabled = (myShortCuts.Items.Count > 0);
            rowCopyButton.Enabled   = (myShortCuts.Items.Count > 0); 
            MoveItemsListButtonsEnable();
        }
        private void rowAddButton_Click(object sender, EventArgs e)
        {
            ShortCut sc = new ShortCut();
            myShortCuts.Items.Add(sc);
            shortCutsDataGridView.CurrentCell = shortCutsDataGridView[0, shortCutsDataGridView.RowCount - 1];
            shortCutsDataGridView.Rows[shortCutsDataGridView.RowCount - 1].Selected = true;
        }
        private void rowRemoveButton_Click(object sender, EventArgs e)
        {
            if (myShortCuts.Items.Count > 0)
            {
                myShortCuts.Items.RemoveAt(shortCutsDataGridView.CurrentRow.Index);
                if (shortCutsDataGridView.RowCount > 0)
                    shortCutsDataGridView.CurrentCell = shortCutsDataGridView[0, 0];
            }
        }
        private void rowCopyButton_Click(object sender, EventArgs e)
        {
            if (myShortCuts.Items.Count > 0)
            {
                myShortCuts.Items.Insert(shortCutsDataGridView.CurrentRow.Index, myShortCuts.Items[shortCutsDataGridView.CurrentRow.Index].Clone());
                shortCutsDataGridView.Rows[shortCutsDataGridView.CurrentRow.Index].Selected = true;
            }
        }
        private void skinNavAddButton_Click(object sender, EventArgs e)
        {
            AddSkinNavLink();
        }
        private void rowUpButton_Click(object sender, EventArgs e)
        {
            MoveItemList(true);
        }
        private void rowDownButton_Click(object sender, EventArgs e)
        {
            MoveItemList(false);
        }
        private void resetCapsLockCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            unsavedChanges = true;
        }
        private void resetNumLockCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            unsavedChanges = true;
        }
        #endregion
        #region Eventi Liste Files & Links Skin
        private void skinItems_Enter(object sender, EventArgs e)
        {
            propLeftPictureBox.Visible = false;                                               //--> il link non è collegato allo shortcut selezionato
            skinItems.BackColor = Color.Aquamarine;
            ShowLinkProperties();
        }
        private void skinItems_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowLinkProperties();
        }
        private void skinItems_DoubleClick(object sender, EventArgs e)
        {
            if (shortCutsDataGridView.CurrentRow != null && shortCutsDataGridView.RowCount > 0 && skinItems.SelectedIndex >= 0)
            {
                if (skinItems.SelectedTab == SkinItems.SkinItemsType.Files)
                {
                    shortCutsDataGridView.Rows[shortCutsDataGridView.CurrentRow.Index].Cells[5].Value = mySkin.SkinFiles[skinItems.SelectedIndex].Id.ToString();
                    shortCutsDataGridView.Rows[shortCutsDataGridView.CurrentRow.Index].Cells[6].Value = string.Empty;
                }
                else
                {
                    shortCutsDataGridView.Rows[shortCutsDataGridView.CurrentRow.Index].Cells[5].Value = mySkin.SkinLinks[skinItems.SelectedIndex].WindowID.ToString();
                    shortCutsDataGridView.Rows[shortCutsDataGridView.CurrentRow.Index].Cells[6].Value = mySkin.SkinLinks[skinItems.SelectedIndex].LoadParameter;
                }
                forceCell = true;
                shortCutsDataGridView.CurrentCell = shortCutsDataGridView[5, shortCutsDataGridView.CurrentRow.Index];
                forceCell = false;
            }
        }
        #endregion
        private void saveButton_Click(object sender, EventArgs e)
        {
            if (Save())
                unsavedChanges = false;
        }
        private void updateButton_Click(object sender, EventArgs e)
        {
            if (Save())
            {
                unsavedChanges = false;
                this.Close();
                this.Dispose();
            }
        }
        private void resetButton_Click(object sender, EventArgs e)
        {
            if (DialogHelper.Question("Configuration data will be overwritten...\nDo you want to proceed?"))
            {
                myShortCuts.LoadConfig(true);
            }
        }
        private void skinNavConfigButton_Click(object sender, EventArgs e)
        {
            if (myShortCuts.Items.ToList().Find(x => x.IsNavigator) == null)
                if (DialogHelper.Question("There is still no link to Skin Navigator, add one?"))
                {
                    AddSkinNavLink();
                    return;
                }

            SkinNavigatorConfig sNv = new SkinNavigatorConfig(myShortCuts.Navigator, mySkin); //--> creazione form per gestione configurazione SkinNavigator
            sNv.ShowDialog();                                                                 //--> visualizzazione form
            unsavedChanges |= sNv.UnsavedChanges;                                             //--> combinazione stato modifiche non salvate (configurazione SkinNavigator)
        }
        private void infoPictureBox_Click(object sender, EventArgs e)
        {
            VersionInfo.ShowInfo(ShortCuter.Properties.Resources.ShortCuter, "...a big thank to MoPath for old version of this plugin!",
                                "http://forum.team-mediaportal.com/threads/shortcuter-plugin-v2.121721/",
                                "http://wiki.team-mediaportal.com/1_MEDIAPORTAL_1/17_Extensions/3_Plugins/ShortCut'er");
        }
        #endregion

        #region Implementazione ISetupForm
        public string PluginName()
        {
            return ExecutingAssembly.Title;
        }
        public string Description()
        {
            return ExecutingAssembly.Description;
        }
        public string Author()
        {
            return ExecutingAssembly.Author;
        }
        public void ShowPlugin()
        {
            new ShortCuterConfig().ShowDialog();
        }
        public bool CanEnable()
        {
            return true;
        }
        public int GetWindowId()
        {
            return -1;
        }
        public bool DefaultEnabled()
        {
            return false;
        }
        public bool HasSetup()
        {
            return true;
        }
        public bool GetHome(out string strButtonText, out string strButtonImage, out string strButtonImageFocus, out string strPictureImage)
        {
            strButtonText       = String.Empty;
            strButtonImage      = String.Empty;
            strButtonImageFocus = String.Empty;
            strPictureImage     = String.Empty;
            return false;
        }
        #endregion
    }
}
