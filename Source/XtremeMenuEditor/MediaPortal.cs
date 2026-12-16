using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Xml;
using Microsoft.Win32;
using My.Common;


namespace ProcessPlugins.XtremeMenuEditor
{
    internal class MediaPortal                                                                //Classe MediaPortal (gestione senza l'ausilio di librerie Team MediaPortal)
    {
        #region Strutture/Classi
        private struct Folders                                                                //Struttura di memorizzazione cartelle
        {
            public string Config;                                                             //Percorso di configurazione
            public string Install;                                                            //Percorso di installazione
            public string Skins;                                                              //Percorso delle skin
            public string Thumbs;                                                             //Percorso generico thumbnails
            public string Caches;                                                             //Percorso cache delle skin
        }
        public struct FanartType                                                              //Struttura dato tipologia di Fanart
        {
            public string SettingValue;                                                       //Valore per impostazioni
            public string Description;                                                        //Descrizione per visualizzazione
            public string ImagesPath;                                                         //Percorso immagini
            public override string ToString() { return Description; }                         //Override metodo ToString per riempire classi ListControl
        }
        public class Skin : MediaPortalSkin                                                   //Sotto-classe Skin (classe derivata da MediaPortalSkin)
        {
            #region Dati
            public struct Overlay                                                             //Struttura elementi di overlay per BasicHome
            {
                public string Value;                                                          //Valore proprietà
                public string Description;                                                    //Descrizione overlay
                public override string ToString() { return Description; }                     //Override metodo ToString per riempire classi ListControl
            }
            private List<string>  _skinBgImages  = new List<string>();                        //Lista immagini di background della skin     (sotto \media)
            private List<string>  _skinBgFolders = new List<string>();                        //Lista cartelle per animazioni della skin    (sotto \media\animations)
            private List<string>  _skinMenuIcons = new List<string>();                        //Lista icone per elementi di menu della skin (sotto \media\icons)
            private List<Overlay> _skinOverlays  = new List<Overlay>();                       //Lista overlay disponibili per BasicHome della skin
            #endregion

            #region Costruttore
            public Skin(string skinName, string skinsPath, string cachesPath) : this(skinName, skinsPath, cachesPath, null) { } 
            public Skin(string skinName, string skinsPath, string cachesPath, string forceMedia) : base(skinName, skinsPath, cachesPath, true)
            {                                                                                 //Costruttore sotto-classe Skin
                if (forceMedia != null)                                                       //Caso di forzatura percorso file multimediali skin
                {
                    _paths.Media      = _paths.Skin + forceMedia;                             //--> modifica percorso file multimediali skin
                    _paths.Animations = _paths.Media + @"Animations\";                        //--> modifica percorso per animazioni (multi-image) skin
                }
                _paths.Icons = _paths.Media + @"Icons\";                                      //--> percorso icone di menu della skin
                _initialized = _initialized && GetSkinBackgroundImages(false)
                                            && GetSkinMultiImageFolders()
                                            && GetSkinIcons()
                                            && GetSkinOverlays();                             //--> raccolta immagini di background, animazioni, icone ed overlays della skin
            }
            #endregion

            #region Metodi Privati
            private bool GetSkinBackgroundImages(bool onlyBigImages)                          //Raccolta immagini di background della skin (onlyBigImages: solo quelle almeno 1280x720)
            {
                DirectoryInfo dInfo = new DirectoryInfo(_paths.Media);
                if (!dInfo.Exists)
                {
                    DialogHelper.Error("Skin media folder not found!", _paths.Media);
                    return false;
                }
                string fName, fExt;
                foreach (FileInfo fInfo in dInfo.GetFiles())                                  //Iterazione per applicazione filtro, eventuale verifica dimensioni e memorizzazione dati
                {
                    fName = fInfo.Name.ToLower();
                    fExt = fInfo.Extension.ToLower();
                    if (onlyBigImages)                                                        //Se richiesta verifica dimensioni immagini
                    {
                        if (fExt == ".png" || fExt == ".jpg" || fExt == ".bmp" || fExt == ".gif")
                        {
                            try
                            {
                                using (Bitmap bgImage = new Bitmap(fInfo.FullName))
                                {
                                    if (bgImage.Height >= 720 && bgImage.Width >= 1280)       //Dimensioni minime immagine di background: 1280x720 pixel
                                        _skinBgImages.Add(fInfo.Name);                        //--> aggiunta immagine nella lista
                                }
                            }
                            catch { }
                        }
                    }
                    else                                                                      //Raccolta immagini veloce in base al nome
                    {
                        if ((fName.StartsWith("hover_") || fName.StartsWith("background")) && (fExt == ".png" || fExt == ".jpg" || fExt == ".bmp" || fExt == ".gif"))
                            _skinBgImages.Add(fInfo.Name);                                    //--> aggiunta immagine nella lista

                    }
                }
                if (_skinBgImages.Count > 0)
                    return true;                                                              //--> raccolta immagini effettuata
                else
                {
                    DialogHelper.Error("No background images found.", _paths.Media);
                    return false;
                }
            }
            private bool GetSkinMultiImageFolders()                                           //Raccolta cartelle per animazioni (background) della skin
            {
                DirectoryInfo dInfo = new DirectoryInfo(_paths.Animations);
                if (!dInfo.Exists)
                {
                    DialogHelper.Error("Skin animations folder not found!", _paths.Animations);
                    return false;
                }
                foreach (DirectoryInfo subdInfo in dInfo.GetDirectories())                    //Iterazione per applicazione filtro e memorizzazione dati
                {
                    if (subdInfo.Name.ToLower() != "anvu" && subdInfo.Name.ToLower() != "ledvu" && subdInfo.Name.ToLower() != "play")
                        _skinBgFolders.Add(subdInfo.Name);                                    //--> aggiunta cartella nella lista
                }
                if (_skinBgFolders.Count > 0)
                    return true;                                                              //--> raccolta cartelle effettuata
                else
                {
                    DialogHelper.Error("No animation folders found.", _paths.Animations);
                    return false;
                }
            }
            private bool GetSkinIcons()                                                       //Raccolta icone per elementi di menu della skin
            {
                DirectoryInfo dInfo = new DirectoryInfo(_paths.Icons);
                if (!dInfo.Exists)
                {
                    DialogHelper.Error("Skin icons folder not found!", _paths.Icons);
                    return false;
                }
                string fExt;
                foreach (FileInfo fInfo in dInfo.GetFiles())                                  //Iterazione per applicazione filtro e memorizzazione dati
                {
                    fExt = fInfo.Extension.ToLower();
                    if ((fExt == ".png" || fExt == ".jpg" || fExt == ".bmp" || fExt == ".gif"))
                        _skinMenuIcons.Add(fInfo.Name);                                       //--> aggiunta icona nella lista
                }
                if (_skinMenuIcons.Count > 0)
                    return true;                                                              //--> raccolta icone effettuata
                else
                {
                    DialogHelper.Error("No icons found.", _paths.Icons);
                    return false;
                }
            }
            private bool GetSkinOverlays()                                                    //Raccolta degli overlay per BasicHome della skin
            {
                const string OverlayPrefix = "BasicHome.Overlay.";                            //Prefisso nomi file identificativi degli overlays per BasicHome

                string[] files = Directory.GetFiles(_paths.Skin);                             //--> lettura file da disco
                foreach (string file in files)                                                //Iterazione per applicazione filtro e memorizzazione dati
                {
                    try
                    {
                        if (file.StartsWith(_paths.Skin + OverlayPrefix) && file.ToLower().EndsWith(".xml"))
                        {
                            XmlDocument xmlFile = new XmlDocument();
                            xmlFile.Load(file);
                            XmlNode node = xmlFile.DocumentElement.SelectSingleNode("/window/comment()");
                            if (node.InnerText.Length > 0)
                            {
                                if (node.InnerText.Contains("OverlayLabel"))
                                {
                                    Overlay ovl = new Overlay();
                                    ovl.Description = node.InnerText.Remove(0, node.InnerText.IndexOf("\"") + 1).Replace("\"",string.Empty).Trim();
                                    ovl.Value = file.Remove(0, file.IndexOf(OverlayPrefix) + OverlayPrefix.Length).Replace(".xml", string.Empty); 
                                    if (ovl.Description.Length > 0 && ovl.Value.Length > 0)
                                        _skinOverlays.Add(ovl);                               //--> aggiunta overlay nella lista
                                }
                            }
                        }
                    }
                    catch { }
                }
                if (_skinOverlays.Count > 0)
                { 
                    Overlay ovl = new Overlay();
                    ovl.Description = "- None - ";
                    ovl.Value = string.Empty;
                    _skinOverlays.Insert(0, ovl);                                             //--> inserimento della scelta per "nessun overlay"
                    return true;                                                              //--> raccolta overlay effettuata
                }
                else
                {
                    DialogHelper.Error("No BasicHome overlay found.", _paths.Skin);
                    return false;
                }
            }
            #endregion

            #region Metodi Pubblici
            public string GetOverlayDescription(string overlayValue)                          //Ottenimento descrizione corrispondente a valore overlay per BasicHome
            {
                Overlay ovl = _skinOverlays.Find(x => x.Value == overlayValue);
                return ovl.Description;
            }
            public string GetOverlayValue(string overlayDescription)                          //Ottenimento valore corrispondente a descrizione overlay per BasicHome
            {
                Overlay ovl = _skinOverlays.Find(x => x.Description == overlayDescription);
                return ovl.Value;
            }
            public string GetMenuIconPath(string iconFile)                                    //Ottenimento path (completo o parziale) icona
            {
                if (iconFile.Length == 0)
                    return string.Empty;
                else
                    return (Path.IsPathRooted(iconFile) ? iconFile : @"Icons\" + iconFile);
            }
            public string GetMenuIconFile(string iconPath)                                    //Ottenimento nome file icona
            {
                try
                {
                    return (Path.IsPathRooted(iconPath) ? iconPath : iconPath.Remove(0, @"Icons\".Length));
                }
                catch { return string.Empty; }
            }
            #endregion

            #region Proprietà
            public List<string>  SkinBgImages  { get { return this._skinBgImages; } }
            public List<string>  SkinBgFolders { get { return this._skinBgFolders; } }
            public List<string>  SkinMenuIcons { get { return this._skinMenuIcons; } }
            public List<Overlay> SkinOverlays  { get { return this._skinOverlays; } }
            #endregion
        }
        #endregion

        #region Dati
        private static Folders   _paths       = new Folders();                                //Percorsi
        private List<FanartType> _fanartTypes = new List<FanartType>();                       //Tipi relativi a Fanart Handler
        public  Skin SelectedSkin;                                                            //Sotto-classe skin
        private bool _initialized;                                                            //Classe inizializzata
        #endregion
        
        #region Costruttore
        public MediaPortal(string skinName)                                                   //Costruttore classe MediaPortal
        {
            if (GetInstallPath() && GetPaths() && GetFanarts())                               //--> lettura percorso di installazione, percorsi di configurazione/skin/cache/.. e raccolta elementi di Fanart disponibili
            {
                string skinMod = skinName, mediaMod = null;
                if (GetUserConfig(ref skinMod, ref mediaMod))                                 //Se presente il file di configurazione utente per l'assembly
                    SelectedSkin = new Skin(skinMod, _paths.Skins, _paths.Caches, mediaMod);  //--> istanziazione classe skin (con eventuale personalizzazione parametri)
                else
                    SelectedSkin = new Skin(skinName, _paths.Skins, _paths.Caches);           //--> istanziazione classe skin (standard)
                _initialized = SelectedSkin.Initialized;                                      //--> classe inizializzata
            }
        }
        #endregion

        #region Metodi Privati
        private bool GetInstallPath()                                                         //Lettura percorso di installazione MediaPortal
        {
            string registryRoot = "SOFTWARE";
            if (IntPtr.Size > 4)
                registryRoot += @"\Wow6432Node";
            try
            {
                RegistryKey mpKey = Registry.LocalMachine.OpenSubKey(registryRoot + @"\Microsoft\Windows\CurrentVersion\Uninstall\MediaPortal\", false);
                if (mpKey != null)
                    _paths.Install = mpKey.GetValue("InstallPath").ToString();
                else
                {
                    mpKey = mpKey.OpenSubKey(registryRoot + @"\Team MediaPortal\MediaPortal\", false);
                    if (mpKey != null)
                        _paths.Install = mpKey.GetValue("ApplicationDir").ToString();
                    else
                        _paths.Install = string.Empty;
                }
            }
            catch (Exception e)
            {
                _paths.Install = string.Empty;
                DialogHelper.Error("MediaPortal installation not found.\nMediaPortal must be installed!", e.Message);
                return false;
            }
            if ((_paths.Install.Length == 0) || (!Directory.Exists(_paths.Install)))
            {
                DialogHelper.Error("MediaPortal installation folder not found!", _paths.Install);
                return false;
            }
            else
                return true;                                                                  //--> percorso di installazione individuato
        }
        private bool GetPaths()                                                               //Lettura percorsi (configurazione/skin/ecc.)
        {
            string personalFolder = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
            string dirs = Path.Combine(personalFolder, @"Team MediaPortal\MediaPortalDirs.xml");
            if (!File.Exists(dirs))
                dirs = _paths.Install + @"\MediaPortalDirs.xml";

            XmlDocument xmlDirs = new XmlDocument();
            if (!File.Exists(dirs))
            {
                DialogHelper.Error("MediaPortal directories file not found!", dirs);
                return false;
            }
            xmlDirs.Load(dirs);
            XmlNodeList nodeList = xmlDirs.DocumentElement.SelectNodes("/Config/Dir");
            foreach (XmlNode node in nodeList)
            {
                XmlNode idNode = node.Attributes.GetNamedItem("id");
                XmlNode pathNode = node.SelectSingleNode("Path");
                switch (idNode.InnerText)
                {
                    case "Config":
                        if (pathNode != null)
                            _paths.Config= CompletePath(pathNode.InnerText);                  //--> percorso di configurazione
                        break;
                    case "Skin":
                        if (pathNode != null)
                            _paths.Skins = CompletePath(pathNode.InnerText);                  //--> percorso delle skin
                        break;
                    case "Thumbs":
                        if (pathNode != null)
                            _paths.Thumbs = CompletePath(pathNode.InnerText);                 //--> percorso generico thumbnails
                        break;
                    case "Cache":
                        if (pathNode != null)
                            _paths.Caches = CompletePath(pathNode.InnerText);                 //--> percorso cache delle skin
                        break;
                }
            }
            if ((_paths.Config.Length == 0) || (!Directory.Exists(_paths.Config))) 
            {
                DialogHelper.Error("MediaPortal configuration folder not found!", _paths.Config);
                return false;
            }
            else
                if ((_paths.Skins.Length == 0) || (!Directory.Exists(_paths.Skins))) 
                {
                    DialogHelper.Error("MediaPortal skins folder not found!", _paths.Skins);
                    return false;
                }
                else
                    if ((_paths.Thumbs.Length == 0) | (!Directory.Exists(_paths.Thumbs)))
                    {
                        DialogHelper.Error("MediaPortal thumbs folder not found!", _paths.Thumbs);
                        return false;
                    }
                    else
                        if ((_paths.Caches.Length == 0) | (!Directory.Exists(_paths.Caches))) 
                        {
                            DialogHelper.Error("MediaPortal skins cache folder not found!", _paths.Caches);
                            return false;
                        }
                        else
                            return true;                                                      //--> percorsi individuati
        }
        private bool GetFanarts()                                                             //Raccolta dei tipi relativi a Fanart Handler
        {
            XmlDocument xmlFile = new XmlDocument();
            try
            {
                using (Stream streamFile = Assembly.GetExecutingAssembly().GetManifestResourceStream("ProcessPlugins.XtremeMenuEditor.Resources.XmlFiles.FanartList.xml"))
                {
                    xmlFile.Load(streamFile);                                                 //Fanart disponibili --> lettura file xml incapsulato
                }
            }
            catch (Exception e)
            {
                DialogHelper.Error("Error loading FanartList.xml.", e.Message);
                return false;
            }
            XmlNodeList nodeList = xmlFile.DocumentElement.SelectNodes("/Items/Item");
            foreach (XmlNode node in nodeList)                                                //Iterazione per memorizzazione dati
            {
                FanartType fType = new FanartType();
                XmlNode innerNode = node.SelectSingleNode("Description");
                if (innerNode != null)
                    fType.Description = innerNode.InnerText;
                innerNode = node.SelectSingleNode("SettingValue");
                if (innerNode != null)
                    fType.SettingValue = innerNode.InnerText;
                innerNode = node.SelectSingleNode("ImagesPath");
                if (innerNode != null)
                    fType.ImagesPath = _paths.Thumbs + innerNode.InnerText;
                _fanartTypes.Add(fType);                                                      //--> aggiunta tipo nella lista
            }
            if (_fanartTypes.Count > 0)
                return true;                                                                  //--> raccolta effettuata
            else
            {
                DialogHelper.Error("No fanart types found loading FanartList.xml.");
                return false;
            }
        }
        private string CompletePath(string incompletePath)                                    //Procedura di completamento percorso
        {
            string commonAppData = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData);
            string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            incompletePath = incompletePath.Replace("%AppData%", appData);
            incompletePath = incompletePath.Replace("%appdata%", appData);
            incompletePath = incompletePath.Replace("%ProgramData%", commonAppData);
            incompletePath = incompletePath.Replace("%programdata%", commonAppData);
            if (!Path.IsPathRooted(incompletePath))
                incompletePath = Path.Combine(_paths.Install, incompletePath);
            if (!incompletePath.EndsWith(@"\"))
                incompletePath += @"\";
            return incompletePath;
        }
        private bool GetUserConfig(ref string skinName, ref string mediaFolder)               //Procedura di lettura eventuale configurazione utente per l'assembly
        {
            string configFile = _paths.Config + ExecutingAssembly.Name + ".Config.xml";

            if (!File.Exists(configFile))                                                     //Verifica presenza del file di configurazione
                return false;

            FileStream fsConfigFile = null;
            XmlDocument xmlConfigFile = new XmlDocument();
            try
            {
                fsConfigFile = new FileStream(configFile, FileMode.Open, FileAccess.Read);
                xmlConfigFile.Load(fsConfigFile);                                             //Lettura file xml di configurazione assembly
                fsConfigFile.Close();                                                         //--> chiusura file

                XmlNode configNode = xmlConfigFile.DocumentElement.SelectSingleNode("/Config");
                XmlNode innerNode = configNode.SelectSingleNode("SkinName");
                if (innerNode != null)
                    skinName = innerNode.InnerText;                                           //--> personalizzazione nome skin
                innerNode = configNode.SelectSingleNode("MediaFolder");
                if (innerNode != null)
                    mediaFolder = innerNode.InnerText;                                        //--> personalizzazione percorso file multimediali skin
                return true;                                                                  //--> file di configurazione letto correttamente
            }
            catch
            {
                return false;                                                                 //--> errore nella lettura del file di configurazione
            }
            finally
            {
                if (fsConfigFile != null)
                    fsConfigFile.Close();                                                     //--> eventuale chiusura oggetto FileStream
            }
        }
        #endregion

        #region Metodi Pubblici
        public string GetFanartDescription(string fanartSettingValue)                         //Ottenimento descrizione corrispondente a valore impostazione di tipo Fanart Handler
        {
            FanartType fType = _fanartTypes.Find(x => x.SettingValue == fanartSettingValue);
            return fType.Description;
        }
        public string GetFanartValue(string fanartDescription)                                //Ottenimento valore impostazione corrispondente a descrizione di tipo Fanart Handler
        {
            FanartType fType = _fanartTypes.Find(x => x.Description == fanartDescription);
            return fType.SettingValue;
        }
        public string GetFanartPath(string fanartDescription)                                 //Ottenimento percorso immagini corrispondente a descrizione di tipo Fanart Handler
        {
            FanartType fType = _fanartTypes.Find(x => x.Description == fanartDescription);
            return fType.ImagesPath;
        }
        #endregion

        #region Proprietà
        public bool Initialized             { get { return this._initialized; } }
        public static string ConfigPath     { get { return _paths.Config; } }
        public static string SkinsPath      { get { return _paths.Skins; } }
        public static string ThumbsPath     { get { return _paths.Thumbs; } }
        public static string CachesPath     { get { return _paths.Caches; } }
        public List<FanartType> FanartTypes { get { return this._fanartTypes; } }
        #endregion
    }
}
