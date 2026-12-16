using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Windows.Forms;

namespace My.Common
{
    internal static class ExecutingAssembly                                                   //Classe per accesso alle proprietà assembly in esecuzione
    {
        #region Dati
        public static readonly string Name;                                                   //Nome progetto
        public static readonly string Title;                                                  //Titolo
        public static readonly string File;                                                   //File binario
        public static readonly string Path;                                                   //Percorso del file binario
        public static readonly string Version;                                                //Versione
        public static readonly string Description;                                            //Descrizione (breve)
        public static readonly string Author;                                                 //Autore
        public static readonly string BuildDate;                                              //Data & ora di compilazione
        #endregion

        #region Costruttore
        static ExecutingAssembly()
        {
            Assembly myAssembly = Assembly.GetExecutingAssembly();                            //Raccolta informazioni assembly in esecuzione
            Name        = myAssembly.GetName().Name.ToString();
            Title       = ((AssemblyTitleAttribute)myAssembly.GetCustomAttributes(typeof(AssemblyTitleAttribute), false)[0]).Title;
            File        = System.IO.Path.GetFileName(myAssembly.Location);
            Path        = System.IO.Path.GetDirectoryName(myAssembly.Location) + @"\"; 
            Version     = myAssembly.GetName().Version.ToString();
            Description = ((AssemblyDescriptionAttribute)myAssembly.GetCustomAttributes(typeof(AssemblyDescriptionAttribute), false)[0]).Description;
            Author      = ((AssemblyCompanyAttribute)myAssembly.GetCustomAttributes(typeof(AssemblyCompanyAttribute), false)[0]).Company;
            BuildDate   = RetrieveLinkerTimestamp(myAssembly.Location);
        }
        #endregion

        #region Metodi Privati
        private static string RetrieveLinkerTimestamp(string filePath)                        //Lettura data & ora di compilazione di un assembly
        {
            const int c_PeHeaderOffset = 60;
            const int c_LinkerTimestampOffset = 8;
            byte[] b = new byte[2048];
            System.IO.Stream s = null;

            try
            {
                s = new System.IO.FileStream(filePath, System.IO.FileMode.Open, System.IO.FileAccess.Read);
                s.Read(b, 0, 2048);
            }
            finally
            {
                if (s != null)
                    s.Close();
            }

            int i = System.BitConverter.ToInt32(b, c_PeHeaderOffset);
            int secondsSince1970 = System.BitConverter.ToInt32(b, i + c_LinkerTimestampOffset);
            DateTime dt = new DateTime(1970, 1, 1, 0, 0, 0);
            dt = dt.AddSeconds(secondsSince1970);
            dt = dt.AddHours(TimeZone.CurrentTimeZone.GetUtcOffset(dt).Hours);
            return dt.ToString();
        }
        #endregion
    }
    internal static class DialogHelper                                                        //Classe per gestire velocemente finestre di dialogo
    {
        #region Dati
        private static readonly string MessageHeader = ExecutingAssembly.Title;               //Intestazione messaggi (titolo assembly)
        #endregion

        #region Metodi Pubblici
        public static void Error(string description)                                          //Emissione messaggio di errore (senza errore specifico)
        {
            Error(description, string.Empty);                                                 //--> override metodo per parametro opzionale
        }
        public static void Error(string description, string error)                            //Emissione messaggio di errore (con errore specifico)
        {
            if (error.Length > 0)
                description += string.Format("\n\n[{0}]", error);                             //--> composizione stringa descrizione per errore specifico
            MessageBox.Show(description, MessageHeader, MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
        }
        public static void Info(string description)                                           //Emissione messaggio informativo
        {
            MessageBox.Show(description, MessageHeader, MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
        }
        public static bool Question(string question)                                          //Emissione messaggio di conferma
        {
            DialogResult ret = MessageBox.Show(question, MessageHeader, MessageBoxButtons.OKCancel, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            return (ret == DialogResult.OK);
        }
        #endregion
    }
    internal static class EnumHelper                                                          //Classe per gestione enumerativi con descrizione
    {
        public static string GetEnumDescription(object enumValue)                             //Ottenimento descrizione enumerativo
        {
            FieldInfo fi = enumValue.GetType().GetField(enumValue.ToString());

            if (fi != null)
            {
                object[] attrs = fi.GetCustomAttributes(typeof(DescriptionAttribute), true);
                if (attrs != null && attrs.Length > 0)
                    return ((DescriptionAttribute)attrs[0]).Description;
            }

            return enumValue.ToString();                                                      //--> se attributo non trovato: si ritorna il valore
        }
        public static T GetEnumFromDescription<T>(string stringValue) where T : struct        //Ottenimento enumerativo da descrizione
        {
            foreach (object e in Enum.GetValues(typeof(T)))
                if (GetEnumDescription((Enum)e).Equals(stringValue))
                    return (T)e;
            throw new ArgumentException("No matching enum value found.");                     //--> se enumerativo non trovato: eccezione
        }
        public static IEnumerable<string> GetEnumDescriptions(Type enumType)                  //Ottenimento descrizioni per riempimento liste
        {
            var strings = new Collection<string>();
            foreach (Enum e in Enum.GetValues(enumType))
                strings.Add(GetEnumDescription(e));
            return strings;
        }
    }
    internal static class GraphTools                                                          //Classe di utilità grafiche
    {
        public static void RoundEdges(Control winControl, int radius)                         //Arrotondamento spigoli controllo grafico (raggiature simmetriche)
        {
            RoundEdges(winControl, radius, radius);
        }
        public static void RoundEdges(Control winControl, int wRadius, int hRadius)           //Arrotondamento spigoli controllo grafico
        {
            Rectangle r = new Rectangle(-1, -1, winControl.Width + 1, winControl.Height + 1);
            GraphicsPath gp = new GraphicsPath();
            gp.AddArc(r.X,                     r.Y,                      wRadius, hRadius, 180, 90);
            gp.AddArc(r.X + r.Width - wRadius, r.Y,                      wRadius, hRadius, 270, 90);
            gp.AddArc(r.X + r.Width - wRadius, r.Y + r.Height - hRadius, wRadius, hRadius,   0, 90);
            gp.AddArc(r.X,                     r.Y + r.Height - hRadius, wRadius, hRadius,  90, 90);
            winControl.Region = new Region(gp);
        }
    }
}
