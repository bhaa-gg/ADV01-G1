using AssSoulation.GenericClass;
using AssSoulation.Helpers;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace AssSoulation
{
    internal class Program
    {
        public static void Reverse([DisallowNull] ArrayList arr)
        {
            int startIndex = 0;
            int lasttIndex = arr.Count -1;
            while (startIndex != lasttIndex)
            {
                object temp = arr[startIndex];
                arr[startIndex]  = arr[lasttIndex];
                arr[lasttIndex] = temp;
                startIndex++;
                lasttIndex--;
            }
        }

        public static int FirstNonRepeatedCharIndex([DisallowNull] string val)
        {
            if (val.Length == 0) return -1;
            Dictionary<char, int> charCount = new Dictionary<char, int>();
            foreach (char ch in val)
            {
                if (charCount.ContainsKey(ch)) charCount[ch]++;
                else charCount[ch] = 1;
            }
            for (int i = 0; i < val.Length; i++) if (charCount[val[i]] == 1) return i;
            return -1;
        }
        public static List<int> FindEven([DisallowNull] List <int>arr) {
            List<int> newList  = new List<int>(arr.Count);
            for (int i = 0; i < arr.Count; i++) if (arr[i] % 2 == 0) newList.Add(arr[i]);  
            return newList;
        }
        static void Main(string[] args)
        {
            #region q1
            //Range<DateTime> range = new Range<DateTime>(
            //    new DateTime(2025, 10, 20),
            //    new DateTime(2025, 10, 25)
            //);
            //Console.WriteLine(range.IsInRange(new DateTime(2025, 10, 24)));
            //Console.WriteLine(range.Length());
            #endregion

            #region q2
            //ArrayList arrayList = new ArrayList() { 1,2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15};
            //Reverse(arrayList);
            //foreach (var item in arrayList)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region q3
            //List<int> arrayList = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15 };
            //arrayList = FindEven(arrayList);
            //foreach (int item in arrayList) Console.WriteLine(item);
            #endregion

            #region q4
            string val = "siwss";
          
            Console.WriteLine(val[FirstNonRepeatedCharIndex(val)]);
            #endregion

        }
    }
}
