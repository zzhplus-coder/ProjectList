namespace AnimalsManagement
{
    internal class Program
    {
        static void Main()
        {
            Service service = new Service();
            List<Animal> animals = service.InitAnimalsList(); //获取初始动物信息

            bool isEnd = false; //判断程序是否要继续运行
            do
            {
                Console.WriteLine("欢迎使用宠物管理系统！请输入对应的数字进行下一步功能");
                Console.WriteLine("1. 显示所有宠物信息");
                Console.WriteLine("2. 添加宠物信息");
                Console.WriteLine("3. 删除宠物信息");
                Console.WriteLine("4. 修改宠物信息");
                Console.WriteLine("5. 退出程序");

                string? input = Console.ReadLine();
                if (int.TryParse(input, out int num))
                {
                    switch (num)
                    {
                        case 1:
                            service.ShowAllAnimals(animals);
                            break;
                        case 2:
                            service.AddAnimals(animals);
                            break;
                        case 3:
                            Console.WriteLine("Testing");
                            break;
                        case 4:
                            Console.WriteLine("Testing");
                            break;
                        case 5:
                            Console.WriteLine("感谢您的使用，程序正在退出...");
                            isEnd = true;
                            break;
                        default:
                            Console.WriteLine("请输入对应的数字\n");
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("无效输入\n");
                }
            } while (!isEnd);
        }
    }
}