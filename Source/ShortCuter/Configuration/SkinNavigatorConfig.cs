using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using My.Common;

namespace ShortCuter.Configuration
{
    internal partial class SkinNavigatorConfig : Form                                         //Form per la configurazione della funzionalità SkinNavigator
    {
        #region Dati
        private SkinNavigator mySkinNavigator;                                                //Istanza classe SkinNavigator (gestione configurazione)
        private Skin          mySkin;                                                         //Istanza classe Skin (dati relativi alla skin di MediaPortal)
        private bool          ctrlInitializing;                                               //Fase di inizializzazione controlli grafici
        private bool          propWriting;                                                    //Fase di scrittura proprietà nei controlli grafici
        private bool          listEditing;                                                    //Fase di editazione liste

        private bool          _unsavedChanges;                                                //Presenza modifiche da salvare
        #endregion

        #region Costruttore
        internal SkinNavigatorConfig(SkinNavigator navigator, Skin skin)
        {
            InitializeComponent();
            mySkinNavigator = navigator;                                                      //--> assegnazione classe SkinNavigator
            mySkin = skin;                                                                    //--> assegnazione classe Skin
            _unsavedChanges = false;                                                          //--> nessuna modifica da salvare
        }
        #endregion

        #region Metodi Privati
        private void InitializeGUI()                                                          //Inizializzazione interfaccia
        {
            ctrlInitializing= true;
            skinItems.Populate(mySkin.SkinFiles, mySkin.SkinLinks, true, false);
            dialogTypeComboBox.DataSource = EnumHelper.GetEnumDescriptions(typeof(SkinNavigator.DialogTypes));
            destinationIconComboBox.DataSource = mySkin.SkinIcons;
            destinationIconComboBox.Text = string.Empty;
            ctrlInitializing = false;

            propWriting = true;
            headerTextBox.Text = mySkinNavigator.General.MenuHeader;
            showSeparatorCheckBox.Checked    = mySkinNavigator.General.ShowSeparator;
            showNumbersCheckBox.Checked      = mySkinNavigator.General.ShowNumbers;
            removeDuplicatesCheckBox.Checked = mySkinNavigator.General.RemoveDuplicates;
            dialogTypeComboBox.SelectedItem  = EnumHelper.GetEnumDescription(mySkinNavigator.General.DialogType);

            groupsListBox.SelectedIndex = -1;
            groupsListBox.DataSource = mySkinNavigator.Items;
            if (mySkinNavigator.Items.Count > 0)
                groupsListBox.SelectedIndex = 0;
            else
                RefreshNavigationListsControls();
            propWriting = false;

            toolTip.SetToolTip(skinItems,                       "Browse links and files of actual skin");
            toolTip.SetToolTip(resetButton,                     "Reset actual SkinNavigator settings and load the default configuration");
            toolTip.SetToolTip(headerTextBox,                   "Header title for SkinNavigator dialog window");
            toolTip.SetToolTip(showSeparatorCheckBox,           "Show groups separator (only for custom menu)");
            toolTip.SetToolTip(showNumbersCheckBox,             "Show items number in SkinNavigator dialog window");
            toolTip.SetToolTip(removeDuplicatesCheckBox,        "Remove duplicated destination (present in more groups)");
            toolTip.SetToolTip(dialogTypeComboBox,              "Choose window dialog type");
            toolTip.SetToolTip(groupsListBox,                   "List of navigation groups");
            toolTip.SetToolTip(groupAddButton,                  "Add navigation group to list");
            toolTip.SetToolTip(groupRemoveButton,               "Remove selected navigation group from list");
            toolTip.SetToolTip(groupUpButton,                   "Move up selected navigation group in list");
            toolTip.SetToolTip(groupDownButton,                 "Move down selected navigation group in list");
            toolTip.SetToolTip(groupTextBox,                    "Navigation group title (not visible)");
            toolTip.SetToolTip(windowsListBox,                  "List of conditional windows for current navigation group");
            toolTip.SetToolTip(windowAddButton,                 "Add conditional window to list");
            toolTip.SetToolTip(windowRemoveButton,              "Remove selected conditional window from list");
            toolTip.SetToolTip(windowUpButton,                  "Move up selected conditional window in list");
            toolTip.SetToolTip(windowDownButton,                "Move down selected conditional window in list");
            toolTip.SetToolTip(destinationsListBox,             "List of destinations for current navigation group");
            toolTip.SetToolTip(destinationAddButton,            "Add destination to list");
            toolTip.SetToolTip(destinationRemoveButton,         "Remove selected destination from list");
            toolTip.SetToolTip(destinationUpButton,             "Move up selected destination in list");
            toolTip.SetToolTip(destinationDownButton,           "Move down selected destination in list");
            toolTip.SetToolTip(destinationTextBox,              "Destination caption visible in dialog window");
            toolTip.SetToolTip(destinationWindowIdTextBox,      "Reset actual SkinNavigator settings and load the default configuration");
            toolTip.SetToolTip(destinationForceCheckBox,        "Force destination if corresponding to current window (reccomended il LoadParameter is not null)");
            toolTip.SetToolTip(destinationLoadParameterTextBox, "Any parameter for load window (see destination plugin's documentation)");
            toolTip.SetToolTip(destinationIconComboBox,         "Destination icon (only for custom menu)");
            toolTip.SetToolTip(destinationIconBrowseButton,     "Choose an external icon for selected destination");
        }
        private void ShowLinkProperties()                                                     //Visualizzazione proprietà link
        {
            if (skinItems.SelectedIndex < 0)                                                  //Se indice invalido --> reset proprietà
            {
                skinFileLabel.Text = "-";
                windowIdLabel.Text = "-";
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
        private void RefreshNavigationListsControls()                                         //Aggiornamento controlli legati alle liste di navigazione
        {
            propWriting = true;
            groupRemoveButton.Enabled = (mySkinNavigator.Items.Count > 0);
            groupUpButton.Enabled = (groupsListBox.SelectedIndex > 0);
            groupDownButton.Enabled = (groupsListBox.SelectedIndex < mySkinNavigator.Items.Count - 1);
            if ((groupsListBox.SelectedIndex < 0) || (groupsListBox.SelectedIndex > mySkinNavigator.Items.Count - 1))
            {
                groupTextBox.Text = string.Empty;
                groupTextBox.Enabled = false;
                windowRemoveButton.Enabled = false;
                windowAddButton.Enabled = false;
                windowUpButton.Enabled = false;
                windowDownButton.Enabled = false;
                windowsListBox.DataSource = null;
                destinationRemoveButton.Enabled = false;
                destinationAddButton.Enabled = false;
                destinationUpButton.Enabled = false;
                destinationDownButton.Enabled = false;
                destinationsListBox.DataSource = null;
                ClearDestination();
            }
            else
            {
                groupTextBox.Text = mySkinNavigator.Items[groupsListBox.SelectedIndex].Caption;
                groupTextBox.Enabled = true;
                windowsListBox.DataSource = mySkinNavigator.Items[groupsListBox.SelectedIndex].Windows;
                windowRemoveButton.Enabled = (mySkinNavigator.Items[groupsListBox.SelectedIndex].Windows.Count > 0); ;
                windowAddButton.Enabled = true;
                windowUpButton.Enabled = (windowsListBox.SelectedIndex > 0);
                windowDownButton.Enabled = (windowsListBox.SelectedIndex < mySkinNavigator.Items[groupsListBox.SelectedIndex].Windows.Count - 1);
                alwaysVisibleLabel.Visible = ((mySkinNavigator.Items[groupsListBox.SelectedIndex].Windows.Count > 0) ? false : true);
                destinationsListBox.DataSource = mySkinNavigator.Items[groupsListBox.SelectedIndex].Destinations;
                destinationRemoveButton.Enabled = (mySkinNavigator.Items[groupsListBox.SelectedIndex].Destinations.Count > 0);
                destinationAddButton.Enabled = true;
                destinationUpButton.Enabled = (destinationsListBox.SelectedIndex > 0);
                destinationDownButton.Enabled = (destinationsListBox.SelectedIndex < mySkinNavigator.Items[groupsListBox.SelectedIndex].Destinations.Count - 1);
                if ((destinationsListBox.SelectedIndex < 0) || (destinationsListBox.SelectedIndex > mySkinNavigator.Items[groupsListBox.SelectedIndex].Destinations.Count - 1))
                    ClearDestination();
                else
                {
                    destinationTextBox.Text = mySkinNavigator.Items[groupsListBox.SelectedIndex].Destinations[destinationsListBox.SelectedIndex].Caption;
                    destinationTextBox.Enabled = true; 
                    destinationWindowIdTextBox.Text = mySkinNavigator.Items[groupsListBox.SelectedIndex].Destinations[destinationsListBox.SelectedIndex].WindowID.ToString();
                    destinationForceCheckBox.Checked = mySkinNavigator.Items[groupsListBox.SelectedIndex].Destinations[destinationsListBox.SelectedIndex].Force;
                    destinationForceCheckBox.Enabled = true;
                    destinationLoadParameterTextBox.Text = mySkinNavigator.Items[groupsListBox.SelectedIndex].Destinations[destinationsListBox.SelectedIndex].LoadParameter;
                    destinationLoadParameterTextBox.Enabled = true;
                    destinationIconComboBox.Text = mySkin.GetIconFile(mySkinNavigator.Items[groupsListBox.SelectedIndex].Destinations[destinationsListBox.SelectedIndex].Icon);
                    destinationIconComboBox.Enabled = true;
                }
            }
            propWriting = false;
        }
        private void ClearDestination()                                                       //Pulizia proprietà destinazione
        {
            destinationTextBox.Text = string.Empty;
            destinationTextBox.Enabled = false;
            destinationWindowIdTextBox.Text = string.Empty;
            destinationForceCheckBox.Checked = false;
            destinationForceCheckBox.Enabled = false;
            destinationLoadParameterTextBox.Text = string.Empty;
            destinationLoadParameterTextBox.Enabled = false;
            destinationIconComboBox.Text = string.Empty;
            destinationIconComboBox.Enabled = false;
        }
        private void MoveGroupList(bool dirUp)                                                //Spostamento gruppo di navigazione
        {
            if ((groupsListBox.SelectedIndex >= 0) && (groupsListBox.SelectedIndex < mySkinNavigator.Items.Count))
            {
                int index = groupsListBox.SelectedIndex;
                SkinNavigator.Item nItem = mySkinNavigator.Items[index];

                listEditing = true;
                mySkinNavigator.Items.RemoveAt(index);
                if (dirUp)
                    index--;
                else
                    index++;
                mySkinNavigator.Items.Insert(index, nItem);
                groupsListBox.Focus(); 
                groupsListBox.SelectedIndex = index;
                RefreshNavigationListsControls();
                listEditing = false;
                _unsavedChanges = true;
            }
        }
        private void MoveWindowList(bool dirUp)                                               //Spostamento finestra di navigazione
        {
            if ((groupsListBox.SelectedIndex >= 0) && (groupsListBox.SelectedIndex < mySkinNavigator.Items.Count) &&
               (windowsListBox.SelectedIndex >= 0) && (windowsListBox.SelectedIndex < mySkinNavigator.Items[groupsListBox.SelectedIndex].Windows.Count))
            {
                int index = windowsListBox.SelectedIndex;
                SkinNavigator.Item.Window nWnd = mySkinNavigator.Items[groupsListBox.SelectedIndex].Windows[index];

                listEditing = true;
                mySkinNavigator.Items[groupsListBox.SelectedIndex].Windows.RemoveAt(index);
                if (dirUp)
                    index--;
                else
                    index++;
                mySkinNavigator.Items[groupsListBox.SelectedIndex].Windows.Insert(index, nWnd);
                windowsListBox.Focus(); 
                windowsListBox.SelectedIndex = index;
                RefreshNavigationListsControls();
                listEditing = false;
                _unsavedChanges = true;
            }
        }
        private void MoveDestinationList(bool dirUp)                                          //Spostamento destinazione di navigazione
        {
            if ((groupsListBox.SelectedIndex >= 0) && (groupsListBox.SelectedIndex < mySkinNavigator.Items.Count) &&
               (destinationsListBox.SelectedIndex >= 0) && (destinationsListBox.SelectedIndex < mySkinNavigator.Items[groupsListBox.SelectedIndex].Destinations.Count))
            {
                int index = destinationsListBox.SelectedIndex;
                SkinNavigator.Item.Destination nDst = mySkinNavigator.Items[groupsListBox.SelectedIndex].Destinations[index];

                listEditing = true;
                mySkinNavigator.Items[groupsListBox.SelectedIndex].Destinations.RemoveAt(index);
                if (dirUp)
                    index--;
                else
                    index++;
                mySkinNavigator.Items[groupsListBox.SelectedIndex].Destinations.Insert(index, nDst);
                destinationsListBox.Focus();
                destinationsListBox.SelectedIndex = index;
                RefreshNavigationListsControls();
                listEditing = false;
                _unsavedChanges = true;
            }
        }
        #endregion

        #region Consumazione Eventi
        #region Eventi Form
        private void SkinNavigatorConfig_Load(object sender, System.EventArgs e)
        {
            InitializeGUI();
        }
        #endregion
        #region Eventi Liste Files & Links Skin
        private void skinItems_Enter(object sender, System.EventArgs e)
        {
            skinItems.BackColor = Color.Aquamarine;
            ShowLinkProperties();
        }
        private void skinItems_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            ShowLinkProperties();
        }
        private void skinItems_Leave(object sender, System.EventArgs e)
        {
            skinItems.BackColor = Color.FromArgb(213, 220, 227);
        }
        #endregion
        #region Eventi Lista Gruppi di Navigazione
        private void groupsListBox_Enter(object sender, System.EventArgs e)
        {
            groupsListBox.BackColor = Color.Aquamarine;
        }
        private void groupsListBox_Leave(object sender, System.EventArgs e)
        {
            groupsListBox.BackColor = Color.White;
        }
        private void groupsListBox_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            if (!listEditing)
                RefreshNavigationListsControls();
        }
        #endregion
        #region Eventi Liste Gruppo Corrente di Navigazione
        private void windowsListBox_Enter(object sender, System.EventArgs e)
        {
            windowsListBox.BackColor = Color.Aquamarine;
        }
        private void windowsListBox_Leave(object sender, System.EventArgs e)
        {
            windowsListBox.BackColor = Color.White;
        }
        private void windowsListBox_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            if (!listEditing)
                RefreshNavigationListsControls();
        }
        private void destinationsListBox_Enter(object sender, System.EventArgs e)
        {
            destinationsListBox.BackColor = Color.Aquamarine;
        }
        private void destinationsListBox_Leave(object sender, System.EventArgs e)
        {
            destinationsListBox.BackColor = Color.White;
        }
        private void destinationsListBox_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            if (!listEditing)
                RefreshNavigationListsControls();
        }
        #endregion
        #region Eventi Modifica Proprietà Generali
        private void headerTextBox_TextChanged(object sender, System.EventArgs e)
        {
            if (!propWriting)
            {
                mySkinNavigator.General.MenuHeader = headerTextBox.Text;
                _unsavedChanges = true;
            }
        }
        private void showSeparatorCheckBox_CheckedChanged(object sender, System.EventArgs e)
        {
            if (!propWriting)
            {
                mySkinNavigator.General.ShowSeparator = showSeparatorCheckBox.Checked;
                _unsavedChanges = true;
            }
        }
        private void showNumbersCheckBox_CheckedChanged(object sender, System.EventArgs e)
        {
            if (!propWriting)
            {
                mySkinNavigator.General.ShowNumbers = showNumbersCheckBox.Checked;
                _unsavedChanges = true;
            }
        }
        private void removeDuplicatesCheckBox_CheckedChanged(object sender, System.EventArgs e)
        {
            if (!propWriting)
            {
                mySkinNavigator.General.RemoveDuplicates = removeDuplicatesCheckBox.Checked;
                _unsavedChanges = true;
            }
        }
        private void dialogTypeComboBox_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            if (!ctrlInitializing && !propWriting)
            {
                mySkinNavigator.General.DialogType = (SkinNavigator.DialogTypes)EnumHelper.GetEnumFromDescription<SkinNavigator.DialogTypes>(dialogTypeComboBox.SelectedItem.ToString());
                _unsavedChanges = true;
            }
        }
        #endregion
        #region Eventi Modifica Proprietà Gruppo
        private void groupTextBox_TextChanged(object sender, System.EventArgs e)
        {
            if (!propWriting && (groupsListBox.SelectedIndex >= 0) && (groupsListBox.SelectedIndex < mySkinNavigator.Items.Count))
            {
                int index = groupsListBox.SelectedIndex;
                mySkinNavigator.Items[index].Caption = groupTextBox.Text;

                SkinNavigator.Item nItem = mySkinNavigator.Items[index];
                
                listEditing = true;
                mySkinNavigator.Items.RemoveAt(index);
                mySkinNavigator.Items.Insert(index, nItem);
                groupsListBox.SelectedIndex = index;
                listEditing = false;
                _unsavedChanges = true;
            }
        }
        #endregion
        #region Eventi Modifica Proprietà Destinazione
        private void destinationTextBox_TextChanged(object sender, System.EventArgs e)
        {
            if (!propWriting && (groupsListBox.SelectedIndex >= 0) && (groupsListBox.SelectedIndex < mySkinNavigator.Items.Count) &&
               (destinationsListBox.SelectedIndex >= 0) && (destinationsListBox.SelectedIndex < mySkinNavigator.Items[groupsListBox.SelectedIndex].Destinations.Count))
            {
                mySkinNavigator.Items[groupsListBox.SelectedIndex].Destinations[destinationsListBox.SelectedIndex].Caption = destinationTextBox.Text;

                SkinNavigator.Item.Destination nDst = new SkinNavigator.Item.Destination();
                nDst = mySkinNavigator.Items[groupsListBox.SelectedIndex].Destinations[destinationsListBox.SelectedIndex];
                listEditing = true;
                int index = destinationsListBox.SelectedIndex;
                mySkinNavigator.Items[groupsListBox.SelectedIndex].Destinations.RemoveAt(index);
                mySkinNavigator.Items[groupsListBox.SelectedIndex].Destinations.Insert(index, nDst);
                destinationsListBox.SelectedIndex = index;
                listEditing = false;
                _unsavedChanges = true;
            }
        }
        private void destinationForceCheckBox_CheckedChanged(object sender, System.EventArgs e)
        {
            if (!propWriting && (groupsListBox.SelectedIndex >= 0) && (groupsListBox.SelectedIndex < mySkinNavigator.Items.Count) &&
               (destinationsListBox.SelectedIndex >= 0) && (destinationsListBox.SelectedIndex < mySkinNavigator.Items[groupsListBox.SelectedIndex].Destinations.Count))
            {
                mySkinNavigator.Items[groupsListBox.SelectedIndex].Destinations[destinationsListBox.SelectedIndex].Force = destinationForceCheckBox.Checked;
                _unsavedChanges = true;
            }
        }
        private void destinationLoadParameterTextBox_TextChanged(object sender, System.EventArgs e)
        {
            if (!propWriting && (groupsListBox.SelectedIndex >= 0) && (groupsListBox.SelectedIndex < mySkinNavigator.Items.Count) &&
               (destinationsListBox.SelectedIndex >= 0) && (destinationsListBox.SelectedIndex < mySkinNavigator.Items[groupsListBox.SelectedIndex].Destinations.Count))
            {
                mySkinNavigator.Items[groupsListBox.SelectedIndex].Destinations[destinationsListBox.SelectedIndex].LoadParameter = destinationLoadParameterTextBox.Text;
                _unsavedChanges = true;
            }
        }
        private void destinationIconComboBox_TextChanged(object sender, System.EventArgs e)
        {
            if (ctrlInitializing)
                return;

            if (!propWriting && (groupsListBox.SelectedIndex >= 0) && (groupsListBox.SelectedIndex < mySkinNavigator.Items.Count) &&
               (destinationsListBox.SelectedIndex >= 0) && (destinationsListBox.SelectedIndex < mySkinNavigator.Items[groupsListBox.SelectedIndex].Destinations.Count))
            {
                mySkinNavigator.Items[groupsListBox.SelectedIndex].Destinations[destinationsListBox.SelectedIndex].Icon = mySkin.GetIconPath(destinationIconComboBox.Text);
                _unsavedChanges = true;
            }
            
            if (destinationIconComboBox.Text.Length > 0)
            {
                string iconName = Path.Combine(mySkin.IconsPath, destinationIconComboBox.Text);
                if (File.Exists(iconName))
                {
                    try { destinationIconPictureBox.LoadAsync(iconName); }
                    catch { }
                }
                else
                    destinationIconPictureBox.Image = ShortCuter.Properties.Resources.IconError;
            }
            else
                destinationIconPictureBox.Image = ShortCuter.Properties.Resources.IconEmpty;
        }
        private void destinationIconBrowseButton_Click(object sender, System.EventArgs e)
        {
            iconOpenFileDialog.InitialDirectory = mySkin.IconsPath;
            if (iconOpenFileDialog.ShowDialog() == DialogResult.OK)
            {
                if (iconOpenFileDialog.FileName.Length > 0)
                {
                    if (iconOpenFileDialog.FileName.ToLower().StartsWith(mySkin.IconsPath.ToLower()))
                        iconOpenFileDialog.FileName = iconOpenFileDialog.FileName.Remove(0, mySkin.IconsPath.Length);
                    destinationIconComboBox.Text = iconOpenFileDialog.FileName;
                }
            }
        }
        #endregion
        #region Eventi Modifica Lista Gruppi di Navigazione
        private void groupAddButton_Click(object sender, System.EventArgs e)
        {
            SkinNavigator.Item nItem = new SkinNavigator.Item();

            listEditing = true;
            mySkinNavigator.Items.Add(nItem);
            groupsListBox.SelectedIndex = mySkinNavigator.Items.Count - 1;
            groupsListBox.Focus();
            RefreshNavigationListsControls();
            listEditing = false;
            _unsavedChanges = true;
        }
        private void groupRemoveButton_Click(object sender, System.EventArgs e)
        {
            if ((groupsListBox.SelectedIndex >= 0) && (groupsListBox.SelectedIndex < mySkinNavigator.Items.Count))
            {
                int index = groupsListBox.SelectedIndex;

                listEditing = true;
                mySkinNavigator.Items.RemoveAt(index);
                groupsListBox.Focus();
                groupsListBox.SelectedIndex = ((index < mySkinNavigator.Items.Count) ? index : index - 1);
                RefreshNavigationListsControls();
                listEditing = false;
                _unsavedChanges = true;
            }
        }
        private void groupUpButton_Click(object sender, System.EventArgs e)
        {
            MoveGroupList(true);
        }
        private void groupDownButton_Click(object sender, System.EventArgs e)
        {
            MoveGroupList(false);
        }
        #endregion
        #region Eventi Modifica Lista Finestre Gruppo di Navigazione
        private void windowAddButton_Click(object sender, System.EventArgs e)
        {
            if ((groupsListBox.SelectedIndex >= 0) && (groupsListBox.SelectedIndex < mySkinNavigator.Items.Count))
            {
                SkinNavigator.Item.Window nWnd = new SkinNavigator.Item.Window();
                if (skinItems.SelectedIndex >= 0)
                {
                    if (skinItems.SelectedTab == SkinItems.SkinItemsType.Files)
                    {
                        nWnd.WindowID = mySkin.SkinFiles[skinItems.SelectedIndex].Id;
                        nWnd.Caption  = string.Format("[ID={0}] {1}", nWnd.WindowID.ToString(), mySkin.SkinFiles[skinItems.SelectedIndex].Name);
                    }
                    else
                    {
                        nWnd.WindowID = mySkin.SkinLinks[skinItems.SelectedIndex].WindowID;
                        nWnd.Caption  = string.Format("[ID={0}] {1}", nWnd.WindowID.ToString(), mySkin.SkinLinks[skinItems.SelectedIndex].Caption);
                    }
                }
                //Controllo duplicazione finestre
                if (mySkinNavigator.Items[groupsListBox.SelectedIndex].Windows.ToList().Find(x => x.WindowID == nWnd.WindowID) != null)
                {
                    DialogHelper.Info("Window already present in list");
                    return;
                }

                listEditing = true;
                mySkinNavigator.Items[groupsListBox.SelectedIndex].Windows.Add(nWnd);
                windowsListBox.SelectedIndex = mySkinNavigator.Items[groupsListBox.SelectedIndex].Windows.Count - 1;
                windowsListBox.Focus();
                RefreshNavigationListsControls();
                listEditing = false;
                _unsavedChanges = true;
            }
        }
        private void windowRemoveButton_Click(object sender, System.EventArgs e)
        {
            if ((groupsListBox.SelectedIndex >= 0) && (groupsListBox.SelectedIndex < mySkinNavigator.Items.Count) &&
               (windowsListBox.SelectedIndex >= 0) && (windowsListBox.SelectedIndex < mySkinNavigator.Items[groupsListBox.SelectedIndex].Windows.Count))
            {
                int index = windowsListBox.SelectedIndex;

                listEditing = true;
                mySkinNavigator.Items[groupsListBox.SelectedIndex].Windows.RemoveAt(index);
                windowsListBox.Focus();
                windowsListBox.SelectedIndex = ((index < mySkinNavigator.Items[groupsListBox.SelectedIndex].Windows.Count) ? index : index - 1);
                RefreshNavigationListsControls();
                listEditing = false;
                _unsavedChanges = true;
            }
        }
        private void windowUpButton_Click(object sender, System.EventArgs e)
        {
            MoveWindowList(true);
        }
        private void windowDownButton_Click(object sender, System.EventArgs e)
        {
            MoveWindowList(false);
        }
        #endregion
        #region Eventi Modifica Lista Destinazioni Gruppo di Navigazione
        private void destinationAddButton_Click(object sender, System.EventArgs e)
        {
            if ((groupsListBox.SelectedIndex >= 0) && (groupsListBox.SelectedIndex < mySkinNavigator.Items.Count))
            {
                SkinNavigator.Item.Destination nDst = new SkinNavigator.Item.Destination();
                if (skinItems.SelectedIndex >= 0)
                {
                    if (skinItems.SelectedTab == SkinItems.SkinItemsType.Files)
                    {
                        nDst.Caption       = mySkin.SkinFiles[skinItems.SelectedIndex].Name;
                        nDst.WindowID      = mySkin.SkinFiles[skinItems.SelectedIndex].Id;
                    }
                    else
                    {
                        nDst.Caption       = mySkin.SkinLinks[skinItems.SelectedIndex].Caption;
                        nDst.WindowID      = mySkin.SkinLinks[skinItems.SelectedIndex].WindowID;
                        nDst.LoadParameter = mySkin.SkinLinks[skinItems.SelectedIndex].LoadParameter;
                        if (nDst.LoadParameter.Length > 0)
                            nDst.Force = true;
                        nDst.Icon          = mySkin.GetIconPath(mySkin.SkinLinks[skinItems.SelectedIndex].IconList);
                    }
                }
                //Controllo duplicazione destinazioni
                if (mySkinNavigator.Items[groupsListBox.SelectedIndex].Destinations.ToList().Find(x => x.WindowID == nDst.WindowID && x.LoadParameter == nDst.LoadParameter) != null)
                {
                    DialogHelper.Info("Destination already present in list");
                    return;
                }

                listEditing = true;
                mySkinNavigator.Items[groupsListBox.SelectedIndex].Destinations.Add(nDst);
                destinationsListBox.SelectedIndex = mySkinNavigator.Items[groupsListBox.SelectedIndex].Destinations.Count - 1;
                destinationsListBox.Focus();
                RefreshNavigationListsControls();
                listEditing = false;
                _unsavedChanges = true;
            }
        }
        private void destinationRemoveButton_Click(object sender, System.EventArgs e)
        {
            if ((groupsListBox.SelectedIndex >= 0) && (groupsListBox.SelectedIndex < mySkinNavigator.Items.Count) &&
               (destinationsListBox.SelectedIndex >= 0) && (destinationsListBox.SelectedIndex < mySkinNavigator.Items[groupsListBox.SelectedIndex].Destinations.Count))
            {
                int index = destinationsListBox.SelectedIndex;

                listEditing = true;
                mySkinNavigator.Items[groupsListBox.SelectedIndex].Destinations.RemoveAt(index);
                destinationsListBox.Focus();
                destinationsListBox.SelectedIndex = ((index < mySkinNavigator.Items[groupsListBox.SelectedIndex].Destinations.Count) ? index : index - 1);
                RefreshNavigationListsControls();
                listEditing = false;
                _unsavedChanges = true;
            }
        }
        private void destinationUpButton_Click(object sender, System.EventArgs e)
        {
            MoveDestinationList(true);
        }
        private void destinationDownButton_Click(object sender, System.EventArgs e)
        {
            MoveDestinationList(false);
        }
        #endregion
        private void resetButton_Click(object sender, System.EventArgs e)
        {
            if (DialogHelper.Question("Skin Navigator configuration data will be overwritten...\nDo you want to proceed?"))
            {
                mySkinNavigator.LoadDefaults();
                _unsavedChanges = true;
                InitializeGUI();
            }
        }
        private void returnButton_Click(object sender, System.EventArgs e)
        {
            this.Close();
        }
        #endregion

        #region Proprietà
        public bool UnsavedChanges { get { return this._unsavedChanges; } }
        #endregion

    }
}
