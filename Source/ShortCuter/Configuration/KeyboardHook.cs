using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace ShortCuter.Configuration
{
    internal class KeyboardHook                                                                //Classe per gestione hook di sistema
    {
		#region Delegati/Strutture
        /// Delegato da richiamare all'intercettazione del messaggio
        ///    Parametri:
        ///    code  : codice hook
        ///    wParam: ID evento intercettato
        ///    lParam: informazioni sull'evento intercettato
        public delegate int HookProc(int code, int wParam, ref HookStruct lParam);
 
        public struct HookStruct                                                               //Struttura hook
        {
		    public int vkCode;
		    public int scanCode;
		    public int flags;
		    public int time;
		    public int dwExtraInfo;
		}
		#endregion

		#region Dati
        #region Costanti
        private const int WH_KEYBOARD_LL = 13;                                                 //Id evento per hook di tastiera di basso livello
        private const int WM_KEYDOWN     = 0x100;                                              //Id messaggio KeyDown
        private const int WM_KEYUP       = 0x101;                                              //Id messaggio KeyUp
        private const int WM_SYSKEYDOWN  = 0x104;                                              //Id messaggio KeyDown (tasto di sistema)
        private const int WM_SYSKEYUP    = 0x105;                                              //Id messaggio KeyUp (tasto di sistema)
        #endregion

		public List<Keys> HookedKeys = new List<Keys>();                                       //Eventuale lista dei tasti da monitorare/intercettare
		private IntPtr hHook     = IntPtr.Zero;                                                //Handle dell'hook
        private IntPtr hInstance = IntPtr.Zero;                                                //Handle dell'istanza della libreria esterna
        private bool   _hooked   = false;                                                      //Hook attivato
        #endregion

        #region Costruttore/Distruttore
        public KeyboardHook()
        {
            hInstance = LoadLibrary("User32");                                                 //--> caricamento libreria esterna e memorizzazione handle
        }
        ~KeyboardHook()
        {
            unhook();                                                                          //--> eventuale disinstallazione dell'hook di sistema
        }
        #endregion

        #region Metodi Privati
        private int hookProc(int code, int wParam, ref HookStruct lParam)                      //Metodo richiamato per l'hook di tastiera
        {
            if (code >= 0)                                                                     //Se codice hook valorizzato
            {
                Keys key = (Keys)lParam.vkCode;
                if (HookedKeys == null || HookedKeys.Count == 0 || HookedKeys.Contains(key))   //Se il tasto appartiene alla lista dei tasti da intercettare (o lista non utilizzata)
                {
                    KeyEventArgs kea = new KeyEventArgs(key);
                    if ((wParam == WM_KEYDOWN || wParam == WM_SYSKEYDOWN) && (KeyDown != null))
                    {
                        KeyDown(this, kea);                                                    //--> richiamo dell'evento KeyDown
                    }
                    else if ((wParam == WM_KEYUP || wParam == WM_SYSKEYUP) && (KeyUp != null))
                    {
                        KeyUp(this, kea);                                                      //--> richiamo dell'evento KeyUp
                    }
                    if (kea.Handled)                                                           //Se l'evento è stato gestito
                        return 1;                                                              //--> il tasto non viene passato al sistema
                }
            }
            return CallNextHookEx(hHook, code, wParam, ref lParam);
        }
        #endregion

        #region Metodi Pubblici
        public void hook()                                                                     //Installazione dell'hook di sistema
        {
            unhook();                                                                          //--> eventuale disinstallazione hook
            hHook = SetWindowsHookEx(WH_KEYBOARD_LL, hookProc, hInstance, 0);                  //--> installazione hook
            _hooked = true;                                                                    //--> memorizzazione hook attivo
        }
        public void unhook()                                                                   //Disinstallazione dell'hook di sistema
        {
            if (_hooked)                                                                       //Se hook attivo
            {
                UnhookWindowsHookEx(hHook);                                                    //--> disinstallazione hook
                _hooked = false;                                                               //--> memorizzazione hook disattivo
            }
        }
        #endregion

        #region Eventi
        public event KeyEventHandler KeyDown;                                                  //Evento di pressione di uno dei tasti da monitorare
        public event KeyEventHandler KeyUp;                                                    //Evento di rilascio di uno dei tasti da monitorare
		#endregion

        #region Proprietà
        public bool Hooked { get { return this._hooked; } }
        #endregion

        #region Importazione DLL
        //Installazione dell'hook, esecuzione dell'evento desiderato [uno dei parametri hInstance o threadId deve essere valorizzato]
		[DllImport("user32.dll")]
		static extern IntPtr SetWindowsHookEx(int idHook, HookProc callback, IntPtr hInstance, uint threadId);

		//Disinstallazione dell'hook (ritorna true se esecuzione con successo)
		[DllImport("user32.dll")]
		static extern bool UnhookWindowsHookEx(IntPtr hInstance);

		//Chiamata a hook successivo
		[DllImport("user32.dll")]
		static extern int CallNextHookEx(IntPtr idHook, int nCode, int wParam, ref HookStruct lParam);

		//Caricamento di una libreria (ritorna l'handle associato)
		[DllImport("kernel32.dll")]
		static extern IntPtr LoadLibrary(string lpFileName);
		#endregion
	}
}
