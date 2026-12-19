using HastaneRandevuSimulasyonu.Models;

namespace HastaneRandevuSimulasyonu.DataStructures
{
    public static class SortingAndSearchAlgorithms
    {
        // Randevuları randevu tarih/saatine göre Merge Sort (O(n log n)) ile sıralar
        public static List<Appointment> MergeSortByDate(List<Appointment> appointments)
        {
            if (appointments.Count <= 1)
                return new List<Appointment>(appointments);

            int mid = appointments.Count / 2;
            var left = MergeSortByDate(appointments.Take(mid).ToList());
            var right = MergeSortByDate(appointments.Skip(mid).ToList());

            return MergeByDate(left, right);
        }

        private static List<Appointment> MergeByDate(List<Appointment> left, List<Appointment> right)
        {
            var merged = new List<Appointment>(left.Count + right.Count);
            int i = 0, j = 0;

            while (i < left.Count && j < right.Count)
            {
                if (left[i].AppointmentDateTime <= right[j].AppointmentDateTime)
                {
                    merged.Add(left[i]);
                    i++;
                }
                else
                {
                    merged.Add(right[j]);
                    j++;
                }
            }

            while (i < left.Count)
            {
                merged.Add(left[i]);
                i++;
            }

            while (j < right.Count)
            {
                merged.Add(right[j]);
                j++;
            }

            return merged;
        }

        // Randevuları Id değerine göre Heap Sort (O(n log n)) ile sıralar
        public static List<Appointment> HeapSortById(List<Appointment> appointments)
        {
            var arr = new List<Appointment>(appointments);
            int n = arr.Count;

            for (int i = n / 2 - 1; i >= 0; i--)
                HeapifyById(arr, n, i);

            for (int i = n - 1; i > 0; i--)
            {
                (arr[0], arr[i]) = (arr[i], arr[0]);
                HeapifyById(arr, i, 0);
            }

            return arr;
        }

        private static void HeapifyById(List<Appointment> arr, int heapSize, int rootIndex)
        {
            int largest = rootIndex;
            int left = 2 * rootIndex + 1;
            int right = 2 * rootIndex + 2;

            if (left < heapSize && arr[left].Id > arr[largest].Id)
                largest = left;

            if (right < heapSize && arr[right].Id > arr[largest].Id)
                largest = right;

            if (largest != rootIndex)
            {
                (arr[rootIndex], arr[largest]) = (arr[largest], arr[rootIndex]);
                HeapifyById(arr, heapSize, largest);
            }
        }

        // Tarih/saate göre sıralanmış randevu listesinde Binary Search (O(log n)) yapar
        public static int BinarySearchByDate(List<Appointment> sortedByDate, DateTime targetDateTime)
        {
            int low = 0;
            int high = sortedByDate.Count - 1;

            while (low <= high)
            {
                int mid = low + (high - low) / 2;
                int cmp = sortedByDate[mid].AppointmentDateTime.CompareTo(targetDateTime);

                if (cmp == 0)
                    return mid;
                if (cmp < 0)
                    low = mid + 1;
                else
                    high = mid - 1;
            }

            return -1;
        }
    }
}