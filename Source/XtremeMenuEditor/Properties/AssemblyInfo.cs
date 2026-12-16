using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
#if DLL_TYPE
using MediaPortal.Common.Utils;
#endif

// Le informazioni generali relative a un assembly sono controllate dal seguente 
// set di attributi. Per modificare le informazioni associate a un assembly
// occorre quindi modificare i valori di questi attributi.
[assembly: AssemblyTitle("Xtreme Menu Editor")]
[assembly: AssemblyDescription("BasicHome Custom Menu Editor for Xtreme Skin")]
[assembly: AssemblyConfiguration("")]
[assembly: AssemblyCompany("nicsergio")]
[assembly: AssemblyProduct("Xtreme Menu Editor")]
[assembly: AssemblyCopyright("---")]
[assembly: AssemblyTrademark("---")]
[assembly: AssemblyCulture("")]

// Se si imposta ComVisible su false, i tipi in questo assembly non saranno visibili 
// ai componenti COM. Se è necessario accedere a un tipo in questo assembly da 
// COM, impostare su true l'attributo ComVisible per tale tipo.
[assembly: ComVisible(false)]

// Se il progetto viene esposto a COM, il GUID che segue verrà utilizzato per creare l'ID della libreria dei tipi
[assembly: Guid("f73c74f4-a654-460f-bd7d-15e5eb31a6aa")]

// Le informazioni sulla versione di un assembly sono costituite dai seguenti quattro valori:
//
//      Numero di versione principale
//      Numero di versione secondario 
//      Numero build
//      Revisione
//
// È possibile specificare tutti i valori oppure impostare valori predefiniti per i numeri relativi alla revisione e alla build 
// utilizzando l'asterisco (*) come descritto di seguito:
// [assembly: AssemblyVersion("1.0.*")]
[assembly: AssemblyVersion("1.0.1.0")]
[assembly: AssemblyFileVersion("1.0.1.0")]

#if DLL_TYPE
//Importante per la compatibilità con MediaPortal (se usato come PlugIn - dll)
[assembly: CompatibleVersion("1.1.6.27644")]
#endif