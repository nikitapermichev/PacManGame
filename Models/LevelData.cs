using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PacManGame.Models
{
    /// <summary>
    /// Сериализуемое описание уровня.
    /// </summary>
    public class LevelData
    {
        /// <summary>Название уровня.</summary>
        public string Name { get; set; }

        /// <summary>Порядковый номер уровня.</summary>
        public int Index { get; set; }

        /// <summary>Строки уровня в символьном представлении.</summary>
        public string[] Rows { get; set; }

        /// <summary>
        /// Конструктор по умолчанию.
        /// </summary>
        public LevelData()
        {
            Name = string.Empty;
            Rows = new string[0];
        }
    }
}
