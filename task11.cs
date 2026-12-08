using System.Linq;


namespace ConsoleApp17
{
    internal class program
    {

        public delegate void Func(string data);

        public class MyClass
        {
            public MyClass(string str)
            {
                
            }
            public void Space(string str)
            {
                string result = string.Join("_", str.ToCharArray());
                Console.WriteLine(result);
            }

            public void Reverse(string str)
            {
                string result = new string(str.Reverse().ToArray());
                Console.WriteLine(result);
            }
        }

        public class Run()
        {
            public void runFunc(Func funcDell, string argument )
            {
                funcDell.Invoke(argument);
            }
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Enter string");
            var str = Console.ReadLine();
            MyClass cls = new MyClass(str);

            Func funcDell = new Func(cls.Space);
            funcDell += cls.Reverse;
            
            Run run = new Run();
            run.runFunc(funcDell,str);
        }
    }
}