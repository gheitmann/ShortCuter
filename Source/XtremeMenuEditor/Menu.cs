using System;
using System.ComponentModel;
using System.IO;
using System.Reflection;
using System.Text;
using System.Xml;
using My.Common;


namespace ProcessPlugins.XtremeMenuEditor
{
    internal class SubMenuItem                                                                 //Classe elemento di sotto-menu
    {
        public string Caption            = string.Empty;                                       //Titolo
        public string XmlFile            = string.Empty;                                       //Nome del file xml della skin
        public int    Hyperlink          = 0;                                                  //Id finestra per visualizzazione in MediaPortal
        public string HyperlinkParameter = string.Empty;                                       //Eventuali parametri aggiuntivi per visualizzazione (sotto-categorie, ecc.)
        public string BackgroundImage    = string.Empty;                                       //File immagine di background
        public string Icon               = string.Empty;                                       //Eventuale icona
        public override string ToString() { return Caption; }                                  //Override metodo ToString per riempire classi ListControl
    }
    internal class SimpleMenuItem : SubMenuItem                                                //Classe elemento di menu semplificato
    {
        public string Context          = string.Empty;                                         //Eventuale testo aggiuntivo ("guarda"-"ascolta"-ecc.)
        public string BackgroundFolder = string.Empty;                                         //Cartella per multi-image di background
        public string FanartHandler    = string.Empty;                                         //Tipologia di fanart per background
        public string Overlay          = string.Empty;                                         //Eventuale riquadro visualizzato in sovrapposizione all'immagine di background
    }
    internal class MenuItem : SimpleMenuItem                                                   //Classe elemento di menu (completo)
    {
        public BindingList<SubMenuItem> SubMenuItems = new BindingList<SubMenuItem>();         //Lista (con associazione dati) degli eventuali elementi di sotto-menu
    }
    internal class MenuItems                                                                   //Classe menu
    {
        #region Dati
        private readonly string SettingsFile;                                                  //File di salvataggio impostazioni di menu
        private readonly int    ItemsMinNum;                                                   //Numero minimo elementi di menu
        private readonly int    ItemsMaxNum;                                                   //Numero massimo elementi di menu
        private readonly int    SubItemsMaxNum;                                                //Numero massimo elementi di sotto-menu
        private struct EditorSettings                                                          //Struttura impostazioni relative all'editor
        {
            public bool ClearCache;                                                            //Pulizia della cartella cache della skin alla generazione del menu
            public bool CreateBackup;                                                          //Creazione BackUp file delle impostazioni (.bak)
        }
        private struct GeneralSettings                                                         //Struttura impostazioni generali di menu
        {
            public bool ShowRSS;                                                               //Attivazione visualizzazione notizie RSS
            public bool ShowContextLabel;                                                      //Attivazione visualizzazione del testo aggiuntivo ("guarda"-"ascolta"-ecc.) degli elementi di menu
            public bool BackgroundAnimated;                                                    //Attivazione animazione immagini di background
            public bool ShowSubItemBackground;                                                 //Attivazione visualizzazione immagini di background specifiche per gli elementi di sotto-menu
            public int  DefaultItemIndex;                                                      //Indice elemento di menu predefinito (selezionato all'entrata)
            public int  MultiImageTime;                                                        //Tempo di commutazione immagini per controlli multi-image     [ms]
        }
        private EditorSettings        _editor  = new EditorSettings();                         //Impostazioni relative all'editor
        private GeneralSettings       _general = new GeneralSettings();                        //Impostazioni generali di menu
        private BindingList<MenuItem> _items   = new BindingList<MenuItem>();                  //Lista (con associazione dati) degli elementi di menu
        private bool _initialized;                                                             //Classe inizializzata
        #endregion

        #region Costruttore
        public MenuItems(string settingsFile,  
                         int itemsMinNum, int itemsMaxNum, int subItemsMaxNum)                //Costruttore classe MenuItems
        {
            SettingsFile   = settingsFile;                                                     //--> percorso & nome file delle impostazioni di menu
            ItemsMinNum    = itemsMinNum;                                                      //--> numero minimo elementi di menu
            ItemsMaxNum    = itemsMaxNum;                                                      //--> numero massimo elementi di menu
            SubItemsMaxNum = subItemsMaxNum;                                                   //--> numero massimo elementi di sotto-menu
            _initialized   = GetMenu(false);                                                   //--> lettura impostazioni di menu
            if (!_initialized)
            {
                DialogHelper.Info("Settings file not found or wrong: default menu will be loaded..");
                _initialized = GetMenu(true);                                                  //Se lettura menu fallita --> caricamento menu predefinito
            }
        }
        #endregion

        #region Metodi Privati
        private bool GetMenu(bool defaultSettings)                                             //Lettura impostazioni di menu
        {
            FileStream userMenu = null;
            try
            {
                XmlDocument xmlFile = new XmlDocument();
                if (defaultSettings)
                    using (Stream defaultMenu = Assembly.GetExecutingAssembly().GetManifestResourceStream("ProcessPlugins.XtremeMenuEditor.Resources.XmlFiles.DefaultMenu.xml"))
                    {
                        xmlFile.Load(defaultMenu);                                             //Menu predefinito --> lettura file xml incapsulato
                    }
                else                                                                           
                {
                    userMenu = new FileStream(SettingsFile, FileMode.Open, FileAccess.Read);
                    xmlFile.Load(userMenu);                                                    //Lettura file xml delle ultime impostazioni
                    userMenu.Close();                                                          //--> chiusura file
                }
                XmlNode editorNode = xmlFile.DocumentElement.SelectSingleNode("/CustomMenu/Editor");
                XmlNode innerNode = editorNode.SelectSingleNode("ClearCache");
                if (innerNode != null)
                    _editor.ClearCache = Convert.ToBoolean(Convert.ToInt16(innerNode.InnerText));
                innerNode = editorNode.SelectSingleNode("CreateBackup");
                if (innerNode != null)
                    _editor.CreateBackup = Convert.ToBoolean(Convert.ToInt16(innerNode.InnerText));
                XmlNode generalNode = xmlFile.DocumentElement.SelectSingleNode("/CustomMenu/General");
                innerNode = generalNode.SelectSingleNode("ShowRSS");
                if (innerNode != null)
                    _general.ShowRSS = Convert.ToBoolean(Convert.ToInt16(innerNode.InnerText));
                innerNode = generalNode.SelectSingleNode("ShowContextLabel");
                if (innerNode != null)
                    _general.ShowContextLabel = Convert.ToBoolean(Convert.ToInt16(innerNode.InnerText));
                innerNode = generalNode.SelectSingleNode("BackgroundAnimated");
                if (innerNode != null)
                    _general.BackgroundAnimated = Convert.ToBoolean(Convert.ToInt16(innerNode.InnerText));
                innerNode = generalNode.SelectSingleNode("ShowSubItemBackground");
                if (innerNode != null)
                    _general.ShowSubItemBackground = Convert.ToBoolean(Convert.ToInt16(innerNode.InnerText));
                innerNode = generalNode.SelectSingleNode("DefaultItemIndex");
                if (innerNode != null)
                    _general.DefaultItemIndex = Convert.ToInt32(innerNode.InnerText);
                innerNode = generalNode.SelectSingleNode("MultiImageTime");
                if (innerNode != null)
                    _general.MultiImageTime = Convert.ToInt32(innerNode.InnerText);
                XmlNodeList nodeList = xmlFile.DocumentElement.SelectNodes("/CustomMenu/Items/Item");
                foreach (XmlNode node in nodeList)                                             //Iterazione per memorizzazione elementi di menu
                {
                    if (_items.Count >= ItemsMaxNum)
                        break;
                    MenuItem mItem = new MenuItem();
                    innerNode = node.SelectSingleNode("Context");
                    if (innerNode != null)
                        mItem.Context = innerNode.InnerText;
                    innerNode = node.SelectSingleNode("Caption");
                    if (innerNode != null)
                        mItem.Caption = innerNode.InnerText;
                    innerNode = node.SelectSingleNode("XmlFile");
                    if (innerNode != null)
                        mItem.XmlFile = innerNode.InnerText;
                    innerNode = node.SelectSingleNode("Hyperlink");
                    if (innerNode != null)
                        mItem.Hyperlink = Convert.ToInt32(innerNode.InnerText);
                    innerNode = node.SelectSingleNode("HyperlinkParameter");
                    if (innerNode != null)
                        mItem.HyperlinkParameter = innerNode.InnerText;
                    innerNode = node.SelectSingleNode("BackgroundImage");
                    if (innerNode != null)
                        mItem.BackgroundImage = innerNode.InnerText;
                    innerNode = node.SelectSingleNode("BackgroundFolder");
                    if (innerNode != null)
                        mItem.BackgroundFolder = innerNode.InnerText;
                    innerNode = node.SelectSingleNode("FanartHandler");
                    if (innerNode != null)
                        mItem.FanartHandler = innerNode.InnerText;
                    innerNode = node.SelectSingleNode("Icon");
                    if (innerNode != null)
                        mItem.Icon = innerNode.InnerText;
                    innerNode = node.SelectSingleNode("Overlay");
                    if (innerNode != null)
                        mItem.Overlay = innerNode.InnerText;
                    XmlNodeList subNodeList = node.SelectNodes("SubItems/SubItem");
                    foreach (XmlNode subNode in subNodeList)                                   //Iterazione per memorizzazione elementi di sotto-menu
                    {
                        if (mItem.SubMenuItems.Count >= SubItemsMaxNum)
                            break;
                        SubMenuItem smItem = new SubMenuItem();
                        innerNode = subNode.SelectSingleNode("Caption");
                        if (innerNode != null)
                            smItem.Caption = innerNode.InnerText;
                        innerNode = subNode.SelectSingleNode("XmlFile");
                        if (innerNode != null)
                            smItem.XmlFile = innerNode.InnerText;
                        innerNode = subNode.SelectSingleNode("Hyperlink");
                        if (innerNode != null)
                            smItem.Hyperlink = Convert.ToInt32(innerNode.InnerText);
                        innerNode = subNode.SelectSingleNode("HyperlinkParameter");
                        if (innerNode != null)
                            smItem.HyperlinkParameter = innerNode.InnerText;
                        innerNode = subNode.SelectSingleNode("BackgroundImage");
                        if (innerNode != null)
                            smItem.BackgroundImage = innerNode.InnerText;
                        innerNode = node.SelectSingleNode("Icon");
                        if (innerNode != null)
                            mItem.Icon = innerNode.InnerText;
                        mItem.SubMenuItems.Add(smItem);                                        //--> aggiunta dell'elemento di sotto-menu nella lista
                    }
                    _items.Add(mItem);                                                         //--> aggiunta dell'elemento di menu nella lista
                }
                if (_general.DefaultItemIndex > _items.Count - 1)
                    _general.DefaultItemIndex = 0;                                             //--> eventuale limitazione indice elemento predefinito
                if (_items.Count > 0)
                {
                    if (_items.Count < ItemsMinNum)
                        DialogHelper.Info("Invalid menu: the number of items should be at least " + ItemsMinNum.ToString() + ".");
                    return true;                                                               //--> lettura menu effettuata
                }
                else
                {
                    if (defaultSettings)                                                       //Se nessun elemento trovato nel menu predefinito: emissione messaggio
                        DialogHelper.Error("No menu items found loading DefaultMenu.xml.");
                    return false;
                }
            }
            catch (Exception e)
            {
                if (defaultSettings)                                                           //Se lettura menu predefinito fallita: emissione messaggio di errore
                    DialogHelper.Error("Error loading DefaultMenu.xml.", e.Message);
                return false;
            }
            finally
            {
                if (userMenu != null)
                    userMenu.Close();                                                          //--> eventuale chiusura oggetto FileStream
            }
        }
        private bool WriteSkinSettings(string skinPath)                                        //Scrittura impostazioni skin
        {
            const string SkinSettingsFile = "SkinSettings.xml";                                //Nome del file delle impostazioni della skin [SkinEngine MediaPortal]

            string skinMenuFile = skinPath + SkinSettingsFile;
            if (!File.Exists(skinMenuFile))
            {
                DialogHelper.Error("Skin settings file not found!", skinMenuFile);
                return false;                                                                  //--> file impostazioni di skin non trovato  
            }
            
            FileStream skinSettings = null;
            try
            {
                XmlDocument xmlSkinSettings = new XmlDocument();
                skinSettings = new FileStream(skinMenuFile, FileMode.Open, FileAccess.Read);
                xmlSkinSettings.Load(skinSettings);                                            //--> lettura file impostazioni skin per manipolazione
                skinSettings.Close();                                                          //--> chiusura file

                XmlNodeList sectionsList = xmlSkinSettings.DocumentElement.SelectNodes("/profile/section");
                int menuSectionIndex = -1;
                for (int i = 0; i < sectionsList.Count; i++)                                   //Iterazione di ricerca impostazioni di tipo stringa
                {
                    if (sectionsList[i].Attributes["name"].Value == "stringsettings")
                    {
                        XmlNodeList settingsList = sectionsList[i].ChildNodes;
                        for (int ii = 0; ii < settingsList.Count; ii++)                        //Iterazione per eventuale eliminazione vecchie impostazioni di menu
                        {
                            if (settingsList[ii].Attributes["name"].Value.StartsWith("#skin.CustomMenu."))
                            {
                                xmlSkinSettings.DocumentElement.SelectSingleNode("/profile").ChildNodes[i].RemoveChild(settingsList[ii]);
                                ii--;                                                          //--> nodo rimosso: necessario aggiustare indice
                            }
                        }
                        menuSectionIndex = i;                                                  //--> memorizzazione indice sezione per la scrittura impostazioni di menu
                    }
                }

                if (menuSectionIndex < 0)                                                      
                {
                    DialogHelper.Error("Section \"stringsettings\" not found!", skinMenuFile);
                    return false;                                                              //--> sezione per la scrittura impostazioni di menu non trovata
                }

                const string NodeName = @"/profile";

                XmlAddMenuSetting(ref xmlSkinSettings, NodeName, menuSectionIndex, "#skin.CustomMenu.General.ShowRSS",               Convert.ToInt16(_general.ShowRSS).ToString());
                XmlAddMenuSetting(ref xmlSkinSettings, NodeName, menuSectionIndex, "#skin.CustomMenu.General.ShowContextLabel",      Convert.ToInt16(_general.ShowContextLabel).ToString());
                XmlAddMenuSetting(ref xmlSkinSettings, NodeName, menuSectionIndex, "#skin.CustomMenu.General.BackgroundAnimated",    Convert.ToInt16(_general.BackgroundAnimated).ToString());
                XmlAddMenuSetting(ref xmlSkinSettings, NodeName, menuSectionIndex, "#skin.CustomMenu.General.ShowSubItemBackground", Convert.ToInt16(_general.ShowSubItemBackground).ToString());
                XmlAddMenuSetting(ref xmlSkinSettings, NodeName, menuSectionIndex, "#skin.CustomMenu.General.DefaultItemIndex", "1"); //(_general.DefaultItemIndex + 1).ToString());
                XmlAddMenuSetting(ref xmlSkinSettings, NodeName, menuSectionIndex, "#skin.CustomMenu.General.MultiImageTime",        _general.MultiImageTime.ToString());

                /* Problema nello skin engine: non si riesce a specificare l'elemento di default in maniera parametrica: viene quindi fissato il primo
                                               e si shiftano tutti gli elementi fino a portare al primo posto quello selezionato */                  
                int itemIndex = _general.DefaultItemIndex;
                XmlAddMenuSetting(ref xmlSkinSettings, NodeName, menuSectionIndex, "#skin.CustomMenu.Items.Count", _items.Count.ToString());
                for (int i = 1; i <= _items.Count; i++)                                        //Iterazione per scrittura elementi di menu
                {
                    XmlAddMenuSetting(ref xmlSkinSettings, NodeName, menuSectionIndex, "#skin.CustomMenu.Items.Item" + i.ToString() + ".Context",            _items[itemIndex].Context);
                    XmlAddMenuSetting(ref xmlSkinSettings, NodeName, menuSectionIndex, "#skin.CustomMenu.Items.Item" + i.ToString() + ".Caption",            _items[itemIndex].Caption);
                    XmlAddMenuSetting(ref xmlSkinSettings, NodeName, menuSectionIndex, "#skin.CustomMenu.Items.Item" + i.ToString() + ".XmlFile",            _items[itemIndex].XmlFile);
                    XmlAddMenuSetting(ref xmlSkinSettings, NodeName, menuSectionIndex, "#skin.CustomMenu.Items.Item" + i.ToString() + ".Hyperlink",          _items[itemIndex].Hyperlink.ToString());
                    XmlAddMenuSetting(ref xmlSkinSettings, NodeName, menuSectionIndex, "#skin.CustomMenu.Items.Item" + i.ToString() + ".HyperlinkParameter", _items[itemIndex].HyperlinkParameter);
                    XmlAddMenuSetting(ref xmlSkinSettings, NodeName, menuSectionIndex, "#skin.CustomMenu.Items.Item" + i.ToString() + ".BackgroundImage",    _items[itemIndex].BackgroundImage);
                    XmlAddMenuSetting(ref xmlSkinSettings, NodeName, menuSectionIndex, "#skin.CustomMenu.Items.Item" + i.ToString() + ".BackgroundFolder",   _items[itemIndex].BackgroundFolder);
                    XmlAddMenuSetting(ref xmlSkinSettings, NodeName, menuSectionIndex, "#skin.CustomMenu.Items.Item" + i.ToString() + ".FanartHandler",      _items[itemIndex].FanartHandler);
                    XmlAddMenuSetting(ref xmlSkinSettings, NodeName, menuSectionIndex, "#skin.CustomMenu.Items.Item" + i.ToString() + ".Icon",               _items[itemIndex].Icon);
                    XmlAddMenuSetting(ref xmlSkinSettings, NodeName, menuSectionIndex, "#skin.CustomMenu.Items.Item" + i.ToString() + ".Overlay",            _items[itemIndex].Overlay);

                    XmlAddMenuSetting(ref xmlSkinSettings, NodeName, menuSectionIndex, "#skin.CustomMenu.Items.Item" + i.ToString() + ".SubItems.Count",     _items[itemIndex].SubMenuItems.Count.ToString());
                    for (int ii = 1; ii <= _items[itemIndex].SubMenuItems.Count; ii++)         //Iterazione per scrittura elementi di sotto-menu
                    {
                        XmlAddMenuSetting(ref xmlSkinSettings, NodeName, menuSectionIndex, "#skin.CustomMenu.Items.Item" + i.ToString() + ".SubItems.SubItem" + ii.ToString() + ".Caption",            _items[itemIndex].SubMenuItems[ii-1].Caption);
                        XmlAddMenuSetting(ref xmlSkinSettings, NodeName, menuSectionIndex, "#skin.CustomMenu.Items.Item" + i.ToString() + ".SubItems.SubItem" + ii.ToString() + ".XmlFile",            _items[itemIndex].SubMenuItems[ii-1].XmlFile);
                        XmlAddMenuSetting(ref xmlSkinSettings, NodeName, menuSectionIndex, "#skin.CustomMenu.Items.Item" + i.ToString() + ".SubItems.SubItem" + ii.ToString() + ".Hyperlink",          _items[itemIndex].SubMenuItems[ii-1].Hyperlink.ToString());
                        XmlAddMenuSetting(ref xmlSkinSettings, NodeName, menuSectionIndex, "#skin.CustomMenu.Items.Item" + i.ToString() + ".SubItems.SubItem" + ii.ToString() + ".HyperlinkParameter", _items[itemIndex].SubMenuItems[ii-1].HyperlinkParameter);
                        XmlAddMenuSetting(ref xmlSkinSettings, NodeName, menuSectionIndex, "#skin.CustomMenu.Items.Item" + i.ToString() + ".SubItems.SubItem" + ii.ToString() + ".BackgroundImage",    _items[itemIndex].SubMenuItems[ii-1].BackgroundImage);
                        XmlAddMenuSetting(ref xmlSkinSettings, NodeName, menuSectionIndex, "#skin.CustomMenu.Items.Item" + i.ToString() + ".SubItems.SubItem" + ii.ToString() + ".Icon",               _items[itemIndex].SubMenuItems[ii-1].Icon);
                    }
                    itemIndex = (itemIndex + 1) % _items.Count;
                }

                skinSettings = new FileStream(skinMenuFile, FileMode.Truncate, FileAccess.Write, FileShare.ReadWrite);
                xmlSkinSettings.Save(skinSettings);                                            //--> salvataggio file impostazioni skin manipolato
                skinSettings.Close();                                                          //--> chiusura file
                return true;                                                                   //--> procedura terminata correttamente
            }
            catch (Exception e)
            {
                DialogHelper.Error("Error writing menu settings in SkinSettings.xml.", e.Message);
                return false;                                                                  //--> procedura terminata con errori
            }
            finally
            {
                if (skinSettings != null)
                    skinSettings.Close();                                                      //--> eventuale chiusura oggetto FileStream
            }
        }
        private bool WriteSkinMultiImages(string skinPath)                                     //Scrittura controlli multi-image skin
        {
            //Questa procedura si è resa necessaria per limitazioni dello skin engine: non si riesce ad assegnare un path parametrico ai controlli multi-image

            const string SkinMltImgPrefix = "BasicHomeBackgrounds.MultiImages.";               //Prefisso nomi file di definizione controlli multi-image della skin

            string[] files = Directory.GetFiles(skinPath);                                     //--> lettura file skin da disco
            foreach (string file in files)                                                     //Iterazione per applicazione filtro e scrittura impostazioni
            {
                if (file.StartsWith(skinPath + SkinMltImgPrefix) && file.ToLower().EndsWith(".xml"))
                {
                    FileStream mltImg = null;
                    try
                    {
                        XmlDocument xmlMltImg = new XmlDocument();
                        mltImg = new FileStream(file, FileMode.Open, FileAccess.Read);
                        xmlMltImg.Load(mltImg);                                                //--> lettura file di definizione controlli multi-image skin
                        mltImg.Close();                                                        //--> chiusura file

                        XmlNodeList controlsList = xmlMltImg.DocumentElement.SelectNodes("/window/controls/control");

                        /* Problema nello skin engine: non si riesce a specificare l'elemento di default in maniera parametrica: viene quindi fissato il primo
                                                       e si shiftano tutti gli elementi fino a portare al primo posto quello selezionato */
                        int i = 0;
                        foreach (XmlNode control in controlsList)                              //Iterazione di modifica proprietà controlli multi-image
                        {
                            if (control.SelectSingleNode("type").InnerText.ToLower() == "multiimage" && i < ItemsMaxNum)
                            {
                                control.SelectSingleNode("imagepath").InnerText    = ((i < _items.Count) ? _items[(i + _general.DefaultItemIndex) % _items.Count].BackgroundFolder : string.Empty);
                                control.SelectSingleNode("timeperimage").InnerText = _general.MultiImageTime.ToString();
                            }
                        }

                        mltImg = new FileStream(file, FileMode.Truncate, FileAccess.Write, FileShare.ReadWrite);
                        xmlMltImg.Save(mltImg);                                                //--> salvataggio file di definizione controlli multi-image skin manipolato
                        mltImg.Close();                                                        //--> chiusura file
                    }
                    catch (Exception e)
                    {
                        DialogHelper.Error("Error writing multi-image settings in " + file, e.Message);
                        return false;                                                          //--> procedura terminata con errori
                    }
                    finally
                    {
                        if (mltImg != null)
                            mltImg.Close();                                                    //--> eventuale chiusura oggetto FileStream
                    }
                }
            }
            return true;                                                                       //--> file di definizione controlli multi-image skin non trovato  
        }
        private void XmlAddMenuSetting(ref XmlDocument xmlSkinSettings, string nodeName, int menuSectionIndex, string nameData, string valueData)
        {                                                                                      //Aggiunta scrittura impostazione di menu
            XmlElement   menuSetting          = xmlSkinSettings.CreateElement("entry");
            XmlAttribute menuSettingAttribute = xmlSkinSettings.CreateAttribute("name");
            menuSetting.InnerText = ((valueData.Length > 0) ? valueData : " ");                //--> conversione stringhe nulle in " "
            menuSettingAttribute.Value = nameData;
            menuSetting.Attributes.Append(menuSettingAttribute);
            xmlSkinSettings.DocumentElement.SelectSingleNode(nodeName).ChildNodes[menuSectionIndex].AppendChild(menuSetting);
        }       
        #endregion

        #region Metodi Pubblici
        public bool SaveMenu(string skinCachePath, string skinPath)                            //Salvataggio impostazioni di menu (e successiva attivazione nella cartella della skin)
        {
            if (_items.Count < ItemsMinNum)                                                    //Controllo della validità del menu
            {
                DialogHelper.Error("Invalid menu: the number of items should be at least " + ItemsMinNum.ToString() + ".");
                return false;
            }
            
            XmlTextWriter menuSettings = null;
            try
            {
                if (File.Exists(SettingsFile))
                {
                    if (_editor.CreateBackup)
                        File.Copy(SettingsFile, SettingsFile + ".bak", true);                  //--> eventuale archiviazione impostazioni precedenti
                    File.Delete(SettingsFile);
                }
                if (_editor.ClearCache && Directory.Exists(skinCachePath))
                    Directory.Delete(skinCachePath, true);                                     //--> eventuale cancellazione cache della skin

                menuSettings = new XmlTextWriter(SettingsFile, Encoding.UTF8);
                menuSettings.Formatting = Formatting.Indented;
                menuSettings.WriteStartDocument();

                menuSettings.WriteStartElement("CustomMenu");
                    menuSettings.WriteStartElement("Editor");                                  //--> salvataggio impostazioni editor
                        menuSettings.WriteElementString("ClearCache",   Convert.ToInt16(_editor.ClearCache).ToString());
                        menuSettings.WriteElementString("CreateBackup", Convert.ToInt16(_editor.CreateBackup).ToString());
                    menuSettings.WriteEndElement();
                    menuSettings.WriteStartElement("General");                                 //--> salvataggio impostazioni generali di menu
                        menuSettings.WriteElementString("ShowRSS",               Convert.ToInt16(_general.ShowRSS).ToString());
                        menuSettings.WriteElementString("ShowContextLabel",      Convert.ToInt16(_general.ShowContextLabel).ToString());
                        menuSettings.WriteElementString("BackgroundAnimated",    Convert.ToInt16(_general.BackgroundAnimated).ToString());
                        menuSettings.WriteElementString("ShowSubItemBackground", Convert.ToInt16(_general.ShowSubItemBackground).ToString());
                        menuSettings.WriteElementString("DefaultItemIndex",      _general.DefaultItemIndex.ToString());
                        menuSettings.WriteElementString("MultiImageTime",        _general.MultiImageTime.ToString());
                    menuSettings.WriteEndElement();
                    menuSettings.WriteStartElement("Items");
                    foreach (MenuItem mItem in _items)                                         //Iterazione per salvataggio elementi di menu
                    {
                        menuSettings.WriteStartElement("Item");
                            menuSettings.WriteElementString("Context",            mItem.Context);
                            menuSettings.WriteElementString("Caption",            mItem.Caption);
                            menuSettings.WriteElementString("XmlFile",            mItem.XmlFile);
                            menuSettings.WriteElementString("Hyperlink",          mItem.Hyperlink.ToString());
                            menuSettings.WriteElementString("HyperlinkParameter", mItem.HyperlinkParameter);
                            menuSettings.WriteElementString("BackgroundImage",    mItem.BackgroundImage);
                            menuSettings.WriteElementString("BackgroundFolder",   mItem.BackgroundFolder);
                            menuSettings.WriteElementString("FanartHandler",      mItem.FanartHandler);
                            menuSettings.WriteElementString("Icon",               mItem.Icon);
                            menuSettings.WriteElementString("Overlay",            mItem.Overlay);
                            if (mItem.SubMenuItems.Count > 0)
                            {
                                menuSettings.WriteStartElement("SubItems");
                                foreach (SubMenuItem smItem in mItem.SubMenuItems)             //Iterazione per salvataggio elementi di sotto-menu
                                {
                                    menuSettings.WriteStartElement("SubItem");
                                        menuSettings.WriteElementString("Caption",            smItem.Caption);
                                        menuSettings.WriteElementString("XmlFile",            smItem.XmlFile);
                                        menuSettings.WriteElementString("Hyperlink",          smItem.Hyperlink.ToString());
                                        menuSettings.WriteElementString("HyperlinkParameter", smItem.HyperlinkParameter);
                                        menuSettings.WriteElementString("BackgroundImage",    smItem.BackgroundImage);
                                        menuSettings.WriteElementString("Icon",               smItem.Icon);
                                    menuSettings.WriteEndElement();
                                }
                                menuSettings.WriteEndElement();
                            }
                        menuSettings.WriteEndElement();
                    }
                    menuSettings.WriteEndElement();
                menuSettings.WriteEndElement();

                menuSettings.Flush();
                menuSettings.Close();
            }
            catch (Exception e)
            {
                DialogHelper.Error("Error saving menu settings.", e.Message);
                return false;
            }
            finally
            {
                if (menuSettings != null)
                    menuSettings.Close();                                                      //--> eventuale chiusura oggetto XmlWriter
            }
            if (WriteSkinSettings(skinPath) && WriteSkinMultiImages(skinPath))                 //--> scrittura impostazioni e controlli multi-image skin
            {
                DialogHelper.Info("Procedure completed successfully.");
                return true;                                                                   //--> procedura terminata correttamente
            }
            else
                return false;                                                                  //--> procedura terminata con errori
        }        
        #endregion

        #region Proprietà
        public bool Initialized                  { get { return this._initialized; } }
        public bool EditorClearCache             { get { return this._editor.ClearCache; }             set { this._editor.ClearCache = value; } }
        public bool EditorCreateBackup           { get { return this._editor.CreateBackup; }           set { this._editor.CreateBackup = value; } }
        public bool GeneralShowRSS               { get { return this._general.ShowRSS; }               set { this._general.ShowRSS = value; } }
        public bool GeneralShowContextLabel      { get { return this._general.ShowContextLabel; }      set { this._general.ShowContextLabel = value; } }
        public bool GeneralBackgroundAnimated    { get { return this._general.BackgroundAnimated; }    set { this._general.BackgroundAnimated = value; } }
        public bool GeneralShowSubItemBackground { get { return this._general.ShowSubItemBackground; } set { this._general.ShowSubItemBackground = value; } }
        public int GeneralDefaultItemIndex       { get { return this._general.DefaultItemIndex; }      set { this._general.DefaultItemIndex = value; } }
        public int GeneralMultiImageTime         { get { return this._general.MultiImageTime; }        set { this._general.MultiImageTime = value; } }
        public BindingList<MenuItem> Items       { get { return this._items; } }
        public int MenuItemsMinNum               { get { return this.ItemsMinNum; } }
        public int MenuItemsMaxNum               { get { return this.ItemsMaxNum; } }
        public int SubMenuItemsMaxNum            { get { return this.SubItemsMaxNum; } }
        #endregion
    }
}
