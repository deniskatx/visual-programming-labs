using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Diagnostics;

namespace Lab4;

public partial class SortRow(string name, int index) : ObservableObject
{
    public string Name => name;
    public int Index => index;
    [ObservableProperty] private int percent;
    [ObservableProperty] private string result = "Готова к запуску";
    [ObservableProperty] private bool available = true;
}

public partial class MainViewModel : ObservableObject
{
    public SortRow[] Rows { get; } = [new("Пузырьковая",0), new("Быстрая",1),
        new("Вставками",2), new("Пирамидальная",3)];
    public int[] Limits { get; } = [1,2,3,4];
    public int Limit { get; set; } = 4;
    public bool Shared { get; set; }
    public int Mode { get; set; }
    public string Size { get; set; } = "10000";
    [ObservableProperty] private string preview = "";
    [ObservableProperty] private string summary = "";
    [ObservableProperty] private bool idle = true;
    private int[] source = [], common = [];
    private readonly object sync = new();
    private readonly Stopwatch timer = new();
    private long total;
    private int active;
    private CancellationTokenSource stop = new();
    private SemaphoreSlim slots = new(4);

    public MainViewModel() => Generate();
    private static string Show(int[] a) => string.Join(", ", a.Take(12)) + (a.Length > 12 ? " …" : "");

    [RelayCommand]
    private void Generate()
    {
        if (!int.TryParse(Size, out int n) || n < 2 || n > 100000)
        {
            Summary = "Введите размер от 2 до 100 000. Исходный массив сохранён.";
            return;
        }
        source = Enumerable.Range(0,n).Select(_ => Random.Shared.Next(1000)).ToArray();
        Preview = $"{n:N0} элементов    ·    {Show(source)}";
        foreach (var row in Rows) { row.Result = "Готова к запуску"; row.Percent = 0; }
        Summary = "Для последовательного запуска выберите один поток.";
    }

    [RelayCommand]
    private void Cancel() => stop.Cancel();

    [RelayCommand]
    private Task AllAsync() => Task.WhenAll(Rows.Select(RunAsync));

    [RelayCommand(AllowConcurrentExecutions = true)]
    private async Task RunAsync(SortRow? row)
    {
        if (row == null || !row.Available) return;
        if (active++ == 0)
        {
            Idle = false;
            slots.Dispose();
            stop.Dispose();
            slots = new(Limit);
            stop = new();
            total = 0;
            common = source.ToArray();
            timer.Restart();
        }
        row.Available = false;
        row.Percent = 0;
        row.Result = "В очереди";
        Summary = "Выполняется сравнение…";
        var token = stop.Token;
        try
        {
            await slots.WaitAsync(token);
            try
            {
                row.Result = "Выполняется…";
                var progress = new Progress<int>(p => row.Percent = Math.Max(row.Percent, p));
                string Compute()
                {
                    var data = Shared ? common : source.ToArray();
                    var watch = Stopwatch.StartNew();
                    long count = ArraySorter.Sort(data, row.Index, token, progress);
                    watch.Stop();
                    Interlocked.Add(ref total, count);
                    return $"{watch.Elapsed.TotalMilliseconds:N2} мс    ·    {count:N0} сравнений\n{Show(data)}";
                }
                string Work()
                {
                    if (!Shared) return Compute();
                    lock (sync) return Compute();
                }
                row.Result = Mode == 0 ? await OnThread(Work) : await Task.Run(Work, token);
                row.Percent = 100;
            }
            finally { slots.Release(); }
        }
        catch (OperationCanceledException) { row.Result = "Отменено"; }
        catch (Exception ex) { row.Result = ex.Message; }
        finally
        {
            row.Available = true;
            if (--active == 0)
            {
                timer.Stop();
                Summary = (token.IsCancellationRequested ? "Остановлено" : "Готово") +
                    $"    ·    {timer.Elapsed.TotalMilliseconds:N2} мс всего    ·    {total:N0} сравнений в завершённых запусках";
                Idle = true;
            }
        }
    }

    private static Task<string> OnThread(Func<string> work)
    {
        var completion = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
        new Thread(() =>
        {
            try { completion.SetResult(work()); }
            catch (Exception ex) { completion.SetException(ex); }
        }) { IsBackground = true }.Start();
        return completion.Task;
    }
}
