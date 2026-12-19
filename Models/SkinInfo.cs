namespace PacManGame.Models
{
    /// <summary>
    /// Описание скина Пакмана.
    /// </summary>
    public class SkinInfo
    {
        /// <summary>Уникальный идентификатор скина.</summary>
        public string Id { get; set; }

        /// <summary>Отображаемое название.</summary>
        public string Name { get; set; }

        /// <summary>Редкость скина.</summary>
        public string Rarity { get; set; }

        /// <summary>Краткое описание.</summary>
        public string Description { get; set; }

        /// <summary>Вес выпадения в кейсе.</summary>
        public int DropWeight { get; set; }

        /// <summary>Возвращает название скина для списков.</summary>
        /// <returns>Название скина.</returns>
        public override string ToString()
        {
            return Name;
        }
    }
}