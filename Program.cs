class Program
{
    static object r1 = new object();
    static object r2 = new object();

    static void Process1()
    {
        lock (r1)
        {
            Console.WriteLine("Process 1: Resource 1 locked");
            Thread.Sleep(1000);

            lock (r2) 
            {
                Console.WriteLine("Process 1: Resource 2 locked");
            }
        }
    }

    static void Process2()
    {
        lock (r2)
        {
            Console.WriteLine("Process 2: Resource 2 locked");
            Thread.Sleep(1000);

            lock (r1) 
            {
                Console.WriteLine("Process 2: Resource 1 locked");
            }
        }
    }

    static void Main()
    {
        Thread t1 = new Thread(Process1);
        Thread t2 = new Thread(Process2);

        t1.Start();
        t2.Start();

        t1.Join();
        t2.Join();
    }
}
