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

        /// <summary>Создаёт репозиторий.</summary>
        public SkinRepository()
        {
            _skins = new List<SkinInfo>
            {
                new SkinInfo
                {
                    Id = "verity",
                    Name = "Верити",
                    Rarity = "Стандарт",
                    Description = "Классический жёлтый Пакман с улыбкой.",
                    DropWeight = 0
                },
                new SkinInfo
                {
                    Id = "kawaii",
                    Name = "Каваити",
                    Rarity = "Редкий",
                    Description = "Розовый милаш с огромными глазами и румянцем.",
                    DropWeight = 30
                },
                new SkinInfo
                {
                    Id = "maymay",
                    Name = "Мей Мейти",
                    Rarity = "Эпический",
                    Description = "Серый кото-пак с пятнистой мордочкой и лапкой.",
                    DropWeight = 20
                },
                new SkinInfo
                {
                    Id = "cruelty",
                    Name = "Жестокости",
                    Rarity = "Легендарный",
                    Description = "Красный монстр с широкой зубастой улыбкой.",
                    DropWeight = 5
                },
                new SkinInfo
                {
                    Id = "tolstyti",
                    Name = "Толстити",
                    Rarity = "Эпический",
                    Description = "Огромный жёлтый голодный Пакман.",
                    DropWeight = 15
                }
            };
        }

        /// <summary>Все скины.</summary>
        /// <returns>Список скинов.</returns>
        public List<SkinInfo> GetAll() { return _skins; }

        /// <summary>Скин по идентификатору (с миграцией classic → verity).</summary>
        /// <param name="id">Идентификатор скина.</param>
        /// <returns>Скин или Верити по умолчанию.</returns>
        public SkinInfo GetById(string id)
        {
            if (!string.IsNullOrEmpty(id))
            {
                if (id == "classic") id = "verity";
                foreach (SkinInfo s in _skins)
                    if (string.Equals(s.Id, id, StringComparison.OrdinalIgnoreCase))
                        return s;
            }
            return _skins[0];
        }

        /// <summary>Крутит кейс и возвращает случайный скин (кроме базового).</summary>
        /// <param name="rng">Генератор случайных чисел.</param>
        /// <returns>Скин.</returns>
        public SkinInfo RollCase(Random rng)
        {
            if (rng == null) rng = new Random();
            int totalWeight = 0;
            var pool = new List<SkinInfo>();

            foreach (SkinInfo s in _skins)
            {
                if (s.Id == "verity") continue;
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