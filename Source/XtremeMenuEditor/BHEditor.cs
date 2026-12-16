using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
#if DLL_TYPE
using MediaPortal.Configuration;
using MediaPortal.GUI.Library;
#endif
using My.Common;


namespace ProcessPlugins.XtremeMenuEditor
{
    #if DLL_TYPE
    //Definizione icone per visualizzazione nella finestra di configurazione di MediaPortal
    [PluginIcons("ProcessPlugins.XtremeMenuEditor.Resources.Images.Editor.png", "ProcessPlugins.XtremeMenuEditor.Resources.Images.Editor.png")]
    #else
    public interface ISetupForm { }                                                           //Definizione "nulla" interfaccia ISetupForm
    #endif
    public partial class BHEditor : Form, ISetupForm                                          //Form principale progetto, con eventuale implementazione interfaccia ISetupForm (per lancio da configurazione MediaPortal)
    {
        #region Dati
        private const string SkinName           = "Xtreme";                                   //Nome della skin
        private const int    MenuItemsMinNum    = 5;                                          //Numero minimo elementi di menu
        private const int    MenuItemsMaxNum    = 10;                                         //Numero massimo elementi di menu
        private const int    SubMenuItemsMaxNum = 5;                                          //Numero massimo elementi di sotto-menu
        private MediaPortal  myMediaPortal;                                                   //Istanza classe Mediaportal (dati relativi all'installazione ed alla skin)
        private MenuItems    myMenu;                                                          //Istanza classe MenuItems   (dati relativi al menu per BasicHome)
        private bool         unsavedChanges;                                                  //Presenza modifiche da salvare
        private bool         showingProperties;                                               //Visualizzazione proprietà elemento in corso
        private bool         movingItem;                                                      //Spostamento elemento di menu o sotto-menu in corso
        private bool         falseRemMenuItem;                                                //Rimozione virtuale elemento di menu (usata per editazione e spostamento)
        private bool         falseAddMenuItem;                                                //Aggiunta virtuale elemento di menu (usata per editazione)
        private string[]     bgImages           = new string[50];                             //Array immagini di background da visualizzare (multi-immagine)
        private int          bgImageIndex       = 0;                                          //Indice immagine di background visualizzata (multi-immagine)
        public enum          ShowItemType                                                     //Tipologie di elemento da visualizzare
        {
            SkinLink    = 0,                                                                  //--> link per la skin
            SkinFile    = 1,                                                                  //--> file della skin
            MenuItem    = 2,                                                                  //--> elemento di menu
            SubMenuItem = 3                                                                   //--> elemento di sotto-menu
        }
        #endregion

        #region Costruttore
        public BHEditor()
        {
            InitializeComponent();
        }
        #endregion

        #region Metodi Privati
        private void InitializeGUI()                                                          //Inizializzazione interfaccia
        {
            singleImageComboBox.DataSource = myMediaPortal.SelectedSkin.SkinBgImages;
            multiImageComboBox.DataSource = myMediaPortal.SelectedSkin.SkinBgFolders;
            fanartComboBox.DataSource = myMediaPortal.FanartTypes;
            iconComboBox.DataSource = myMediaPortal.SelectedSkin.SkinMenuIcons;
            overlayComboBox.DataSource =  myMediaPortal.SelectedSkin.SkinOverlays;
            menuListBox.DataSource = myMenu.Items;
            menuListBox.SelectedIndex = 0;
            ModifyMenuListButtonsEnable();
            DefaultMenuItemRefresh();
            defaultMenuItemComboBox.SelectedIndex = myMenu.GeneralDefaultItemIndex;
            showRssCheckBox.Checked = myMenu.GeneralShowRSS;
            showContextLabelCheckBox.Checked = myMenu.GeneralShowContextLabel;
            backgroundAnimatedCheckBox.Checked = myMenu.GeneralBackgroundAnimated;
            showSubItemBackgroundCheckBox.Checked = myMenu.GeneralShowSubItemBackground;
            int multiImageTime = myMenu.GeneralMultiImageTime / 1000;
            multiImageTimeTrackBar.Value = ((multiImageTime >= multiImageTimeTrackBar.Minimum & multiImageTime <= multiImageTimeTrackBar.Maximum) ? multiImageTime : multiImageTimeTrackBar.Maximum);
            multiIMageTimeLabel.Text = multiImageTimeTrackBar.Value.ToString();
            clearCacheCheckBox.Checked = myMenu.EditorClearCache;
            createBackupCheckBox.Checked = myMenu.EditorCreateBackup;
            skinItems.Populate(myMediaPortal.SelectedSkin.SkinFiles, myMediaPortal.SelectedSkin.SkinLinks, true, false);

            unsavedChanges = false;                                                           //--> necessario a fine aggiornamento controlli grafici

            fanartHandlerPictureBox.Parent = backgroundPictureBox;
            fanartHandlerPictureBox.Location = new Point(fanartHandlerPictureBox.Location.X - backgroundPictureBox.Location.X,
                                                         fanartHandlerPictureBox.Location.Y - backgroundPictureBox.Location.Y);
            GraphTools.RoundEdges(backgroundPictureBox, 45);

            toolTip.SetToolTip(menuRowAddButton,        "Add menu item to list");
            toolTip.SetToolTip(menuRowRemoveButton,     "Remove selected menu item from list");
            toolTip.SetToolTip(menuRowEditButton,       "Update menu item properties");
            toolTip.SetToolTip(menuRowUpButton,         "Move up menu item in list");
            toolTip.SetToolTip(menuRowDownButton,       "Move down menu item in list");
            toolTip.SetToolTip(subMenuRowAddButton,     "Add menu sub-item to list");
            toolTip.SetToolTip(subMenuRowRemoveButton,  "Remove selected sub-menu item from list");
            toolTip.SetToolTip(subMenuRowEditButton,    "Update sub-menu item properties");
            toolTip.SetToolTip(subMenuRowUpButton,      "Move up sub-menu item in list");
            toolTip.SetToolTip(subMenuRowDownButton,    "Move down sub-menu item in list");
            toolTip.SetToolTip(defaultMenuItemComboBox, "Select the menu item displayed when BasicHome starts");
            toolTip.SetToolTip(saveButton,              "Save settings and create custom menu");
            toolTip.SetToolTip(infoPictureBox,          "Version information");
        }
        private void ShowItemProperties(ShowItemType itemType, int index, bool focused)       //Visualizzazione proprietà elemento di skin/menu/sotto-menu
        {
            if (!focused || index < 0)
                return;                                                                       //Se controllo non attivo o indice invalido --> uscita dalla procedura

            const string propBoxText = "Item Properties";
            showingProperties = true;                                                         //--> inibizione eventi di rinfresco immagini
            switch (itemType)
            {
                case ShowItemType.SkinFile:                                                   //File della skin
                    propertiesGroupBox.Text = propBoxText + " (Skin Files)";
                    contextTextBox.Enabled= true;
                    contextTextBox.Text = string.Empty;
                    captionTextBox.Text = string.Empty;
                    skinFileShowLabel.Text = myMediaPortal.SelectedSkin.SkinFiles[index].Name;
                    windowIdShowLabel.Text = myMediaPortal.SelectedSkin.SkinFiles[index].Id.ToString();
                    loadParameterTextBox.Text = string.Empty;
                    multiImageRadioButton.Enabled = true;
                    fanartRadioButton.Enabled = true;
                    singleImageRadioButton.Checked = true;
                    singleImageComboBox.Text = "hover_extensions.png";
                    multiImageComboBox.SelectedIndex = 0;
                    fanartComboBox.SelectedIndex = 0;
                    iconComboBox.Text = string.Empty;
                    overlayGroupBox.Enabled = true;
                    overlayComboBox.SelectedIndex = 0;
                    propLeftPictureBox.Visible = true;
                    propRightPictureBox.Visible = false;
                    menuRowAddButton.Visible = true;
                    subMenuRowAddButton.Visible = true;
                    menuRowEditButton.Visible = false;
                    subMenuRowEditButton.Visible = false;
                    skinItems.BackColor = Color.Aquamarine;
                    menuListBox.BackColor = Color.White;
                    subMenuListBox.BackColor = Color.White;
                    break;

                case ShowItemType.SkinLink:                                                   //Link per la skin
                    propertiesGroupBox.Text = propBoxText + " (Default Links)";
                    contextTextBox.Enabled= true;
                    contextTextBox.Text = myMediaPortal.SelectedSkin.SkinLinks[index].Context;
                    captionTextBox.Text = myMediaPortal.SelectedSkin.SkinLinks[index].Caption;
                    skinFileShowLabel.Text = myMediaPortal.SelectedSkin.SkinLinks[index].XmlFile;
                    windowIdShowLabel.Text = myMediaPortal.SelectedSkin.SkinLinks[index].WindowID.ToString();
                    loadParameterTextBox.Text = myMediaPortal.SelectedSkin.SkinLinks[index].LoadParameter;
                    multiImageRadioButton.Enabled = true;
                    fanartRadioButton.Enabled = true;
                    if (myMediaPortal.SelectedSkin.SkinLinks[index].BackgroundImage.Length > 0)
                    {
                        singleImageRadioButton.Checked = true;
                        singleImageComboBox.Text = myMediaPortal.SelectedSkin.SkinLinks[index].BackgroundImage;
                    }
                    else
                    {
                        if (myMediaPortal.SelectedSkin.SkinLinks[index].BackgroundFolder.Length > 0)
                        {
                            multiImageRadioButton.Checked = true;
                            multiImageComboBox.Text = myMediaPortal.SelectedSkin.SkinLinks[index].BackgroundFolder;
                        }
                        else
                        {
                            if (myMediaPortal.SelectedSkin.SkinLinks[index].FanartHandler.Length > 0)
                            {
                                fanartRadioButton.Checked = true;
                                fanartComboBox.SelectedIndex = fanartComboBox.FindStringExact(myMediaPortal.GetFanartDescription(myMediaPortal.SelectedSkin.SkinLinks[index].FanartHandler));
                            }
                
                        }
                    }
                    iconComboBox.Text = string.Empty;
                    overlayGroupBox.Enabled = true;
                    overlayComboBox.SelectedIndex = overlayComboBox.FindStringExact(myMediaPortal.SelectedSkin.GetOverlayDescription(myMediaPortal.SelectedSkin.SkinLinks[index].Overlay));
                    propLeftPictureBox.Visible = true;
                    propRightPictureBox.Visible = false;
                    menuRowAddButton.Visible = true;
                    subMenuRowAddButton.Visible = true;
                    menuRowEditButton.Visible = false;
                    subMenuRowEditButton.Visible = false;
                    skinItems.BackColor = Color.Aquamarine;
                    menuListBox.BackColor = Color.White;
                    subMenuListBox.BackColor = Color.White;
                    break;

                case ShowItemType.MenuItem:                                                   //Elemento di menu
                    propertiesGroupBox.Text = propBoxText + " (Menu)";
                    contextTextBox.Enabled= true;
                    contextTextBox.Text = myMenu.Items[index].Context;
                    captionTextBox.Text = myMenu.Items[index].Caption;
                    skinFileShowLabel.Text = myMenu.Items[index].XmlFile;
                    windowIdShowLabel.Text = myMenu.Items[index].Hyperlink.ToString();
                    loadParameterTextBox.Text = myMenu.Items[index].HyperlinkParameter;
                    multiImageRadioButton.Enabled = true;
                    fanartRadioButton.Enabled = true;
                    if (myMenu.Items[index].BackgroundImage.Length > 0)
                    {
                        singleImageRadioButton.Checked = true;
                        singleImageComboBox.Text = myMenu.Items[index].BackgroundImage;
                    }
                    else
                    {
                        if (myMenu.Items[index].BackgroundFolder.Length > 0)
                        {
                            multiImageRadioButton.Checked = true;
                            multiImageComboBox.Text = myMenu.Items[index].BackgroundFolder;
                        }
                        else
                        {
                            if (myMenu.Items[index].FanartHandler.Length > 0)
                            {
                                fanartRadioButton.Checked = true;
                                fanartComboBox.SelectedIndex = fanartComboBox.FindStringExact(myMediaPortal.GetFanartDescription(myMenu.Items[index].FanartHandler));
                            }

                        }
                    }
                    iconComboBox.Text = myMediaPortal.SelectedSkin.GetMenuIconFile(myMenu.Items[index].Icon);
                    overlayGroupBox.Enabled = true;
                    overlayComboBox.SelectedIndex = overlayComboBox.FindStringExact(myMediaPortal.SelectedSkin.GetOverlayDescription(myMenu.Items[index].Overlay));
                    propLeftPictureBox.Visible = false;
                    propRightPictureBox.Visible = true;
                    menuRowAddButton.Visible = false;
                    subMenuRowAddButton.Visible = true;
                    menuRowEditButton.Visible = true;
                    subMenuRowEditButton.Visible = false;
                    menuListBox.BackColor = Color.Aquamarine;
                    subMenuListBox.BackColor = Color.White;
                    skinItems.BackColor = Color.FromArgb(213, 220, 227);
                    break;

                case ShowItemType.SubMenuItem:                                                //Elemento di sotto-menu
                    if (menuListBox.SelectedIndex < 0)
                        return;
                    propertiesGroupBox.Text = propBoxText + " (Sub Menu)";
                    contextTextBox.Enabled = false;
                    contextTextBox.Text = string.Empty;
                    captionTextBox.Text = myMenu.Items[menuListBox.SelectedIndex].SubMenuItems[index].Caption;
                    skinFileShowLabel.Text = myMenu.Items[menuListBox.SelectedIndex].SubMenuItems[index].XmlFile;
                    windowIdShowLabel.Text = myMenu.Items[menuListBox.SelectedIndex].SubMenuItems[index].Hyperlink.ToString();
                    loadParameterTextBox.Text = myMenu.Items[menuListBox.SelectedIndex].SubMenuItems[index].HyperlinkParameter;
                    singleImageRadioButton.Checked = true;
                    singleImageComboBox.Text = myMenu.Items[menuListBox.SelectedIndex].SubMenuItems[index].BackgroundImage;
                    multiImageComboBox.SelectedIndex = 0;
                    multiImageRadioButton.Enabled = false;
                    fanartComboBox.SelectedIndex = 0;
                    fanartRadioButton.Enabled = false;
                    iconComboBox.Text = myMediaPortal.SelectedSkin.GetMenuIconFile(myMenu.Items[menuListBox.SelectedIndex].SubMenuItems[index].Icon);
                    overlayGroupBox.Enabled = false;
                    overlayComboBox.SelectedIndex = 0;
                    propLeftPictureBox.Visible = false;
                    propRightPictureBox.Visible = true;
                    menuRowAddButton.Visible = true;
                    subMenuRowAddButton.Visible = false;
                    menuRowEditButton.Visible = false;
                    subMenuRowEditButton.Visible = true;
                    subMenuListBox.BackColor = Color.Aquamarine;
                    menuListBox.BackColor = Color.White;
                    skinItems.BackColor = Color.FromArgb(213, 220, 227);
                    break;

            }
            showingProperties = false;                                                        //--> riabilitazione eventi di rinfresco immagini
            RefreshImageRadioButton();
            ShowBackgroundImage();
        }
        private void RefreshImageRadioButton()                                                //Aggiornamento abilitazione controlli legati ai pulsanti opzione per l'immagine di background
        {
            singleImageComboBox.Enabled      = singleImageRadioButton.Checked;
            singleImageBrowseButton.Enabled  = singleImageRadioButton.Checked;
            multiImageComboBox.Enabled       = multiImageRadioButton.Checked;
            multiImageBrowseButton.Enabled   = multiImageRadioButton.Checked;
            fanartComboBox.Enabled           = fanartRadioButton.Checked;
            singleImageRadioButton.BackColor = (singleImageRadioButton.Checked ? Color.LightGoldenrodYellow : Color.FromArgb(213, 220, 227));
            multiImageRadioButton.BackColor  = (multiImageRadioButton.Checked  ? Color.LightGoldenrodYellow : Color.FromArgb(213, 220, 227));
            fanartRadioButton.BackColor      = (fanartRadioButton.Checked      ? Color.LightGoldenrodYellow : Color.FromArgb(213, 220, 227));
        }
        private void ShowBackgroundImage()                                                    //Visualizzazione immagine(i) di sfondo selezionata per l'elemento
        {
            backgroundImageTimer.Enabled = false;
            fanartHandlerPictureBox.Visible = fanartRadioButton.Checked;
            if (singleImageRadioButton.Checked)                                               //Caso di immagine di sfondo singola
            {
                string bgImageName = Path.Combine(myMediaPortal.SelectedSkin.MediaPath, singleImageComboBox.Text);
                if (File.Exists(bgImageName))
                {
                    try   { backgroundPictureBox.LoadAsync(bgImageName); }
                    catch { }
                }
                else
                    backgroundPictureBox.Image = ProcessPlugins.XtremeMenuEditor.Properties.Resources.BackgroundError;
            }
            else
                if (multiImageRadioButton.Checked)                                            //Caso di cartella di animazione (multi-immagine)
                    CycleBackgroundImage(Path.Combine(myMediaPortal.SelectedSkin.AnimationsPath, multiImageComboBox.Text));
                else
                    if (fanartRadioButton.Checked)                                            //Caso di attivazione Fanart Handler
                        CycleBackgroundImage(myMediaPortal.GetFanartPath(fanartComboBox.Text));
        }
        private void CycleBackgroundImage(string imagesPath)                                  //Attivazione ciclica di cambio immagine di background
        {
            Array.Clear(bgImages, 0, bgImages.Length);
            bgImageIndex = 0;
            int bgImagesNum = 0;
            DirectoryInfo dInfo = new DirectoryInfo(imagesPath);
            if (dInfo.Exists)
            {
                foreach (FileInfo fInfo in dInfo.GetFiles())                                  //Iterazione di aggiunta immagini (con filtro)
                {
                    if (bgImagesNum < bgImages.Length)
                    {
                        string fExt = fInfo.Extension.ToLower();
                        if (fExt == ".png" || fExt == ".jpg" || fExt == ".bmp" || fExt == ".gif")
                        {
                            bgImages[bgImagesNum] = fInfo.FullName;
                            bgImagesNum++;
                        }
                    }
                    else
                        break;
                }
            }
            if (bgImagesNum > 0)
            {
                try { backgroundPictureBox.LoadAsync(bgImages[0]); }
                catch { }
                backgroundImageTimer.Enabled = true;                                          //--> attivazione timer per cambio immagine
            }
            else                                                                              //--> altrimenti nessuna immagine valida
            {
                backgroundPictureBox.Image = ProcessPlugins.XtremeMenuEditor.Properties.Resources.BackgroundError;
                fanartHandlerPictureBox.Visible = false;
            }
        }
        private void MoveMenuItemList(bool dirUp)                                             //Spostamento elemento di menu
        {
            movingItem = true;
            int index = menuListBox.SelectedIndex;
            MenuItem mItem = myMenu.Items[index];
            falseRemMenuItem = true;
            myMenu.Items.RemoveAt(index);
            falseRemMenuItem = false;
            if (dirUp)
                index--;
            else
                index++;
            myMenu.Items.Insert(index, mItem);
            menuListBox.SelectedIndex = index;
            movingItem = false;
        }
        private void MoveSubMenuItemList(bool dirUp)                                          //Spostamento elemento di sotto-menu
        {
            unsavedChanges = true;
            movingItem = true;
            int index = subMenuListBox.SelectedIndex;
            SubMenuItem smItem = myMenu.Items[menuListBox.SelectedIndex].SubMenuItems[index];
            myMenu.Items[menuListBox.SelectedIndex].SubMenuItems.RemoveAt(index);
            if (dirUp)
                index--;
            else
                index++;
            myMenu.Items[menuListBox.SelectedIndex].SubMenuItems.Insert(index, smItem);
            subMenuListBox.SelectedIndex = index;
            movingItem = false;
        }
        private void ModifyMenuListButtonsEnable()                                            //Abilitazione/disabilitazione pulsanti di modifica menu
        {
            menuRowRemoveButton.Enabled = (myMenu.Items.Count > myMenu.MenuItemsMinNum);
            menuRowAddButton.Enabled    = (myMenu.Items.Count < myMenu.MenuItemsMaxNum);
            menuRowUpButton.Enabled     = (menuListBox.SelectedIndex > 0);
            menuRowDownButton.Enabled   = (menuListBox.SelectedIndex < myMenu.Items.Count - 1);
            if ((menuListBox.SelectedIndex < 0) || (menuListBox.SelectedIndex > myMenu.Items.Count-1))
            {
                subMenuRowRemoveButton.Enabled = false;
                subMenuRowAddButton.Enabled    = false;
                subMenuRowUpButton.Enabled     = false;
                subMenuRowDownButton.Enabled   = false;
            }
            else
            {
                subMenuListBox.DataSource      =  myMenu.Items[menuListBox.SelectedIndex].SubMenuItems;
                subMenuRowRemoveButton.Enabled = (myMenu.Items[menuListBox.SelectedIndex].SubMenuItems.Count > 0);
                subMenuRowAddButton.Enabled    = (myMenu.Items[menuListBox.SelectedIndex].SubMenuItems.Count < myMenu.SubMenuItemsMaxNum);
                subMenuRowUpButton.Enabled     = (subMenuListBox.SelectedIndex > 0);
                subMenuRowDownButton.Enabled   = (subMenuListBox.SelectedIndex < myMenu.Items[menuListBox.SelectedIndex].SubMenuItems.Count - 1);
            }
        }
        private void AddItemMenuList(bool edit)                                               //Aggiunta o editazione elemento di menu
        {
            if (captionTextBox.Text.Length == 0)
            {
                DialogHelper.Info("A caption is requested.");
                return;
            }
            MenuItem mItem = new MenuItem();
            mItem.Context = contextTextBox.Text;
            mItem.Caption = captionTextBox.Text;
            mItem.XmlFile = skinFileShowLabel.Text;
            mItem.Hyperlink = Convert.ToInt32(windowIdShowLabel.Text);
            mItem.HyperlinkParameter = loadParameterTextBox.Text;
            if (singleImageRadioButton.Checked)
                mItem.BackgroundImage = singleImageComboBox.Text;
            else
                if (multiImageRadioButton.Checked)
                    mItem.BackgroundFolder = multiImageComboBox.Text;
                else
                    if (fanartRadioButton.Checked)
                        mItem.FanartHandler = myMediaPortal.GetFanartValue(fanartComboBox.Text);
            mItem.Icon = myMediaPortal.SelectedSkin.GetMenuIconPath(iconComboBox.Text);
            mItem.Overlay = myMediaPortal.SelectedSkin.GetOverlayValue(overlayComboBox.Text);
            if (edit)                                                                         //Caso di editazione: rimozione ed re-inserimento elemento
            {
                int index = menuListBox.SelectedIndex;
                mItem.SubMenuItems = myMenu.Items[index].SubMenuItems;
                falseRemMenuItem = true;
                myMenu.Items.RemoveAt(index);
                falseRemMenuItem = false;
                falseAddMenuItem = true;
                myMenu.Items.Insert(index, mItem);
                falseAddMenuItem = false;
                menuListBox.SelectedIndex = index;
                updateNotifyTimer.Enabled = false;
                updateNotifyMenuPictureBox.Visible = false;
            }
            else                                                                              //Caso di aggiunta elemento
            {
                myMenu.Items.Add(mItem);
                menuListBox.SelectedIndex = myMenu.Items.Count - 1;
            }
            menuListBox.Focus();
            ModifyMenuListButtonsEnable();
        }                                           
        private void AddSubItemMenuList(bool edit)                                            //Aggiunta o editazione elemento di sotto-menu
        {
            if (captionTextBox.Text.Length == 0)
            {
                DialogHelper.Info("A caption is requested.");
                return;
            }

            if (contextTextBox.Text.Length > 0 || multiImageRadioButton.Checked || fanartRadioButton.Checked || overlayComboBox.SelectedIndex > 0)
                DialogHelper.Info("Sub-menu items limitations:\n" +
                                  "  - only support single background image (no multi-image, no fanart)\n" +
                                  "  - do not support overlay\n"                                           +
                                  "  - do not display context labels"                                      );

            unsavedChanges = true;
            SubMenuItem smItem = new SubMenuItem();
            smItem.Caption = captionTextBox.Text;
            smItem.XmlFile = skinFileShowLabel.Text;
            smItem.Hyperlink = Convert.ToInt32(windowIdShowLabel.Text);
            smItem.HyperlinkParameter = loadParameterTextBox.Text;
            smItem.BackgroundImage = singleImageComboBox.Text;
            smItem.Icon = myMediaPortal.SelectedSkin.GetMenuIconPath(iconComboBox.Text);
            if (edit)                                                                         //Caso di editazione: rimozione ed re-inserimento elemento
            {
                int index = subMenuListBox.SelectedIndex;
                myMenu.Items[menuListBox.SelectedIndex].SubMenuItems.RemoveAt(index);
                myMenu.Items[menuListBox.SelectedIndex].SubMenuItems.Insert(index, smItem);
                subMenuListBox.SelectedIndex = index;
                updateNotifyTimer.Enabled = false;
                updateNotifySubMenuPictureBox.Visible = false;
            }
            else                                                                              //Caso di aggiunta elemento
            {
                myMenu.Items[menuListBox.SelectedIndex].SubMenuItems.Add(smItem);
                subMenuListBox.SelectedIndex = myMenu.Items[menuListBox.SelectedIndex].SubMenuItems.Count - 1;
            }
            subMenuListBox.Focus();
            ModifyMenuListButtonsEnable();
        }
        private void DefaultMenuItemRefresh()                                                 //Aggiornamento elemento di menu predefinito
        {
            int    defaultItemIndex = defaultMenuItemComboBox.SelectedIndex;
            string defaultItemText  = defaultMenuItemComboBox.Text;

            //Aggiornamento combo per elemento predefinito [senza associazione dati]
            defaultMenuItemComboBox.DataSource = myMenu.Items.ToList<MenuItem>();
            //Se nessuna aggiunta di elemento di menu in corso (editazione) si lascia inalterato l'indice
            if (!falseAddMenuItem)
                //Ricerca se elemento precedentemente selezionato è ancora presente
                defaultItemIndex = defaultMenuItemComboBox.FindStringExact(defaultItemText);
            //Se elemento non trovato, viene selezionato il primo
            defaultMenuItemComboBox.SelectedIndex = (defaultItemIndex < 0) ? 0 : defaultItemIndex;
        }
        private void SaveMenu()                                                               //Salvataggio impostazioni e creazione menu
        {
            myMenu.GeneralDefaultItemIndex      = defaultMenuItemComboBox.SelectedIndex;
            myMenu.GeneralShowRSS               = showRssCheckBox.Checked;
            myMenu.GeneralShowContextLabel      = showContextLabelCheckBox.Checked;
            myMenu.GeneralBackgroundAnimated    = backgroundAnimatedCheckBox.Checked;
            myMenu.GeneralShowSubItemBackground = showSubItemBackgroundCheckBox.Checked;
            myMenu.GeneralMultiImageTime        = multiImageTimeTrackBar.Value * 1000;
            myMenu.EditorClearCache             = clearCacheCheckBox.Checked;
            myMenu.EditorCreateBackup           = createBackupCheckBox.Checked;

            if (myMenu.SaveMenu(myMediaPortal.SelectedSkin.CachePath,
                myMediaPortal.SelectedSkin.SkinPath))                                         //--> salvataggio & creazione (con eventuale cancellazione cache)
                 unsavedChanges = false;
        }
        #endregion

        #region Consumazione Eventi
        #region Eventi Form
        private void BHEditorForm_Load(object sender, EventArgs e)
        {
            //Raccolta dati relativi all'installazione di MediaPortal ed alla skin
            myMediaPortal = new MediaPortal(SkinName);
            if (myMediaPortal.Initialized)
            {
                string settingsFile = MediaPortal.ConfigPath + ExecutingAssembly.Name + ".xml";
                //Lettura impostazioni e gestione menu
                myMenu = new MenuItems(settingsFile, MenuItemsMinNum, MenuItemsMaxNum, SubMenuItemsMaxNum);
                if (myMenu.Initialized)
                {
                    //Sottoscrizione evento di modifica lista elementi di menu
                    myMenu.Items.ListChanged += new ListChangedEventHandler(myMenuItems_ListChanged);
                    //Inizializzazione interfaccia grafica
                    InitializeGUI();
                 }
            }
            //Se inizializzazione classi non completata
            if (!myMediaPortal.Initialized || !myMenu.Initialized)
            {
                this.Close();
                this.Dispose();
            }
        }
        private void BHEditorForm_Shown(object sender, EventArgs e)
        {
            skinItems.Focus();
        }
        private void BHEditorForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (unsavedChanges)                                                               //Se presenti modifiche non salvate
            {                                                                                 //Richiesta conferma per chiusura applicazione
                if (!DialogHelper.Question("Unsaved changes will be lost...\nDo you want to proceed?"))
                {
                    e.Cancel = true;                                                          //--> annullamento chiusura form
                    return;
                }
            }
        }
        #endregion
        #region Eventi Liste Files & Links Skin
        private void skinItems_Enter(object sender, EventArgs e)
        {
            ShowItemProperties((ShowItemType)skinItems.SelectedTab, skinItems.SelectedIndex, skinItems.Focused);
        }
        private void skinItems_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowItemProperties((ShowItemType)skinItems.SelectedTab, skinItems.SelectedIndex, skinItems.Focused);
        }
        #endregion
        #region Eventi Selezione Immagine(i) Background & Icona
        private void singleImageRadioButton_CheckedChanged(object sender, EventArgs e)
        {
            if (showingProperties)
                return;
            RefreshImageRadioButton();
            ShowBackgroundImage();
            if (menuRowEditButton.Visible || subMenuRowEditButton.Visible)
                updateNotifyTimer.Enabled = true;
        }
        private void multiImageRadioButton_CheckedChanged(object sender, EventArgs e)
        {
            if (showingProperties)
                return;
            RefreshImageRadioButton();
            ShowBackgroundImage();
            if (menuRowEditButton.Visible || subMenuRowEditButton.Visible)
                updateNotifyTimer.Enabled = true;
        }
        private void fanartRadioButton_CheckedChanged(object sender, EventArgs e)
        {
            if (showingProperties)
                return;
            RefreshImageRadioButton();
            ShowBackgroundImage();
            if (menuRowEditButton.Visible || subMenuRowEditButton.Visible)
                updateNotifyTimer.Enabled = true;
        }
        private void singleImageBrowseButton_Click(object sender, EventArgs e)
        {
            singleImageOpenFileDialog.InitialDirectory = myMediaPortal.SelectedSkin.MediaPath;
            if (singleImageOpenFileDialog.ShowDialog() == DialogResult.OK)
            {
                if (singleImageOpenFileDialog.FileName.Length>0)
                {
                    if (singleImageOpenFileDialog.FileName.ToLower().StartsWith(myMediaPortal.SelectedSkin.MediaPath.ToLower()))
                        singleImageOpenFileDialog.FileName = singleImageOpenFileDialog.FileName.Remove(0, myMediaPortal.SelectedSkin.MediaPath.Length);
                    singleImageComboBox.Text = singleImageOpenFileDialog.FileName;
                }
            }
        }
        private void multiImageBrowseButton_Click(object sender, EventArgs e)
        {
            multiImageFolderBrowserDialog.SelectedPath = myMediaPortal.SelectedSkin.AnimationsPath;
            if (multiImageFolderBrowserDialog.ShowDialog() == DialogResult.OK)
            {
                if (multiImageFolderBrowserDialog.SelectedPath.Length>0)
                {
                    if (multiImageFolderBrowserDialog.SelectedPath.ToLower().StartsWith(myMediaPortal.SelectedSkin.AnimationsPath.ToLower()))
                        multiImageFolderBrowserDialog.SelectedPath = multiImageFolderBrowserDialog.SelectedPath.Remove(0, myMediaPortal.SelectedSkin.AnimationsPath.Length);
                    multiImageComboBox.Text = multiImageFolderBrowserDialog.SelectedPath;
                }
            }
        }
        private void iconBrowseButton_Click(object sender, EventArgs e)
        {
            iconOpenFileDialog.InitialDirectory = myMediaPortal.SelectedSkin.IconsPath;
            if (iconOpenFileDialog.ShowDialog() == DialogResult.OK)
            {
                if (iconOpenFileDialog.FileName.Length > 0)
                {
                    if (iconOpenFileDialog.FileName.ToLower().StartsWith(myMediaPortal.SelectedSkin.IconsPath.ToLower()))
                        iconOpenFileDialog.FileName = iconOpenFileDialog.FileName.Remove(0, myMediaPortal.SelectedSkin.IconsPath.Length);
                    iconComboBox.Text = iconOpenFileDialog.FileName;
                }
            }
        }
        #endregion
        #region Eventi Visualizzazione Immagine(i) Background & Icona
        private void singleImageComboBox_TextChanged(object sender, EventArgs e)
        {
            if (showingProperties)
                return;
            ShowBackgroundImage();
            if (menuRowEditButton.Visible || subMenuRowEditButton.Visible)
                updateNotifyTimer.Enabled = true;
        }
        private void multiImageComboBox_TextChanged(object sender, EventArgs e)
        {
            if (showingProperties)
                return;
            ShowBackgroundImage();
            if (menuRowEditButton.Visible || subMenuRowEditButton.Visible)
                updateNotifyTimer.Enabled = true;
        }
        private void fanartComboBox_TextChanged(object sender, EventArgs e)
        {
            if (showingProperties)
                return;
            ShowBackgroundImage();
            if (menuRowEditButton.Visible || subMenuRowEditButton.Visible)
                updateNotifyTimer.Enabled = true;
        }
        private void backgroundImageTimer_Tick(object sender, EventArgs e)
        {
            if (bgImageIndex < bgImages.Length - 1)
            {
                bgImageIndex++;
                if (bgImages[bgImageIndex] == null)
                    bgImageIndex = 0;
            }
            else
                bgImageIndex = 0;
            try   { backgroundPictureBox.LoadAsync(bgImages[bgImageIndex]); }
            catch { }
        }
        private void iconComboBox_TextChanged(object sender, EventArgs e)
        {
            if (iconComboBox.Text.Length > 0)
            {
                string iconName = Path.Combine(myMediaPortal.SelectedSkin.IconsPath, iconComboBox.Text);
                if (File.Exists(iconName))
                {
                    try { iconPictureBox.LoadAsync(iconName); }
                    catch { }
                }
                else
                    iconPictureBox.Image = ProcessPlugins.XtremeMenuEditor.Properties.Resources.IconError;
            }
            else
                iconPictureBox.Image = ProcessPlugins.XtremeMenuEditor.Properties.Resources.IconEmpty;

            if (!showingProperties && (menuRowEditButton.Visible || subMenuRowEditButton.Visible))
                updateNotifyTimer.Enabled = true;
        }
        #endregion
        #region Eventi Modifica Altre Proprietà Elemento
        private void labelTextBox_TextChanged(object sender, EventArgs e)
        {
            if (!showingProperties && (menuRowEditButton.Visible || subMenuRowEditButton.Visible))
                updateNotifyTimer.Enabled = true;
        }
        private void captionTextBox_TextChanged(object sender, EventArgs e)
        {
            if (!showingProperties && (menuRowEditButton.Visible || subMenuRowEditButton.Visible))
                updateNotifyTimer.Enabled = true;
        }
        private void loadParameterTextBox_TextChanged(object sender, EventArgs e)
        {
            if (!showingProperties && (menuRowEditButton.Visible || subMenuRowEditButton.Visible))
                updateNotifyTimer.Enabled = true;
        }
        private void overlayComboBox_TextChanged(object sender, EventArgs e)
        {
            if (!showingProperties && (menuRowEditButton.Visible || subMenuRowEditButton.Visible))
                updateNotifyTimer.Enabled = true;
        }
        #endregion
        #region Eventi Liste Menu & Sotto-Menu
        private void menuListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            subMenuArrowPictureBox.Top = 22 + ((menuListBox.SelectedIndex >= 0) ? menuListBox.SelectedIndex : 0) * menuListBox.ItemHeight;
            ModifyMenuListButtonsEnable();
            ShowItemProperties(ShowItemType.MenuItem, menuListBox.SelectedIndex, menuListBox.Focused);
            if (!movingItem)
            {
                updateNotifyTimer.Enabled = false;
                updateNotifyMenuPictureBox.Visible = false;
            }
        }
        private void menuListBox_Enter(object sender, EventArgs e)
        {
            ShowItemProperties(ShowItemType.MenuItem, menuListBox.SelectedIndex, menuListBox.Focused);
        }
        private void subMenuListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            ModifyMenuListButtonsEnable();
            ShowItemProperties(ShowItemType.SubMenuItem, subMenuListBox.SelectedIndex, subMenuListBox.Focused);
            if (!movingItem)
            {
                updateNotifyTimer.Enabled = false;
                updateNotifySubMenuPictureBox.Visible = false;
            }
        }
        private void subMenuListBox_Enter(object sender, EventArgs e)
        {
            ShowItemProperties(ShowItemType.SubMenuItem, subMenuListBox.SelectedIndex, subMenuListBox.Focused);
        }
        #endregion
        #region Eventi Modifica Impostazioni Generali Menu
        private void defaultMenuItemComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (defaultMenuItemComboBox.SelectedIndex >= 0)
            {
                defaultItemLeftPanel.Top = 25 + defaultMenuItemComboBox.SelectedIndex * menuListBox.ItemHeight;
                defaultItemLeftPanel.Visible = true;
            }
            else
                defaultItemLeftPanel.Visible = false;
            defaultItemRightPanel.Top = defaultItemLeftPanel.Top;
            defaultItemRightPanel.Visible = defaultItemLeftPanel.Visible;

            unsavedChanges = true;
        }
        private void showRssCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            unsavedChanges = true;
        }
        private void showContextLabelCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            unsavedChanges = true;
        }
        private void backgroundAnimatedCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            unsavedChanges = true;
        }
        private void showSubItemBackgroundCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            unsavedChanges = true;
        }
        private void multiImageTimeTrackBar_ValueChanged(object sender, EventArgs e)
        {
            unsavedChanges = true;
            multiIMageTimeLabel.Text = multiImageTimeTrackBar.Value.ToString();
        }
        private void clearCacheCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            unsavedChanges = true;
        }
        private void createBackupCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            unsavedChanges = true;
        }
        #endregion
        #region Eventi Modifica Lista Elementi Menu
        private void menuRowRemoveButton_Click(object sender, EventArgs e)
        {
            int index = menuListBox.SelectedIndex;
            myMenu.Items.RemoveAt(index);
            menuListBox.Focus();
            menuListBox.SelectedIndex = ((index < myMenu.Items.Count) ? index : index-1);
            ShowItemProperties(ShowItemType.MenuItem, menuListBox.SelectedIndex, menuListBox.Focused);
            ModifyMenuListButtonsEnable();
            updateNotifyTimer.Enabled = false;
            updateNotifyMenuPictureBox.Visible = false;
        }
        private void menuRowAddButton_Click(object sender, EventArgs e)
        {
            AddItemMenuList(false);
        }
        private void menuRowEditButton_Click(object sender, EventArgs e)
        {
            AddItemMenuList(true);
        }
        private void menuRowUpButton_Click(object sender, EventArgs e)
        {
            MoveMenuItemList(true);
        }
        private void menuRowDownButton_Click(object sender, EventArgs e)
        {
            MoveMenuItemList(false);
        }
        private void myMenuItems_ListChanged(object sender, EventArgs e)
        {
            unsavedChanges = true;
            if (!falseRemMenuItem && myMenu.Items.Count > 0)
                DefaultMenuItemRefresh();
        }
        #endregion
        #region Eventi Modifica Lista Elementi Sotto-Menu
        private void subMenuRowRemoveButton_Click(object sender, EventArgs e)
        {
            unsavedChanges = true;
            int index = subMenuListBox.SelectedIndex;
            myMenu.Items[menuListBox.SelectedIndex].SubMenuItems.RemoveAt(index);
            subMenuListBox.Focus();
            subMenuListBox.SelectedIndex = ((index < myMenu.Items[menuListBox.SelectedIndex].SubMenuItems.Count) ? index : index - 1);
            ShowItemProperties(ShowItemType.SubMenuItem, subMenuListBox.SelectedIndex, subMenuListBox.Focused);
            ModifyMenuListButtonsEnable();
            if (myMenu.Items[menuListBox.SelectedIndex].SubMenuItems.Count == 0)
            {
                subMenuRowAddButton.Visible = true;
                subMenuRowEditButton.Visible = false;
            }
            updateNotifyTimer.Enabled = false;
            updateNotifySubMenuPictureBox.Visible = false;
        }
        private void subMenuRowAddButton_Click(object sender, EventArgs e)
        {
            AddSubItemMenuList(false);
        }
        private void subMenuRowEditButton_Click(object sender, EventArgs e)
        {
            AddSubItemMenuList(true);
        }
        private void subMenuRowUpButton_Click(object sender, EventArgs e)
        {
            MoveSubMenuItemList(true);
        }
        private void subMenuRowDownButton_Click(object sender, EventArgs e)
        {
            MoveSubMenuItemList(false);
        }
        #endregion
        #region Eventi Notifica Elemento Non Aggiornato
        private void updateNotifyTimer_Tick(object sender, EventArgs e)
        {
            if (menuRowEditButton.Visible)
                updateNotifyMenuPictureBox.Visible = !updateNotifyMenuPictureBox.Visible;
            else
                if (subMenuRowEditButton.Visible)
                    updateNotifySubMenuPictureBox.Visible = !updateNotifySubMenuPictureBox.Visible;
        }
        private void menuRowEditButton_VisibleChanged(object sender, EventArgs e)
        {
            if (!menuRowEditButton.Visible)
            {
                updateNotifyTimer.Enabled = false;
                updateNotifyMenuPictureBox.Visible = false;
            }
        }
        private void subMenuRowEditButton_VisibleChanged(object sender, EventArgs e)
        {
            if (!subMenuRowEditButton.Visible)
            {
                updateNotifyTimer.Enabled = false;
                updateNotifySubMenuPictureBox.Visible = false;
            }
        }
        #endregion
        private void saveButton_Click(object sender, EventArgs e)
        {
            SaveMenu();
        }
        private void infoPictureBox_Click(object sender, EventArgs e)
        {
            VersionInfo.ShowInfo(XtremeMenuEditor.Properties.Resources.Editor, "...a big thank to Marduk65 for this skin!",
                                 "http://forum.team-mediaportal.com/threads/skin-xtreme-widescreen-16-9-11-10-2013-new-version-1-3-0-1-released.109707/", string.Empty);
        }
        #endregion

        #region Implementazione ISetupForm
        #if DLL_TYPE
        public string PluginName()
        {
            return Tools.MyAssembly.Title;
        }
        public string Description()
        {
            return Tools.MyAssembly.Description;
        }
        public string Author()
        {
            return Tools.MyAssembly.Author;
        }
        public void ShowPlugin()
        {
            new BHEditor().ShowDialog();
        }
        public bool CanEnable()
        {
            return false;
        }
        public int GetWindowId()
        {
            return -1;
        }
        public bool DefaultEnabled()
        {
            return true;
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
        #endif
        #endregion
    }
}
