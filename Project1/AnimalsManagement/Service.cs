using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace AnimalsManagement
{
    internal class Service
    {
        /// <summary>
        /// 初始化动物信息列表
        /// </summary>
        /// <returns>动物信息列表</returns>
        public List<Animal> InitAnimalsList()
        {
            Animal animal0 = new Animal
            {
                ID = "cat1",
                Type = "cat",
                Age = "6个月",
                Feature = "白色，头部有黑色斑点",
                Personality = "很粘人，喜欢吃猫条零食和小鱼仔",
                Nickname = "小白"
            };

            Animal animal1 = new Animal
            {
                ID = "cat2",
                Type = "cat",
                Age = "1年1个月",
                Feature = "棕色，尾部有黑色斑点",
                Personality = "不是很粘人，喜欢吃猫条零食和小鱼仔",
                Nickname = "花姑娘"
            };

            Animal animal2 = new Animal
            {
                ID = "dog3",
                Type = "dog",
                Age = "7个月",
                Feature = "黄色，中华田园犬，嘴巴有点黑色",
                Personality = "喜欢吃脆骨，喜欢到处溜达",
                Nickname = "野鸡脚"
            };

            List<Animal> animals = new List<Animal>
            {
                animal0,
                animal1,
                animal2
            };
            return animals;
        }

        /// <summary>
        /// 显示所有动物信息
        /// </summary>
        /// <param name="animals">动物信息列表</param>
        public void ShowAllAnimals(List<Animal> animals)
        {
            foreach (var item in animals)
            {
                Console.WriteLine($"ID #: {item.ID}");
                Console.WriteLine($"物种: {item.Type}");
                Console.WriteLine($"年龄: {item.Age}");
                Console.WriteLine($"绰号: {item.Nickname}");
                Console.WriteLine($"特征: {item.Feature}");
                Console.WriteLine($"性格: {item.Personality}\n");
            }
        }

        /// <summary>
        /// 添加宠物信息
        /// </summary>
        /// <param name="animals">动物信息列表</param>
        public void AddAnimals(List<Animal> animals)
        {
            bool isEnd = false;
            do
            {
                Console.WriteLine("请输入物种名称：[dog/cat]");
                string? input = Console.ReadLine()?.Trim().ToLower(); //删空格、转小写
                if (input is "dog" or "cat")
                {
                    Animal animal = new Animal
                    {
                        ID = input + (animals.Count + 1),
                        Type = input
                    };
                    Console.WriteLine("请输入宠物年龄：");
                    input = Console.ReadLine();
                    animal.Age = string.IsNullOrWhiteSpace(input) ? "未知" : input;

                    Console.WriteLine("请输入宠物绰号：");
                    input = Console.ReadLine();
                    animal.Nickname = string.IsNullOrWhiteSpace(input) ? "无" : input;

                    Console.WriteLine("请输入宠物特征：");
                    input = Console.ReadLine();
                    animal.Feature = string.IsNullOrWhiteSpace(input) ? "无" : input;

                    Console.WriteLine("请输入宠物性格：");
                    input = Console.ReadLine();
                    animal.Personality = string.IsNullOrWhiteSpace(input) ? "无" : input;

                    animals.Add(animal);

                    bool isRightKey;
                    do
                    {
                        Console.WriteLine("宠物信息已录入，还需要继续录入吗？[y/n]");
                        input = Console.ReadLine()?.Trim().ToLower();
                        if (input is "n")
                        {
                            isEnd = true;
                            isRightKey = true;
                        }
                        else if (input is "y")
                        {
                            isEnd = false;
                            isRightKey = true;
                        }
                        else
                        {
                            Console.WriteLine("无效输入");
                            isRightKey = false;
                        }
                    } while (!isRightKey);
                }
                else
                {
                    Console.WriteLine("无效输入");
                }
            } while (!isEnd);
        }
    }
}