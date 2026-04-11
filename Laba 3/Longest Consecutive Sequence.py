class Solution(object):
    def longestConsecutive(self, nums):

        s = set(nums)
        best = 0

        for num in s:
            if num - 1 not in s:
                length = 1
                cur = num
                while cur + 1 in s:
                    cur += 1
                    length += 1
                best = max(best, length)

        return best