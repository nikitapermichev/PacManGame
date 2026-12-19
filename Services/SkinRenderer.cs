using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using PacManGame.Models;

namespace PacManGame.Services
{
    /// <summary>
    /// Отрисовка Пакмана в зависимости от скина.
    /// </summary>
    public static class SkinRenderer
    {
        /// <summary>Рисует Пакмана с указанным скином.</summary>
        /// <param name="g">Графический контекст.</param>
        /// <param name="skinId">Идентификатор скина.</param>
        /// <param name="cx">Центр X.</param>
        /// <param name="cy">Центр Y.</param>
        /// <param name="r">Радиус.</param>
        /// <param name="direction">Направление.</param>
        /// <param name="elapsedSeconds">Время для анимации рта.</param>
        public static void Draw(Graphics g, string skinId, float cx, float cy, float r,
            Direction direction, double elapsedSeconds)
        {
            if (string.IsNullOrEmpty(skinId)) skinId = "classic";

            float mouth = 5f + 30f * (float)Math.Abs(Math.Sin(elapsedSeconds * 10.0));

            float centerAngle;
            switch (direction)
            {
                case Direction.Right: centerAngle = 0f; break;
                case Direction.Down: centerAngle = 90f; break;
                case Direction.Left: centerAngle = 180f; break;
                case Direction.Up: centerAngle = 270f; break;
                default: centerAngle = 0f; break;
            }

            GraphicsState state = g.Save();
            try
            {
                g.TranslateTransform(cx, cy);
                if (skinId == "tolstyti") g.ScaleTransform(1.3f, 1.0f);

                DrawBody(g, skinId, r, centerAngle, mouth);
                DrawFaceDetails(g, skinId, r, centerAngle);
            }
            finally
            {
                g.Restore(state);
            }
        }

        private static void DrawBody(Graphics g, string skinId, float r, float centerAngle, float mouth)
        {
            Color mainColor = Color.FromArgb(255, 230, 0);
            Color highlightColor = Color.FromArgb(90, 255, 255, 255);

            switch (skinId)
            {
                case "verity": mainColor = Color.FromArgb(0, 200, 255); highlightColor = Color.FromArgb(120, 220, 255, 255); break;
                case "cruelty": mainColor = Color.FromArgb(180, 20, 30); highlightColor = Color.FromArgb(80, 255, 120, 120); break;
                case "maymay": mainColor = Color.FromArgb(170, 50, 255); highlightColor = Color.FromArgb(100, 230, 180, 255); break;
                case "kawaii": mainColor = Color.FromArgb(255, 130, 190); highlightColor = Color.FromArgb(120, 255, 230, 240); break;
                case "tolstyti": mainColor = Color.FromArgb(80, 190, 60); highlightColor = Color.FromArgb(90, 200, 255, 180); break;
            }

            using (var shadow = new SolidBrush(Color.FromArgb(60, 0, 0, 0)))
                g.FillEllipse(shadow, -r + 2, -r + 2, r * 2, r * 2);

            float startAngle = centerAngle + mouth;
            float sweepAngle = 360f - mouth * 2f;

            if (skinId == "cruelty")
            {
                using (var brush = new SolidBrush(mainColor))
                    g.FillEllipse(brush, -r, -r, r * 2, r * 2);

                using (var dark = new SolidBrush(Color.FromArgb(40, 0, 0)))
                {
                    double a1 = (centerAngle - 25) * Math.PI / 180.0;
                    double a2 = (centerAngle + 25) * Math.PI / 180.0;
                    float x1 = (float)(Math.Cos(a1) * r), y1 = (float)(Math.Sin(a1) * r);
                    float x2 = (float)(Math.Cos(a2) * r), y2 = (float)(Math.Sin(a2) * r);
                    g.FillPolygon(dark, new[]
                    {
                        new PointF(0, 0),
                        new PointF(x1, y1),
                        new PointF(x1 * 0.6f, y1 * 0.6f + r * 0.18f),
                        new PointF(x2 * 0.6f, y2 * 0.6f - r * 0.18f),
                        new PointF(x2, y2)
                    });
                }
            }
            else
            {
                using (var brush = new SolidBrush(mainColor))
                    g.FillPie(brush, -r, -r, r * 2, r * 2, startAngle, sweepAngle);
            }

            using (var highlight = new SolidBrush(highlightColor))
                g.FillEllipse(highlight, -r * 0.5f, -r * 0.6f, r * 0.5f, r * 0.4f);
        }

        private static void DrawFaceDetails(Graphics g, string skinId, float r, float centerAngle)
        {
            double eyeAngle = (centerAngle - 90.0) * Math.PI / 180.0;
            float ex = (float)Math.Cos(eyeAngle) * r * 0.35f;
            float ey = (float)Math.Sin(eyeAngle) * r * 0.35f;

            switch (skinId)
            {
                case "classic":
                    using (var brush = new SolidBrush(Color.Black))
                        g.FillEllipse(brush, ex - 2, ey - 2, 4, 4);
                    break;

                case "verity":
                    using (var frame = new Pen(Color.White, 2f))
                    using (var lens = new SolidBrush(Color.FromArgb(80, 255, 255, 255)))
                    {
                        g.FillEllipse(lens, ex - 6, ey - 5, 10, 8);
                        g.DrawEllipse(frame, ex - 6, ey - 5, 10, 8);
                    }
                    using (var pupil = new SolidBrush(Color.DarkBlue))
                        g.FillEllipse(pupil, ex - 2, ey - 2, 4, 4);
                    break;

                case "cruelty":
                    using (var brush = new SolidBrush(Color.Yellow))
                        g.FillEllipse(brush, ex - 3, ey - 3, 6, 5);
                    using (var pen = new Pen(Color.Black, 2f))
                        g.DrawLine(pen, ex - 5, ey - 5, ex + 5, ey - 2);
                    break;

                case "maymay":
                    using (var cap = new SolidBrush(Color.FromArgb(255, 220, 40)))
                    {
                        g.FillPie(cap, -r * 0.65f, -r * 1.15f, r * 1.3f, r * 0.9f, 180, 180);
                        g.FillRectangle(cap, -r * 0.65f, -r * 0.75f, r * 1.3f, r * 0.18f);
                    }
                    DrawStar(g, ex, ey, 5, Color.Yellow);
                    break;

                case "kawaii":
                    using (var bow = new SolidBrush(Color.DeepPink))
                    {
                        g.FillEllipse(bow, -r * 0.5f, -r * 1.05f, r * 0.45f, r * 0.3f);
                        g.FillEllipse(bow, -r * 0.05f, -r * 1.05f, r * 0.45f, r * 0.3f);
                    }
                    using (var blush = new SolidBrush(Color.FromArgb(140, 255, 60, 120)))
                    {
                        g.FillEllipse(blush, -r * 0.65f, r * 0.1f, r * 0.35f, r * 0.2f);
                        g.FillEllipse(blush, r * 0.3f, r * 0.1f, r * 0.35f, r * 0.2f);
                    }
                    using (var white = new SolidBrush(Color.White))
                    using (var black = new SolidBrush(Color.Black))
                    {
                        g.FillEllipse(white, ex - 4, ey - 4, 8, 8);
                        g.FillEllipse(black, ex - 2, ey - 2, 5, 5);
                        g.FillEllipse(white, ex - 1, ey - 2, 2, 2);
                    }
                    break;

                case "tolstyti":
                    using (var doubleChin = new Pen(Color.FromArgb(80, 0, 60, 0), 2f))
                        g.DrawArc(doubleChin, -r * 0.6f, r * 0.2f, r * 1.2f, r * 0.5f, 20, 140);
                    using (var brush = new SolidBrush(Color.Black))
                        g.FillEllipse(brush, ex - 2, ey - 2, 4, 4);
                    break;
            }
        }

        private static void DrawStar(Graphics g, float cx, float cy, float r, Color color)
        {
            PointF[] pts = new PointF[10];
            for (int i = 0; i < 10; i++)
            {
                double angle = Math.PI / 5 * i - Math.PI / 2;
                float rad = (i % 2 == 0) ? r : r * 0.45f;
                pts[i] = new PointF(cx + (float)Math.Cos(angle) * rad, cy + (float)Math.Sin(angle) * rad);
            }
            using (var brush = new SolidBrush(color))
                g.FillPolygon(brush, pts);
        }
    }
}