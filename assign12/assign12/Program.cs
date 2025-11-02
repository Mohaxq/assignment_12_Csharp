using System.Collections;

namespace assign12
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1
            /*int[] arr = { 1, 2, 3, 4, 5, 7, 6, 5, 1, 2, 4, 2, 4, 1 };
            Hashtable ht = new Hashtable();
            foreach (int num in arr)
            {
                if (ht.ContainsKey(num))
                {
                    ht[num] = (int)ht[num] + 1;
                }
                else
                {
                    ht[num] = 1;
                }
            }
            foreach (DictionaryEntry entry in ht)
            {
                Console.WriteLine($"Number {entry.Key} occurs {entry.Value} times.");
            }*/
            //2
            /*Hashtable ht = new Hashtable();
            ht["mohamed"] = 1;
            ht["menna"] = 20;
            ht["ahmed"] = 0;
            ht["magdy"] = 10;
            int mx = int.MinValue;
            foreach (DictionaryEntry entry in ht)
            {
                if ((int)entry.Value > mx)
                {

                    mx = (int)entry.Value;
                }
            }
            foreach(DictionaryEntry entry in ht)
            {
                if ((int)entry.Value == mx)
                {
                    Console.WriteLine($"the key for highest value is : {entry.Key}");
                }
            }
            */

            //3
            /*Console.WriteLine("enter target string");
            string target = Console.ReadLine();
            List<int> list = new List<int>();
            Hashtable ht = new Hashtable();
            ht[1] = "apple";
            ht[2] = "manga";
            ht[3] = "kofta";

            foreach (DictionaryEntry item in ht)
            {
                if ((string)item.Value == target)
                {
                    list.Add((int)item.Key);
                }
            }
            foreach (int i in list)
            {
                Console.WriteLine(i);
            }
            */

            //5
            /*int[] arr = { 1, 2, 1, 0, 5, 6, 5, 6, 9, 9 };
            Hashtable ht = new Hashtable();
            foreach (int num in arr)
            {
                if (!ht.ContainsKey(num))
                {
                    ht[num] = 1;
                }
                else
                {
                    ht[num] = (int)ht[num] + 1;
                }
            }
            foreach (DictionaryEntry entry in ht)
            {
                if ((int)entry.Value > 1)
                {
                    Console.WriteLine($"there is duplicate");
                    return;
                }
            }
            Console.WriteLine("there is no duplicate");
            */

            //6
            /*SortedDictionary<int, string> sd = new SortedDictionary<int, string>();
            sd[2] = "mohamed";
            sd[1] = "ahmed";
            sd[4] = "menna";
            sd[3] = "magdy";
            foreach (KeyValuePair<int, string> entry in sd)
            {
                Console.WriteLine($"Key: {entry.Key}, Value: {entry.Value}");
            }
            sd.Remove(2);
            sd.Add(10,"sara");
            */

            //7
            /*SortedList<int,string> sl = new SortedList<int, string>();
            sl[3] = "mohamed";
            sl[1] = "ahmed";
            sl[4] = "menna";
            sl[2] = "magdy";
            foreach (KeyValuePair<int, string> entry in sl)
            {
                Console.WriteLine($"Key: {entry.Key}, Value: {entry.Value}");
            }
            */

            //8
            /*Console.WriteLine("enter number");
            int n = int.Parse(Console.ReadLine());
            int []arr = new int[n+1];
            for (int i = 1; i <= n; i++)
            {
                arr[i] = int.Parse(Console.ReadLine());
            }
            HashSet<int> hs = new HashSet<int>(arr);
            for (int i = 1; i <= n; i++)
            {
                if(!hs.Contains(i))
                {
                    Console.WriteLine("not in array");
                    Console.WriteLine(i);
                }
            }*/

            //9
            /*List<int> list = new List<int>() { 2, 2, 3, 4, 5, 4, 9, 8, 9 };
            HashSet<int> hs = new HashSet<int>();
            foreach (int num in list)
            {
                hs.Add(num);
            }
            foreach (int num in hs)
            {
                Console.WriteLine(num);
            }
            */

            //10
            /*Hashtable ht = new Hashtable();
            ht["mohamed"] = 90;
            ht["ahmed"] = 80;
            ht["menna"] = 85;
            Hashtable ht2 = new Hashtable();
            foreach (DictionaryEntry entry in ht)
            {
                ht2[ht[entry.Key]] = entry.Key;
            }
            foreach (DictionaryEntry entry in ht2)
            {
                Console.WriteLine($"Key: {entry.Key}, Value: {entry.Value}");
            }
            */

            //11
            /*HashSet<int> hs = new HashSet<int>() { 1, 2, 3, 4, 5 };
            HashSet<int> hs2 = new HashSet<int>() { 1, 9, 7, 0, 10 };
            HashSet<int> intersection = new HashSet<int>(hs);
            intersection.UnionWith(hs2);
            foreach (int num in intersection)
            {
                Console.WriteLine(num);
            }
            */

            //12
            /*Console.WriteLine("enter target char");
            char target = Console.ReadLine()[0];
            Dictionary<string,int> d = new Dictionary<string,int>();
            d["mohamed"] = 1;
            d["menna"] = 20;
            d["ahmed"] = 0;
            d["magdy"] = 10;
            d["aya"] = 5;
            int cnt = 0;
            foreach (KeyValuePair<string, int> entry in d)
            {
                string key = (string)entry.Key;
                if(key[0]==target)
                {
                    cnt++;
                }    
            }
            Console.WriteLine($"the count is : {cnt}");
            */

            //13
            /*Console.WriteLine("enter the target number");
            int target = int.Parse(Console.ReadLine());
            SortedSet<int> ss = new SortedSet<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
            List<int> result = new List<int>();
            foreach (int i in ss)
            {

                if (i > target) result.Add(i);
            }
            foreach (int num in result)
            {
                Console.WriteLine(num);

            }
            */

            //14
            /*SortedList<int ,int> sl = new SortedList<int, int>();
            sl[1] = 1;
            sl[2] = 2;
            sl[3] = 30;
            sl[5] = 5;
            sl[10] = 3;
            foreach (KeyValuePair<int, int> entry in sl)
            {
                if (entry.Value % 2 == 0)
                {
                    Console.WriteLine($"Key: {entry.Key}");
                }
            }
            */
        }
    }
}
