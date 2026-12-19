using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using PacManGame.Models;

namespace PacManGame.Services
{
    /// <summary>
    /// Отрисовка Пакмана в стиле скинов.
    /// </summary>
    public static class SkinRenderer
    {
        /// <summary>Рисует Пакмана с указанным скином.</summary>
        /// <param name="g">Контекст.</param>
        /// <param name="skinId">Идентификатор скина.</param>
        /// <param name="cx">Центр X.</param>
        /// <param name="cy">Центр Y.</param>
        /// <param name="r">Радиус.</param>
        /// <param name="direction">Направление.</param>
        /// <param name="elapsedSeconds">Время.</param>
        public static void Draw(Graphics g, string skinId, float cx, float cy, float r,
            Direction direction, double elapsedSeconds)
        {
            if (string.IsNullOrEmpty(skinId)) skinId = "verity";
            if (skinId == "classic") skinId = "verity";

            GraphicsState state = g.Save();
            try
            {
                g.TranslateTransform(cx, cy);

                switch (skinId)
                {
                    case "kawaii": DrawKawaii(g, r); break;
                    case "maymay": DrawMaymay(g, r); break;
                    case "cruelty": DrawCruelty(g, r); break;
                    case "tolstyti": DrawTolstyti(g, r); break;
                    default: DrawVerity(g, r, direction, elapsedSeconds); break;
                }
            }
            finally
            {
                g.Restore(state);
            }
        }

        // ---------- Тень ----------
        private static void DrawShadow(Graphics g, float r, float sx = 2.5f, float sy = 3f)
        {
            using (var shadow = new SolidBrush(Color.FromArgb(70, 0, 0, 0)))
                g.FillEllipse(shadow, -r + sx, -r + sy, r * 2, r * 2);
        }

        private static void DrawGloss(Graphics g, float r)
        {
            using (var b = new SolidBrush(Color.FromArgb(100, 255, 255, 255)))
            {
                g.FillEllipse(b, -r * 0.55f, -r * 0.70f, r * 0.55f, r * 0.34f);
                g.FillEllipse(b, -r * 0.22f, -r * 0.85f, r * 0.22f, r * 0.14f);
            }
        }

        // ---------- Верити (классический жёлтый) ----------
        // ---------- Верити (классический жёлтый) ----------
        private static void DrawVerity(Graphics g, float r, Direction direction, double elapsed)
        {
            DrawShadow(g, r);

            // Целый круг (без вырезанного сектора)
            using (var b = new SolidBrush(Color.FromArgb(255, 230, 0)))
                g.FillEllipse(b, -r, -r, r * 2, r * 2);

            // Контур
            using (var pen = new Pen(Color.FromArgb(180, 140, 0), Math.Max(1.6f, r * 0.11f)))
                g.DrawEllipse(pen, -r, -r, r * 2, r * 2);

            DrawGloss(g, r);

            // Глазки
            float eyeY = -r * 0.18f;
            using (var eye = new SolidBrush(Color.FromArgb(25, 25, 25)))
            {
                g.FillEllipse(eye, -r * 0.30f, eyeY, r * 0.13f, r * 0.22f);
                g.FillEllipse(eye, r * 0.17f, eyeY, r * 0.13f, r * 0.22f);
            }

            // Улыбка (только дуга, без выреза)
            using (var smile = new Pen(Color.FromArgb(35, 35, 35), Math.Max(2f, r * 0.13f)))
            {
                smile.StartCap = LineCap.Round;
                smile.EndCap = LineCap.Round;
                g.DrawArc(smile, -r * 0.55f, -r * 0.05f, r * 1.10f, r * 0.85f, 25, 130);
            }
        }

        // ---------- Каваити (розовый милаш) ----------
        private static void DrawKawaii(Graphics g, float r)
        {
            DrawShadow(g, r);

            using (var b = new SolidBrush(Color.FromArgb(255, 170, 210)))
                g.FillEllipse(b, -r, -r, r * 2, r * 2);

            using (var pen = new Pen(Color.FromArgb(210, 110, 160), Math.Max(1.6f, r * 0.11f)))
                g.DrawEllipse(pen, -r, -r, r * 2, r * 2);

            DrawGloss(g, r);

            // Большие глаза
            float eyeY = -r * 0.10f;
            float eyeW = r * 0.62f, eyeH = r * 0.75f;
            float leftX = -r * 0.60f, rightX = r * 0.60f - eyeW;

            using (var white = new SolidBrush(Color.White))
            using (var dark = new SolidBrush(Color.FromArgb(60, 30, 40)))
            using (var pupil = new SolidBrush(Color.FromArgb(20, 10, 15)))
            using (var glint = new SolidBrush(Color.White))
            {
                g.FillEllipse(white, leftX, eyeY, eyeW, eyeH);
                g.FillEllipse(white, rightX, eyeY, eyeW, eyeH);

                g.FillEllipse(dark, leftX + eyeW * 0.12f, eyeY + eyeH * 0.12f, eyeW * 0.78f, eyeH * 0.78f);
                g.FillEllipse(dark, rightX + eyeW * 0.10f, eyeY + eyeH * 0.12f, eyeW * 0.78f, eyeH * 0.78f);

                g.FillEllipse(pupil, leftX + eyeW * 0.30f, eyeY + eyeH * 0.30f, eyeW * 0.40f, eyeH * 0.40f);
                g.FillEllipse(pupil, rightX + eyeW * 0.30f, eyeY + eyeH * 0.30f, eyeW * 0.40f, eyeH * 0.40f);

                g.FillEllipse(glint, leftX + eyeW * 0.34f, eyeY + eyeH * 0.30f, eyeW * 0.18f, eyeH * 0.18f);
                g.FillEllipse(glint, rightX + eyeW * 0.34f, eyeY + eyeH * 0.30f, eyeW * 0.18f, eyeH * 0.18f);
            }

            // Румянец
            using (var blush = new SolidBrush(Color.FromArgb(90, 255, 80, 130)))
            {
                g.FillEllipse(blush, -r * 0.75f, r * 0.25f, r * 0.35f, r * 0.18f);
                g.FillEllipse(blush, r * 0.40f, r * 0.25f, r * 0.35f, r * 0.18f);
            }

            // Рот
            using (var mouth = new Pen(Color.FromArgb(180, 60, 100), Math.Max(1.4f, r * 0.09f)))
                g.DrawArc(mouth, -r * 0.20f, r * 0.35f, r * 0.40f, r * 0.22f, 20, 140);
        }

        // ---------- Мей Мейти (серый котёнок) ----------
        private static void DrawMaymay(Graphics g, float r)
        {
            DrawShadow(g, r);

            // Ушки
            using (var fur = new SolidBrush(Color.FromArgb(210, 210, 220)))
            using (var inner = new SolidBrush(Color.FromArgb(245, 210, 220)))
            {
                g.FillPolygon(fur, new[]
                {
                    new PointF(-r * 0.55f, -r * 0.80f),
                    new PointF(-r * 0.30f, -r * 1.05f),
                    new PointF(-r * 0.10f, -r * 0.70f)
                });
                g.FillPolygon(fur, new[]
                {
                    new PointF(r * 0.10f, -r * 0.70f),
                    new PointF(r * 0.30f, -r * 1.05f),
                    new PointF(r * 0.55f, -r * 0.80f)
                });

                g.FillPolygon(inner, new[]
                {
                    new PointF(-r * 0.42f, -r * 0.82f),
                    new PointF(-r * 0.28f, -r * 0.95f),
                    new PointF(-r * 0.18f, -r * 0.75f)
                });
                g.FillPolygon(inner, new[]
                {
                    new PointF(r * 0.18f, -r * 0.75f),
                    new PointF(r * 0.28f, -r * 0.95f),
                    new PointF(r * 0.42f, -r * 0.82f)
                });
            }

            // Морда
            using (var fur = new SolidBrush(Color.FromArgb(210, 210, 220)))
                g.FillEllipse(fur, -r, -r * 0.85f, r * 2, r * 1.85f);

            using (var pen = new Pen(Color.FromArgb(130, 130, 150), Math.Max(1.4f, r * 0.09f)))
                g.DrawEllipse(pen, -r, -r * 0.85f, r * 2, r * 1.85f);

            DrawGloss(g, r * 0.85f);

            // Пятнышки на лбу
            using (var spots = new SolidBrush(Color.FromArgb(160, 150, 160)))
            {
                g.FillEllipse(spots, -r * 0.30f, -r * 0.45f, r * 0.10f, r * 0.10f);
                g.FillEllipse(spots, -r * 0.10f, -r * 0.55f, r * 0.09f, r * 0.09f);
                g.FillEllipse(spots, r * 0.08f, -r * 0.48f, r * 0.10f, r * 0.10f);
                g.FillEllipse(spots, -r * 0.20f, -r * 0.30f, r * 0.08f, r * 0.08f);
                g.FillEllipse(spots, r * 0.15f, -r * 0.33f, r * 0.09f, r * 0.09f);
            }

            // Глаза (чёрные, овальные)
            using (var eye = new SolidBrush(Color.FromArgb(20, 20, 25)))
            using (var glint = new SolidBrush(Color.White))
            {
                g.FillEllipse(eye, -r * 0.55f, -r * 0.10f, r * 0.35f, r * 0.28f);
                g.FillEllipse(eye, r * 0.20f, -r * 0.10f, r * 0.35f, r * 0.28f);

                g.FillEllipse(glint, -r * 0.47f, -r * 0.05f, r * 0.08f, r * 0.08f);
                g.FillEllipse(glint, r * 0.28f, -r * 0.05f, r * 0.08f, r * 0.08f);
            }

            // Носик
            using (var nose = new SolidBrush(Color.FromArgb(90, 70, 80)))
                g.FillEllipse(nose, -r * 0.07f, r * 0.18f, r * 0.14f, r * 0.10f);

            // Рот
            using (var mouth = new Pen(Color.FromArgb(80, 70, 80), Math.Max(1.2f, r * 0.07f)))
            {
                g.DrawArc(mouth, -r * 0.25f, r * 0.20f, r * 0.20f, r * 0.18f, 10, 160);
                g.DrawArc(mouth, r * 0.05f, r * 0.20f, r * 0.20f, r * 0.18f, 10, 160);
            }

            // Лапка внизу
            using (var paw = new SolidBrush(Color.FromArgb(240, 240, 245)))
            {
                g.FillEllipse(paw, r * 0.10f, r * 0.45f, r * 0.85f, r * 0.55f);
            }
            using (var pad = new SolidBrush(Color.FromArgb(40, 40, 50)))
            {
                g.FillEllipse(pad, r * 0.40f, r * 0.65f, r * 0.28f, r * 0.20f);
                g.FillEllipse(pad, r * 0.25f, r * 0.55f, r * 0.10f, r * 0.10f);
                g.FillEllipse(pad, r * 0.43f, r * 0.50f, r * 0.10f, r * 0.10f);
                g.FillEllipse(pad, r * 0.60f, r * 0.50f, r * 0.10f, r * 0.10f);
                g.FillEllipse(pad, r * 0.75f, r * 0.58f, r * 0.10f, r * 0.10f);
            }
        }

        // ---------- Жестокости (красный с зубастой улыбкой) ----------
        private static void DrawCruelty(Graphics g, float r)
        {
            DrawShadow(g, r);

            using (var b = new SolidBrush(Color.FromArgb(230, 30, 30)))
                g.FillEllipse(b, -r, -r, r * 2, r * 2);

            using (var pen = new Pen(Color.FromArgb(120, 10, 10), Math.Max(1.6f, r * 0.11f)))
                g.DrawEllipse(pen, -r, -r, r * 2, r * 2);

            DrawGloss(g, r);

            // Глаза
            using (var eye = new SolidBrush(Color.FromArgb(25, 10, 10)))
            {
                g.FillEllipse(eye, -r * 0.35f, -r * 0.32f, r * 0.12f, r * 0.24f);
                g.FillEllipse(eye, r * 0.22f, -r * 0.32f, r * 0.12f, r * 0.24f);
            }

            // Широкая улыбка с зубами
            RectangleF mouthRect = new RectangleF(-r * 0.70f, r * 0.05f, r * 1.40f, r * 0.85f);
            using (var mouthPath = new GraphicsPath())
            {
                mouthPath.AddArc(mouthRect, 15, 150);
                mouthPath.CloseFigure();

                using (var mouthBrush = new SolidBrush(Color.FromArgb(40, 10, 10)))
                    g.FillPath(mouthBrush, mouthPath);

                // Белые зубы
                using (var teeth = new SolidBrush(Color.White))
                {
                    g.FillRectangle(teeth, -r * 0.62f, r * 0.15f, r * 0.55f, r * 0.10f);
                    g.FillRectangle(teeth, r * 0.07f, r * 0.15f, r * 0.55f, r * 0.10f);
                }

                using (var lip = new Pen(Color.FromArgb(20, 10, 10), Math.Max(1.4f, r * 0.08f)))
                    g.DrawPath(lip, mouthPath);
            }
        }

        // ---------- Толстити (огромный жёлтый) ----------
        private static void DrawTolstyti(Graphics g, float r)
        {
            DrawShadow(g, r * 1.05f, 3f, 4f);

            // Нижнее «тело» (толстые щёки)
            using (var body = new SolidBrush(Color.FromArgb(245, 215, 70)))
                g.FillEllipse(body, -r * 1.15f, -r * 0.15f, r * 2.30f, r * 1.45f);

            using (var outline = new Pen(Color.FromArgb(160, 130, 20), Math.Max(1.6f, r * 0.10f)))
                g.DrawEllipse(outline, -r * 1.15f, -r * 0.15f, r * 2.30f, r * 1.45f);

            // Верхняя голова
            using (var head = new SolidBrush(Color.FromArgb(255, 230, 90)))
                g.FillEllipse(head, -r * 0.80f, -r * 1.05f, r * 1.60f, r * 1.30f);

            using (var outline = new Pen(Color.FromArgb(180, 140, 0), Math.Max(1.6f, r * 0.10f)))
                g.DrawEllipse(outline, -r * 0.80f, -r * 1.05f, r * 1.60f, r * 1.30f);

            DrawGloss(g, r * 0.75f);

            // Глазки
            using (var eye = new SolidBrush(Color.FromArgb(30, 25, 10)))
            {
                g.FillEllipse(eye, -r * 0.22f, -r * 0.55f, r * 0.09f, r * 0.16f);
                g.FillEllipse(eye, r * 0.13f, -r * 0.55f, r * 0.09f, r * 0.16f);
            }

            // Широкая улыбка с зубами
            using (var mouth = new SolidBrush(Color.FromArgb(40, 25, 15)))
                g.FillPie(mouth, -r * 0.45f, -r * 0.30f, r * 0.90f, r * 0.55f, 0, 180);

            using (var teeth = new SolidBrush(Color.FromArgb(255, 250, 220)))
                g.FillRectangle(teeth, -r * 0.40f, -r * 0.30f, r * 0.80f, r * 0.08f);

            // Тёмная линия между щеками
            using (var line = new Pen(Color.FromArgb(180, 140, 20), Math.Max(1.4f, r * 0.08f)))
                g.DrawArc(line, -r * 0.70f, -r * 0.10f, r * 1.40f, r * 0.55f, 10, 160);
        }
    }
}