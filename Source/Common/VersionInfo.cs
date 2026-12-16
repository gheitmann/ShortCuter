using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace My.Common
{
    internal partial class VersionInfo : Form                                                 //Form di visualizzazione informazioni sulla versione
    {
        #region Dati
        static VersionInfo myVersionInfo;                                                     //Istanza form di visualizzazione versione                                                
        const double MovingOpacity = 0.6;                                                     //Opacità durante lo spostamento della form
        private bool mouseSel = false;                                                        //Selezione form con mouse attiva
        private int eXSel = 0;                                                                //Memorizzazione coordinata X di pick del mouse (per spostamento form)
        private int eYSel = 0;                                                                //Memorizzazione coordinata Y di pick del mouse (per spostamento form)
        #endregion

        #region Costruttore
        public VersionInfo()
        {
            InitializeComponent();
        }
        #endregion

        #region Metodi Pubblici
        public static void ShowInfo(Image logo, string comment, string forumURL, string wikiURL)
        {                                                                                     //Visualizzazione informazioni sulla versione
            myVersionInfo = new VersionInfo();
            myVersionInfo.logoPictureBox.Image = logo;                                        //--> logo applicazione
            GraphTools.RoundEdges(myVersionInfo, 75, 50);                                     //--> arrotondamento spigoli form

            myVersionInfo.versionLabel.Text     = ExecutingAssembly.Version;
            myVersionInfo.fileLabel.Text        = ExecutingAssembly.File;
            myVersionInfo.titleLabel.Text       = ExecutingAssembly.Title;
            myVersionInfo.descriptionLabel.Text = ExecutingAssembly.Description;
            myVersionInfo.authorLabel.Text      = ExecutingAssembly.Author;
            myVersionInfo.buildDateLabel.Text   = ExecutingAssembly.BuildDate;

            if (comment.Length > 0)                                                           //Eventuale visualizzazione commento
            {
                myVersionInfo.commentLabel.Visible= true;
                myVersionInfo.commentLabel.Text = comment;
            }

            if (forumURL.Length > 0)                                                          //Eventuale visualizzazione link forum
            {
                myVersionInfo.internetPictureBox.Visible = true;
                myVersionInfo.forumLinkLabel.Visible = true;
                myVersionInfo.forumLinkLabel.Links.Add(0, myVersionInfo.forumLinkLabel.Text.Length, forumURL);
                if (wikiURL.Length > 0)                                                       //Eventuale visualizzazione link documentazione
                {
                    myVersionInfo.wikiLinkLabel.Visible = true;
                    myVersionInfo.wikiLinkLabel.Links.Add(0, myVersionInfo.wikiLinkLabel.Text.Length, wikiURL);
                }
            }

            myVersionInfo.ShowDialog();                                                       //--> visualizzazione form
        }
        #endregion

        #region Consumazione Eventi
        #region Eventi Form
        private void VersionInfo_Paint(object sender, PaintEventArgs e)
        {
            Graphics mGraphics = e.Graphics;
            Rectangle mArea = new Rectangle(0, 0, this.Width, this.Height);
            LinearGradientBrush mLGB = new LinearGradientBrush(mArea, Color.FromArgb(96, 155, 173), Color.FromArgb(245, 251, 251), LinearGradientMode.ForwardDiagonal);
            mGraphics.FillRectangle(mLGB, mArea);
            
            Rectangle r = new Rectangle(-1, -1, this.Width + 1, 36);
            mLGB = new LinearGradientBrush(r, Color.Navy, Color.MediumTurquoise, LinearGradientMode.ForwardDiagonal);
            GraphicsPath gp = new GraphicsPath();
            gp.AddLine(r.X, r.Y, r.X + r.Width, r.Y);
            gp.AddArc(r.X + r.Width - 40, r.Y + r.Height - 20, 40, 20, 0, 90);
            gp.AddArc(r.X, r.Y + r.Height - 20, 40, 20, 90, 90);         
            mGraphics.FillPath(mLGB, gp);

            if (this.internetPictureBox.Visible)
            {
                Pen p = new Pen(Color.DarkBlue);
                mGraphics.DrawLine(p, 12, 275, 442, 275);
                p.Dispose();
            }
        }
        private void VersionInfo_MouseDown(object sender, MouseEventArgs e)
        {
            mouseSel = true;
            eXSel = e.X;
            eYSel = e.Y;
            this.Opacity = MovingOpacity;
        }
        private void VersionInfo_MouseMove(object sender, MouseEventArgs e)
        {
            if (mouseSel)
            {
                this.Left -= (eXSel - e.X);
                this.Top  -= (eYSel - e.Y);
            }
        }
        private void VersionInfo_MouseUp(object sender, MouseEventArgs e)
        {
            mouseSel = false;
            this.Opacity = 1;
        }
        #endregion
        #region Eventi Visita Links
        private void forumLinkLabel_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Process.Start(e.Link.LinkData.ToString());
            e.Link.Visited = true;
        }
        private void wikiLinkLabel_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Process.Start(e.Link.LinkData.ToString());
            e.Link.Visited = true;
        }
        #endregion
        private void okPictureBox_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        #endregion
    }
}
