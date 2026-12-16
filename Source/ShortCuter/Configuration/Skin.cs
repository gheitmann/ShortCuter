using System.Collections.Generic;
using System.IO;
using My.Common;

namespace ShortCuter.Configuration
{
    internal class Skin : MediaPortalSkin                                                     //Classe per gestione skin di MediaPortal
    {
        #region Dati
        private List<string> _skinSounds = new List<string>();                                //Lista effetti sonori della skin
        private List<string> _skinIcons  = new List<string>();                                //Lista icone di navigazione della skin
        #endregion

        #region Costruttore
        public Skin(string skinName, string skinsPath, string cachesPath) : base(skinName, skinsPath, cachesPath, false)
        {                                                                                     //Costruttore classe Skin
            _paths.Icons = _paths.Media + @"ShortCuter\";                                     //--> percorso icone di navigazione della skin
            _initialized = _initialized && GetSkinSounds();                                   //--> raccolta effetti sonori della skin
            GetSkinIcons();                                                                   //--> raccolta icone di navigazione della skin (non pregiudicano l'inizializzazione della classe)
        }
        #endregion

        #region Metodi Privati
        private bool GetSkinSounds()                                                          //Raccolta effetti sonori della skin
        {
            DirectoryInfo dInfo = new DirectoryInfo(_paths.Sounds);
            if (!dInfo.Exists)
            {
                DialogHelper.Error("Skin sounds folder not found!", _paths.Sounds);
                return false;
            }
            foreach (FileInfo fInfo in dInfo.GetFiles())                                      //Iterazione per applicazione filtro e memorizzazione dati
            {
                if (fInfo.Extension.ToLower() == ".wav")
                    _skinSounds.Add(fInfo.Name);                                              //--> aggiunta effetto sonoro nella lista
            }
            if (_skinSounds.Count > 0)
            {
                _skinSounds.Insert(0, string.Empty);                                          //--> aggiunta della selezione per nessun effetto sonoro
                return true;                                                                  //--> raccolta effetti sonori effettuata
            }
            else
            {
                DialogHelper.Error("No sounds found.", _paths.Sounds);
                return false;
            }
        }
        private bool GetSkinIcons()                                                           //Raccolta icone di navigazione della skin
        {
            DirectoryInfo dInfo = new DirectoryInfo(_paths.Icons);
            if (!dInfo.Exists)
            {
                //DialogHelper.Error("Skin icons folder not found!", _paths.Icons);
                return false;
            }
            string fExt;
            foreach (FileInfo fInfo in dInfo.GetFiles())                                      //Iterazione per applicazione filtro e memorizzazione dati
            {
                fExt = fInfo.Extension.ToLower();
                if ((fExt == ".png" || fExt == ".jpg" || fExt == ".bmp" || fExt == ".gif"))
                    _skinIcons.Add(fInfo.Name);                                               //--> aggiunta icona nella lista
            }
            if (_skinIcons.Count > 0)
                return true;                                                                  //--> raccolta icone effettuata
            else
            {
                //DialogHelper.Error("No icons found.", _paths.Icons);
                return false;
            }
        }
        #endregion

        #region Metodi Pubblici
        public string GetIconPath(string iconFile)                                            //Ottenimento path (completo o parziale) icona
        {
            if (iconFile.Length == 0)
                return string.Empty;
            else
                return (Path.IsPathRooted(iconFile) ? iconFile : @"ShortCuter\" + iconFile);
        }
        public string GetIconFile(string iconPath)                                            //Ottenimento nome file icona
        {
            try
            {
                return (Path.IsPathRooted(iconPath) ? iconPath : iconPath.Remove(0, @"ShortCuter\".Length));
            }
            catch { return string.Empty; }
        }
        #endregion

        #region Proprietà
        public List<string> SkinSounds { get { return this._skinSounds; } }
        public List<string> SkinIcons  { get { return this._skinIcons; } }
        #endregion
    }
}
