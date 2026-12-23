using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnimalsManagement
{
    internal class Service
    {
        public void InitAnimalsList()
        {
            Animal animal0 = new Animal
            {
                ID = "cat1",
                Breed = "cat",
                Age = "6个月",
                Feature = "白色，头部有黑色斑点",
                Personality = "很粘人，喜欢吃猫条零食和小鱼仔",
                Nickname = "小白"
            };

            Animal animal1 = new Animal
            {
                ID = "cat2",
                Breed = "cat",
                Age = "1年1个月",
                Feature = "棕色，尾部有黑色斑点",
                Personality = "不是很粘人，喜欢吃猫条零食和小鱼仔",
                Nickname = "花姑娘"
            };

            Animal animal2 = new Animal
            {
                ID = "dog1",
                Breed = "dog",
                Age = "7个月",
                Feature = "黄色，中华田园犬，嘴巴有点黑色",
                Personality = "喜欢吃脆骨，喜欢到处溜达",
                Nickname = "野鸡脚"
            };
        }
    }
}
