using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using PacManGame.Models;
using PacManGame.Services;

namespace PacManGame.Controls
{
    /// <summary>
    /// Рулетка кейса: лента случайных скинов, остановка точно на выбранном индексе.
    /// Результат гарантированно совпадает с карточкой под стрелкой.
    /// </summary>
    public class CaseRouletteControl : Control
    {
        private const int CardWidth = 110;
        private const int CardHeight = 110;
        private const int CardGap = 10;
        private const int SpinDurationMs = 5500;
        private const int SlowDownStartMs = 3500;

        private readonly List<SkinInfo> _strip = new List<SkinInfo>();
        private readonly SkinRepository _skinRepo = new SkinRepository();
        private readonly Random _rng = new Random();

        private double _offset;
        private double _speed;
        private double _maxSpeed;
        private Stopwatch _watch;
        private bool _spinning;
        private int _targetIndex;
        private SkinInfo _resultSkin;

        /// <summary>Событие: рулетка остановилась на скине под стрелкой.</summary>
        public event Action<SkinInfo> SpinFinished;

        /// <summary>Создаёт элемент управления рулетки.</summary>
        public CaseRouletteControl()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw, true);
            BackColor = Color.FromArgb(12, 12, 18);
        }

        /// <summary>Запускает вращение рулетки и сама выбирает результат.</summary>
        public void StartSpin()
        {
            if (_spinning) return;

            BuildStrip();
            _offset = 0;
            _speed = 0;
            _maxSpeed = 2400.0;
            _spinning = true;

            _watch = Stopwatch.StartNew();

            var timer = new Timer();
            timer.Interval = 16;
            timer.Tick += (s, e) =>
            {
                if (!_spinning)
                {
                    timer.Stop();
                    timer.Dispose();
                    return;
                }

                UpdateSpin();
                Invalidate();
            };
            timer.Start();
        }

        private void BuildStrip()
        {
            _strip.Clear();

            var pool = new List<SkinInfo>();
            foreach (var s in _skinRepo.GetAll())
            {
                if (s.Id == "verity") continue; // базовый не выпадает
                pool.Add(s);
            }

            if (pool.Count == 0)
                pool.Add(_skinRepo.GetById("verity"));

            const int totalCards = 60;

            // Сначала лента из случайных карточек
            for (int i = 0; i < totalCards; i++)
                _strip.Add(pool[_rng.Next(pool.Count)]);

            // Выбираем, какой скин должен выпасть (с учётом веса)
            SkinInfo final = _skinRepo.RollCase(_rng);

            // Ставим финальный скин в индекс, который окажется под стрелкой
            _targetIndex = 45;
            _strip[_targetIndex] = final;
            _resultSkin = final;
        }

        private void UpdateSpin()
        {
            double t = _watch.Elapsed.TotalMilliseconds;

            if (t < SlowDownStartMs)
            {
                _speed = Math.Min(_maxSpeed, _speed + 150 * 0.016);
            }
            else
            {
                double remain = SpinDurationMs - SlowDownStartMs;
                double p = Math.Min(1.0, (t - SlowDownStartMs) / remain);
                double ease = 1.0 - p * p;
                _speed = Math.Max(0, _maxSpeed * ease);
            }

            _offset += _speed * 0.016;

            if (t >= SpinDurationMs)
            {
                float step = CardWidth + CardGap;

                // Центр контрола (стрелка) в координатах ленты
                double pointerX = _offset + Width / 2.0;

                // Находим карточку, центр которой ближе всего к стрелке
                int bestIndex = 0;
                double bestDist = double.MaxValue;
                for (int i = 0; i < _strip.Count; i++)
                {
                    double cardCenter = i * step + CardWidth / 2.0;
                    double dist = Math.Abs(cardCenter - pointerX);
                    if (dist < bestDist)
                    {
                        bestDist = dist;
                        bestIndex = i;
                    }
                }

                // Подгоняем _offset так, чтобы именно bestIndex оказался ровно под стрелкой
                double cardCenterFinal = bestIndex * step + CardWidth / 2.0;
                _offset = cardCenterFinal - Width / 2.0;

                _resultSkin = _strip[bestIndex];

                _spinning = false;
                Invalidate();

                var handler = SpinFinished;
                if (handler != null) handler(_resultSkin);
            }
        }

        /// <summary>Отрисовка рулетки.</summary>
        /// <param name="e">Аргументы Paint.</param>
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.FromArgb(12, 12, 18));

            if (_strip.Count == 0) return;

            float y = (Height - CardHeight) / 2f;

            for (int i = 0; i < _strip.Count; i++)
            {
                float x = (float)(i * (CardWidth + CardGap) - _offset);
                if (x + CardWidth < -20 || x > Width + 20) continue;

                DrawCard(g, x, y, _strip[i]);
            }

            using (var leftFade = new LinearGradientBrush(
                new Rectangle(0, 0, 160, Height),
                Color.FromArgb(210, 12, 12, 18),
                Color.FromArgb(0, 12, 12, 18),
                LinearGradientMode.Horizontal))
            {
                leftFade.WrapMode = WrapMode.TileFlipXY;
                g.FillRectangle(leftFade, 0, 0, 160, Height);
            }

            using (var rightFade = new LinearGradientBrush(
                new Rectangle(Width - 160, 0, 160, Height),
                Color.FromArgb(0, 12, 12, 18),
                Color.FromArgb(210, 12, 12, 18),
                LinearGradientMode.Horizontal))
            {
                rightFade.WrapMode = WrapMode.TileFlipXY;
                g.FillRectangle(rightFade, Width - 160, 0, 160, Height);
            }

            DrawCenterMarker(g);
        }

        private void DrawCard(Graphics g, float x, float y, SkinInfo skin)
        {
            var rect = new RectangleF(x, y, CardWidth, CardHeight);

            using (var shadow = new SolidBrush(Color.FromArgb(80, 0, 0, 0)))
                g.FillRectangle(shadow, x + 3, y + 4, CardWidth, CardHeight);

            using (var b = new SolidBrush(Color.FromArgb(24, 28, 46)))
                g.FillRectangle(b, rect);

            Color rarityColor;
            switch (skin.Rarity)
            {
                case "Редкий": rarityColor = Color.DodgerBlue; break;
                case "Эпический": rarityColor = Color.MediumOrchid; break;
                case "Легендарный": rarityColor = Color.Gold; break;
                default: rarityColor = Color.Gray; break;
            }

            using (var pen = new Pen(rarityColor, 2f))
                g.DrawRectangle(pen, x, y, CardWidth, CardHeight);

            using (var b = new SolidBrush(rarityColor))
                g.FillRectangle(b, x, y + CardHeight - 6, CardWidth, 6);

            float cx = x + CardWidth / 2f;
            float cy = y + CardHeight / 2f - 8f;
            float r = CardWidth * 0.28f;
            SkinRenderer.Draw(g, skin.Id, cx, cy, r, Direction.Right, 0.35);

            using (var textBrush = new SolidBrush(Color.White))
            using (var sf = new StringFormat { Alignment = StringAlignment.Center })
            {
                g.DrawString(skin.Name, new Font("Segoe UI", 8.5f, FontStyle.Bold),
                    textBrush, new RectangleF(x, y + CardHeight - 26, CardWidth, 20), sf);
            }
        }

        private void DrawCenterMarker(Graphics g)
        {
            int cx = Width / 2;

            using (var pen = new Pen(Color.Yellow, 3f))
            {
                g.DrawLine(pen, cx, 0, cx, 14);
                g.DrawLine(pen, cx, Height - 14, cx, Height);
            }

            using (var b = new SolidBrush(Color.Yellow))
            {
                g.FillPolygon(b, new[]
                {
                    new Point(cx - 8, 0), new Point(cx + 8, 0), new Point(cx, 12)
                });
                g.FillPolygon(b, new[]
                {
                    new Point(cx - 8, Height), new Point(cx + 8, Height), new Point(cx, Height - 12)
                });
            }
        }
    }
}