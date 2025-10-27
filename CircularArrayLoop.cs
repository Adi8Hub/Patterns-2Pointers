public bool CircularArrayLoop(int[] nums) 
{
    int n = nums.Length;

    for (int i = 0; i < n; i++)
    {
        if (nums[i] == 0) continue; // already visited

        bool isForward = nums[i] > 0;
        int slow = i, fast = i;

        while (true)
        {
            slow = GetNext(nums, slow, isForward);
            fast = GetNext(nums, fast, isForward);
            if (fast != -1)
                fast = GetNext(nums, fast, isForward);

            if (slow == -1 || fast == -1 || slow == fast)
                break;
        }

        if (slow != -1 && slow == fast)
            return true;

        // Mark all visited elements as 0
        int index = i;
        int sign = nums[i];
        while (nums[index] * sign > 0)
        {
            int next = ((index + nums[index]) % n + n) % n;
            nums[index] = 0;
            index = next;
        }
    }

    return false;
}

private int GetNext(int[] nums, int index, bool isForward) {
    bool direction = nums[index] > 0;
    if (isForward != direction) return -1;
    int next = (index + nums[index]) % nums.Length;
    if (next < 0) next += nums.Length;
    if (next == index) return -1;
    return next;
}
