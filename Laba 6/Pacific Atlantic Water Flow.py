class Solution(object):
    def pacificAtlantic(self, heights):

        if not heights or not heights[0]:
            return []
            
        rows, cols = len(heights), len(heights[0])
        pacific_reachable = set()
        atlantic_reachable = set()
        
        def dfs(r, c, reachable, prev_height):
    
            if (r < 0 or r >= rows or c < 0 or c >= cols or 
                (r, c) in reachable or heights[r][c] < prev_height):
                return
                
 
            reachable.add((r, c))
            

            dfs(r + 1, c, reachable, heights[r][c])
            dfs(r - 1, c, reachable, heights[r][c])
            dfs(r, c + 1, reachable, heights[r][c])
            dfs(r, c - 1, reachable, heights[r][c])

        for r in range(rows):

            dfs(r, 0, pacific_reachable, heights[r][0])

            dfs(r, cols - 1, atlantic_reachable, heights[r][cols - 1])

        for c in range(cols):
   
            dfs(0, c, pacific_reachable, heights[0][c])

            dfs(rows - 1, c, atlantic_reachable, heights[rows - 1][c])
            

        result = []
        for r in range(rows):
            for c in range(cols):
                if (r, c) in pacific_reachable and (r, c) in atlantic_reachable:
                    result.append([r, c])
                    
        return result