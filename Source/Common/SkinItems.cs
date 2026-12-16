using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;

namespace My.Common
{
    internal partial class SkinItems : UserControl                                             //Controllo utente per visualizzazione elementi della skin
    {
        #region Dati
        private static ImageList skinLinksImgs = new ImageList();                              //Lista immagini per i link della skin (visualizzazione a treeview)
        public enum SkinItemsType                                                              //Tipologie di elementi della skin
        {
            Links = 0,                                                                         //--> link predefiniti
            Files = 1                                                                          //--> file
        }
        #endregion

        #region Costruttore
        public SkinItems()
        {
            InitializeComponent();
        }
        static SkinItems()
        {
            //Lettura nomi delle immagini per il treeview dei link della skin incapsulate nell'eseguibile              
            var resNames = Assembly.GetExecutingAssembly().GetManifestResourceNames().Where(name => name.Contains(".Resources.Images.TreeViewIcons."));
            
            skinLinksImgs.ImageSize = new Size(24, 24);
            skinLinksImgs.ColorDepth = ColorDepth.Depth32Bit;
            foreach (string resName in resNames)                                               //Iterazione di caricamento immagini per treeview link della skin
            {
                try
                {
                    //Chiave: nome immagine senza percorso
                    string resKey = resName.Remove(0, resName.LastIndexOf("TreeViewIcons.") + "TreeViewIcons.".Length);
                    //Aggiunta dell'immagine
                    skinLinksImgs.Images.Add(resKey, Image.FromStream(Assembly.GetExecutingAssembly().GetManifestResourceStream(resName)));
                }
                catch { }
            }
        }
        #endregion

        #region Metodi Pubblici
        internal void Populate(List<MediaPortalSkin.SkinFile> skinFiles,
                               List<MediaPortalSkin.SkinLink> skinLinks,
                               bool selectFirst, bool collapseTreeView)                        //Popolamento del controllo
        {
            skinFilesListBox.DataSource = skinFiles;

            int i = 0;
            skinLinksTreeView.Nodes.Clear();
            skinLinksTreeView.ImageList = skinLinksImgs;                                       //--> aggancio a lista immagini per treeview
            TreeNode node = new TreeNode();
            foreach (MediaPortalSkin.SkinLink skLink in skinLinks)                             //Iterazione di popolazione treeview
            {
                if (skLink.IsFather)                                                           //--> nodo padre
                    node = skinLinksTreeView.Nodes.Add(i.ToString(), skLink.ToString(), skLink.IconList, skLink.IconList);
                else                                                                           //--> nodo figlio
                    node.Nodes.Add(i.ToString(), skLink.ToString(), skLink.IconList, skLink.IconList);
                i++;                                                                           //La chiave (Name) dei nodi corrisponde all'indice della lista _skinLinks
            }
            
            if (collapseTreeView)
                skinLinksTreeView.CollapseAll();                                               //--> nodi collassati
            else
                skinLinksTreeView.ExpandAll();                                                 //--> nodi espansi

            skinFilesListBox.SelectedIndex = (selectFirst ? 0 : -1);                           //--> eventuale selezione primo elemento della lista
            if (selectFirst)
                skinLinksTreeView.SelectedNode = skinLinksTreeView.Nodes[0];                   //--> eventuale selezione primo elemento del treeview
        }
        public new void Focus()                                                                //Distribuzione del fuoco tra treeview link e lista file
        {
            if (itemsTabControl.SelectedIndex == (int)SkinItemsType.Links)
                skinLinksTreeView.Focus();
            else
                skinFilesListBox.Focus();
        }
        #endregion
       
        #region Consumazione Eventi
        private void SkinItemsControl_SizeChanged(object sender, EventArgs e)
        {
            itemsTabControl.Size   = this.Size;
            skinLinksTreeView.Size = new Size(this.Size.Width - 12, this.Size.Height - 35);
            skinFilesListBox.Size  = new Size(this.Size.Width - 12, this.Size.Height - 35);
        }
        private void itemsTabControl_SelectedIndexChanged(object sender, EventArgs e)
        {
            Focus();
        }
        private void itemsTabControl_Click(object sender, EventArgs e)
        {
            Focus();
        }
        private void skinFilesListBox_Enter(object sender, EventArgs e)
        {
            if (Enter != null)
                Enter(sender, e);                                                              //--> pubblicazione evento
        }
        private void skinFilesListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (SelectedIndexChanged != null)
                SelectedIndexChanged(sender, e);                                               //--> pubblicazione evento
        }
        private void skinFilesListBox_DoubleClick(object sender, EventArgs e)
        {
            if (DoubleClick != null)
                DoubleClick(sender, e);                                                        //--> pubblicazione evento
        }
        private void skinLinksTreeView_Enter(object sender, EventArgs e)
        {
            if (Enter != null)
                Enter(sender, e);                                                              //--> pubblicazione evento
        }
        private void skinLinksTreeView_AfterSelect(object sender, TreeViewEventArgs e)
        {
            if (SelectedIndexChanged != null)
                SelectedIndexChanged(sender, e);                                               //--> pubblicazione evento
        } 
        private void skinLinksTreeView_DoubleClick(object sender, EventArgs e)
        {
            if (DoubleClick != null)
                DoubleClick(sender, e);                                                        //--> pubblicazione evento
        }
        #endregion

        #region Eventi
        public new event EventHandler Enter;                                                   //Evento di ricezione del fuoco
        public new event EventHandler DoubleClick;                                             //Evento di doppio click su un elemento
        public event     EventHandler SelectedIndexChanged;                                    //Evento di modifica indice elemento selezionato
        #endregion

        #region Proprietà
        public SkinItemsType SelectedTab { get { return (SkinItemsType)itemsTabControl.SelectedIndex; } set { itemsTabControl.SelectedIndex = (int)value; } }
        public new Color BackColor       { get { return skinFilesListBox.BackColor; }                   set { if (skinFilesListBox.BackColor != value) { skinFilesListBox.BackColor = value; skinLinksTreeView.BackColor = value; } } }
        public new bool Focused          { get { return (skinFilesListBox.Focused | skinLinksTreeView.Focused | itemsTabControl.Focused); } }
        public int SelectedIndex
        {
            get
            {
                if (itemsTabControl.SelectedIndex == (int)SkinItemsType.Links)
                    return (skinLinksTreeView.SelectedNode != null) ? Convert.ToInt32(skinLinksTreeView.SelectedNode.Name) : -1;
                else
                    return skinFilesListBox.SelectedIndex;
            }
            set
            {
                if (itemsTabControl.SelectedIndex == (int)SkinItemsType.Links)
                {
                    try
                    {
                        //Indice nodo selezionato TreeView --> corrispondente a chiave)
                        skinLinksTreeView.SelectedNode = ((value >= 0) ? skinLinksTreeView.Nodes.Find(value.ToString(), true)[0] : null);
                    }
                    catch
                    {
                        skinLinksTreeView.SelectedNode = null;                                 //--> in caso di errore: nessun nodo selezionato
                    }
                }
                else
                    skinFilesListBox.SelectedIndex = value;                                    //--> selezione eventuale file corrispondente a WindowID
            }
        }
        #endregion
    }
}
