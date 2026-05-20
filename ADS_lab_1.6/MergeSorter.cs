namespace Lab1_6_Analysis
{
    public static class MergeSorter
    {
        public static void Sort(int[] array, int left, int right, int[] temp)
        {
            if (left < right)
            {
                int middle = left + (right - left) / 2;

                Sort(array, left, middle, temp);
                Sort(array, middle + 1, right, temp);

                Merge(array, left, middle, right, temp);
            }
        }

        private static void Merge(int[] array, int left, int middle, int right, int[] temp)
        {
            int i = left;
            int j = middle + 1;
            int k = left;

            while (i <= middle && j <= right)
            {
                if (array[i] <= array[j])
                {
                    temp[k] = array[i];
                    i++;
                }
                else
                {
                    temp[k] = array[j];
                    j++;
                }
                k++;
            }

            while (i <= middle)
            {
                temp[k] = array[i];
                i++;
                k++;
            }

            while (j <= right)
            {
                temp[k] = array[j];
                j++;
                k++;
            }

            for (int l = left; l <= right; l++)
            {
                array[l] = temp[l];
            }
        }
    }
}