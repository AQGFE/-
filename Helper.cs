using System;

namespace MyProgram
{
    public class Helper
    {
        public static void Wait()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("\n按下任意键继续...");
            Console.ResetColor();
            Console.ReadKey();
        }
        public static string GetString(string enter, string error){
            while (true)
            {
                Console.Write(enter);
                string? input = Console.ReadLine();
                if (string.IsNullOrEmpty(input)) {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine(error);
                    Console.ResetColor();
                }
                else return input;
            }
        }
        public static double GetDouble(string enter, string error){
            while (true)
            {
                string input = GetString(enter, error);
                double output;
                if (double.TryParse(input, out output)) return output;
                else{
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine(error);
                    Console.ResetColor();
                }
            }
        }
        public static List<string> CutString(string input, string delimiter){
            List<string> strList = new List<string>();
            string? temp = "";
            for (int i = 0; i < input.Length; i++){
                if (input[i].ToString() != delimiter){
                    temp += input[i];
                    if (i + 1 == input.Length) strList.Add(temp);
                }
                else if (!string.IsNullOrEmpty(temp)){
                    strList.Add(temp);
                    temp = "";
                }
            }
            return strList;
        }
        public static string Choose(List<string> str, string enter){
            if (enter == "all"){
                enter = "请输入[";
                for (int i = 0; i < str.Count; i++){
                    enter += str[i];
                    if (i != str.Count - 1) enter += "/";
                }
                enter += "]: ";
            }
            while (true){
                string input = GetString(enter, "错误! 输入不能为空!");
                input = input.ToLower();
                for (int i = 0; i < str.Count; i++){
                    if (str[i].ToLower() == input) return input;
                }
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("无效输入.");
                Console.ResetColor();
            }
        }
    }
}