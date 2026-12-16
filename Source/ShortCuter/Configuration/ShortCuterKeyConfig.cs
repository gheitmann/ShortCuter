using System;
using System.Drawing;
using System.Windows.Forms;

namespace ShortCuter.Configuration
{
    internal partial class ShortCuterKeyConfig : Form                                         //Form per assegnazione key allo shortcut corrente
    {
        #region Dati
        private ShortCut mySc;                                                                //Istanza classe ShortCut per gestione shorcut corrente
        private KeyboardHook keyboardHook;                                                    //Istanza classe KeyboardHook (gestione hook di tastiera)
        #endregion

        #region Costruttore
        internal ShortCuterKeyConfig(ShortCut currentShortCut, Point startLocation)
        {
            InitializeComponent();
            Location = startLocation;                                                         //--> impostazione posizione form
            mySc = currentShortCut;                                                           //--> impostazione riferimento a shortcut corrente
            Text = "'" + mySc.Caption + "' ShortCut";                                         //--> titolo della finestra corrispondente a nome shorcut
            keyLabel.Text = mySc.Key;                                                         //--> visualizzazione tasto correntemente assegnato

            keyboardHook = new KeyboardHook();                                                //--> creazione oggetto per gestione hook di tastiera
        }
        #endregion

        #region Consumazione Eventi
        private void ShortCuterKeyConfig_Load(object sender, EventArgs e)
        {
            keyboardHook.KeyDown += new KeyEventHandler(keyboardHook_KeyDown);                //--> sottoscrizione evento di KeyDown
            keyboardHook.hook();                                                              //--> attivazione hook di tastiera
        }
        private void ShortCuterKeyConfig_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (keyboardHook != null)
            {
                keyboardHook.unhook();                                                        //--> disattivazione hook di tastiera
                keyboardHook.KeyDown -= keyboardHook_KeyDown;                                 //--> annullamento sottoscrizione evento di KeyDown
            }
        }
        private void okPictureBox_Click(object sender, EventArgs e)
        {
            mySc.Key = keyLabel.Text;                                                         //--> memorizzazione tasto assegnato allo shortcut                                                       
            this.Close();                                                                     //--> chiusura form
        }
        private void keyboardHook_KeyDown(object sender, KeyEventArgs e)                      //Evento KeyDown intercettato dall'hook
        {
            if (!KeyCombination.IsModifier(e.KeyCode))
                keyLabel.Text = e.KeyCode.ToString();                                         //--> visualizzazione tasto premuto, se non corrisponde ad un modificatore
            e.Handled = true;                                                                 //--> il tasto premuto viene ignorato
        }
        #endregion
    }
}
