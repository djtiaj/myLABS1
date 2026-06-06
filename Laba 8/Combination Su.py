class Solution(object):
    def combinationSum(self, candidates, target):

        result = []
        
        def backtrack(i, cur, total):

            if total == target:
                result.append(list(cur))
                return

            if i >= len(candidates) or total > target:
                return
                
            cur.append(candidates[i])

            backtrack(i, cur, total + candidates[i])

            cur.pop()
            backtrack(i + 1, cur, total)
            
        backtrack(0, [], 0)
        return result