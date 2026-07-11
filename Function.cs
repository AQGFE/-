using System;
using System.Collections.Generic;
using System.IO;

namespace MyProgram{
	public static class Function{

        //分离方法
        public static void AddRect(){
            bool _mainLoop = true;
            bool _lLoop = true;
            while (_mainLoop){
                Console.WriteLine($"\n----- 矩形{GValue.rectList.Count + 1} -----");
                _lLoop = true;
                while (_lLoop){
                    string input = Helper.GetString("输入长度 (输入\"end\"结束):", "请输入正确的数字.");
                    if (input.ToLower() == "end"){
                        _lLoop = false;
                        _mainLoop = false;
                    }
                    else if (double.TryParse(input, out double l)){
                        double w = Helper.GetDouble("输入宽度:", "请输入正确的数字.");
                        GValue.rectList.Add(new Rectangle(l, w));
                        _lLoop = false;
                    }
                    else {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("请输入正确的数字.");
                        Console.ResetColor();
                    }
                }
            }
        }
        public static void ShowReport(){
            Console.Clear();
            Console.WriteLine(GValue.title);
            Console.WriteLine($"----- 矩形列表 (更新于{DateTime.Now.ToString("yyyy-MM-dd")} {DateTime.Now.ToString("HH:mm:ss")}) -----");
            for (int i = 0; i < GValue.rectList.Count; i++){
                Console.WriteLine($"#{i + 1} 面积: {GValue.rectList[i].Area} | 周长: {GValue.rectList[i].Perimeter}");
            }
            Console.WriteLine("----------------");
        }

        //存储
        private static string filePath = "rectList.txt";
        public static void SaveList(){
            List<string> lines = new List<string>();
            for (int i = 0; i < GValue.rectList.Count; i++){
                lines.Add($"{GValue.rectList[i].Length},{GValue.rectList[i].Width}");
            }
            bool loop = true;
            while (loop){
                try{
                    File.WriteAllLines(filePath, lines);
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("保存完成!");
                    Console.ResetColor();
                    break;
                }
                catch (UnauthorizedAccessException){
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("文件被隐藏/设置为只读, 是否继续保存? 这将使得文件属性被更改.");
                    Console.ResetColor();
                    switch (Helper.Choose(new List<string> {"Y", "N"}, "all")){
                        case ("y"):
                            FileAttributes attributes = File.GetAttributes(filePath);
                            attributes &= ~FileAttributes.ReadOnly;
                            attributes &= ~FileAttributes.Hidden;
                            File.SetAttributes(filePath, attributes);
                            break;
                        case ("n"):
                            loop = false;
                            break;
                    }
                }
            }
        }
        public static void TryLoad(){
            if (File.Exists(filePath)){
                Console.WriteLine("你想要加载 \"rectList.txt\" 吗？");
                switch (Helper.Choose(new List<string> {"Y", "N"}, "all")){
                    case("y"):
                        LoadList();
                        break;
                }
            }
        }
        public static void LoadList(){
            if (!File.Exists(filePath)) {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("无法加载 \"rectList.txt\" .");
                Console.ResetColor();
            }
            else{
                List<string> lines = new List<string>(File.ReadAllLines(filePath));
                if(lines.Count > 0){
                    GValue.rectList.Clear();
                    GValue.rectList.Capacity = 0;
                    for (int i = 0; i < lines.Count; i++)
                    {
                        List<string> line = Helper.CutString(lines[i], ",");
                        if (line.Count == 2)
                        {
                            if (double.TryParse(line[0], out double l) && double.TryParse(line[1], out double w)){
                                GValue.rectList.Add(new Rectangle(l, w));
                                Console.ForegroundColor = ConsoleColor.Green;
                                Console.WriteLine($"加载矩形{i + 1}成功!");
                                Console.ResetColor();
                            }
                        }
                        else if (line.Count != 0) {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine($"加载矩形{i + 1}失败.");
                            Console.ResetColor();
                        }
                    }
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("加载完成.");
                    Console.ResetColor();
                    Helper.Wait();
                }
                else{
                    Console.WriteLine("文件是空的!");
                    Helper.Wait();
                }
            }
        }
	}
}