public class NumArray {

    private  int[] _tree;
    private  int _n = 0;
    public NumArray(int[] nums)
    {
        _tree = new int[2*nums.Length];
        int n = nums.Length;
        _n = n;
        nums.CopyTo(_tree, n);
        for (int i = n - 1; i >= 1; i--)
        {
            _tree[i] = _tree[i * 2] + _tree[i * 2 + 1];
        }
    }
    
    public void Update(int index, int val)
    {
        index += _n;
        _tree[index] = val;
        
        while (index > 1)
        {
            index /= 2;
            _tree[index] = _tree[index * 2] + _tree[index * 2 + 1];
        }
    }
    
    public int SumRange(int left, int right)
    {
        int ans = 0;

        left += _n;
        right += _n;
        while (left <= right)
        {

            if (left % 2 == 1)
            {
                ans += _tree[left];
                left --;
            }

            if (right % 2 == 0)
            {
                ans += _tree[right];
                right --;
            }
            left /= 2;
            right /= 2;
        }

        return ans;
    }
}

