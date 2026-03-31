using System;

namespace ArrayObject
{
    public static class ArrayTasks
    {
        /// Task 1
        public static void ChangeElementsInArray(int[] nums)
        {
            if (nums == null || nums.Length <= 1)
                return;

            int n = nums.Length;
            for (int i = 0; i < n / 2; i++)
            {
                int leftIndex = i;
                int rightIndex = n - 1 - i;

                if (nums[leftIndex] % 2 == 0 && nums[rightIndex] % 2 == 0)
                {
                    int temp = nums[leftIndex];
                    nums[leftIndex] = nums[rightIndex];
                    nums[rightIndex] = temp;
                }
            }
        }
        /// Task 2
        public static int DistanceBetweenFirstAndLastOccurrenceOfMaxValue(int[] nums)
        {
            if (nums == null || nums.Length == 0)
                return 0;

            int maxValue = nums[0];
            for (int i = 1; i < nums.Length; i++)
            {
                if (nums[i] > maxValue)
                    maxValue = nums[i];
            }

            int firstIndex = -1;
            int lastIndex = -1;

            for (int i = 0; i < nums.Length; i++)
            {
                if (nums[i] == maxValue)
                {
                    if (firstIndex == -1)
                        firstIndex = i;

                    lastIndex = i;
                }
            }

            return lastIndex - firstIndex;
        }

        /// Task 3 
        public static void ChangeMatrixDiagonally(int[,] matrix)
        {
            if (matrix == null)
                return;

            int size = matrix.GetLength(0); 

            for (int i = 0; i < size; i++) 
            {
                for (int j = 0; j < size; j++)
                {
                    if (j < i)
                    {
                        matrix[i, j] = 0;
                    }
                    else if (j > i)
                    {
                        matrix[i, j] = 1;
                    }
                }
            }
        }
    }
}
