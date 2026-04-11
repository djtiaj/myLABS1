class Solution(object):
    def topKFrequent(self, nums, k):

        count = {}
        for x in nums:
            count[x] = count.get(x, 0) + 1

        buckets = [[] for _ in range(len(nums) + 1)]
        
        for num, freq in count.items():
            buckets[freq].append(num)
        res = []

        for freq in range(len(nums), 0, -1):
            for num in buckets[freq]:
                res.append(num)
                if len(res) == k:
                    return res