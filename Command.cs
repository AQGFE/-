using System;
using System.Collections.Generic;

namespace MyProgram{
	class Command{
		static List<string> command = new List<string>();
		public static void RunCommand(){
			bool loop = true;
			int i = 0;
			while (loop){
				GetCommand();
				switch(command[0].ToLower()){

					//add/creat
					case ("add"):
					case ("creat"):
						if (Excess(1)) break;
						Console.Clear();
            			Console.WriteLine(GValue.title);
						Function.AddRect();
						loop = false;
						break;

					//remove/delete
					case ("remove"):
					case ("delete"):
						if (Excess(2)) break;
						if (int.TryParse(command[1], out i) && i <= GValue.rectList.Count && i > 0)
						{
							GValue.rectList.RemoveAt(i - 1);
							loop = false;
						}
						else if (command[1] == "all"){
							GValue.rectList.Clear();
							GValue.rectList.Capacity = 0;
							Console.Clear();
            				Console.WriteLine(GValue.title);
							loop = false;
							break;
						}
						else
						{
							Console.ForegroundColor = ConsoleColor.Red;
							Console.WriteLine($"未找到矩形{command[1]}.");
							Console.ResetColor();
						}
						break;

					//reset
					case ("reset"):
						if (Excess(2)) break;
						if (int.TryParse(command[1], out i) && i <= GValue.rectList.Count){
							Console.Clear();
            				Console.WriteLine(GValue.title);
							Console.WriteLine($"-----重设矩形{i}-----");
							while(true){
								string input = Helper.GetString("输入长度 (输入\"end\"结束):", "请输入正确的数字.");
								if (input.ToLower() == "end"){
									loop = false;
									break;
								}
								else if (double.TryParse(input, out double l)){
									double w = Helper.GetDouble("输入宽度:", "请输入正确的数字.");
									GValue.rectList[i - 1] = new Rectangle(l, w);
									loop = false;
									break;
								}
								else Console.WriteLine("请输入正确的数字.");
							}
						}
						else
						{
							Console.ForegroundColor = ConsoleColor.Red;
							Console.WriteLine($"未找到矩形{command[1]}.");
							Console.ResetColor();
						}
						break;

					//save
					case ("save"):
						if (Excess(1)) break;
						Function.SaveList();
						break;

					//load
					case ("load"):
						if (Excess(1)) break;
						Function.LoadList();
						loop = false;
						break;

					//exit
					case ("exit"):
						if (Excess(1)) break;
						Console.ForegroundColor = ConsoleColor.Yellow;
						Console.WriteLine("你要退出吗? 这将会丢失未保存的更改");
						Console.ResetColor();
						switch (Helper.Choose(new List<string> {"Y", "N"}, "all")){
							case("y"):
								Console.Clear();
								Environment.Exit(0);
								break;
						}
						break;

					//help
					case ("help"):
						if (Excess(1)) break;
						Console.WriteLine(@"
可用命令:
help                    获取帮助.
add/creat               为列表增加新矩形.
remove/delete [int]/all 移除指定矩形.
reset [int]             重设指定矩形.
save                    保存列表到文件.
load                    加载文件内的矩形.
exit                    退出程序.
");
						break;

					//unkonw command
					default:
						Console.Write("未知命令:");
						Console.ForegroundColor = ConsoleColor.Red;
						Console.WriteLine(command[0]);
						Console.ResetColor();
						break;
				}
			}
		}
		static void GetCommand(){
			string input = Helper.GetString("输入命令 (输入 \"help\" 以获取帮助): ", "请输入命令.");
			command = Helper.CutString(input, " ");
		}
		static bool Excess(int number){
			if (number < command.Count){
				Console.Write("未知的值: ");
				for(int i = 0; i < command.Count; i++){
					if (i < number) Console.Write(command[i]);
					else{
						Console.ForegroundColor = ConsoleColor.Red;
						Console.Write(command[i]);
						Console.ResetColor();
					}
					Console.Write(" ");
				}
				Console.WriteLine("\n");
				return true;
			}
			else if (number > command.Count)
			{
				Console.Write("缺失值: ");
				for (int i = 0; i < number; i++)
				{
					if (i < command.Count) Console.Write(command[i]);
					else
					{
						Console.ForegroundColor = ConsoleColor.Red;
						Console.Write("[_]");
						Console.ResetColor();
					}
					Console.Write(" ");
				}
				Console.WriteLine("\n");
				return true;
			}
			else return false;
		}
	}
}