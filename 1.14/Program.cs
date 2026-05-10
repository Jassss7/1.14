 internal class Program
{
    static volatile bool _fermatiAdesso; // modificata e letta da più thread
    static void Main(string[] args)
    {
        Thread t1 = new Thread(Worker);
        t1.Start();
        Thread.Sleep(1000);
        _fermatiAdesso = true;
        t1.Join();
        Console.WriteLine("Finito");
    }
    public static void Worker()
    {
        int count = 0;
        while (!_fermatiAdesso)
        {
            Console.WriteLine(count);
            count++;
            Thread.Sleep(200);
        }
    }
}