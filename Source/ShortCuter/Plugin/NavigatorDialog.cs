using System;
using System.Drawing;
using System.Reflection;
using MediaPortal.Dialogs;
using MediaPortal.ExtensionMethods;
using MediaPortal.GUI.Library;
using My.Common;
using Action = MediaPortal.GUI.Library.Action;

namespace ShortCuter.Plugin
{
    public class NavigatorDialog : GUIDialogMenu                                           //Classe per personalizzazione finestra di dialogo
    {
        #region Dati
        public const int     DialogWindowID   = 2821976;                                   //Id finestra di dialogo personalizzata
        public const string  DialogSkinFile   =  "ShortCuter.Navigator.DialogMenu.xml";    //File della skin per personalizzazione finestra di dialogo
        private const string PropSelectedIcon = "#ShortCuter.Navigator.SelectedIcon";      //Proprietà relativa all'icona elemento selezionato
        private const string PropDialogView   = "#ShortCuter.Navigator.DialogView";        //Proprietà relativa alla tipologia visualizzazione finestra di dialogo
        private bool         _panelView;                                                   //Visualizzazione finestra di dialogo come pannello di icone
        private int          _panelRowIcons;                                               //Numero di icone per riga nella visualizzazione a pannello
        #endregion

        #region Controlli Grafici
        [SkinControl(6)]  protected GUIThumbnailPanel panelView        = null;             //Pannello icone per visualizzazione alternativa a lista
        [SkinControl(10)] protected GUIImage          logo             = null;             //Logo Skin Navigator
        #endregion
 
        #region Metodi Privati
        private void UpdateSelectedIcon()                                                  //Aggiornamento icona elemento selezionato                                     
        {
            if (btnClose != null && btnClose.IsFocused)
                GUIPropertyManager.SetProperty(PropSelectedIcon, string.Empty);            //--> nessuna icona se posizionati sul pulsante di chiusura
            else                                                                           //--> altrimenti impostazione icona elemento selezionato
                if (_panelView)
                {
                    if (panelView.SelectedListItem != null)
                        GUIPropertyManager.SetProperty(PropSelectedIcon, panelView.SelectedListItem.IconImage);
                }
                else
                    if (listView.SelectedListItem != null)
                        GUIPropertyManager.SetProperty(PropSelectedIcon, listView.SelectedListItem.IconImage);
        }
        #endregion

        #region Metodi Pubblici
        public override bool Init()                                                        //Override metodo Init
        {
            return Load(GUIGraphicsContext.GetThemedSkinFile(@"\" + DialogSkinFile));      //--> inizializzazione solo se presente il file della skin per personalizzare la finestra di dialogo
        }
        public override string GetModuleName()                                             //Override metodo GetModuleName
        {
            return ExecutingAssembly.Title;                                                //--> ritorno del titolo dell'assembly
        }
        protected override void OnWindowLoaded()                                           //Override metodo OnWindowLoaded
        {
            base.OnWindowLoaded();
            try
            {
                _defaultControlId = (_panelView ? panelView.GetID : listView.GetID);       //--> impostazione controllo con fuoco all'avvio a seconda del tipo di visualizzazione
                if (_panelView)
                    _panelRowIcons = panelView._width / panelView.ItemWidthBig;            //--> determinazione numero di icone visualizzate su ogni riga del pannello
            }
            catch { }
        }
        public override bool OnMessage(GUIMessage message)                                 //Override metodo OnMessage
        {
            int selectedIndex = selectedItemIndex;
            bool rtn = base.OnMessage(message);

            if (message.Message == GUIMessage.MessageType.GUI_MSG_WINDOW_INIT && _panelView && panelView != null)
            {
                panelView.Clear();
                for (int i = 0; i < listItems.Count; i++)
                    panelView.Add((GUIListItem)listItems[i]);                              //--> aggiunta elementi nel pannello
                if (selectedIndex >= 0)
                    OnMessage(new GUIMessage(GUIMessage.MessageType.GUI_MSG_ITEM_SELECT, GetID, 0, panelView.GetID, selectedIndex, 0, null));
            }

            UpdateSelectedIcon();                                                          //--> aggiornamento icona elemento selezionato
            return rtn;
        }
        protected override void OnPageLoad()                                               //Override metodo OnPageLoad
        {
            base.OnPageLoad();
            lblHeading2.Label = ExecutingAssembly.Title;                                   //--> forzatura label "Menu"

            GUIPropertyManager.SetProperty(PropSelectedIcon, string.Empty);                //--> inizializzazione proprietà relativa all'icona elemento selezionato
            GUIPropertyManager.SetProperty(PropDialogView, _panelView ? "Panel" : "List"); //--> impostazione tipologia visualizzazione finestra di dialogo

            int navControlId = 0;
            if (_panelView)                                                                //Visualizzazione a pannello icone
            {
                if (panelView != null)
                {
                    GUIControl.ShowControl(GetID, panelView.GetID);                        //--> controllo pannello icone visualizzato
                    panelView.ShowBigIcons(true);                                          //--> visualizzazione icone grandi
                    navControlId = panelView.GetID;                                        //--> pannello: controllo per navigazione
                }
                if (listView != null)
                    GUIControl.HideControl(GetID, listView.GetID);                         //--> controllo lista nascosto
            }
            else                                                                           //Visualizzazione a lista
            {
                if (listView != null)
                {
                    GUIControl.ShowControl(GetID, listView.GetID);                         //--> controllo lista visualizzato
                    navControlId = listView.GetID;                                         //--> lista: controllo per navigazione
                }
                if (panelView != null)
                    GUIControl.HideControl(GetID, panelView.GetID);                        //--> controllo pannello icone nascosto
            }

            if (btnClose != null && navControlId > 0)                                      //--> impostazione navigazione dal pulsante di chiusura
            {
                btnClose.NavigateUp    = navControlId;
                btnClose.NavigateDown  = navControlId;
                btnClose.NavigateLeft  = navControlId;
                btnClose.NavigateRight = navControlId;
            }

            if (logo != null)
            {
                try
                {
                    logo.MemoryImage = Image.FromStream(Assembly.GetExecutingAssembly().GetManifestResourceStream("ShortCuter.Resources.Images.SkinNavigator.png"));
                    logo.SetFileName("[ShortCuter:NavigatorLogo]");                        //--> impostazione immagine logo Skin Navigator
                }
                catch { }
            }
        }
        protected override void OnClicked(int controlId, GUIControl control, Action.ActionType actionType)
        {                                                                                  //Override metodo OnClicked
            base.OnClicked(controlId, control, actionType);
            if (control == panelView && panelView.SelectedListItem != null)                //Gestione caso visualizzazione a pannello
            {
                selectedItemIndex = panelView.SelectedListItemIndex;
                selectedItemLabel = panelView.SelectedListItem.Label;
                int pos = selectedItemLabel.IndexOf(" ");
                if (pos > 0)
                {
                    selectedItemLabel = selectedItemLabel.Substring(pos + 1);
                }
                selectedId = panelView.SelectedListItem.ItemId;
                PageDestroy();
            }
        }
        public override void OnAction(Action action)                                       //Override metodo OnAction
        {
            base.OnAction(action);
            UpdateSelectedIcon();                                                          //--> aggiornamento icona elemento selezionato
        }
        public new void selectOption(string keySelected)                                   //Nuova implementazione metodo selectOption
        {
            if (_panelView)                                                                //Con visualizzazione a pannello --> selezione elemento pannello
            {
                int selected;
                try               { selected = int.Parse(keySelected) - 1; }
                catch (Exception) { selected = -1; }
                if (selected >= 0 && selected < listItems.Count && panelView != null)
                {
                    OnMessage(new GUIMessage(GUIMessage.MessageType.GUI_MSG_SETFOCUS,    GetID, 0, panelView.GetID, 0, 0, null));
                    OnMessage(new GUIMessage(GUIMessage.MessageType.GUI_MSG_ITEM_SELECT, GetID, 0, panelView.GetID, selected, 0, null));
                    OnMessage(new GUIMessage(GUIMessage.MessageType.GUI_MSG_CLICKED,     GetID,    panelView.GetID, 0, 0, 0, null));
                    selectedItemIndex = selected;
                }
            }
            else
                base.selectOption(keySelected);                                            //--> altrimenti selezione elemento lista
        }
        public override void Dispose()                                                     //Override metodo Dispose
        {
            panelView.SafeDispose();
            logo.SafeDispose();
            base.Dispose();
        }
        #endregion

        #region Proprietà
        public override int GetID { get { return DialogWindowID; } }
        public bool PanelView     { get { return this._panelView; } set { this._panelView = value; } }
        public int PanelRowIcons  { get { return this._panelRowIcons; } }
        #endregion
    }
}
