using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Windows.Forms;
using System.Xml;
using MediaPortal.Dialogs;
using MediaPortal.GUI.Library;
using MediaPortal.Player;
using MediaPortal.Profile;
using MediaPortal.Util;
using ShortCuter.Plugin;

namespace ShortCuter
{
    internal class WindowLink                                                                  //Classe collegamento ad una finestra di MediaPortal
    {
        #region Dati
        private string _caption;                                                               //Titolo link
        private int    _windowID;                                                              //Id finestra per visualizzazione in MediaPortal
        private string _loadParameter;                                                         //Eventuali parametri di caricamento per visualizzazione (sotto-categorie, ecc.)

        private const int InvalidID         =    -1;                                           //Id finestra invalido
        private const int NavigatorID       =  -999;                                           //Id per attivazione Skin Navigator
        private const int TrailersControlID = 11899;                                           //Id controllo per attivazione plugin Trailers
        #endregion

        #region Costruttore
        public WindowLink() : this(false) { }                                                  //Costruttore classe WindowLink (senza argomenti)
        public WindowLink(bool skinNavigator)                                                  //Costruttore classe WindowLink
        {
            if (skinNavigator)                                                                 //Se richiesta destinazione corrispondente a Skin Navigator
            {
                _caption = "Skin Navigator";                                                   //--> titolo Skin Navigator
                _windowID = NavigatorID;                                                       //--> Id finestra virtuale per attivazione Skin Navigator
            }
            else
            {
                _caption = "Link";                                                             //--> inizializzazione titolo
                _windowID = 0;                                                                 //--> inizializzazione Id finestra
            }
            _loadParameter = string.Empty;                                                     //--> inizializzazione parametri di caricamento per visualizzazione
        }
        #endregion

        #region Metodi Pubblici
        public bool Go() { return Go(null); }                                                  //Visualizzazione finestra del collegamento (senza delegato per log)
        public bool Go(LogEventHandler Log)                                                    //Visualizzazione finestra del collegamento
        {
            if (_caption.Length > 0 && Log != null)
                Log(this, new LogEventArgs(LogEventArgs.LogLevels.Info, "Go to link destination, " + this.ToString()));

            try
            {
                GUIGraphicsContext.ResetLastActivity();

                if (_loadParameter.Length > 0)                                                 //Se richiesti parametri di caricamento
                {
                    bool loadParameterChange = false;
                    string loadParameter = _loadParameter;
                    while (true)                                                               //Ricerca eventuali GUIProperties
                    {
                        int i = loadParameter.IndexOf("(#"), ii = 0;
                        if (i >= 0)
                            ii = loadParameter.IndexOf(")", i);
                        if (i >= 0 && (ii > i))
                        {
                            string propName = loadParameter.Remove(ii).Remove(0, i + 1);
                            if (propName.Length > 0)
                            {
                                loadParameter = loadParameter.Remove(i) + GUIPropertyManager.GetProperty(propName).Trim() + loadParameter.Remove(0, ii + 1);
                                loadParameterChange = true;
                            }
                            else
                                break;
                        }
                        else
                            break;
                    }
                    if (loadParameterChange && Log != null)
                        Log(this, new LogEventArgs(LogEventArgs.LogLevels.Debug, string.Format("GUIProperties replaced, LoadParameter=[{0}]", loadParameter)));

                    GUIWindowManager.ActivateWindow(_windowID, loadParameter, true);           //--> richiamo schermata con parametri di caricamento
                }
                else                                                                           //Richiamo schermata senza parametri di caricamento
                {
                    GUIMessage msg;
                    if (_windowID == TrailersControlID)                                        //Se richiesta di attivazione plugin Trailers
                        msg = new GUIMessage(GUIMessage.MessageType.GUI_MSG_CLICKED, 0, TrailersControlID, TrailersControlID, 0, 0, null);
                    else                                                                       //Caso normale di attivazione finesta MediaPortal
                        msg = new GUIMessage(GUIMessage.MessageType.GUI_MSG_GOTO_WINDOW, 0, 0, 0, _windowID, 0, null);

                    GUIWindowManager.SendMessage(msg);                                         //--> invio messaggio per attivazione finestra
                }
                return true;                                                                   //--> comando eseguito con successo
            }
            catch (Exception e)
            {
                if (Log != null)
                    Log(this, new LogEventArgs(LogEventArgs.LogLevels.Error, "Error going to window", e));
                return false;                                                                  //--> comando non completato
            }
        }
        public bool GoPrevious() { return GoPrevious(null); }                                  //Ritorno alla finestra precedente (senza delegato per log)
        public bool GoPrevious(LogEventHandler Log)                                            //Ritorno alla finestra precedente
        {
            if (_caption.Length > 0 && Log != null)
                Log(this, new LogEventArgs(LogEventArgs.LogLevels.Info, "Go to previous window"));

            try
            {
                GUIGraphicsContext.ResetLastActivity();
                GUIWindowManager.ShowPreviousWindow();                                         //--> visualizzazione finestra precedente
                return true;                                                                   //--> comando eseguito con successo
            }
            catch (Exception e)
            {
                if (Log != null)
                    Log(this, new LogEventArgs(LogEventArgs.LogLevels.Error, "Error going to previous window", e));
                return false;                                                                  //--> comando non completato
            }
        }
        public WindowLink Clone()                                                              //Clonazione collegamento
        {
            WindowLink lnk    = new WindowLink();
            lnk.Caption       = _caption;
            lnk.WindowID      = _windowID;
            lnk.LoadParameter = _loadParameter;
            return lnk;
        }
        public WindowLink GetData(WindowLink lnk)                                              //Copiatura dati da un'altro collegamento
        {
            if (lnk != null)
            {
                _caption       = lnk.Caption;
                _windowID      = lnk.WindowID;
                _loadParameter = lnk.LoadParameter;
            }
            return this;
        }
        public void Reset()                                                                    //Reset destinazione (invalidazione)
        {
            _caption = string.Empty;                                                           //--> reset titolo link
            _windowID = InvalidID;                                                             //--> invalidazione Id finestra
            _loadParameter = string.Empty;                                                     //--> reset parametri di caricamento
        }
        public override string ToString()                                                      //Override metodo ToString per stampare le proprietà del link
        {
            return string.Format("{0}-->WindowID={1}{2}", (_caption.Length > 0)       ? string.Format("Link \"{0}\" ", _caption)              : string.Empty,
                                                          _windowID.ToString(),
                                                          (_loadParameter.Length > 0) ? string.Format(" LoadParameter=[{0}]", _loadParameter) : string.Empty);
        }
        #endregion

        #region Proprietà
        public virtual bool IsValid     { get { return (this._windowID > InvalidID || this.IsNavigator); } }
        public virtual bool IsNavigator { get { return (this._windowID == NavigatorID); } }
        public string Caption           { get { return this._caption; }       set { this._caption = value; } }
        public int WindowID             { get { return this._windowID; }      set { this._windowID = value; } }
        public string LoadParameter     { get { return this._loadParameter; } set { this._loadParameter = value; } }
        #endregion
    }
    internal class KeyCombination                                                              //Classe combinazione di tasti
    {
        #region Dati
        private string _key;                                                                   //Tasto (stringa corrispondente a KeyCode)
        private bool   _ctrl;                                                                  //Utilizzo del modificatore "Ctrl"  - combinazione di tasti 
        private bool   _alt;                                                                   //Utilizzo del modificatore "Alt"   - combinazione di tasti
        private bool   _shift;                                                                 //Utilizzo del modificatore "Shift" - combinazione di tasti

        private static readonly List<Keys> ModifierKeys = new List<Keys>();                    //Lista dei tasti modificatori
        #endregion

        #region Costruttore
        static KeyCombination()                                                                //Costruttore statico classe KeyCombination
        {
            ModifierKeys.Add(Keys.ControlKey);                                                 //--> aggiunta del tasto Control tra i modificatori
            ModifierKeys.Add(Keys.LControlKey);                                                //--> aggiunta del tasto Control (sinistro) tra i modificatori
            ModifierKeys.Add(Keys.RControlKey);                                                //--> aggiunta del tasto Control (destro) tra i modificatori
            ModifierKeys.Add(Keys.Menu);                                                       //--> aggiunta del tasto Alt tra i modificatori
            ModifierKeys.Add(Keys.LMenu);                                                      //--> aggiunta del tasto Alt (sinistro) tra i modificatori
            ModifierKeys.Add(Keys.RMenu);                                                      //--> aggiunta del tasto Alt (destro) tra i modificatori
            ModifierKeys.Add(Keys.ShiftKey);                                                   //--> aggiunta del tasto Shift tra i modificatori
            ModifierKeys.Add(Keys.LShiftKey);                                                  //--> aggiunta del tasto Shift (sinistro) tra i modificatori
            ModifierKeys.Add(Keys.RShiftKey);                                                  //--> aggiunta del tasto Shift (destro) tra i modificatori
        }
        public KeyCombination()                                                                //Costruttore classe KeyCombination
        {
            _key   = "A";                                                                      //--> inizializzazione tasto
            _ctrl  = true;                                                                     //--> inizializzazione utilizzo del modificatore "Ctrl" 
            _alt   = false;                                                                    //--> inizializzazione utilizzo del modificatore "Alt"
            _shift = true;                                                                     //--> inizializzazione utilizzo del modificatore "Shift"
        }
        public KeyCombination(KeyEventArgs k)                                                  //Costruttore classe KeyCombination da evento di pressione tasto
        {
            _key   = k.KeyCode.ToString();                                                     //--> assegnazione tasto
            _ctrl  = k.Control;                                                                //--> utilizzo del modificatore "Ctrl" 
            _alt   = k.Alt;                                                                    //--> utilizzo del modificatore "Alt"
            _shift = k.Shift;                                                                  //--> utilizzo del modificatore "Shift"
        }
        #endregion

        #region Metodi Pubblici
        public static bool IsModifier(Keys key)                                                //Verifica se un tasto corrisponde ad un modificatore
        {
            return ModifierKeys.Contains(key);
        }
        public override string ToString()                                                      //Override metodo ToString per stampare la combinazione di tasti
        {
            return string.Format("Key={0}<{1}>", string.Format("{0}{1}{2}", (_ctrl)  ? "<CTRL>"  : string.Empty,
                                                                            (_alt)   ? "<ALT>"   : string.Empty,
                                                                            (_shift) ? "<SHIFT>" : string.Empty),
                                                 _key);
        }
        #endregion

        #region Proprietà
        public bool IsValid
        {
            get
            {
                KeysConverter kc = new KeysConverter();
                Keys key = new Keys();
                try { key = (Keys)kc.ConvertFromString(_key); }
                catch { }
                return (key != Keys.None && !ModifierKeys.Contains(key));                      //--> verifica se la stringa corrisponde ad un tasto e che il tasto non sia un modificatore
            }
        }
        public string Key { get { return this._key; }   set { this._key = value; } }
        public bool Ctrl  { get { return this._ctrl; }  set { this._ctrl = value; } }
        public bool Alt   { get { return this._alt; }   set { this._alt = value; } }
        public bool Shift { get { return this._shift; } set { this._shift = value; } }
        #endregion
    }
    internal class ShortCut : INotifyPropertyChanged                                           //Classe shortcut (scorciatoia da tastiera) con notifica variazione proprietà per binding su GridView
    {
        #region Dati
        private string         _caption;                                                       //Titolo link
        private KeyCombination _keys;                                                          //Combinazione di tasti per attivazione shortcut                 
        private WindowLink     _destination;                                                   //Destinazione dello shortcut
        private bool           _return;                                                        //Ritorno a finestra precedente se si è già a destinazione
        private string         _soundEffect;                                                   //File relativo all'eventuale effetto sonoro
        #endregion

        #region Costruttore
        public ShortCut() : this(false) { }                                                    //Costruttore classe ShortCut (senza argomenti)
        public ShortCut(bool skinNavigator)                                                    //Costruttore classe ShortCut
        {
            _caption             = (skinNavigator ? "Skin Navigator" : "ShortCut");            //--> inizializzazione titolo
            _keys                = new KeyCombination();                                       //--> istanziazione classe KeyCombination
            _destination         = new WindowLink(skinNavigator);                              //--> istanziazione classe WindowLink
            _destination.Caption = string.Empty;                                               //--> reset caption destinazione (gestita caption shortcut)
            _return              = false;                                                      //--> inizializzazione ritorno a finestra precedente se si è già a destinazione
            _soundEffect         = "click.wav";                                                //--> inizializzazione effetto sonoro
        }
        #endregion

        #region Metodi Privati
        private void NotifyPropertyChanged(string name)                                        //Notifica variazione proprietà
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(name));                     //--> pubblicazione evento
        }
        private void Play(bool back)                                                           //Manda effetto sonoro (da specificare se per eventuale ritorno a finestra precedente)
        {
            try
            {
                if (_soundEffect.Length > 0 && !g_Player.Playing)
                    Utils.PlaySound(back ? "back.wav" : _soundEffect, false, true);            //--> eventuale effetto sonoro
            }
            catch { }
        }
        #endregion

        #region Metodi Pubblici
        public bool Go() { return Go(null); }                                                  //Visualizzazione finestra del collegamento (senza delegato per log)
        public bool Go(LogEventHandler Log)                                                    //Visualizzazione finestra del collegamento
        {
            if (_caption.Length > 0 && Log != null)
                Log(this, new LogEventArgs(LogEventArgs.LogLevels.Info, "Go to shortcut destination, " + this.ToString()));

            Play();                                                                            //--> eventuale effetto sonoro
            return _destination.Go(Log);                                                       //--> visualizzazione finestra di destinazione
        }
        public bool GoPrevious() { return GoPrevious(null); }                                  //Ritorno alla finestra precedente (senza delegato per log)
        public bool GoPrevious(LogEventHandler Log)                                            //Ritorno alla finestra precedente
        {
            if (_caption.Length > 0 && Log != null)
                Log(this, new LogEventArgs(LogEventArgs.LogLevels.Info, "Go to previous window"));

            Play(true);                                                                        //--> eventuale effetto sonoro
            return _destination.GoPrevious(Log);                                               //--> visualizzazione finestra precedente
        }
        public void Play() { Play(false); }                                                    //Manda effetto sonoro dello shortcut
        public ShortCut Clone()                                                                //Clonazione shortcut
        {
            ShortCut sc     = new ShortCut();
            sc.Caption      = _caption;
            sc.Key          = _keys.Key;
            sc.Ctrl         = _keys.Ctrl;
            sc.Alt          = _keys.Alt;
            sc.Shift        = _keys.Shift;
            sc._destination = _destination.Clone();
            sc.Return       = _return;
            sc.SoundEffect  = _soundEffect;
            return sc;
        }
        public override string ToString()                                                      //Override metodo ToString per stampare le proprietà dello shortcut
        {
            return string.Format("ShortCut \"{0}\" {1} {2}", _caption, _keys.ToString(), _destination.ToString());
        }
        #endregion

        #region Eventi
        public event PropertyChangedEventHandler PropertyChanged;                              //Implementazione INotifyPropertyChanged: evento di notifica variazione proprietà 
        #endregion

        #region Proprietà
        public bool IsValid           { get { return this._destination.IsValid && this._keys.IsValid; } }
        public bool IsNavigator       { get { return this._destination.IsNavigator; } }
        public string Caption         { get { return this._caption; }                   set { this._caption = value;                   this.NotifyPropertyChanged("Caption"); } }
        public string Key             { get { return this._keys.Key; }                  set { this._keys.Key = value;                  this.NotifyPropertyChanged("Key"); } }
        public bool Ctrl              { get { return this._keys.Ctrl; }                 set { this._keys.Ctrl = value;                 this.NotifyPropertyChanged("Ctrl"); } }
        public bool Alt               { get { return this._keys.Alt; }                  set { this._keys.Alt = value;                  this.NotifyPropertyChanged("Alt"); } }
        public bool Shift             { get { return this._keys.Shift; }                set { this._keys.Shift = value;                this.NotifyPropertyChanged("Shift"); } }
        public int WindowID           { get { return this._destination.WindowID; }      set { this._destination.WindowID = value;      this.NotifyPropertyChanged("WindowID"); } }
        public string LoadParameter   { get { return this._destination.LoadParameter; } set { this._destination.LoadParameter = value; this.NotifyPropertyChanged("LoadParameter"); } }
        public bool Return            { get { return this._return; }                    set { this._return = value;                    this.NotifyPropertyChanged("Return"); } }
        public string SoundEffect     { get { return this._soundEffect; }               set { this._soundEffect = value;               this.NotifyPropertyChanged("SoundEffect"); } }
        public WindowLink Destination { get { return this._destination.Clone(); } }
        #endregion
    }
    internal class SkinNavigator                                                               //Classe di gestione Skin Navigator
    {
        #region Classi
        public class GeneralSettings                                                           //Sotto-classe di gestione impostazioni generali Skin Navigator
        {
            #region Dati
            private string      _menuHeader;                                                   //Titolo menu di navigazione      
            private bool        _showSeparator;                                                //Visualizzazione separatore gruppi di destinazioni
            private bool        _showNumbers;                                                  //Visualizzazione numeri cossispondenti a voci menu (per accesso da telecomando)
            private bool        _removeDuplicates;                                             //Rimozione destinazioni duplicate
            private DialogTypes _dialogType;                                                   //Tipologia della finestra di dialogo da utilizzare
            #endregion

            #region Costruttore
            public GeneralSettings()                                                           //Costruttore classe GeneralSettings
            {
                _menuHeader       = "Skin Navigator";                                          //--> titolo menu di navigazione
                _showSeparator    = true;                                                      //--> visualizzazione separatore attiva
                _showNumbers      = true;                                                      //--> visualizzazione numeri cossispondenti a voci menu
                _removeDuplicates = true;                                                      //--> rimozione di destinazioni duplicate
                _dialogType       = DialogTypes.DefaultDialog;                                 //--> utilizzo della finestra di dialogo predefinita
            }
            #endregion

            #region Proprietà
            public string MenuHeader      { get { return this._menuHeader; }       set { this._menuHeader = value; } }
            public bool ShowSeparator     { get { return this._showSeparator; }    set { this._showSeparator = value; } }
            public bool ShowNumbers       { get { return this._showNumbers; }      set { this._showNumbers = value; } }
            public bool RemoveDuplicates  { get { return this._removeDuplicates; } set { this._removeDuplicates = value; } }
            public DialogTypes DialogType { get { return this._dialogType; }       set { this._dialogType = value; } }
            #endregion
        }
        public class Item                                                                      //Sotto-classe elemento per navigazione
        {
            #region Classi
            public class Window                                                                //Sotto-classe finestra di abilitazione alla navigazione
            {
                #region Dati
                private string _caption;                                                       //Titolo finestra
                private int    _windowID;                                                      //Id finestra
                #endregion

                #region Costruttore
                public Window()                                                                //Costruttore classe Window
                {
                    _caption  = string.Empty;                                                  //--> inizializzazione titolo
                    _windowID = 0;                                                             //--> inizializzazione Id finestra
                }
                #endregion

                #region Metodi Pubblici
                public override string ToString() { return (_caption); }                       //Override metodo ToString per riempire classi ListControl
                #endregion

                #region Proprietà
                public string Caption { get { return this._caption; }  set { this._caption = value; } }
                public int WindowID   { get { return this._windowID; } set { this._windowID = value; } }
                #endregion
            }
            public class Destination : WindowLink                                              //Sotto-classe destinazione di navigazione
            {
                #region Dati
                private bool   _force;                                                         //Forzatura destinazione
                private string _icon;                                                          //Icona destinazione
                #endregion

                #region Costruttore
                public Destination() : base()                                                  //Costruttore classe Destination
                {
                    _force = false;                                                            //--> inizializzazione forzatura destinazione
                    _icon = string.Empty;                                                      //--> inizializzazione icona
                }
                #endregion

                #region Metodi Pubblici
                public override string ToString() { return (base.Caption); }                   //Override metodo ToString per riempire classi ListControl
                #endregion

                #region Proprietà
                public override bool IsValid     { get { return (base.IsValid && !base.IsNavigator); } }
                public override bool IsNavigator { get { return false; } }
                public bool          Force       { get { return this._force; } set { this._force = value; } }
                public string        Icon        { get { return this._icon; }  set { this._icon = value; } }
                #endregion
            }
            #endregion

            #region Dati
            private string                   _caption;                                         //Titolo elemento di navigazione
            private BindingList<Window>      _windows;                                         //Lista (con associazione dati) delle finestre di abilitazione alle destinazioni
            private BindingList<Destination> _destinations;                                    //Lista (con associazione dati) delle destinazioni
            #endregion

            #region Costruttore
            public Item()                                                                      //Costruttore classe Item
            {
                _caption      = "Navigator Group";                                             //--> inizializzazione titolo
                _windows      = new BindingList<Window>();                                     //--> istanziazione finestre di abilitazione alle destinazioni
                _destinations = new BindingList<Destination>();                                //--> istanziazione destinazioni
            }
            #endregion

            #region Metodi Pubblici
            public override string ToString() { return (_caption); }                           //Override metodo ToString per riempire classi ListControl
            #endregion

            #region Proprietà
            public string Caption                        { get { return this._caption; } set { this._caption = value; } }
            public BindingList<Window> Windows           { get { return this._windows; } }
            public BindingList<Destination> Destinations { get { return this._destinations; } }
            #endregion
        }
        #endregion

        #region Dati
        public enum DialogTypes                                                                //Tipologie di finestre di dialogo
        {
            [Description("Default Menu Dialog")]              DefaultDialog = 0,               //--> finestra di dialogo predefinita (DialogMenu)
            [Description("Custom Menu Dialog - List")]        CustomList    = 1,               //--> finestra di dialogo personalizzata - lista
            [Description("Custom Menu Dialog - Icons Panel")] CustomPanel   = 2                //--> finestra di dialogo personalizzata - pannello icone
        }
        private GeneralSettings   _general;                                                    //Impostazioni generali
        private BindingList<Item> _items;                                                      //Lista (con associazione dati) elementi di navigazione
        #endregion

        #region Costruttore
        public SkinNavigator()                                                                 //Costruttore classe SkinNavigator
        {
            _general = new GeneralSettings();                                                  //--> istanziazione impostazioni generali
            _items   = new BindingList<Item>();                                                //--> istanziazione lista elementi di navigazione 
        }
        #endregion

        #region Metodi Privati
        private Item.Destination ShowMenuDialog(List<Item.Destination> destinations)           //Visualizzazione menu di navigazione
        {
            GUIDialogMenu   dlg    = null;
            NavigatorDialog navDlg = null;

            bool customDialog = (_general.DialogType != DialogTypes.DefaultDialog && (File.Exists(GUIGraphicsContext.Skin  + @"\" + NavigatorDialog.DialogSkinFile) ||
                                                                                      File.Exists(GUIGraphicsContext.Theme + @"\" + NavigatorDialog.DialogSkinFile)));
            if (customDialog)                                                                  //Utilizzo della finestra di dialogo personalizzata
            {
                navDlg = (NavigatorDialog)GUIWindowManager.GetWindow(NavigatorDialog.DialogWindowID);
                if (navDlg != null)
                    navDlg.PanelView = (_general.DialogType == DialogTypes.CustomPanel);       //--> eventuale visualizzazione a pannello di icone
                dlg = navDlg;                                                                  //--> accesso con metodi della classe base
            }
            else                                                                               //Utilizzo della finestra di dialogo predefinita
                dlg = (GUIDialogMenu)GUIWindowManager.GetWindow((int)GUIWindow.Window.WINDOW_DIALOG_MENU);

            if (dlg == null)                                                                   //--> finestra di dialogo non agganciata
                throw new NullReferenceException(String.Format("Dialog menu window reference is null! (ID:{0})", (customDialog ? NavigatorDialog.DialogWindowID : (int)GUIWindow.Window.WINDOW_DIALOG_MENU)));  
            dlg.Reset();
            try { dlg.SetHeading(_general.MenuHeader); }                                       //--> intestazione menu (+ allocazione risorse e caricamento file skin)
            catch (NullReferenceException e)
            {
                if (!dlg.WindowLoaded)
                    throw new NullReferenceException(String.Format("Dialog menu skin file not loaded! (Class:{0})", dlg.ToString()), e);
                else
                    throw;
            }
            
            dlg.ShowQuickNumbers = _general.ShowNumbers;                                       //--> visualizzazione numeri per accesso diretto
            Item.Destination nullDst = new Item.Destination();
            nullDst.Reset();                                                                   //--> creazione destinazione invalida (appoggio per separatore gruppi)

            for (int i = 0; i < destinations.Count; i++)                                       //Iterazione per popolamento lista
            {
                if (destinations[i] != null && destinations[i].IsValid)
                {
                    GUIListItem lstItem  = new GUIListItem(destinations[i].Caption);           //--> creazione elemento GUIListItem
                    lstItem.IconImage    = destinations[i].Icon;                               //--> percorso eventuale icona destinazione (visualizzazione lista)
                    lstItem.IconImageBig = destinations[i].Icon;                               //--> percorso eventuale icona destinazione (visualizzazione pannello)
                    dlg.Add(lstItem);                                                          //--> aggiunta elemento nella lista
                }
                else                                                                           //--> se destinazione nulla: aggiunta separatore
                {
                    dlg.ShowQuickNumbers = false;                                              //--> numero per accesso diretto non visualizzato con separatore
                    if (_general.DialogType == DialogTypes.CustomPanel)                        //--> nel caso di pannello: aggiunta elementi vuoti fino a forzare una nuova riga
                    {
                        int mIndex = i;                                                        //--> memorizzazione indice destinazioni corrispondente a separatore
                        destinations.RemoveAt(i);                                              //--> rimozione preventiva elemento nullo (separatore) nella lista destinazioni
                        i--;                                                                   //--> adeguamento indice per rimozione elemento
                        for (int ii = 0; ((mIndex + ii) % navDlg.PanelRowIcons) != 0; ii++)    //Iterazione di aggiunta elementi vuoti per forzare una nuova riga
                        {
                            dlg.Add(string.Empty);                                             //--> aggiunta riquadro vuoto                                            
                            destinations.Insert(mIndex, nullDst);                              //--> inserzione destinazione invalida per mantenere sincronizzati gli indici delle destinazioni con gli elementi selezionabili
                            i++;                                                               //--> adeguamento indice per inserzione elemento
                        }
                    }
                    else
                        dlg.Add(string.Empty);                                                 //--> nel caso di lista: aggiunta stringa vuota                                     
                    dlg.ShowQuickNumbers = _general.ShowNumbers;                               //--> ripristino della visualizzazione numeri per accesso diretto
                }
            }

            dlg.DoModal(GUIWindowManager.ActiveWindow);                                        //--> visualizzazione menu

            if (dlg.SelectedLabel >= 0 && dlg.SelectedLabel < destinations.Count)
                return destinations[dlg.SelectedLabel];                                        //--> ritorno destinazione selezionata
            else
                return nullDst;                                                                //--> nessun elemento selezionato (destinazione invalida)
        }
        #endregion

        #region Metodi Pubblici
        public bool LoadDefaults()                                                             //Caricamento impostazioni predefinita
        {
            try
            {
                XmlDocument xmlFile = new XmlDocument();
                using (Stream defaultConfig = Assembly.GetExecutingAssembly().GetManifestResourceStream("ShortCuter.Resources.XmlFiles.DefaultConfig.xml"))
                {
                    xmlFile.Load(defaultConfig);                                               //Configurazione predefinita --> lettura file xml incapsulato
                }
                return LoadConfig(xmlFile);                                                    //--> caricamento configurazione Skin Navigator
            }
            catch { return false; }
        }
        public bool LoadConfig(XmlDocument xmlFile)                                            //Caricamento configurazione
        {
            _items.Clear();                                                                    //--> pulizia lista elementi di navigazione

            XmlNode innerNode;
            XmlNode navigatorNode = xmlFile.DocumentElement.SelectSingleNode("/ShortCuter/Navigator");
            if (navigatorNode != null)                                                         //Se presenti impostazioni di navigazione
            {
                XmlNode generalNode = navigatorNode.SelectSingleNode("General");
                if (generalNode != null)                                                       //Se presenti impostazioni generali
                {
                    innerNode = generalNode.SelectSingleNode("MenuHeader");
                    if (innerNode != null)
                        _general.MenuHeader = innerNode.InnerText;
                    innerNode = generalNode.SelectSingleNode("ShowSeparator");
                    if (innerNode != null)
                        _general.ShowSeparator = Convert.ToBoolean(Convert.ToInt16(innerNode.InnerText));
                    innerNode = generalNode.SelectSingleNode("ShowNumbers");
                    if (innerNode != null)
                        _general.ShowNumbers = Convert.ToBoolean(Convert.ToInt16(innerNode.InnerText));
                    innerNode = generalNode.SelectSingleNode("RemoveDuplicates");
                    if (innerNode != null)
                        _general.RemoveDuplicates = Convert.ToBoolean(Convert.ToInt16(innerNode.InnerText));
                    innerNode = generalNode.SelectSingleNode("DialogType");
                    if (innerNode != null)
                        _general.DialogType = (SkinNavigator.DialogTypes)Enum.Parse(typeof(SkinNavigator.DialogTypes), innerNode.InnerText);
                }
                else
                    return false;                                                              //--> impostazioni non caricate (sezione General non presente)
                XmlNodeList nodeList = navigatorNode.SelectNodes("Items/Item");
                foreach (XmlNode node in nodeList)                                             //Iterazione per memorizzazione elementi di navigazione
                {
                    Item navItem = new Item();
                    innerNode = node.SelectSingleNode("Caption");
                    if (innerNode != null)
                        navItem.Caption = innerNode.InnerText;
                    XmlNodeList wndList = node.SelectNodes("Windows/Window");
                    foreach (XmlNode wndNode in wndList)                                       //Iterazione per memorizzazione finestre di abilitazione alle destinazioni
                    {
                        Item.Window wnd = new Item.Window();
                        innerNode = wndNode.SelectSingleNode("Caption");
                        if (innerNode != null)
                            wnd.Caption = innerNode.InnerText;
                        innerNode = wndNode.SelectSingleNode("WindowID");
                        if (innerNode != null)
                            wnd.WindowID = Convert.ToInt32(innerNode.InnerText);
                        navItem.Windows.Add(wnd);                                              //--> aggiunta finestra di abilitazione
                    }
                    XmlNodeList dstList = node.SelectNodes("Destinations/Destination");
                    foreach (XmlNode dstNode in dstList)                                       //Iterazione per memorizzazione destinazioni
                    {
                        Item.Destination dst = new Item.Destination();
                        innerNode = dstNode.SelectSingleNode("Caption");
                        if (innerNode != null)
                            dst.Caption = innerNode.InnerText;
                        innerNode = dstNode.SelectSingleNode("WindowID");
                        if (innerNode != null)
                            dst.WindowID = Convert.ToInt32(innerNode.InnerText);
                        innerNode = dstNode.SelectSingleNode("LoadParameter");
                        if (innerNode != null)
                            dst.LoadParameter = innerNode.InnerText;
                        innerNode = dstNode.SelectSingleNode("Force");
                        if (innerNode != null)
                            dst.Force = Convert.ToBoolean(Convert.ToInt16(innerNode.InnerText));
                        innerNode = dstNode.SelectSingleNode("Icon");
                        if (innerNode != null)
                            dst.Icon = innerNode.InnerText;
                        if (dst.IsValid)
                            navItem.Destinations.Add(dst);                                     //--> aggiunta destinazione
                    }
                    _items.Add(navItem);                                                       //--> aggiunta elemento di navigazione
                }
                return (_items.Count > 0);                                                     //--> impostazioni caricate (almeno un elemento di navigazione configurato)
            }
            else
                return false;                                                                  //--> impostazioni non caricate (sezione Navigator non presente)
        }
        public void SaveConfig(XmlTextWriter xmlSettings)                                      //Salvataggio configurazione
        {
            xmlSettings.WriteStartElement("Navigator");
                xmlSettings.WriteStartElement("General");
                    xmlSettings.WriteElementString("MenuHeader",       _general.MenuHeader);
                    xmlSettings.WriteElementString("ShowSeparator",    Convert.ToInt16(_general.ShowSeparator).ToString());
                    xmlSettings.WriteElementString("ShowNumbers",      Convert.ToInt16(_general.ShowNumbers).ToString());
                    xmlSettings.WriteElementString("RemoveDuplicates", Convert.ToInt16(_general.RemoveDuplicates).ToString());
                    xmlSettings.WriteElementString("DialogType",       _general.DialogType.ToString());
                xmlSettings.WriteEndElement();

                xmlSettings.WriteStartElement("Items");
                    foreach (Item navItem in _items)                                           //Iterazione per salvataggio elementi di navigazione
                    {
                        xmlSettings.WriteStartElement("Item");
                            xmlSettings.WriteElementString("Caption", navItem.Caption);
                            xmlSettings.WriteStartElement("Windows");
                                foreach (Item.Window wnd in navItem.Windows)                   //Iterazione per salvataggio finestre di abilitazione
                                {
                                    xmlSettings.WriteStartElement("Window");
                                        xmlSettings.WriteElementString("Caption",  wnd.Caption);
                                        xmlSettings.WriteElementString("WindowID", wnd.WindowID.ToString());
                                    xmlSettings.WriteEndElement();
                                }
                            xmlSettings.WriteEndElement();
                            xmlSettings.WriteStartElement("Destinations");
                                foreach (Item.Destination dst in navItem.Destinations)         //Iterazione per salvataggio destinazioni
                                {
                                    xmlSettings.WriteStartElement("Destination");
                                        xmlSettings.WriteElementString("Caption",       dst.Caption);
                                        xmlSettings.WriteElementString("WindowID",      dst.WindowID.ToString());
                                        xmlSettings.WriteElementString("LoadParameter", dst.LoadParameter);
                                        xmlSettings.WriteElementString("Force",         Convert.ToInt16(dst.Force).ToString());
                                        xmlSettings.WriteElementString("Icon",          dst.Icon);
                                    xmlSettings.WriteEndElement();
                                }
                            xmlSettings.WriteEndElement();
                        xmlSettings.WriteEndElement();
                    }
                xmlSettings.WriteEndElement();
            xmlSettings.WriteEndElement();
        }
        public WindowLink Go() { return Go(null); }                                            //Gestione finestra di dialogo e navigazione alla destinazione selezionata (senza delegato per log)
        public WindowLink Go(LogEventHandler Log)                                              //Gestione finestra di dialogo e navigazione alla destinazione selezionata
        {
            if (Log != null)
                Log(this, new LogEventArgs(LogEventArgs.LogLevels.Info, string.Format("Request Skin Navigator dialog menu ({0})", Enum.GetName(typeof(SkinNavigator.DialogTypes), _general.DialogType))));

            try
            {
                int actWindowID = GUIWindowManager.ActiveWindow;                               //--> id finestra attuale

                Item.Destination nullDst = new Item.Destination();
                nullDst.Reset();                                                               //--> creazione destinazione invalida (appoggio per separatore gruppi)

                List<Item.Destination> dlgDst = new List<Item.Destination>();                  //--> lista destinazioni corrispondenti agli elementi da visualizzare nel menu di dialogo
                foreach (Item item in _items)                                                  //Iterazione per valutazione elementi di navigazione impostati
                {
                    if (item.Windows.Count == 0 || item.Windows.ToList().Find(x => x.WindowID == actWindowID) != null)
                    {                                                                          //Controllo se finestra attuale contenuta nel gruppo di finestre di abilitazione destinazioni
                        bool first = true;
                        foreach (Item.Destination dst in item.Destinations)                    //Iterazione di aggiunta destinazioni
                        {
                            if ((dlgDst.Find(x => x.WindowID == dst.WindowID && x.LoadParameter == dst.LoadParameter) == null || !_general.RemoveDuplicates) && (dst.WindowID != actWindowID || dst.Force))
                            {                                                                  //Controllo destinazione duplicata o corrispondente a finestra attuale
                                if (_general.ShowSeparator && first && dlgDst.Count > 0)       //Eventuale inserzione separatore destinazioni
                                    dlgDst.Add(nullDst);                                       //--> aggiunta destinazione invalida corrispondente a separatore
                                dlgDst.Add(dst);                                               //--> aggiunta destinazione corrispondente
                                first = false;
                            }
                        }
                    }
                }

                if (dlgDst.Count > 0)                                                          //Se raccolta almeno una destinazione da proporre
                {
                    //Visualizzazione finestra di dialogo per navigazione (e ritorno eventuale destinazione selezionata, se non selezionato niente: destinazione invalida)
                    WindowLink selectedLnk = new WindowLink().GetData((WindowLink)ShowMenuDialog(dlgDst));
                    if (selectedLnk != null && selectedLnk.IsValid)
                    {
                        if (selectedLnk.Go(Log))                                               //--> attivazione destinazione selezionata
                            return selectedLnk;                                                //--> ritorno destinazione attivata
                    }
                    else
                        if (Log != null)
                            Log(this, new LogEventArgs(LogEventArgs.LogLevels.Info, "No links selected from Skin Navigator dialog menu, WindowID=" + actWindowID));
                }
                else
                    if (Log != null)
                        Log(this, new LogEventArgs(LogEventArgs.LogLevels.Info, "No links found for Skin Navigator, WindowID=" + actWindowID));
                return null;
            }
            catch (Exception e)
            {
                if (Log != null)
                    Log(this, new LogEventArgs(LogEventArgs.LogLevels.Error, "Error opening Skin Navigator dialog menu", e));
                return null;
            }
        }
        #endregion

        #region Proprietà
        public GeneralSettings General { get { return this._general; } }
        public BindingList<Item> Items { get { return this._items; } }
        #endregion
    }
    internal class ShortCuts                                                                   //Classe di gestione degli shortcuts configurati
    {
        #region Classi
        public class GeneralSettings                                                           //Sotto-classe di gestione impostazioni generali
        {
            #region Dati
            private LockKeys.LockKeyActions _forcingCapsLock;                                  //Tipologia di forzatura Caps-Lock all'avvio
            private LockKeys.LockKeyActions _forcingNumLock;                                   //Tipologia di forzatura Num-Lock all'avvio
            private bool                    _restoreOvr;                                       //Eventuale ripristino alla chiusura degli stati forzati
            #endregion

            #region Costruttore
            public GeneralSettings()                                                           //Costruttore classe GeneralSettings
            {
                _forcingCapsLock = LockKeys.LockKeyActions.None;                               //--> default: nessuna modifica stato Caps-Lock
                _forcingNumLock  = LockKeys.LockKeyActions.None;                               //--> default: nessuna modifica stato Num-Lock
                _restoreOvr      = false;                                                      //--> default: nessun ripristino
            }
            #endregion

            #region Proprietà
            public LockKeys.LockKeyActions ForcingCapsLock { get { return this._forcingCapsLock; } set { this._forcingCapsLock = value; } }
            public LockKeys.LockKeyActions ForcingNumLock  { get { return this._forcingNumLock; }  set { this._forcingNumLock = value; } }
            public bool                    RestoreOvr      { get { return this._restoreOvr; }      set { this._restoreOvr = value; } }
            #endregion
        }
        #endregion

        #region Dati
        private readonly string       SettingsFile;                                            //File di salvataggio impostazioni
        private GeneralSettings       _general;                                                //Impostazioni generali
        private BindingList<ShortCut> _items;                                                  //Lista (con associazione dati) degli shortcuts configurati
        private SkinNavigator         _navigator;                                              //Skin Navigator
        private bool                  _initialized;                                            //Classe inizializzata
        private WindowLink            lastDestination;                                         //Dati ultima destinazione attivata
        #endregion

        #region Costruttore
        public ShortCuts(string settingsFile)                                                  //Costruttore classe ShortCuts
        {
            SettingsFile             = settingsFile;                                           //--> percorso & nome file delle impostazioni
            _general                 = new GeneralSettings();                                  //--> istanziazione impostazioni generali
            _items                   = new BindingList<ShortCut>();                            //--> istanziazione lista shortcuts
            _navigator               = new SkinNavigator();                                    //--> istanziazione  Skin Navigator
            _initialized             = false;                                                  //--> reset classe inizializzata

            lastDestination          = new WindowLink();                                       //--> istanziazione ultima destinazione attivata dal plugin
            lastDestination.Reset();                                                           //--> reset ultima destinazione attivata dal plugin
        }
        #endregion

        #region Metodi Privati
        private bool LoadDeprecatedConfig()                                                    //Caricamento configurazione obsoleta
        {
            try
            {
                using (Settings confReader = new Settings(SettingsFile))
                {
                    const string sectionName = "ShortCuterForm";
                    const string capPrefix   = "Titel";
                    const string keyPrefix   = "Key";
                    const string widPrefix   = "ID";

                    if (!confReader.HasSection<string>(sectionName))
                        return false;                                                          //--> se sezione non presente: il file non corrisponde

                    bool ctrl  = confReader.GetValueAsBool(sectionName, "ModCtrl", false);     //--> utilizzo del modificatore ctrl per tutti gli shortcut
                    bool shift = confReader.GetValueAsBool(sectionName, "ModShift", false);    //--> utilizzo del modificatore shift per tutti gli shortcut

                    for (int i = 1; i <= 20; i++)                                              //Iterazione di lettura shortcut
                    {
                        ShortCut sc = new ShortCut();
                        sc.Caption  = confReader.GetValueAsString(sectionName, capPrefix + string.Format("{0:00}", i), string.Empty);
                        sc.Key      = confReader.GetValueAsString(sectionName, keyPrefix + string.Format("{0:00}", i), string.Empty).ToUpper();
                        sc.WindowID = confReader.GetValueAsInt(sectionName,    widPrefix + string.Format("{0:00}", i), -1);
                        sc.Ctrl     = ctrl;
                        sc.Alt      = false;
                        sc.Shift    = shift;
                        if (sc.IsValid)                                                        //Se shortcut valido
                            _items.Add(sc);                                                    //--> aggiunta dello shortcut nella lista
                    }
                    return (_items.Count > 0);
                }
            }
            catch { return false; }
        }
        private List<ShortCut> GetShortCutsGroup(KeyCombination k)                             //Raccolta lista shortcut associati alla combinazione di tasti
        {
            return _items.ToList().FindAll(x => x.Key == k.Key && x.Ctrl == k.Ctrl && x.Alt == k.Alt && x.Shift == k.Shift);
        }
        private bool AlreadyAtDestination(ShortCut sc)                                         //Verifica se finestra attuale corrispondente a destinazione shortcut
        {
            if (GUIWindowManager.ActiveWindow == sc.WindowID)                                  //Prima verifica: da gestore finestre di mediaPortal
            {
                if (lastDestination.WindowID == sc.WindowID)                                   //Seconda verifica: utilizzo dei parametri memorizzati dalla classe se attendibili
                    if (lastDestination.LoadParameter == sc.LoadParameter)                     //--> verifica corrispondenza eventuali parametri di caricamento per visualizzazione
                    {
                        if (Log != null)
                            Log(this, new LogEventArgs(LogEventArgs.LogLevels.Info, "Actual window (ID & LoadParameter) corresponds to destination, " + sc.ToString()));
                        return true;                                                           //--> finestra attuale e parametri di caricamento corrispondenti a destinazione shortcut
                    }
                    else
                        return false;                                                          //--> parametri di caricamento per visualizzazione non corrispondenti a destinazione shortcut
                else                                                                           //Altrimenti parametri memorizzati dalla classe non attendibili (non si riescono a verificare i parametri di caricamento)
                {
                    if (sc.LoadParameter.Length == 0)                                          //Se destinazione senza parametri di caricamento
                    {
                        if (Log != null)
                            Log(this, new LogEventArgs(LogEventArgs.LogLevels.Info, "Actual window (ID) corresponds to destination, " + sc.ToString()));
                        return true;                                                           //--> finestra attuale corrispondente a destinazione shortcut
                    }
                    else
                        return false;                                                          //--> finestra attuale non corrispondente a destinazione shortcut
                }
            }
            else
                return false;                                                                  //--> finestra attuale non corrispondente a destinazione shortcut
        }
        #endregion

        #region Metodi Pubblici
        public bool Initialize()                                                               //Inizializzazione
        {
            _initialized = LoadConfig(false);                                                  //--> caricamento configurazione (standard) shortcuts
            if (!_initialized)
            {
                if (Log != null)
                    Log(this, new LogEventArgs(LogEventArgs.LogLevels.Debug, "Deprecated config will be loaded.."));
                _initialized = LoadDeprecatedConfig();                                         //--> eventuale caricamento configurazione obsoleta (versione vecchia)
                if (!_initialized)
                {
                    if (Log != null)
                        Log(this, new LogEventArgs(LogEventArgs.LogLevels.Info, "Settings file not found or wrong: default config will be loaded.."));
                    _initialized = LoadConfig(true);                                           //Se caricamento configurazione fallita --> caricamento configurazione predefinita
                }
            }
            return _initialized;
        }
        public bool LoadConfig(bool defaultSettings)                                           //Caricamento configurazione
        {
            _items.Clear();                                                                    //--> pulizia lista shortcuts
            FileStream userConfig = null;
            try
            {
                XmlDocument xmlFile = new XmlDocument();
                if (defaultSettings)
                    using (Stream defaultConfig = Assembly.GetExecutingAssembly().GetManifestResourceStream("ShortCuter.Resources.XmlFiles.DefaultConfig.xml"))
                    {
                        xmlFile.Load(defaultConfig);                                           //Configurazione predefinita --> lettura file xml incapsulato
                    }
                else
                {
                    userConfig = new FileStream(SettingsFile, FileMode.Open, FileAccess.Read);
                    xmlFile.Load(userConfig);                                                  //Lettura file xml delle ultime impostazioni
                    userConfig.Close();                                                        //--> chiusura file
                }

                XmlNode innerNode;
                XmlNode generalNode = xmlFile.DocumentElement.SelectSingleNode("/ShortCuter/General");
                if (generalNode != null)                                                       //Se presente sezione "General" (implementata da V2.0.5)
                {
                    innerNode = generalNode.SelectSingleNode("ForcingCapsLock");
                    if (innerNode != null)
                        _general.ForcingCapsLock = (LockKeys.LockKeyActions)Enum.Parse(typeof(LockKeys.LockKeyActions), innerNode.InnerText);
                    else
                    {
                        innerNode = generalNode.SelectSingleNode("ResetCapsLock");             //Necessario per compatibilità con file di configurazione V2.0.5
                        if (innerNode != null && Convert.ToBoolean(Convert.ToInt16(innerNode.InnerText)))
                            _general.ForcingCapsLock = LockKeys.LockKeyActions.Off;
                    }
                    innerNode = generalNode.SelectSingleNode("ForcingNumLock");
                    if (innerNode != null)
                        _general.ForcingNumLock = (LockKeys.LockKeyActions)Enum.Parse(typeof(LockKeys.LockKeyActions), innerNode.InnerText);
                    else
                    {
                        innerNode = generalNode.SelectSingleNode("ResetNumLock");              //Necessario per compatibilità con file di configurazione V2.0.5
                        if (innerNode != null && Convert.ToBoolean(Convert.ToInt16(innerNode.InnerText)))
                            _general.ForcingNumLock = LockKeys.LockKeyActions.Off;
                    }
                    innerNode = generalNode.SelectSingleNode("RestoreOvr");
                    if (innerNode != null)
                        _general.RestoreOvr = Convert.ToBoolean(Convert.ToInt16(innerNode.InnerText));
                }
                XmlNodeList nodeList = xmlFile.DocumentElement.SelectNodes("/ShortCuter/Items/Item");
                foreach (XmlNode node in nodeList)                                             //Iterazione per memorizzazione impostazioni shortcuts
                {
                    ShortCut sc = new ShortCut();
                    innerNode = node.SelectSingleNode("Caption");
                    if (innerNode != null)
                        sc.Caption = innerNode.InnerText;
                    innerNode = node.SelectSingleNode("Key");
                    if (innerNode != null)
                        sc.Key = innerNode.InnerText;
                    innerNode = node.SelectSingleNode("Ctrl");
                    if (innerNode != null)
                        sc.Ctrl = Convert.ToBoolean(Convert.ToInt16(innerNode.InnerText));
                    innerNode = node.SelectSingleNode("Alt");
                    if (innerNode != null)
                        sc.Alt = Convert.ToBoolean(Convert.ToInt16(innerNode.InnerText));
                    innerNode = node.SelectSingleNode("Shift");
                    if (innerNode != null)
                        sc.Shift = Convert.ToBoolean(Convert.ToInt16(innerNode.InnerText));
                    innerNode = node.SelectSingleNode("WindowID");
                    if (innerNode != null)
                        sc.WindowID = Convert.ToInt32(innerNode.InnerText);
                    else
                    {
                        innerNode = node.SelectSingleNode("Hyperlink");                        //Necessario per compatibilità con file di configurazione V2.0.0
                        if (innerNode != null)
                            sc.WindowID = Convert.ToInt32(innerNode.InnerText);
                    }
                    innerNode = node.SelectSingleNode("LoadParameter");
                    if (innerNode != null)
                        sc.LoadParameter = innerNode.InnerText;
                    else
                    {
                        innerNode = node.SelectSingleNode("HyperlinkParameter");               //Necessario per compatibilità con file di configurazione V2.0.0
                        if (innerNode != null)
                            sc.LoadParameter = innerNode.InnerText;
                    }
                    innerNode = node.SelectSingleNode("Return");
                    if (innerNode != null)
                        sc.Return = Convert.ToBoolean(Convert.ToInt16(innerNode.InnerText));
                    innerNode = node.SelectSingleNode("SoundEffect");
                    if (innerNode != null)
                        sc.SoundEffect = innerNode.InnerText;
                    if (sc.IsValid)                                                            //Se shortcut valido
                        _items.Add(sc);                                                        //--> aggiunta dello shortcut nella lista
                }
                if (_items.Count > 0)
                {
                    if (!_navigator.LoadConfig(xmlFile) && Log != null)                        //--> caricamento configurazione Skin Navigator
                        Log(this, new LogEventArgs(LogEventArgs.LogLevels.Debug, "No Skin Navigator settings found loading configuration."));
                    return true;                                                               //--> lettura configurazione effettuata
                }
                else
                {
                    if (defaultSettings && Log != null)                                        //Se nessun shortcut trovato nella configurazione predefinita: emissione messaggio
                        Log(this, new LogEventArgs(LogEventArgs.LogLevels.Info, "No shortcuts found loading DefaultConfig.xml."));
                    return false;
                }
            }
            catch (Exception e)
            {
                if (defaultSettings && Log != null)                                            //Se lettura configurazione predefinita fallita: emissione messaggio di errore
                    Log(this, new LogEventArgs(LogEventArgs.LogLevels.Error, "Error loading DefaultConfig.xml.", e));
                return false;
            }
            finally
            {
                if (userConfig != null)
                    userConfig.Close();                                                        //--> eventuale chiusura oggetto FileStream
            }
        }
        public bool SaveConfig()                                                               //Salvataggio configurazione
        {
            XmlTextWriter xmlSettings = null;
            try
            {
                if (File.Exists(SettingsFile))
                {
                    File.Copy(SettingsFile, SettingsFile + ".bak", true);                      //--> eventuale archiviazione impostazioni precedenti
                    File.Delete(SettingsFile);
                }

                xmlSettings = new XmlTextWriter(SettingsFile, Encoding.UTF8);
                xmlSettings.Formatting = Formatting.Indented;
                xmlSettings.WriteStartDocument();

                xmlSettings.WriteStartElement("ShortCuter");
                    xmlSettings.WriteStartElement("General");
                        xmlSettings.WriteElementString("ForcingCapsLock", _general.ForcingCapsLock.ToString());
                        xmlSettings.WriteElementString("ForcingNumLock",  _general.ForcingNumLock.ToString());
                        xmlSettings.WriteElementString("RestoreOvr",      Convert.ToInt16(_general.RestoreOvr).ToString());
                    xmlSettings.WriteEndElement();
                    xmlSettings.WriteStartElement("Items");
                        foreach (ShortCut sc in _items)                                        //Iterazione per salvataggio sortcuts
                        {
                            xmlSettings.WriteStartElement("Item");
                                xmlSettings.WriteElementString("Caption",       sc.Caption);
                                xmlSettings.WriteElementString("Key",           sc.Key);
                                xmlSettings.WriteElementString("Ctrl",          Convert.ToInt16(sc.Ctrl).ToString());
                                xmlSettings.WriteElementString("Alt",           Convert.ToInt16(sc.Alt).ToString());
                                xmlSettings.WriteElementString("Shift",         Convert.ToInt16(sc.Shift).ToString());
                                xmlSettings.WriteElementString("WindowID",      sc.WindowID.ToString());
                                xmlSettings.WriteElementString("LoadParameter", sc.LoadParameter);
                                xmlSettings.WriteElementString("Return",        Convert.ToInt16(sc.Return).ToString());
                                xmlSettings.WriteElementString("SoundEffect",   sc.SoundEffect);
                            xmlSettings.WriteEndElement();
                        }
                    xmlSettings.WriteEndElement();
                    _navigator.SaveConfig(xmlSettings);                                        //--> salvataggio configurazione Skin Navigator
                xmlSettings.WriteEndElement();

                xmlSettings.Flush();
                xmlSettings.Close();
            }
            catch (Exception e)
            {
                if (Log != null)
                    Log(this, new LogEventArgs(LogEventArgs.LogLevels.Error, "Error saving settings.", e));
                return false;
            }
            finally
            {
                if (xmlSettings != null)
                    xmlSettings.Close();                                                       //--> eventuale chiusura oggetto XmlWriter
            }
            if (Log != null)
                Log(this, new LogEventArgs(LogEventArgs.LogLevels.Info, "Procedure completed successfully."));
            return true;                                                                       //--> procedura terminata correttamente
        }
        public void KeysReceiving(KeyEventArgs keyData)                                        //Ricezione tasti premuti ed analisi richieste
        {
            KeyCombination k = new KeyCombination(keyData);
            if (k.IsValid)                                                                     //Verifica se la combinazione di tasti è valida
            {
                List<ShortCut> scList = GetShortCutsGroup(k);                                  //--> raccolta lista shortcut associati alla combinazione di tasti attuale
                if (scList != null && scList.Count > 0)                                        //Se trovato almeno uno shortcut
                {
                    keyData.Handled = true;                                                    //--> evento gestito
                    ShortCut sc = scList.Find(x => x.IsNavigator);                             //Ricerca eventuali corrispondenze a Skin Navigator              
                    if (sc != null)                                                            //Se combinazione di tasti corrispondente a Skin Navigator
                    {
                        sc.Play();                                                             //--> eventuale effetto sonoro
                        lastDestination.GetData(Navigator.Go(Log));                            //--> gestione navigazione alla destinazione selezionata (ed eventuale memorizzazione)
                    }
                    else                                                                       //Shortcuts normali
                        if (scList.Count == 1)                                                 //Shortcut a destinazione singola
                        {
                            if (scList[0].Return && AlreadyAtDestination(scList[0]))           //Se impostato flag di ritorno e finestra attuale corrispondente a destinazione
                                scList[0].GoPrevious(Log);                                     //--> visualizzazione finestra precedente
                            else
                                if (scList[0].Go(Log))                                         //--> visualizzazione finestra di destinazione shortcut
                                    lastDestination.GetData(scList[0].Destination);            //--> aggiornamento ultima destinazione
                        }
                        else                                                                   //Shortcut a destinazione multipla (ciclico)
                        {
                            int scIndex = 0;
                            for (int i = 0; i < scList.Count; i++)                             //Iterazione di verifica se la finestra attuale corrisponde ad una delle destinazioni
                            {
                                if (AlreadyAtDestination(scList[i]))
                                {
                                    scIndex = (i + 1) % scList.Count;                          //--> impostazione indice shortcut successivo
                                    break;
                                }
                            }
                            if (scList[scIndex].Go(Log))                                       //--> visualizzazione finestra di destinazione shortcut
                                lastDestination.GetData(scList[scIndex].Destination);          //--> aggiornamento ultima destinazione
                        }
                }
                else                                                                           //Combinazione di tasti non corrispondente a nessuno shortcut
                    if (Log != null)
                        Log(this, new LogEventArgs(LogEventArgs.LogLevels.Info, "Key not mapped: " + k.ToString()));
            }
        }
        public void WindowChanged(int windowID)                                                //Evento di finestra attiva modificata (richiamato dall'esterno)
        {
            if (lastDestination.WindowID != windowID)                                          //Se attivata una finestra non corrispondente all'ultima destinazione della classe
                lastDestination.Reset();                                                       //--> invalidazione parametri memorizzati relativi all'ultima destinazione
        }
        #endregion

        #region Eventi
        public event LogEventHandler Log;                                                      //Evento di log 
        #endregion

        #region Proprietà
        public bool Initialized            { get { return this._initialized; } }
        public GeneralSettings General     { get { return this._general; } }
        public BindingList<ShortCut> Items { get { return this._items; } }
        public SkinNavigator Navigator     { get { return this._navigator; } }
        #endregion
    }
}
