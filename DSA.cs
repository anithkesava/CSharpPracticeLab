using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace CSharpPracticeLab
{
    public class DSA
    {
        public static int[] FindDuplicates(int[] nums)
        {
            var dih = new Dictionary<int, int>();
            for (int i = 0; i < nums.Length; i++)
            {
                if (!dih.ContainsKey(nums[i]))
                {
                    dih[nums[i]] = 1;
                }
                else
                {
                    dih[nums[i]]++;
                }
            }
            //check if the values is more than one then all those key are presented more than a time. return that as a result
            return dih.Where(x => x.Value > 1).Select(x => x.Key).ToArray();
        }
        public static int[] FindDuplicatesByUsingHashSet(int[] nums)
        {
            var hash = new HashSet<int>();
            var duplicates = new HashSet<int>();
            foreach (int num in nums)
            {
                if (!hash.Add(num))
                {
                    duplicates.Add(num);
                }
            }
            return duplicates.ToArray();
        }
        public static int[] RemoveDuplicates(int[] nums)
        {
            var dih = new Dictionary<int, int>();
            foreach (int n in nums)
            {
                if (!dih.ContainsKey(n))
                    dih[n] = 1;
                else
                    dih[n]++;
            }
            return dih.Where(x => x.Value == 1).Select(x => x.Key).ToArray();
        }
        public static bool IsArrayDuplicated(int[] nums)
        {
            var hashSet = new HashSet<int>();
            foreach (var num in nums)
            {
                if (!hashSet.Add(num))
                    return true;
            }
            return false;
        }
        public static int[] IntersectionOfTwo(int[] array1, int[] array2)
        {
            var hash1 = UniqueElements(array1);
            var hash2 = UniqueElements(array2);
            var hash3 = new HashSet<int>();
            foreach (var h in hash1)
            {
                if (hash2.Contains(h))
                    hash3.Add(h);
            }
            return hash3.ToArray();
        }
        private static HashSet<int> UniqueElements(int[] array)
        {
            var hash = new HashSet<int>();
            foreach (var n in array)
            {
                hash.Add(n);
            }
            return hash;
        }
        public static bool IsBothSameArray(int[] array1, int[] array2)
        {
            var hash1 = UniqueElements(array1);
            var hash2 = UniqueElements(array2);
            if (hash1.Count() == hash2.Count())
            {
                foreach (var h in hash1)
                {
                    if (!hash2.Contains(h))
                        return false;
                }
            }
            else
            {
                return false;
            }
            return true;
        }
        public static int FirstRepeatedElement(int[] array)
        {
            var dih = new Dictionary<int, int>();
            foreach (int n in array)
            {
                if (!dih.ContainsKey(n))
                    dih[n] = 1;
                else
                    dih[n]++;
            }
            foreach (int arr in array)
            {
                if (dih[arr] > 1)
                    return arr;
            }
            return -1;
        }

        public static int FirstRepeatedOccurrence(int[] array)
        {
            var dih = new Dictionary<int, int>();
            foreach (int n in array)
            {
                if (dih.ContainsKey(n))
                    return n;
                else
                    dih[n] = 1;
            }
            return -1;
        }
        public static bool IsHappyNumber(int number)
        {
            var hash = new HashSet<int>();
            hash.Add(number);
            var result = ExtractValuesAndSquareEmAsString(number);
            while (result != 1 && hash.Add(result))
            {
                result = ExtractValuesAndSquareEmAsString(result);
            }
            return result == 1;
        }


        /*
        public static int ExtractValuesAndSquareEm(int number)
        {
            //for example: given number is 19. 

            int sum = 0;

            while (number > 0)
            {
                int digit = number % 10; // 9
                sum += digit * digit; //  9x9 = 81
                number = number / 10; // 1
            }

            return sum;
        }
        */
        public static int ExtractValuesAndSquareEmAsString(int num)
        {
            string numStr = num.ToString();
            int sum = 0;
            for (int i = 0; i < numStr.Length; i++)
            {
                int n = int.Parse(numStr[i].ToString());
                sum += n * n;
            }
            return sum;
        }
        public static string ReverseString(string str)
        {
            string reverseStr = "";
            for (int i = str.Length - 1; i >= 0; i--)
            {
                reverseStr += str[i];
            }
            return reverseStr;
        }
        public static int[] ReverseArray(int[] array)
        {
            //note: without creating new array just change the index position of an existing array. 
            int left = 0;
            int right = array.Length - 1;
            while (left < right)
            {
                Swap(left, right, array);
                left++;
                right--;
            }
            return array;
        }
        private static int[] Swap(int a, int b, int[] arr)
        {
            int temp = arr[a];
            arr[a] = arr[b];
            arr[b] = temp;
            return arr;
        }
        public static int[] FindIndexOfElement(int num, int[] arr)
        {
            var hashSet = new HashSet<int>();
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] == num)
                    hashSet.Add(i);
            }
            return hashSet.ToArray();
        }
        public static bool IsUniqueNumberHasDistinctFrequency(int[] arr)
        {
            var dih = new Dictionary<int, int>();
            var hash = new HashSet<int>();

            foreach (var ar in arr)
            {
                if (!dih.ContainsKey(ar))
                    dih[ar] = 1;
                else
                    dih[ar]++;
            }
            foreach (var d in dih)
            {
                if (!hash.Add(d.Value))
                    return false;
            }
            return true;
        }
    }

    public class Car
    {
        public int Speed { get; set; }
    }
}
