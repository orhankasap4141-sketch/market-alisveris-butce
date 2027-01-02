using System;
using System.Windows.Forms;
using MarketAlisverisButce.BLL;
using MarketAlisverisButce.DAL;



namespace MarketAlisverisButce.UI
{
    public partial class AnaForm : Form
    {
        private readonly CuzdanServisi _cuzdan = new CuzdanServisi(new CuzdanDeposu());
        private readonly BildirimServisi _bildirim;
        private DateTime _sonBildirimGunu = DateTime.MinValue;
        private static readonly TimeSpan BildirimSaati = new TimeSpan(20, 0, 0);

        public AnaForm()
        {
            InitializeComponent();
            _bildirim = new BildirimServisi(new HarcamaDeposu(), _cuzdan);
            Activated += (_, _) => OzetiYenile();
            Shown += (_, _) =>
            {
                if (_cuzdan.AktifCuzdan() == null)
                    new CuzdanForm().ShowDialog();
                OzetiYenile();
            };
        }

        private void OzetiYenile()
        {
            lblOzet.Text = $"Kalan bütçe: {_cuzdan.KalanButce():N2} TL";
        }

        private void BildirimGonder()
        {
            var (baslik, metin) = _bildirim.MesajHazirla();
            notifyIcon1.Visible = true;
            notifyIcon1.ShowBalloonTip(5000, baslik, metin, ToolTipIcon.Info);
        }

        private void btnCuzdan_Click(object sender, EventArgs e) => new CuzdanForm().ShowDialog();
        private void btnListe_Click(object sender, EventArgs e) => new ListeForm().ShowDialog();
        private void btnHarcama_Click(object sender, EventArgs e) => new HarcamaForm().ShowDialog();
        private void btnBildirimTest_Click(object sender, EventArgs e) => BildirimGonder();

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (DateTime.Now.TimeOfDay >= BildirimSaati && _sonBildirimGunu.Date != DateTime.Today)
            {
                _sonBildirimGunu = DateTime.Today;
                BildirimGonder();
            }
        }
    }
}

