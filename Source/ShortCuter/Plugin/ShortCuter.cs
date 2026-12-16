using System;
using System.Windows.Forms;
using MediaPortal.Configuration;
using MediaPortal.GUI.Library;
//using Action = MediaPortal.GUI.Library.Action;
using My.Common;

namespace ShortCuter.Plugin
{
    public class ShortCuter : GUIInternalWindow //: IPlugin                                    //Classe gestore shortcuts
    {
        #region Dati
        private ShortCuts    myShortCuts;                                                      //Istanza classe ShortCuts (dati relativi ai shortcuts configurati)
        private RawInputHook rawInput;                                                         //Istanza classe RawInputHook (gestione hook mediante metodo raw input)
        bool    ovrCapsLock = false;                                                           //Flag stato CapsLock modificato
        bool    ovrNumLock  = false;                                                           //Flag stato NumLock modificato
        private static readonly string LogPrefix;                                              //Prefisso per log eventi
        #endregion

        #region Costruttore
        static ShortCuter()                                                                    //Costruttore classe ShortCuter
        {
            LogPrefix = ExecutingAssembly.Title + ": ";                                        //Header per log su file (titolo assembly)
        }
        #endregion

        #region Override GUIInternalWindow
        public override bool Init()                                                            //Avvio del plugin
        {
            MpLog(new LogEventArgs(LogEventArgs.LogLevels.Info, "Plugin started"));

            string settingsFile = Config.GetFile(Config.Dir.Config, ExecutingAssembly.Name + ".xml");
            myShortCuts = new ShortCuts(settingsFile);                                         //Creazione classe per gestione shorcuts
            myShortCuts.Log += new LogEventHandler(myShortCuts_Log);                           //--> sottoscrizione evento di log shortuts

            if (myShortCuts.Initialize())                                                      //Inizializzazione & lettura impostazioni shorcuts
            {
                ovrCapsLock = LockKeys.ChangeCapsLock(myShortCuts.General.ForcingCapsLock);    //--> eventuale memorizzazione stato CapsLock modificato
                if (ovrCapsLock)
                    MpLog(new LogEventArgs(LogEventArgs.LogLevels.Info, "CapsLock " + ((myShortCuts.General.ForcingCapsLock == LockKeys.LockKeyActions.Off) ? "deactivated" : "activated")));
                ovrNumLock = LockKeys.ChangeNumLock(myShortCuts.General.ForcingNumLock);       //--> eventuale memorizzazione stato NumLock modificato
                if (ovrNumLock)
                    MpLog(new LogEventArgs(LogEventArgs.LogLevels.Info, "NumLock " + ((myShortCuts.General.ForcingNumLock == LockKeys.LockKeyActions.Off) ? "deactivated" : "activated")));

                try
                {
                    rawInput = new RawInputHook(GUIGraphicsContext.form.Handle);               //--> creazione hook mediante RawInput
                    rawInput.KeyDown += new KeyEventHandler(rawInput_KeyDown);                 //--> sottoscrizione evento KeyDown
                }
                catch (Exception e)
                {
                    MpLog(new LogEventArgs(LogEventArgs.LogLevels.Error, "Error creating raw input hook", e));
                }

                try
                {
                    //Sottoscrizione evento di attivazione finestra di MediaPortal
                    GUIWindowManager.OnActivateWindow += new GUIWindowManager.WindowActivationHandler(GUIWindowManager_OnActivateWindow);
                }
                catch (Exception e)
                {
                    MpLog(new LogEventArgs(LogEventArgs.LogLevels.Error, "Error subscription ActivateWindow event", e));
                }
            }
            else
                MpLog(new LogEventArgs(LogEventArgs.LogLevels.Error, "Error loading configuration"));
            return false;                                                                      //--> nessun file principale per visualizzazione plugin
        }
        public override void DeInit()                                                          //Terminazione del plugin
        {
            if (myShortCuts.General.RestoreOvr)                                                //Se richiesto il ripristino delle forzature alla chiusura
            {
                if (ovrCapsLock)
                    LockKeys.ChangeCapsLock();                                                 //--> ripristino stato CapsLock
                if (ovrNumLock)
                    LockKeys.ChangeNumLock();                                                  //--> ripristino stato NumLock
            }
            MpLog(new LogEventArgs(LogEventArgs.LogLevels.Info, "Plugin stopped"));
            if (myShortCuts != null)
                myShortCuts.Log               -= myShortCuts_Log;                              //--> annullamento sottoscrizione evento di log shortuts
            if (rawInput != null)
                rawInput.KeyDown              -= rawInput_KeyDown;                             //--> annullamento sottoscrizione evento shortuts
            GUIWindowManager.OnActivateWindow -= GUIWindowManager_OnActivateWindow;            //--> annullamento sottoscrizione evento di attivazione finestra di MediaPortal
            base.DeInit();                                                                     //--> metodo classe base
        }
        public override string GetModuleName()                                                 //Valorizzazione proprietà #currentmodule al caricamento
        {
            return ExecutingAssembly.Title;
        }
        public override int GetID { get { return (NavigatorDialog.DialogWindowID + 1); } }     //--> id finestra (deve avere un valore >0 e diverso da NavigatorDialog)
        #endregion

        #region Metodi Privati
        private void MpLog(LogEventArgs e)                                                     //Registrazione evento su log di MediaPortal
        {
            string message = LogPrefix + e.LogMessage;

            switch (e.LogLevel)
            {
                case LogEventArgs.LogLevels.Error:
                    if (e.LogException != null)
                        message += " [" + e.LogException.Message + " (" + e.LogException.StackTrace + ")]";
                    Log.Error(message);                                                       //--> log errore
                    break;
                case LogEventArgs.LogLevels.Info:
                    Log.Info(message);                                                        //--> log messaggio informativo           
                    break;
                case LogEventArgs.LogLevels.Debug:
                    Log.Debug(message);                                                       //--> log informazione per debug           
                    break;
            }
        }
        #endregion
       
        #region Consumazione Eventi
        private void rawInput_KeyDown(object sender, KeyEventArgs e)                           //Evento di pressione tasto
        {
            myShortCuts.KeysReceiving(e);                                                      //--> pubblicazione a gestore shortcuts
        }
        private void GUIWindowManager_OnActivateWindow(int windowID)                           //Evento di attivazione finestra di MediaPortal
        {
            myShortCuts.WindowChanged(windowID);                                               //--> pubblicazione a gestore shortcuts
        }
        private void myShortCuts_Log(object sender, LogEventArgs e)                            //Evento di log gestore shortcuts
        {
            MpLog(e);                                                                          //--> log
        }
        #endregion
    }
}
