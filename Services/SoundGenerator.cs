using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace PacManGame.Services
{
    /// <summary>
    /// Генератор встроенных WAV-файлов (звуки синтезируются программно).
    /// </summary>
    public static class SoundGenerator
    {
        private const int SampleRate = 22050;

        /// <summary>Создаёт WAV-файлы в папке, если их нет.</summary>
        /// <param name="soundsDir">Папка звуков.</param>
        public static void EnsureSoundsExist(string soundsDir)
        {
            if (string.IsNullOrWhiteSpace(soundsDir)) return;
            Directory.CreateDirectory(soundsDir);

            string bgmChill = Path.Combine(soundsDir, "bgm_chill.wav");
            if (!File.Exists(bgmChill))
            {
                short[] samples = BuildChillBgm();
                WriteWav(bgmChill, samples);
                string bgmLegacy = Path.Combine(soundsDir, "bgm.wav");
                if (!File.Exists(bgmLegacy)) WriteWav(bgmLegacy, samples);
            }

            //CreateIfMissing(Path.Combine(soundsDir, "siren.wav"), BuildSiren);
            CreateIfMissing(Path.Combine(soundsDir, "eat.wav"), BuildEat);
            CreateIfMissing(Path.Combine(soundsDir, "powerup.wav"), BuildPowerUp);
            CreateIfMissing(Path.Combine(soundsDir, "eat_ghost.wav"), BuildEatGhost);
            CreateIfMissing(Path.Combine(soundsDir, "win.wav"), BuildWin);
            CreateIfMissing(Path.Combine(soundsDir, "lose.wav"), BuildLose);
        }

        private static void CreateIfMissing(string path, Func<short[]> generator)
        {
            if (File.Exists(path)) return;
            WriteWav(path, generator());
        }

        private static short[] BuildChillBgm()
        {
            const double barDuration = 3.0;
            const int bars = 8;
            int totalSamples = (int)(SampleRate * barDuration * bars);
            float[] buffer = new float[totalSamples];

            double[] bassNotes = { 110.00, 87.31, 130.81, 98.00 };
            double[][] padChords =
            {
                new double[] { 220.00, 261.63, 329.63, 392.00 },
                new double[] { 174.61, 220.00, 261.63, 329.63 },
                new double[] { 261.63, 329.63, 392.00, 493.88 },
                new double[] { 196.00, 246.94, 293.66, 392.00 }
            };
            double[][] arpPatterns =
            {
                new double[] { 440.00, 659.25, 523.25, 783.99, 659.25, 523.25, 440.00, 659.25 },
                new double[] { 349.23, 523.25, 440.00, 659.25, 523.25, 440.00, 349.23, 523.25 },
                new double[] { 392.00, 659.25, 523.25, 783.99, 659.25, 523.25, 392.00, 659.25 },
                new double[] { 392.00, 587.33, 493.88, 783.99, 587.33, 493.88, 392.00, 587.33 }
            };

            for (int bar = 0; bar < bars; bar++)
            {
                int chordIndex = bar % 4;
                int barStart = (int)(bar * barDuration * SampleRate);

                AddBassNote(buffer, barStart, bassNotes[chordIndex], barDuration * 0.85, 0.22);
                foreach (double freq in padChords[chordIndex])
                    AddPadNote(buffer, barStart, freq, barDuration, 0.08);

                double eighth = barDuration / 8.0;
                for (int i = 0; i < 8; i++)
                {
                    if (bar >= 4 && (i == 3 || i == 7)) continue;
                    int noteStart = barStart + (int)(i * eighth * SampleRate);
                    AddArpNote(buffer, noteStart, arpPatterns[chordIndex][i], eighth * 1.8, 0.13);
                }
            }

            ApplyLowPass(buffer, 0.28f);
            ApplyLowPass(buffer, 0.28f);
            ApplyEdgeFade(buffer, 0.04, 0.08);
            return NormalizeToShort(buffer, 0.42f);
        }

        private static void AddBassNote(float[] buffer, int start, double freq, double duration, double amp)
        {
            int count = (int)(SampleRate * duration);
            int maxLen = Math.Min(count, buffer.Length - start);
            if (maxLen <= 0) return;
            for (int i = 0; i < maxLen; i++)
            {
                double t = (double)i / SampleRate;
                double env = SoftEnvelope(t, duration, 0.04, 0.25);
                double val = Math.Sin(2.0 * Math.PI * freq * t) * amp * env;
                val += Math.Sin(2.0 * Math.PI * freq * 2.0 * t) * amp * 0.18 * env;
                buffer[start + i] += (float)val;
            }
        }

        private static void AddPadNote(float[] buffer, int start, double freq, double duration, double amp)
        {
            int count = (int)(SampleRate * duration);
            int maxLen = Math.Min(count, buffer.Length - start);
            if (maxLen <= 0) return;
            double detune = 0.35;
            for (int i = 0; i < maxLen; i++)
            {
                double t = (double)i / SampleRate;
                double env = SoftEnvelope(t, duration, 0.35, 0.6);
                double v1 = Math.Sin(2.0 * Math.PI * (freq - detune) * t);
                double v2 = Math.Sin(2.0 * Math.PI * (freq + detune) * t);
                buffer[start + i] += (float)((v1 + v2) * 0.5 * amp * env);
            }
        }

        private static void AddArpNote(float[] buffer, int start, double freq, double duration, double amp)
        {
            int count = (int)(SampleRate * duration);
            int maxLen = Math.Min(count, buffer.Length - start);
            if (maxLen <= 0) return;
            for (int i = 0; i < maxLen; i++)
            {
                double t = (double)i / SampleRate;
                double s = Math.Sin(2.0 * Math.PI * freq * t);
                if (s > 1.0) s = 1.0; if (s < -1.0) s = -1.0;
                double tri = 2.0 / Math.PI * Math.Asin(s);
                double attack = Math.Min(1.0, t / 0.008);
                double decay = Math.Exp(-3.5 * t / duration);
                buffer[start + i] += (float)(tri * amp * attack * decay);
            }
        }

        private static double SoftEnvelope(double t, double total, double attack, double release)
        {
            if (t < 0) return 0;
            if (t < attack) return t / attack;
            if (t > total - release) return Math.Max(0, (total - t) / release);
            return 1.0;
        }

        private static void ApplyLowPass(float[] buffer, float alpha)
        {
            if (buffer.Length == 0) return;
            float y = buffer[0];
            for (int i = 1; i < buffer.Length; i++) { y += alpha * (buffer[i] - y); buffer[i] = y; }
        }

        private static void ApplyEdgeFade(float[] buffer, double fadeInSec, double fadeOutSec)
        {
            int fadeIn = Math.Min((int)(fadeInSec * SampleRate), buffer.Length / 2);
            for (int i = 0; i < fadeIn; i++) buffer[i] *= (float)i / fadeIn;
            int fadeOut = Math.Min((int)(fadeOutSec * SampleRate), buffer.Length / 2);
            for (int i = 0; i < fadeOut; i++) { int idx = buffer.Length - 1 - i; buffer[idx] *= (float)i / fadeOut; }
        }

        private static short[] NormalizeToShort(float[] buffer, float targetPeak)
        {
            for (int i = 0; i < buffer.Length; i++)
                if (float.IsNaN(buffer[i]) || float.IsInfinity(buffer[i])) buffer[i] = 0f;
            float max = 0.0001f;
            for (int i = 0; i < buffer.Length; i++) { float abs = Math.Abs(buffer[i]); if (abs > max) max = abs; }
            float scale = targetPeak / max;
            short[] result = new short[buffer.Length];
            for (int i = 0; i < buffer.Length; i++)
            {
                float v = buffer[i] * scale;
                if (v > 1f) v = 1f; if (v < -1f) v = -1f;
                result[i] = (short)(v * short.MaxValue);
            }
            return result;
        }

        private static short[] BuildSiren()
        {
            var result = new List<short>();
            int steps = 60; double duration = 1.6;
            for (int i = 0; i < steps; i++)
            {
                double t = (double)i / steps;
                double freq = 420 + 220 * Math.Abs(Math.Sin(t * Math.PI * 4));
                AppendSine(result, freq, duration / steps, 0.16);
            }
            return result.ToArray();
        }

        private static short[] BuildEat()
        {
            var r = new List<short>();
            AppendTriangle(r, 880, 0.06, 0.22);
            AppendTriangle(r, 1100, 0.04, 0.18);
            return r.ToArray();
        }

        private static short[] BuildPowerUp()
        {
            var r = new List<short>();
            AppendTriangle(r, 440, 0.08, 0.22);
            AppendTriangle(r, 554, 0.08, 0.22);
            AppendTriangle(r, 659, 0.08, 0.22);
            AppendTriangle(r, 880, 0.16, 0.26);
            return r.ToArray();
        }

        private static short[] BuildEatGhost()
        {
            var r = new List<short>();
            AppendTriangle(r, 600, 0.05, 0.22);
            AppendTriangle(r, 800, 0.05, 0.22);
            AppendTriangle(r, 1000, 0.05, 0.22);
            AppendTriangle(r, 1300, 0.12, 0.26);
            return r.ToArray();
        }

        private static short[] BuildWin()
        {
            var r = new List<short>();
            AppendTriangle(r, 523, 0.12, 0.24);
            AppendTriangle(r, 659, 0.12, 0.24);
            AppendTriangle(r, 784, 0.12, 0.24);
            AppendTriangle(r, 1046, 0.35, 0.28);
            return r.ToArray();
        }

        private static short[] BuildLose()
        {
            var r = new List<short>();
            AppendTriangle(r, 392, 0.18, 0.24);
            AppendTriangle(r, 330, 0.18, 0.24);
            AppendTriangle(r, 262, 0.18, 0.24);
            AppendTriangle(r, 196, 0.4, 0.28);
            return r.ToArray();
        }

        private static void AppendSine(List<short> list, double freq, double duration, double amplitude)
        {
            int count = (int)(SampleRate * duration);
            for (int i = 0; i < count; i++)
            {
                double env = FadeEnvelope(i, count);
                double val = Math.Sin(2.0 * Math.PI * freq * i / SampleRate) * amplitude * env;
                list.Add((short)(val * short.MaxValue));
            }
        }

        private static void AppendTriangle(List<short> list, double freq, double duration, double amplitude)
        {
            int count = (int)(SampleRate * duration);
            for (int i = 0; i < count; i++)
            {
                double t = (double)i / SampleRate;
                double env = FadeEnvelope(i, count);
                double s = Math.Sin(2.0 * Math.PI * freq * t);
                if (s > 1.0) s = 1.0; if (s < -1.0) s = -1.0;
                double tri = 2.0 / Math.PI * Math.Asin(s);
                list.Add((short)(tri * amplitude * env * short.MaxValue));
            }
        }

        private static double FadeEnvelope(int index, int total)
        {
            int fade = Math.Max(1, total / 10);
            if (index < fade) return (double)index / fade;
            if (index > total - fade) return (double)(total - index) / fade;
            return 1.0;
        }

        private static void WriteWav(string path, short[] samples)
        {
            using (var fs = new FileStream(path, FileMode.Create, FileAccess.Write))
            using (var bw = new BinaryWriter(fs, Encoding.ASCII))
            {
                int dataSize = samples.Length * 2;
                bw.Write(Encoding.ASCII.GetBytes("RIFF"));
                bw.Write(36 + dataSize);
                bw.Write(Encoding.ASCII.GetBytes("WAVE"));
                bw.Write(Encoding.ASCII.GetBytes("fmt "));
                bw.Write(16);
                bw.Write((short)1); bw.Write((short)1);
                bw.Write(SampleRate); bw.Write(SampleRate * 2);
                bw.Write((short)2); bw.Write((short)16);
                bw.Write(Encoding.ASCII.GetBytes("data"));
                bw.Write(dataSize);
                foreach (short s in samples) bw.Write(s);
            }
        }
    }
}