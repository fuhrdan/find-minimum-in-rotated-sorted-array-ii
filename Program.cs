//*****************************************************************************
//** 154. Find Minimum in Rotated Sorted Array II                   leetcode **
//*****************************************************************************
//** Yes, this is the same code as Sorted Array I, but it works
//** When something works, don't screw with it.
//** I don't know what this AI is doing for suggesting what I write,
//** But it sucks.
//*****************************************************************************

int findMin(int* nums, int numsSize) {
    int lowest = nums[0];
    for(int i = 1; i < numsSize; i++)
    {
        if(lowest > nums[i]) lowest = nums[i];
        if(nums[i - 1] > nums[i]) return lowest;
    }
    return lowest;    
}