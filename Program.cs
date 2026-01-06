class b3_task8
{
    static void Main()
    {
        string[] input = Console.ReadLine().Split();
        int N = Convert.ToInt32(input[0]);
        int M = Convert.ToInt32(input[1]);
        int[] alltowers = new int[N + 1];
        int[] guarded = new int[M + 1];
        for (int i = 1; i <= M; i++)
        {
            guarded[i] = Convert.ToInt32(Console.ReadLine());
        }
        for (int i = 1; i <= N; i++)
        {
            alltowers[i] = 0;
        }
        for (int i = 1; i <= M; i++)
        {
            alltowers[guarded[i]] = 1;
        }
        bool isguarded = false;
        int cnt = 0;
        for (int i = 1; i < N; i++)
        {
            if (alltowers[i] == 0 && alltowers[i + 1] == 0 && !isguarded)
            {
                cnt++;
                isguarded = true;
            }
            else if (alltowers[i] == 0)
            {
                isguarded = false;
            }
        }
        Console.WriteLine(cnt);
    }
}