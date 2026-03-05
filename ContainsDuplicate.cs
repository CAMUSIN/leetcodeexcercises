public class Duplicate {
    // O(n^2) time complexity
    public bool ContainsDuplicateN2(int[] nums) {
        for(int i = 0; i < nums.Length; i++){
            for(int j = 1; j < nums.Length; j++){
                if(nums[i] == nums[j]){
                    return true;
                }
            }
        }
        return false;
    }

    // O(n) time complexity
    public bool ContainsDuplicateN(int[] nums) {
        HashSet<int> set = new HashSet<int>();

        foreach(int num in nums){
            if(set.Contains(num)){
                return true;
            }
            set.Add(num);
        }
        return false;
    }
}