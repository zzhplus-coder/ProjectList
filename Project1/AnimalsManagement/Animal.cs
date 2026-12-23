using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnimalsManagement
{
    internal class Animal
    {
        /// <summary>
        /// 宠物ID
        /// </summary>
        public required string ID { get; set; }

        /// <summary>
        /// 宠物品种
        /// </summary>
        public required string Breed { get; set; }

        /// <summary>
        /// 宠物年龄
        /// </summary>
        public string? Age { get; set; }

        /// <summary>
        /// 宠物特征
        /// </summary>
        public string? Feature { get; set; }

        /// <summary>
        /// 宠物性格
        /// </summary>
        public string? Personality { get; set; }

        /// <summary>
        /// 宠物绰号
        /// </summary>
        public string? Nickname { get; set; }
    }
}
