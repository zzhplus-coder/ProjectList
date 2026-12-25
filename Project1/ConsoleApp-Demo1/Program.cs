#if false
#region 华氏度转摄氏度练习
int fahrenheit = 94; //华氏度

//摄氏度 = (华氏度 - 32) x 5 / 9
//5和9默认是整数int，需要转换成小数才可以让计算结果是小数
decimal celsius = (fahrenheit - 32) * 5m / 9m;

Console.WriteLine($"The temperature is {celsius.ToString("F1")} Celsius.");

Console.WriteLine("Windows " + 1 + 1);
Console.WriteLine(5m / 10m);
#endregion

#region 打印成绩练习
//初始化成绩列表
List<int> num0 = new List<int>
{
    93, 87, 98, 95, 100
};
List<int> num1 = new List<int>
{
    80, 83, 82, 88, 85
};
List<int> num2 = new List<int>
{
    84, 96, 73, 85, 79
};
List<int> num3 = new List<int>
{
    90, 92, 98, 100, 97
};

//存入字典数值
Dictionary<string, List<int>> nameList = new Dictionary<string, List<int>>
{
    { "Sophia", num0 },
    { "Nicolas", num1 },
    { "Zahirah", num2 },
    { "Jeong", num3 }
};

double avgScore;//平均分
char rating;//评分等级 A or B

Console.WriteLine("Studeng\t\tGrade");
foreach (var item in nameList)
{
    avgScore = item.Value.Average();
    if (avgScore >= 90)
    {
        rating = 'A';
    }
    else
    {
        rating = 'B';
    }
    Console.WriteLine(item.Key + "\t\t" + avgScore + " " + rating);
}
#endregion

#region 计算学生GPA
//交互程序
Console.Write("输入学生名字：");
string? input0 = Console.ReadLine();
string name = string.IsNullOrWhiteSpace(input0) ? "无名氏" : input0;

Console.Write("输入课程数量：");
int courseNum = Convert.ToInt32(Console.ReadLine());

List<Course> list = new List<Course>();

for (int i = 1; i <= courseNum; i++)
{
    Console.Write($"输入第{i}个课程的名称：");
    string? input1 = Console.ReadLine();
    Console.Write($"输入第{i}个课程的成绩：");
    double grade = Convert.ToDouble(Console.ReadLine());
    Console.Write($"输入第{i}个课程的信用小时数：");
    double hours = Convert.ToDouble(Console.ReadLine());

    Course course = new Course
    {
        Name = string.IsNullOrWhiteSpace(input1) ? "无科目名" : input1,
        Grade = grade,
        ReditHours = hours
    };
    list.Add(course);
}

Console.WriteLine($"学生：{name}");
Console.WriteLine($"\n课程\t成绩\t学分");

double totalGrade = 0;
double totalHours = 0;
foreach (Course course in list)
{
    Console.WriteLine($"{course.Name}\t{course.Grade}\t{course.ReditHours}");
    totalGrade += course.Grade * course.ReditHours;
    totalHours += course.ReditHours;
}
double GPA = totalGrade / totalHours;
Console.WriteLine($"最终GPA：\t{GPA.ToString("F2")}");

//课程属性类
public class Course
{
    public string? Name { get; set; }
    public double Grade { get; set; }
    public double ReditHours { get; set; }
}
#endregion

#region 模拟投骰子游戏
//投骰子游戏
//说明：一共三次机会，如果任意两次骰子的数值相同就获得2点积分奖励，如果三次数值都相同则获得6点积分奖励
//最终骰子数值+所有奖励得粉大于等于15就获胜，否则失败
int round = 0;
int[] numArray = new int[3];
Random random = new Random();
while (true)
{
    Console.Write($"按下Y开始投第{round + 1}个骰子：");
    string? letter = Console.ReadLine();
    if (string.Equals(letter, "Y", StringComparison.OrdinalIgnoreCase))
    {
        int num = random.Next(1, 7);
        Console.WriteLine($"第{round + 1}轮的骰子点数为：{num}");
        numArray[round] = num;
        round++;
        if (round == 3) break;
    }
    else
    {
        Console.WriteLine("输入错误，请重新输入！");
    }
}

int total = numArray[0] + numArray[1] + numArray[2];
if ((numArray[0] == numArray[1]) && (numArray[1] == numArray[2]))
{
    Console.WriteLine("三次相同，奖励6点数");
    total += 6;
}
else if ((numArray[0] == numArray[1]) || (numArray[1] == numArray[2]) || (numArray[2] == numArray[0]))
{
    Console.WriteLine("两次相同，奖励2点数");
    total += 2;
}

//switch表达式
string reward = total switch
{
    >= 16 => "一辆新车",
    >= 10 => "一台新的笔记本电脑",
    7 => "一次旅行机会",
    _ => "一只小猫"
};
Console.WriteLine($"最终点数是{total}，恭喜获得了{reward}！");
#endregion

#region 模拟订阅到期
Random random = new Random();
int days = random.Next(15);
if (days == 0)
{
    Console.WriteLine("你的订阅已到期");
}
else if (days == 1)
{
    Console.WriteLine($"你的订阅还剩1天到期，现在续费享受20%的折扣");
}
else if (days <= 5)
{
    Console.WriteLine($"你的订阅还剩{days}天到期，现在续费享受10%的折扣");
}
else if (days <= 10)
{
    Console.WriteLine("你的订阅即将到期，请尽快续订");
}
#endregion

#region 学生成绩计算器练习
string? loopLetter; //用于判断是否需要继续添加学生人数
do
{
    Console.Write("输入学生人数：");
    int studentNum = Convert.ToInt32(Console.ReadLine());
    List<Student> studentList = new List<Student>();
    for (int i = 1; i <= studentNum; i++)
    {
        Console.Write($"输入第{i}位学生的名字：");
        string? input = Console.ReadLine();
        string name = string.IsNullOrWhiteSpace(input) ? "无名氏" : input;
        int[] scoreArr = new int[5];
        for (int j = 0; j < scoreArr.Length; j++)
        {
            Console.Write($"输入第{j + 1}次考试成绩：");
            scoreArr[j] = Convert.ToInt32(Console.ReadLine());
        }
        Console.Write("输入额外学分：");
        int credits = Convert.ToInt32(Console.ReadLine()); //获取学分
        decimal scoreAVG = (decimal)scoreArr.Average(); //获取平均分
        decimal total = scoreAVG + (credits * (decimal)0.1); //总分 = 平均分 + (学分的10%)
        string level = Tool.GetLevel(total);
        Student student = new Student
        {
            Name = name,
            Score = total,
            Rating = level
        };
        studentList.Add(student);
    }
    Console.WriteLine("学生姓名\t得分\t评级\n");
    foreach (var stu in studentList)
    {
        Console.WriteLine($"{stu.Name}\t{stu.Score}\t{stu.Rating}");
    }
    Console.WriteLine("还需要添加学生信息吗？Y/N");
    loopLetter = Console.ReadLine();
}
while (string.Equals(loopLetter, "Y", StringComparison.OrdinalIgnoreCase));
#endregion

#region 使用单独的计算类获取税额
double subtotal = 49.9;
double tax = Calculator.CalculateTax(subtotal, taxRate: 0.04);
double total = Calculator.CalculateTotal(subtotal, tax);
Console.WriteLine($"税后总金额为：{total:c}");
#endregion

#region 模拟日志文件输出和写入
string timeNow; //当前时间
string path = "D:\\Test File.txt"; //日志文件地址
string[] taskArr = { "程序已启动...", "程序运行中...", "程序结束中...", "程序已结束..." };
File.WriteAllText(path, string.Empty); //清空当前txt文件内容
foreach (string task in taskArr)
{
    timeNow = DateTime.Now.ToString("G");
    File.AppendAllText(path, $"[{timeNow}]\t{task}\n");
}

string? line;
using StreamReader reader = new StreamReader(path);
while ((line = reader.ReadLine()) != null)
{
    Console.WriteLine(line);
}
#endregion

#region 使用两种不同判断方式实现FizzBuzz
//使用if条件判断实现FizzBuzz
for (int i = 1; i <= 100; i++)
{
    if (i % 3 == 0 && i % 5 == 0)
    {
        Console.WriteLine($"{i} - FizzBuzz");
    }
    else if (i % 3 == 0)
    {
        Console.WriteLine($"{i} - Fizz");
    }
    else if (i % 5 == 0)
    {
        Console.WriteLine($"{i} - Buzz");
    }
    else
    {
        Console.WriteLine(i);
    }
}

//使用switch加条件判断(when)实现FizzBuzz
for (int i = 1; i <= 100; i++)
{
    string output = i switch
    {
        _ when i % 3 == 0 && i % 5 == 0 => $"{i} - FizzBuzz",
        _ when i % 3 == 0 => $"{i} - Fizz",
        _ when i % 5 == 0 => $"{i} - Buzz",
        _ => $"{i}"
    };
    Console.WriteLine(output);
}
#endregion

#region 使用do-while循环实现英雄和怪物的战斗
int healthHero = 10;
int healthMonster = 10;
Random random = new Random();
do
{
    Console.WriteLine("英雄发起攻击");
    int attackValue = random.Next(1, 11);
    healthMonster -= attackValue;
    Console.WriteLine($"怪物受到{attackValue}点伤害，生命值剩余{healthMonster}");
    if (healthMonster > 0)
    {
        Console.WriteLine("怪物发起攻击");
        attackValue = random.Next(1, 11);
        healthHero -= attackValue;
        Console.WriteLine($"英雄受到{attackValue}点伤害，生命值剩余{healthHero}");
    }
} while (healthHero > 0 && healthMonster > 0);

if (healthHero > healthMonster)
{
    Console.WriteLine("英雄获胜");
}
else
{
    Console.WriteLine("怪物获胜");
}
#endregion

#region do-while循环练习和switch练习
/* 练习do-while循环
int validNum = 0;
do
{
    Console.WriteLine("请输入整数5~10");
    string? read = Console.ReadLine();
    if (int.TryParse(read, out int num))
    {
        if (num < 5 || num > 10)
        {
            Console.WriteLine("当前输入的数字不在规定范围内，请重新输入");
            continue;
        }
        Console.WriteLine($"有效输入，当前值为：{num}");
        validNum = num;
    }
    else
    {
        Console.WriteLine("无效输入，请输入正确的数字");
    }
} while (validNum < 5 || validNum > 10);
 */

/* 练习switch结构和do-while循环
bool isValid = false;
string userName = string.Empty;
do
{
    Console.WriteLine("请输入用户权限名称：[Administrator、Manager、User]");
    string? input = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(input))
    {
        Console.WriteLine("无效输入，请重新输入");
        continue;
    }
    input = input.Trim().ToLower();
    isValid = input switch
    {
        "administrator" => true,
        "manager" => true,
        "user" => true,
        _ => false
    };
    if (isValid)
    {
        userName = input;
    }
    else
    {
        Console.WriteLine("用户名不合规，请输入以下其中一种：[Administrator、Manager、User]");
    }

} while (isValid == false);
Console.WriteLine($"输入完成，当前用户名为：{userName}");
 */

/* 练习字符串分割过滤
string[] myStrings = new string[2]
{
    "I like pizza. I like roast chicken. I like salad.",
    "I like all three of the menu choices"
};

List<string> outputList = new List<string>();

foreach (var item in myStrings)
{
    string[] splitArr = item.Split('.', StringSplitOptions.RemoveEmptyEntries); //第二个参数用于剔除空白选项

    foreach (var txt in splitArr)
    {
        outputList.Add(txt.Trim());
    }
}

foreach (var txt in outputList)
{
    Console.WriteLine(txt);
}
 */
#endregion

#region 冒泡排序算法练习
int[] nums = new int[] { 5, 3, 4, 0, 1, 2 };
for (int i = 0; i < nums.Length; i++)
{
    string output = i == (nums.Length - 1) ? $"{nums[i]}\n" : $"{nums[i]}, ";
    Console.Write(output); //展示最开始未排序的数字串
}

for (int i = 0; i < nums.Length - 1; i++)
{
    bool swapped = false; //每轮开始默认没有发生交换
    for (int j = 0; j < nums.Length - 1 - i; j++) //每次排序完成当前数已经位于数组最末尾了，所以可以剔除比较
    {
        if (nums[j] > nums[j + 1])
        {
            int temp = nums[j];
            nums[j] = nums[j + 1];
            nums[j + 1] = temp;
            swapped = true; //发生了交换
        }
        for (int y = 0; y < nums.Length; y++)
        {
            string output = y == (nums.Length - 1) ? $"{nums[y]}\n" : $"{nums[y]}, ";
            Console.Write(output); //展示逐步比较数字的过程，并打印出数字串
        }
    }
    if (!swapped)
    {
        break; //如果一整个循环比较都没有发生交换，就证明数组已经排序完成，提前结束
    }
    Console.WriteLine("\n");
}
#endregion

#region 数据类型练习Demo
int num = (int)1.5123m;
int num1 = Convert.ToInt32(1.4999m);

Console.WriteLine(num);
Console.WriteLine(num1);

string[] values = { "12.3", "45", "ABC", "11", "DEF" };
double count = 0;
string text = string.Empty;
foreach (var item in values)
{
    if (double.TryParse(item, out double num))
    {
        count += num;
    }
    else
    {
        text += item;
    }
}
Console.WriteLine($"message: {text}");
Console.WriteLine($"total: {count}");

int value1 = 11;
decimal value2 = 6.2m;
float value3 = 4.3f;

// 在这里编写代码以设置 result1
// 你需要将结果四舍五入到最接近的整数（不要只是截断）
int result1 = Convert.ToInt32(value1 / value2);
Console.WriteLine($"用 value2 除 value1，并把结果显示为整数: {result1}");

// 在这里写你的代码来设置 result2
decimal result2 = value2 / (decimal)value3;
Console.WriteLine($"用 value3 除以 value2，然后以小数形式显示结果: {result2}");

// 在这里写代码来设置 result3
float result3 = value3 / value1;
Console.WriteLine($"用 value1 除 value3，并以浮点数显示结果: {result3}");
#endregion

#region 数组操作练习
string[] myArray = new string[] { "B14", "A11", "B12", "A13" };

Console.WriteLine("正在对数组进行排序....");
Array.Sort(myArray); //对数组进行默认排序，字母A-Z，数字0-9
foreach (var array in myArray)
{
    Console.WriteLine($"-- {array}");
}

Console.WriteLine("正在对数组进行反转....");
Array.Reverse(myArray); //数组顺序反转(整个倒过来)
foreach (var array in myArray)
{
    Console.WriteLine($"-- {array}");
}

Console.WriteLine("正在清除数组中第1, 2个元素的数据....");
Array.Clear(myArray, 0, 2); //清除数组中从索引[0]开始的2个元素的数据
foreach (var array in myArray)
{
    Console.WriteLine($"-- {array}");
}

Console.WriteLine("正在增加数组长度....");
Array.Resize(ref myArray, 6); //把数组长度增加到6
foreach (var array in myArray)
{
    Console.WriteLine($"-- {array}");
}

Console.WriteLine("正在缩短数组长度....");
Array.Resize(ref myArray, 3); //把数组长度缩短到3
foreach (var array in myArray)
{
    Console.WriteLine($"-- {array}");
}
#endregion
#endif

using ConsoleApp_Demo1;
using System;
using System.Diagnostics.Metrics;
using Billing;
using System.Collections;

class Program
{
    public static void Main()
    {
        //string value = "ABC123";
        //char[] valueArray = value.ToCharArray();
        //Array.Reverse(valueArray);
        //string result = new string(valueArray); //new string()方法可以把字符数组直接拼成字符串
        //Console.WriteLine(result);

        //string result1 = string.Join(",", valueArray); //对数组中每个元素之间加入","
        //Console.WriteLine(result1);

        //string[] strArr = result1.Split(','); //按','分割字符串形成字符串数组
        //foreach (var item in strArr)
        //{
        //    Console.WriteLine($"-- {item}");
        //}

        //把每个单词反转为镜像但不改变顺序
        string text = "The quick brown fox jumps over the lazy dog";
        Console.WriteLine(text);
        string[] splitTxt = text.Split(' ');

        for (int i = 0; i < splitTxt.Length; i++)
        {
            char[] charArr = splitTxt[i].ToCharArray();
            Array.Reverse(charArr);
            string txt = new string(charArr);
            splitTxt[i] = txt;
        }
        text = string.Join(' ', splitTxt);
        Console.WriteLine(text);

        //char[] txtArr = text.ToCharArray(); //字符串转字符数组
        //Array.Reverse(txtArr); //反转数组
        //string mirror = new string(txtArr); //使用string构造函数把字符数组转换为字符串
        //Console.WriteLine(mirror);
    }

    public class Student
    {
        public string? Name { get; set; }
        public decimal Score { get; set; }
        public string? Rating { get; set; }
    }
}