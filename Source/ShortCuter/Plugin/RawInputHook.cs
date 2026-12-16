using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace ShortCuter.Plugin
{
    internal class RawInputHook : IMessageFilter                                               //Classe per gestione hook mediante raw input
    {
        #region Dati
        private const int WM_INPUT = 0x00ff;                                                   //Id messaggio per RawInput
        private List<RAWINPUTDEVICE> devices = new List<RAWINPUTDEVICE>();                     //Lista dispositivi di input controllati
        private bool _backgroundInput;                                                         //Consenti ricezione eventi anche con finestra in background
        #endregion

        #region Costruttore
        public RawInputHook(IntPtr windowHandle)
        {
            _backgroundInput = false;                                                          //--> default: monitoraggio solo con finestra in primo piano
            AddKeyboardDevice(windowHandle);                                                   //--> monitoraggio input da tastiera
            RegisterDevices();                                                                 //--> registrazione dispositivi
            Application.AddMessageFilter(this);                                                //--> aggiunta del filtro messaggi
        }
        #endregion

        #region Implementazione IMessageFilter
        public bool PreFilterMessage(ref Message m)                                            //Ricezione del messaggio di Windows
        {
            if (m.Msg == WM_INPUT)                                                             //Se messaggio per eventi RawInput
                if (m.WParam == (IntPtr)0 || _backgroundInput)                                 //Verifica se applicazione in primo piano o abilitazione anche in background
                    if (KeyDown != null)                                                       //Se evento sottoscritto
                        return ProcessRawInput(m.LParam);                                      //--> processazione evento
            return false;                                                                      //--> altrimenti messaggio gestito dal sistema
        }
        #endregion

        #region Metodi Privati
        private void AddKeyboardDevice(IntPtr windowHandle)                                    //Aggiunta della tastiera come dispositivo da monitorare
        {
            const ushort UsagePage = 1;                                                        //Device per il controllo generico del desktop
            const ushort Usage = 6;                                                            //Tipologia di device (tastiera)
            const Int32 Flags = 0x100;                                                         //[RIDEV_INPUTSINK] Abilita a ricevere gli eventi anche se l'applicazione non è in primo piano (windowHandle deve essere specificato)

            devices.Add(new RAWINPUTDEVICE(UsagePage, Usage, Flags, windowHandle));            //--> agiunta nella lista dei dispositivi da monitorare
        }
        private bool RegisterDevices()                                                         //Registrazione dei dispositivi specificati
        {
            if (devices.Count == 0) return false;

            RAWINPUTDEVICE[] d = devices.ToArray();
            return RegisterRawInputDevices(d, devices.Count, Marshal.SizeOf(typeof(RAWINPUTDEVICE)));
        }
        private bool ProcessRawInput(IntPtr hRawInput)                                         //Processazione RawInput
        {
            RAWINPUT pData = new RAWINPUT();
            int pcbSize = Marshal.SizeOf(typeof(RAWINPUT));

            int result = GetRawInputData(hRawInput, RawInputCommand.Input, out pData, ref pcbSize, Marshal.SizeOf(typeof(RAWINPUTHEADER)));

            if (result != -1)
            {
                if (pData.Header.Type == RawInputType.Keyboard)                                //Se input da tastiera
                {
                    if ((pData.Keyboard.Flags & 0x0001) == 0)                                  //Primo bit di Flags = 0 --> evento KeyDown (a 1 --> KeyUp)
                    {
                        try
                        {
                            Keys key = (Keys)pData.Keyboard.VirtualKey;                        //KeyCode del tasto premuto

                            #region Metodo con GetAsyncKeyState (non funziona con applicazioni come HIP)
                            /*
                            if ((GetAsyncKeyState(Keys.ControlKey) & 0x8000) != 0)
                                key = key | Keys.Control;                                      //--> aggiunta eventuale modificatore CTRL
                            if ((GetAsyncKeyState(Keys.Menu)       & 0x8000) != 0)
                                key = key | Keys.Alt;                                          //--> aggiunta eventuale modificatore ALT
                            if ((GetAsyncKeyState(Keys.ShiftKey)   & 0x8000) != 0)
                                key = key | Keys.Shift;                                        //--> aggiunta eventuale modificatore SHIFT
                            */
                            #endregion

                            key = key | Control.ModifierKeys;                                  //--> aggiunta di eventuali modificatori
                            KeyEventArgs kea = new KeyEventArgs(key);                          //--> generazione argomenti per evento KeyEvent

                            KeyDown(this, kea);                                                //--> richiamo dell'evento KeyDown
                            if (kea.Handled)                                                   //Se l'evento è stato gestito
                                return true;                                                   //--> il messaggio non viene passato ai filtri successivi
                        }
                        catch { }
                    }
                }
            }
            return false;                                                                      //--> il messaggio viene passato ad eventuali filtri successivi
        }
        #endregion

        #region Eventi
        public event KeyEventHandler KeyDown;                                                  //Evento di pressione tasto
        #endregion

        #region Proprietà
        public bool BackgroundInput { get { return this._backgroundInput; } set { this._backgroundInput = value; } }
        #endregion
  
        #region Importazione DLL
        //Registrazione dispositivi da monitorare
        [DllImport("user32.dll")]
        static extern bool RegisterRawInputDevices([MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] RAWINPUTDEVICE[] pRawInputDevices, int uiNumDevices, int cbSize);

        //Ottenimento dati relativi all'evento di RawInput
        [DllImport("user32.dll")]
        static extern int GetRawInputData(IntPtr hRawInput, RawInputCommand uiCommand, out RAWINPUT pData, ref int pcbSize, int cbSizeHeader);

        //Controllo dello stato di un tasto
        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern short GetAsyncKeyState(Keys key);
        #endregion
    }

    #region Strutture/Enumerativi
    [StructLayout(LayoutKind.Sequential)]
    struct RAWINPUTDEVICE                                                                      //Struttura dispositivo per RawInput
    {
        public ushort UsagePage;                                                               //Tipologia di device
        public ushort Usage;                                                                   //Sotto-tipologia di device (tastiera/mouse/..)
        public Int32  Flags;                                                                   //Modalità di monitoraggio
        public IntPtr WindowHandle;                                                            //Handle della finestra (necessario con Flags = RIDEV_INPUTSINK)

        public RAWINPUTDEVICE(ushort usagePage, ushort usage, Int32 flags, IntPtr windowHandle)
        {
            UsagePage = usagePage;
            Usage = usage;
            Flags = flags;
            WindowHandle = windowHandle;
        }
    }

    [StructLayout(LayoutKind.Explicit)]
    public struct RAWINPUT                                                                     //Struttura dati per RawInput
    {
        [FieldOffset(0)]
        public RAWINPUTHEADER Header;
        [FieldOffset(16)]
        public RAWKEYBOARD Keyboard;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct RAWINPUTHEADER                                                               //Struttura dati Header per evento RawInput
    {
        public RawInputType Type;
        public int Size;
        public IntPtr Device;
        public IntPtr wParam;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct RAWKEYBOARD                                                                  //Struttura dati Keyboard per evento RawInput
    {
        public ushort MakeCode;                                                                //Codice "grezzo" del tasto, prima della traduzione in funzione della tastiera (corrisponde a DirectInput)
        public ushort Flags;                                                                   //Flags per la tipologa di scansione (0=KeyDown, 1=KeyUp, 2=Versione sx del tasto, 4=Versione dx del tasto)
        public ushort Reserved;                                                                //---
        public ushort VirtualKey;                                                              //KeyCode compatibile con il messaggio
        public int    Message;                                                                 //Tipo di messaggio
        public int    ExtraInformation;                                                        //Informazioni addizionali del dispositivo che ha generato l'evento
    }

    public enum RawInputType                                                                   //Tipologie di dispositivo per RawInput
    {
        Mouse = 0,
        Keyboard = 1,
        HID = 2
    }

    enum RawInputCommand                                                                       //Tipologie di comando per ottenimento dati su evento RawInput
    {
        Input = 0x10000003,
        Header = 0x10000005
    }
    #endregion
}
