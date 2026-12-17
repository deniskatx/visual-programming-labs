namespace Lab4;

public static class ArraySorter
{
    public static long Sort(int[] a, int algorithm, CancellationToken token, IProgress<int> progress)
    {
        long count = 0;
        int n = a.Length, last = 0, finished = 0;
        bool Less(int x, int y)
        {
            if ((++count & 4095) == 0) token.ThrowIfCancellationRequested();
            return x < y;
        }
        void Step(int done)
        {
            token.ThrowIfCancellationRequested();
            int percent = (int)(99L * done / n);
            if (percent > last) progress.Report(last = percent);
        }
        void Swap(int i, int j) => (a[i], a[j]) = (a[j], a[i]);

        void Quick(int left, int right)
        {
            if (left >= right) return;
            int i = left, j = right, pivot = a[(left + right) / 2];
            while (i <= j)
            {
                while (Less(a[i], pivot)) i++;
                while (Less(pivot, a[j])) j--;
                if (i <= j) Swap(i++, j--);
            }
            finished += i - j - 1;
            if (left == j) finished++;
            if (right == i) finished++;
            Step(finished);
            Quick(left, j);
            Quick(i, right);
        }
        void Sift(int root, int end)
        {
            while (2 * root + 1 < end)
            {
                int child = 2 * root + 1;
                if (child + 1 < end && Less(a[child], a[child + 1])) child++;
                if (!Less(a[root], a[child])) break;
                Swap(root, child);
                root = child;
            }
        }
        token.ThrowIfCancellationRequested();
        switch (algorithm)
        {
            case 0:
                for (int end = n - 1; end > 0; end--)
                {
                    bool changed = false;
                    for (int i = 0; i < end; i++)
                        if (Less(a[i+1], a[i])) { Swap(i, i+1); changed = true; }
                    Step(n - end);
                    if (!changed) break;
                }
                break;
            case 1: Quick(0, n - 1); break;
            case 2:
                for (int i = 1; i < n; i++)
                {
                    int value = a[i], j = i;
                    while (j > 0 && Less(value, a[j-1])) { a[j] = a[j-1]; j--; }
                    a[j] = value;
                    Step(i);
                }
                break;
            case 3:
                for (int i = n/2 - 1; i >= 0; i--) Sift(i, n);
                for (int i = n - 1; i > 0; i--) { Swap(0, i); Sift(0, i); Step(n - i); }
                break;
        }
        return count;
    }
}
