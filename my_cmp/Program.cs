using System;
using System.IO;

namespace my_cmp
{
    public class App
    {
        public static int Run(string[] args, TextReader input, TextWriter output, TextWriter error)
        {
            if (args.Length != 2)
            {
                error.WriteLine("Usage: my_cmp file1 file2");
                return 2; 
            }

            string file1 = args[0];
            string file2 = args[1];

            if (!File.Exists(file1))
            {
                error.WriteLine($"my_cmp: {file1}: No such file or directory");
                return 2;
            }

            if (!File.Exists(file2))
            {
                error.WriteLine($"my_cmp: {file2}: No such file or directory");
                return 2;
            }

            try
            {
                using (FileStream fs1 = File.OpenRead(file1))
                using (FileStream fs2 = File.OpenRead(file2))
                {
                    long byteCount = 1;
                    long lineCount = 1;
                    int b1, b2;

                    while (true)
                    {
                        b1 = fs1.ReadByte();
                        b2 = fs2.ReadByte();

                        if (b1 != b2)
                        {
                            if (b1 == -1)
                            {
                                error.WriteLine($"cmp: EOF on {file1}");
                                return 1;
                            }
                            if (b2 == -1)
                            {
                                error.WriteLine($"cmp: EOF on {file2}");
                                return 1;
                            }

                            output.WriteLine($"{file1} {file2} differ: byte {byteCount}, line {lineCount}");
                            return 1; 
                        }

                        if (b1 == -1)
                        {
                            return 0;
                        }

                        if (b1 == '\n')
                        {
                            lineCount++;
                        }
                        byteCount++;
                    }
                }
            }
            catch (Exception ex)
            {
                error.WriteLine($"my_cmp: {ex.Message}");
                return 2;
            }
        }
    }

    public class Program
    {
        public static int Main(string[] args)
        {
            return App.Run(args, Console.In, Console.Out, Console.Error);
        }
    }
}