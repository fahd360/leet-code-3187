public class Solution {

    public class arr
    {
        private int _n = 0;
        public  int[] BluidTheTree(int[] arr)
        {
            int n = arr.Length;
            int[] tree = new int[n * 2];
            arr.CopyTo(tree, n );
            for (int i = n - 1; i >= 1; i--)
            {
                tree[i] = tree[i*2]+tree[(i*2)+1];
            }
            _n = n;
            return tree;
        }

        public  int FindSum(int l, int r , int[] arr)
        {
            int ans = 0;
            l += _n;
            r += _n;
            while (l <= r)
            {
                if (l % 2 == 1)
                {
                    ans += arr[l];
                    l += 1;
                }

                if (r % 2 == 0)
                {
                    ans += arr[r];
                    r -= 1;
                }
                r /= 2;
                l /= 2;
            }
            return ans;
        }

        public int[] Update(int i, int v, int[] arr)
        {
            i += _n;
            arr[i] = v;
            while (i != 1)
            {
                i /= 2;
                arr[i] = arr[i*2]+ arr[(i*2)+1];
            }
            return arr;
        }
    }
    public static int[] MakeNewArray(int[] arr)
    {
        int[] newArr = new int[arr.Length];
        newArr[0] = 0;
        for (int i = 1; i < arr.Length - 1; i++)
        {
            if (arr[i] > arr[i - 1] && arr[i] > arr[i + 1])
            {
                newArr[i] = 1;
            }
            else
            {
                newArr[i] = 0;
            }
        }
        return newArr;
    }

    public IList<int> CountOfPeaks(int[] nums, int[][] queries) {
  int[] newArr = MakeNewArray(nums);
        var t = new arr(); 
        int [] tree = t.BluidTheTree(newArr);
        List<int> output = new(10);
        
        for (int row = 0; row < queries.GetLength(0); row++)
        {
            if (queries[row][0] == 1)
            {
                int l = queries[row][1];
                int r = queries[row][2];
                if (l + 1 > r - 1)
                {
                    output.Add(0);
                }
                else
                {
                    output.Add(t.FindSum(l + 1, r - 1, tree));
                }
            }
            else
            {
                int index = queries[row][1];
                nums[index] = queries[row][2];
                int p1 = index - 1;
                if (p1 > 0 && p1 < newArr.Length - 1)
                {
                    if (nums[p1] > nums[p1 - 1] && nums[p1] > nums[p1 + 1])
                    {
                        newArr[p1] = 1;
                        t.Update(p1, 1, tree);
                    }
                    else
                    {
                        newArr[p1] = 0;
                        t.Update(p1, 0, tree);
                    }
                }

                if (index > 0 && index < newArr.Length - 1)
                {
                    if (nums[index] > nums[index - 1] && nums[index] > nums[index + 1])
                    {
                        newArr[index] = 1;
                        t.Update(index, 1, tree);
                    }
                    else
                    {
                        newArr[index] = 0;
                        t.Update(index, 0, tree);
                    }
                }
                int p2 = index + 1;
                if (p2 > 0 && p2 < newArr.Length - 1)
                {
                    if (nums[p2] > nums[p2 - 1] && nums[p2] > nums[p2 + 1])
                    {
                        newArr[p2] = 1;
                        t.Update(p2, 1, tree);
                    }
                    else
                    {
                        newArr[p2] = 0;
                        t.Update(p2, 0, tree);
                    }
                }            
            }
        }      return output;
    }
}