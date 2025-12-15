using System.Collections.Generic;

namespace ArraysAndLists
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //QUESTION ONE

            double[] MyArray = new double[10];

            MyArray[0] = 1.0;
            MyArray[1] = 1.1;
            MyArray[2] = 1.2;
            MyArray[3] = 1.3;
            MyArray[4] = 1.4;
            MyArray[5] = 1.5;
            MyArray[6] = 1.6;
            MyArray[7] = 1.7;
            MyArray[8] = 1.8;
            MyArray[9] = 1.9;


            Console.WriteLine("the element at index 0 is " + MyArray[0]);
            Console.WriteLine("the element at index 1 is " + MyArray[1]);
            Console.WriteLine("the element at index 2 is " + MyArray[2]);
            Console.WriteLine("the element at index 3 is " + MyArray[3]);
            Console.WriteLine("the element at index 4 is " + MyArray[4]);
            Console.WriteLine("the element at index 5 is " + MyArray[5]);
            Console.WriteLine("the element at index 6 is " + MyArray[6]);
            Console.WriteLine("the element at index 7 is " + MyArray[7]);
            Console.WriteLine("the element at index 8 is " + MyArray[8]);
            Console.WriteLine("the element at index 9 is " + MyArray[9]);

            Console.WriteLine();
            //QUESTION TWO 

            int[] AnArray = new int[10];

            for (int i = 0; i < AnArray.Length; i++)
            {
                AnArray[i] = i;
            }

            for (int i = 0; i < AnArray.Length; i++)
            {
                Console.WriteLine("the element at index " + i + " is " + AnArray[i]);
            }

            Console.WriteLine();
            //QUESTION THREE

            int[] studentArray = { 87, 68, 94, 100, 83, 78, 85, 91, 76, 87 };
            int total = 0;

            for (int i = 0; i < studentArray.Length;i++)
            {
                total += studentArray[i];
            }


            Console.WriteLine("The total sum of marks is " + total );
            Console.WriteLine("This was out of " + studentArray.Length + " students.");
            Console.WriteLine("Therefor the average is " + (total / studentArray.Length));



            Console.WriteLine();
            //QUESTION FOUR

            string[] studentNames = new string[6];

            for (int i = 0;i < studentNames.Length;i++)
            {
                Console.WriteLine("Please input student name number " + i+1);
                studentNames[i] = Console.ReadLine();
            }

            for (int i = 0;i < studentNames.Length;i++) 
            {
                Console.WriteLine("The student at index " + i + " is named " + studentNames[i]);
            }

            Console.WriteLine();

            //QUESTION FIVE 

            double[] doubleData = new double[10];
            int currentSize = 0;
            double currentLargest, currentSmallest;

            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine("Please enter double for index " + i);
                doubleData[i] = Convert.ToDouble(Console.ReadLine());
            }


            currentLargest = doubleData[0];
            for (int i = 1; i < doubleData.Length; i++)
            {
                if (doubleData[i] > currentLargest)
                {
                    currentLargest = doubleData[i];
                }

                Console.WriteLine("Entry at index " + i + "ïs " + doubleData[i]);
            }

            Console.WriteLine("The largest value in the array is: " + currentLargest);

            Console.WriteLine();



            //QUESTION SIX 
            int[,] multiArray = new int[3, 4] { { 1, 2, 3, 4 }, {1, 1, 1, 1 }, {2, 2, 2, 2 } };

            for (int i = 0; i < multiArray.GetLength(0); i++)
            {
                for (int j = 0; j < multiArray.GetLength(1); j++)
                {
                    Console.Write(multiArray[i, j] + "\t");
                }
                
                Console.WriteLine();
            }


            //QUESTION SEVEN

            List<String> myStudentList = new List<String>();
            
            Random randomValue = new Random();
            int randomNumber = randomValue.Next(1, 12); 

            Console.WriteLine("You need to add "+ randomNumber + " student/s to your class list. ");
            for (int i = 0; i < randomNumber; i++) 
            {
                Console.Write("Please enter name of student " + (i+1) + ":");
                myStudentList.Add(Console.ReadLine());
                Console.WriteLine();
            }





            //QUESTION EIGHT 
            static bool Palindrome(int[] array)
            {
                // Check if the array is null or its length is less than 1.
                if (array == null || array.Length < 1)
                {
                    return false;
                }

                // Check if the array is a palindrome.
                int left = 0;
                int right = array.Length - 1;
                while (left < right)
                {
                    if (array[left] != array[right])
                    {
                        return false;
                    }
                    left++;
                    right--;
                }

                return true;
            }


            int[] array1 = { 1, 2, 1 };
            int[] array2 = { 3, 2, 1 };


            Console.WriteLine("Array 1? " + Palindrome(array1));
            Console.WriteLine("Array 2? " + Palindrome(array2));

            Console.WriteLine();



            //QUESTION NINE


            static bool IsSorted(List<int> list)
            {
                for (int i = 1; i < list.Count; i++)
                {
                    if (list[i] < list[i - 1])
                    {
                        return false;
                    }
                }
                return true;
            }


            static void PrintList(List<int> list)
            {
                if (list == null)
                {
                    Console.WriteLine("null");
                    return;
                }

                Console.Write("{ ");
                foreach (int num in list)
                {
                    Console.Write(num + " ");
                }
                Console.WriteLine("}");

            }


            static List<int> Merge(List<int> list_a, List<int> list_b)
            {
                
                bool isSortedA = IsSorted(list_a);
                bool isSortedB = IsSorted(list_b);

                if (!isSortedA || !isSortedB)
                {
                    
                    return null;
                }

                
                List<int> mergedList = new List<int>();
                int indexA = 0;
                int indexB = 0;

                while (indexA < list_a.Count && indexB < list_b.Count)
                {
                    if (list_a[indexA] < list_b[indexB])
                    {
                        mergedList.Add(list_a[indexA]);
                        indexA++;
                    }
                    else
                    {
                        mergedList.Add(list_b[indexB]);
                        indexB++;
                    }
                }

                // Add remaining elements from list_a (if any).
                while (indexA < list_a.Count)
                {
                    mergedList.Add(list_a[indexA]);
                    indexA++;
                }

                // Add remaining elements from list_b (if any).
                while (indexB < list_b.Count)
                {
                    mergedList.Add(list_b[indexB]);
                    indexB++;
                }

                return mergedList;
            }

            //the following are testing cases for Merge(): 
            List<int> list_a1 = new List<int> { 1, 2, 2, 5 };
            List<int> list_b1 = new List<int> { 1, 3, 4, 5, 7 };
            List<int> mergedList1 = Merge(list_a1, list_b1);
            PrintList(mergedList1);

            List<int> list_a2 = new List<int> { 1, 2, 2, 5 };
            List<int> list_b2 = new List<int>();
            List<int> mergedList2 = Merge(list_a2, list_b2);
            PrintList(mergedList2);

            List<int> list_a3 = new List<int> { 5, 2, 2, 1 };
            List<int> list_b3 = new List<int> { 1, 3, 4, 5, 7 };
            List<int> mergedList3 = Merge(list_a3, list_b3);
            PrintList(mergedList3);

            Console.WriteLine();

            //QUESTION TEN

            static int[] ArrayConversion(int[,] array)
            {
                int rows = array.GetLength(0);
                int cols = array.GetLength(1);

                int[] result = new int[rows * cols];
                int index = 0;

                // Extract odd values column by column in ascending order.
                for (int col = 0; col < cols; col++)
                {
                    for (int row = 0; row < rows; row++)
                    {
                        if (array[row, col] % 2 != 0)
                        {
                            result[index] = array[row, col];
                            index++;
                        }
                    }
                }

                // Resize the result array to remove unused elements (if any).
                Array.Resize(ref result, index);

                return result;
            }


            //the following is a test of the implemented method: 
            
            int[,] inputArray =
            { { 0, 2, 4, 0, 9, 5 },
            { 7, 1, 3, 3, 2, 1 },
            { 1, 3, 9, 8, 5, 6 },
            { 4, 6, 7, 9, 1, 0 }};


            int[] resultArray = ArrayConversion(inputArray);

            Console.WriteLine("Resulting one-dimensional array: ");

            Console.Write("{ ");
            foreach (int num in resultArray)
            {
                Console.Write(num + " ");
            }
            Console.Write("}");



        }
    }
}