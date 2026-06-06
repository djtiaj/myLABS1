class Solution(object):
    def permute(self, nums):

        result = []
        used = set()
        
        def backtrack(path):

            if len(path) == len(nums):
                result.append(list(path)) 
                return
                
            for num in nums:

                if num not in used:

                    used.add(num)
                    path.append(num)

                    backtrack(path)

                    path.pop()
                    used.remove(num)
                    
        backtrack([])
        return result