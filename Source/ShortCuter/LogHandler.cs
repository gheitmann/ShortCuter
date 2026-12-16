using System;

namespace ShortCuter
{
    internal delegate void LogEventHandler(object sender, LogEventArgs e);                     //Delegato per evento di log
    internal class LogEventArgs : EventArgs                                                    //Argomenti per evento di log
    {
        #region Dati
        private LogLevels _logLevel;                                                           //Livello di log
        private string    _logMessage;                                                         //Messaggio di log 
        private Exception _logException;                                                       //Eventuale eccezione

        public enum LogLevels                                                                  //Tipologie di livelli di log
        {
            Debug = 0,                                                                         //--> log per debug   (solo log su file)
            Info  = 1,                                                                         //--> log informativo (necessario notificare all'utente)
            Error = 2                                                                          //--> log di errore
        }
        #endregion

        #region Costruttore
        public LogEventArgs(LogLevels logLevel, string logMessage) : this(logLevel, logMessage, null) { }
        public LogEventArgs(LogLevels logLevel, string logMessage, Exception logException)
        {
            _logLevel = logLevel;                                                              //--> inizializzazione livello di log
            _logMessage = logMessage;                                                          //--> inizializzazione messaggio di log
            _logException = logException;                                                      //--> inizializzazione eccezione relativa al log
        }
        #endregion

        #region Proprietà
        public LogLevels LogLevel     { get { return this._logLevel; } }
        public string LogMessage      { get { return this._logMessage; } }
        public Exception LogException { get { return this._logException; } }
        #endregion
    }
}
