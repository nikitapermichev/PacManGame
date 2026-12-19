using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using PacManGame.Models;
using PacManGame.Services;

namespace PacManGame
{
    /// <summary>
    /// Форма инвентаря: просмотр открытых скинов и выбор активного.
    /// </summary>
    public partial class InventoryForm : Form
    {
        private readonly SaveService _saveService = new SaveService();
        private readonly SkinRepository _skinRepo = new SkinRepository();

        private GameProgress _progress;
        private readonly List<SkinInfo> _availableSkins = new List<SkinInfo>();
        private SkinInfo _selectedSkin;

        /// <summary>Конструктор инвентаря.</summary>
        public InventoryForm()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            _progress = _saveService.LoadProgress("progress");

            var unique = new List<string>();
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            if (_progress.UnlockedSkins != null)
            {
                foreach (string id in _progress.UnlockedSkins)
                {
                    if (string.IsNullOrWhiteSpace(id)) continue;
                    string trimmed = id.Trim();
                    if (trimmed.Equals("classic", StringComparison.OrdinalIgnoreCase))
                        trimmed = "verity";

                    if (seen.Add(trimmed))
                        unique.Add(trimmed);
                }
            }

            if (!seen.Contains("verity"))
            {
                unique.Insert(0, "verity");
                seen.Add("verity");
            }

            _progress.UnlockedSkins = unique;

            if (string.IsNullOrEmpty(_progress.SelectedSkinId) ||
                _progress.SelectedSkinId == "classic" ||
                !_progress.UnlockedSkins.Contains(_progress.SelectedSkinId))
            {
                _progress.SelectedSkinId = "verity";
            }

            _availableSkins.Clear();
            lstSkins.Items.Clear();

            foreach (string id in _progress.UnlockedSkins)
            {
                SkinInfo info = _skinRepo.GetById(id);
                _availableSkins.Add(info);
                lstSkins.Items.Add(info);
            }

            if (lstSkins.Items.Count > 0)
            {
                int idx = 0;
                for (int i = 0; i < _availableSkins.Count; i++)
                    if (_availableSkins[i].Id == _progress.SelectedSkinId) { idx = i; break; }
                lstSkins.SelectedIndex = idx;
            }
        
        }

        private void lstSkins_SelectedIndexChanged(object sender, EventArgs e)
        {
            int idx = lstSkins.SelectedIndex;
            if (idx < 0 || idx >= _availableSkins.Count) return;

            _selectedSkin = _availableSkins[idx];

            string equipped = (_progress.SelectedSkinId == _selectedSkin.Id) ? " [ВЫБРАН]" : "";
            lblInfo.Text = string.Format(
                "{0}{1}\r\n\r\nРедкость: {2}\r\n\r\n{3}",
                _selectedSkin.Name, equipped, _selectedSkin.Rarity, _selectedSkin.Description);

            picPreview.Invalidate();
        }

        private void picPreview_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.Black);

            if (_selectedSkin == null) return;

            float cx = picPreview.ClientSize.Width / 2f;
            float cy = picPreview.ClientSize.Height / 2f;
            float r = Math.Min(cx, cy) - 18f;

            SkinRenderer.Draw(g, _selectedSkin.Id, cx, cy, r, Direction.Right, 0.35);
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            if (_selectedSkin == null) return;

            _progress.SelectedSkinId = _selectedSkin.Id;
            _saveService.SaveProgress(_progress, "progress");

            MessageBox.Show(this,
                string.Format("Скин «{0}» выбран!", _selectedSkin.Name),
                "Инвентарь", MessageBoxButtons.OK, MessageBoxIcon.Information);

            lstSkins_SelectedIndexChanged(sender, e);
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void InventoryForm_Load(object sender, EventArgs e)
        {

        }
    }
}