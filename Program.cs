using System.Globalization;

namespace Week_11_Challenge
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] nums = [2, 0, 2, 1, 1, 0];
            sortColors(nums);

            string text1 = "nlaebolko";
            string text2 = "loonbalxballpoon";
            Console.WriteLine($"Number of ballons are: {numberOfBalloons(text1)}");
            Console.WriteLine($"Number of ballons are: {numberOfBalloons(text2)}");
        }

        static void sortColors(int[] nums)
        {
            static void swap(int i, int j, int[] nums)
            {
                (nums[i], nums[j]) = (nums[j], nums[i]);
            }

            int l = 0, r = nums.Length - 1, i = 0;
            while (i <= r)
            {
                if (nums[i] == 0)
                {
                    swap(l, i, nums);
                    l++;
                }
                else if (nums[i] == 2)
                {
                    swap(i, r, nums);
                    r--;
                    i--;
                }
                i++;
            }
            printArray(nums);
        }

        static void printArray(int[] nums)
        {
            foreach (var item in nums)
            {
                Console.Write(item + " ");
            }
            Console.WriteLine();
        }

        static int numberOfBalloons(string text)
        {
            int count = text.Length;
            Dictionary<char, int> balloon = new Dictionary<char, int> ()
            {
                {'b', 1},
                {'a', 1},
                {'l', 2},
                {'o', 2},
                {'n', 1}
            };

            Dictionary<char, int> textDict = new Dictionary<char, int>();
            foreach (var c in text)
            {
                if (balloon.ContainsKey(c))
                {
                    if (textDict.ContainsKey(c))
                    {
                        textDict[c]++;
                    }
                    else
                    {
                        textDict[c] = 1;
                    }
                }
            }

            foreach (var kvp in balloon)
            {
                textDict.TryGetValue(kvp.Key, out int value);
                count = Math.Min(count, value / kvp.Value);
            }

            return count;
            
        }
    }
}
