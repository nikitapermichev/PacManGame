using System;
using System.Collections.Generic;
using PacManGame.Models;

namespace PacManGame.Services
{
    /// <summary>
    /// Репозиторий скинов Пакмана и логика кейса.
    /// </summary>
    public class SkinRepository
    {
        private readonly List<SkinInfo> _skins;

        /// <summary>Создаёт репозиторий со скинами.</summary>
        public SkinRepository()
        {
            _skins = new List<SkinInfo>
            {
                new SkinInfo { Id = "classic", Name = "Классический", Rarity = "Стандарт",
                    Description = "Обычный жёлтый Пакман.", DropWeight = 0 },
                new SkinInfo { Id = "verity", Name = "Верити", Rarity = "Редкий",
                    Description = "Холодный разум и аналитический взгляд.", DropWeight = 30 },
                new SkinInfo { Id = "kawaii", Name = "Каваити", Rarity = "Редкий",
                    Description = "Милаш с румянцем и бантиком.", DropWeight = 30 },
                new SkinInfo { Id = "maymay", Name = "Мей Мейти", Rarity = "Эпический",
                    Description = "Фиолетовый модник в кепке.", DropWeight = 20 },
                new SkinInfo { Id = "tolstyti", Name = "Толстити", Rarity = "Эпический",
                    Description = "Очень широкий и очень голодный.", DropWeight = 15 },
                new SkinInfo { Id = "cruelty", Name = "Жестокости", Rarity = "Легендарный",
                    Description = "Багровый монстр с острыми зубами.", DropWeight = 5 }
            };
        }

        /// <summary>Возвращает все скины.</summary>
        /// <returns>Список скинов.</returns>
        public List<SkinInfo> GetAll() { return _skins; }

        /// <summary>Находит скин по идентификатору.</summary>
        /// <param name="id">Идентификатор скина.</param>
        /// <returns>Скин или первый по умолчанию.</returns>
        public SkinInfo GetById(string id)
        {
            if (!string.IsNullOrEmpty(id))
                foreach (SkinInfo s in _skins)
                    if (s.Id == id) return s;
            return _skins[0];
        }

        /// <summary>Крутит кейс и возвращает случайный скин.</summary>
        /// <param name="rng">Генератор случайных чисел.</param>
        /// <returns>Выпавший скин.</returns>
        public SkinInfo RollCase(Random rng)
        {
            if (rng == null) rng = new Random();
            int totalWeight = 0;
            var pool = new List<SkinInfo>();
            foreach (SkinInfo s in _skins)
            {
                if (s.Id == "classic") continue;
                if (s.DropWeight > 0) { pool.Add(s); totalWeight += s.DropWeight; }
            }
            if (pool.Count == 0) return _skins[0];
            int roll = rng.Next(0, totalWeight);
            int acc = 0;
            foreach (SkinInfo s in pool)
            {
                acc += s.DropWeight;
                if (roll < acc) return s;
            }
            return pool[pool.Count - 1];
        }
    }
}