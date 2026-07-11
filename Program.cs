using System;
using System.Collections.Generic;

namespace MyProgram{
    class Program{
        static void Main(){
            Console.Clear();
            Function.TryLoad();
            Console.Clear();
            Console.Title = "MyProgram";
            Console.WriteLine(GValue.title);
            Function.AddRect();            
            while (true){
                Function.ShowReport();
                Command.RunCommand();
            }
        }
    }

    //分离全局变量
    public static class GValue
    {
        public static List<Rectangle> rectList = new List<Rectangle>();
        public static string title = "===== 矩形管理器 =====";
    }
}