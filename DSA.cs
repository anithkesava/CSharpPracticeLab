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

    }
}
