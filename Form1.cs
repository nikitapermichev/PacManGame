using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PacManGame.Services;

namespace PacManGame
{
    /// <summary>
    /// Главное меню игры Pac-Man.
    /// </summary>
    public partial class Form1 : Form
    {
        private readonly SaveService _saveService = new SaveService();

        /// <summary>
        /// Конструктор главного меню.
        /// </summary>
        public Form1()
        {
            InitializeComponent();
            RefreshContinueButton();
        }
        private void RefreshContinueButton()
        {
            try
            {
                var progress = _saveService.LoadProgress("progress");
                bool hasProgress =
                    progress.Score > 0 ||
                    progress.CurrentLevelIndex > 0 ||
                    progress.Lives < 3;

                btnContinue.Enabled = hasProgress;

                lblProgress.Text = hasProgress
                    ? string.Format(
                        "Сохранение: уровень {0}, счёт {1}, жизней {2}",
                        progress.CurrentLevelIndex + 1, progress.Score, progress.Lives)
                    : "Сохранений нет";
            }
            catch (Exception ex)
            {
                btnContinue.Enabled = false;
                lblProgress.Text = "Ошибка загрузки сохранения: " + ex.Message;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        /// <summary>Обработчик кнопки «Новая игра».</summary>
        private void btnNewGame_Click(object sender, EventArgs e)
        {
            using (var form = new LevelSelectForm())
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    MessageBox.Show(this,
                        string.Format("Выбран уровень: {0}.\nЗапуск игры", form.SelectedLevelName),
                        "Новая игра", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RefreshContinueButton();
                }
                
            }
        }
        /// <summary>Обработчик кнопки «Продолжить».</summary>
        private void btnContinue_Click(object sender, EventArgs e)
        {
            try
            {
                var progress = _saveService.LoadProgress("progress");
                MessageBox.Show(this,
                    string.Format("Продолжение: уровень {0}, счёт {1}, жизней {2}.",
                        progress.CurrentLevelIndex + 1, progress.Score, progress.Lives),
                    "Продолжить", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Ошибка загрузки: " + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        /// <summary>Обработчик кнопки «Настройки».</summary>
        private void btnSettings_Click(object sender, EventArgs e)
        {
            using (var form = new SettingsForm())
            {
                form.ShowDialog(this);
            }
        }

        /// <summary>Обработчик кнопки «Выход».</summary>
        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}




        

       
        

        
        

        

        