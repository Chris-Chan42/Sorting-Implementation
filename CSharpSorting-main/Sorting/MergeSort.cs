using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sorting
{
    public class MergeSort : Sort
    {
        public MergeSort(Action<int[]> display) : base(display)
        {
        }

        public override async Task<int[]> sort(int[] arr, CancellationToken token)
        {
            await MergeSortRecursive(arr, 0, arr.Length - 1, token);
            return arr;
        }

        private async Task MergeSortRecursive(int[] arr, int left, int right, CancellationToken token)
        {
            if (left < right)
            {
                int mid = left + (right - left) / 2;
                await MergeSortRecursive(arr, left, mid, token);
                await MergeSortRecursive(arr, mid + 1, right, token);
                await Merge(arr, left, mid, right, token);
            }

        }

        private async Task Merge(int[] arr, int left, int mid, int right, CancellationToken token)
        { 
            int[] temp = new int[right - left + 1];

            int i = left;
            int j = mid + 1;
            int k = 0;

            while (i <= mid && j <= right)
            {
                if (arr[i] <= arr[j])
                {
                    temp[k++] = arr[i++];
                }
                else
                {
                    temp[k++] = arr[j++];
                }
            }

            while (i <= mid)
            {
                temp[k++] = arr[i++];
            }

            while (j <= right)
            {
                temp[k++] = arr[j++];
            }

            for (int x = 0; x < temp.Length; x++)
            { 
                arr[left + x] = temp[x];
                await Task.Delay(100);
                displayFunc(arr);
                token.ThrowIfCancellationRequested();
            }
        }
    }
}
