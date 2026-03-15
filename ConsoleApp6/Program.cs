using System;
using System.Diagnostics;
using System.Threading;

namespace Test2
{
    public class Program
    {
        public static void Main(string[] args)
        {

            Thread thread1 = new Thread(() =>
            {
                while (true)
                {
                    Console.Clear();

                    var processes = Process.GetProcesses();

                    int count = 0;

                    for (int i = processes.Length - 1; i >= 0; i--)
                    {
                        Console.WriteLine(processes[i].ProcessName);

                        count++;

                        if (count == 20)
                        {
                            break;
                        }
                    }

                    Thread.Sleep(500);
                }
            });


            Thread thread2 = new Thread(() =>
            {
                while (true)
                {
                    var text = Console.ReadLine();

                    var parts = text.Split(' ');

                    if (parts[0] == "start")
                    {
                        Process.Start(parts[1]);
                    }

                    else if (parts[0] == "kill")
                    {
                        var name = parts[1].Replace(".exe", "");

                        var list = Process.GetProcessesByName(name);

                        foreach (var p in list)
                        {
                            p.Kill();
                        }
                    }
                }
            });


            thread1.Start();
            thread2.Start();


            while (true)
            {
                Thread.Sleep(1000);
            }

        }
    }
}