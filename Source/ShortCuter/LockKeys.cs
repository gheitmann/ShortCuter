using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace ShortCuter
{
    internal static class LockKeys                                                             //Classe per modifica stato blocco maiuscole/numeri
    {
        #region Costanti
        const int KEYEVENTF_EXTENDEDKEY = 0x1;                                                 //Da impostare come flag per far precedere il codice per la scansione HW dal byte 0xE0 (tasti estesi)
        const int KEYEVENTF_KEYUP = 0x2;                                                       //Da impostare come flag per ottenere l'azione di rilascio del tasto
        const int VK_NUMLOCK = 0x90;                                                           //Codice VirtualKey di NumLock
        const int HK_NUMLOCK = 0x45;                                                           //Codice HardwareKey di NumLock (per scansione HW -> bScan)
        const int VK_CAPITAL = 0x14;                                                           //Codice VirtualKey di CapsLock
        const int SC_CAPITAL = 0x3A;                                                           //Codice HardwareKey di CapsLock (per scansione HW -> bScan)

        public enum LockKeyActions                                                             //Tipologie di azioni di modica stato
        {
            [Description("Force OFF")]  Off  = 0,                                              //--> reset blocco
            [Description("Force ON")]   On   = 1,                                              //--> forzatura blocco
            [Description("Not Change")] None = 2                                               //--> nessuna modifica (stato invariato)
        }
        #endregion

        #region Metodi Pubblici
        public static bool ChangeCapsLock(LockKeyActions forcing)                              //Richiesta di modifica stato CapsLock
        {
            if ((Control.IsKeyLocked(Keys.CapsLock) & forcing == LockKeyActions.Off) ||
               (!Control.IsKeyLocked(Keys.CapsLock) & forcing == LockKeyActions.On))           //Se richiesta una variazione di stato
            {
                ChangeCapsLock();                                                              //--> modifica stato CapsLock
                return true;                                                                   //--> stato CapsLock modificato
            }
            else
                return false;                                                                  //--> stato CapsLock non modificato
        }
        public static void ChangeCapsLock()                                                    //Modifica stato CapsLock (ON/OFF)
        {
            keybd_event(VK_CAPITAL, SC_CAPITAL, 0,               (UIntPtr)0);                  //--> simulazione pressione del tasto CapsLock
            keybd_event(VK_CAPITAL, SC_CAPITAL, KEYEVENTF_KEYUP, (UIntPtr)0);                  //--> simulazione rilascio del tasto CapsLock
        }
        public static bool ChangeNumLock(LockKeyActions forcing)                               //Richesta di modifica stato NumLock
        {
            if ((Control.IsKeyLocked(Keys.NumLock) & forcing == LockKeyActions.Off) ||
               (!Control.IsKeyLocked(Keys.NumLock) & forcing == LockKeyActions.On))            //Se richiesta una variazione di stato
            {
                ChangeNumLock();                                                               //--> modifica stato NumLock
                return true;                                                                   //--> stato NumLock modificato
            }
            else
                return false;                                                                  //--> stato NumLock non modificato
        }
        public static void ChangeNumLock()                                                     //Modifica stato NumLock (ON/OFF)
        {
            keybd_event(VK_NUMLOCK, HK_NUMLOCK, KEYEVENTF_EXTENDEDKEY, (UIntPtr)0);            //--> simulazione pressione del tasto NumLock
            keybd_event(VK_NUMLOCK, HK_NUMLOCK, KEYEVENTF_EXTENDEDKEY | KEYEVENTF_KEYUP,
                                                                       (UIntPtr)0);            //--> simulazione rilascio del tasto NumLock
        }
        #endregion

        #region Importazione DLL
        //Simulazione eventi di tastiera
        [DllImport("user32.dll")]
        static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, UIntPtr dwExtraInfo);
        #endregion
    }
}
