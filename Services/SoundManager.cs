using System;
using System.Diagnostics;
using System.IO;
using System.Media;
using System.Windows.Media;
using PacManGame.Models;

namespace PacManGame.Services
{
    /// <summary>
    /// Гибридный менеджер звука:
    /// BGM и сирена через WPF MediaPlayer, эффекты через SoundPlayer.
    /// </summary>
    public class SoundManager : IDisposable
    {
        private readonly string _soundsDir;
        private readonly MediaPlayer _bgm = new MediaPlayer();
        private readonly MediaPlayer _siren = new MediaPlayer();

        private readonly SoundPlayer _eat = new SoundPlayer();
        private readonly SoundPlayer _powerup = new SoundPlayer();
        private readonly SoundPlayer _eatGhost = new SoundPlayer();
        private readonly SoundPlayer _win = new SoundPlayer();
        private readonly SoundPlayer _lose = new SoundPlayer();

        private double _masterVolume = 0.5;
        private bool _sirenActive;
        private bool _disposed;

        /// <summary>Полный путь к папке со звуками.</summary>
        public string SoundsDirectory { get { return _soundsDir; } }

        /// <summary>Создаёт менеджер звука.</summary>
        /// <param name="volumePercent">Громкость (0–100).</param>
        public SoundManager(int volumePercent)
        {
            _soundsDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Sounds");
            try { SoundGenerator.EnsureSoundsExist(_soundsDir); }
            catch (Exception ex) { Debug.WriteLine("[SoundManager] EnsureSoundsExist: " + ex); }

            _bgm.MediaEnded += (s, e) => { _bgm.Position = TimeSpan.Zero; _bgm.Play(); };
            _siren.MediaEnded += (s, e) => { _siren.Position = TimeSpan.Zero; _siren.Play(); };

            LoadMediaPlayer(_bgm, "bgm_chill.wav");
            LoadMediaPlayer(_siren, "siren.wav");

            LoadSoundPlayer(_eat, "eat.wav");
            LoadSoundPlayer(_powerup, "powerup.wav");
            LoadSoundPlayer(_eatGhost, "eat_ghost.wav");
            LoadSoundPlayer(_win, "win.wav");
            LoadSoundPlayer(_lose, "lose.wav");

            SetVolume(volumePercent);
        }

        private void LoadMediaPlayer(MediaPlayer player, string fileName)
        {
            string path = Path.Combine(_soundsDir, fileName);
            if (!File.Exists(path)) return;
            try { player.Open(new Uri(Path.GetFullPath(path))); }
            catch (Exception ex) { Debug.WriteLine("[SoundManager] Open " + fileName + ": " + ex.Message); }
        }

        private void LoadSoundPlayer(SoundPlayer player, string fileName)
        {
            string path = Path.Combine(_soundsDir, fileName);
            if (!File.Exists(path)) return;
            try { player.SoundLocation = path; player.Load(); }
            catch (Exception ex) { Debug.WriteLine("[SoundManager] Load " + fileName + ": " + ex.Message); }
        }

        /// <summary>Устанавливает общую громкость.</summary>
        /// <param name="volumePercent">Громкость (0–100).</param>
        public void SetVolume(int volumePercent)
        {
            if (volumePercent < 0) volumePercent = 0;
            if (volumePercent > 100) volumePercent = 100;
            _masterVolume = volumePercent / 100.0;
            _bgm.Volume = _masterVolume * 0.7;
            _siren.Volume = _masterVolume * 0.5;
        }

        /// <summary>Запускает фоновую музыку.</summary>
        public void StartBackgroundMusic()
        {
            if (_disposed) return;
            try { _bgm.Position = TimeSpan.Zero; _bgm.Play(); }
            catch (Exception ex) { Debug.WriteLine("[SoundManager] BGM: " + ex.Message); }
        }

        /// <summary>Останавливает фоновую музыку.</summary>
        public void StopBackgroundMusic()
        {
            try { _bgm.Stop(); } catch { }
        }

        /// <summary>Включает/выключает сирену.</summary>
        /// <param name="active">Активна ли сирена.</param>
        public void SetSirenActive(bool active)
        {
            if (_disposed) return;
            if (_sirenActive == active) return;
            _sirenActive = active;
            try
            {
                if (active) { _siren.Position = TimeSpan.Zero; _siren.Play(); }
                else _siren.Stop();
            }
            catch (Exception ex) { Debug.WriteLine("[SoundManager] Siren: " + ex.Message); }
        }

        /// <summary>Проигрывает эффект.</summary>
        /// <param name="sound">Тип звука.</param>
        public void PlayEffect(GameSound sound)
        {
            if (_disposed || _masterVolume <= 0.001) return;
            try
            {
                switch (sound)
                {
                    case GameSound.Pellet: _eat.Play(); break;
                    case GameSound.PowerPellet: _powerup.Play(); break;
                    case GameSound.GhostEaten: _eatGhost.Play(); break;
                    case GameSound.Victory: _win.Play(); break;
                    case GameSound.GameOver: _lose.Play(); break;
                    case GameSound.LifeLost: _powerup.Play(); break;
                }
            }
            catch (Exception ex) { Debug.WriteLine("[SoundManager] Effect: " + ex.Message); }
        }

        /// <summary>Останавливает все звуки.</summary>
        public void StopAll()
        {
            try
            {
                _bgm.Stop(); _siren.Stop(); _eat.Stop(); _powerup.Stop();
                _eatGhost.Stop(); _win.Stop(); _lose.Stop();
            }
            catch { }
        }

        /// <summary>Освобождает ресурсы.</summary>
        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            StopAll();
            _bgm.Close(); _siren.Close();
            _eat.Dispose(); _powerup.Dispose(); _eatGhost.Dispose();
            _win.Dispose(); _lose.Dispose();
        }
    }
}