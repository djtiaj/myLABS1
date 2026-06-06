class Solution(object):
    def canFinish(self, numCourses, prerequisites):

        graph = {i: [] for i in range(numCourses)}
        for course, prereq in prerequisites:
            graph[prereq].append(course)
            

        state = [0] * numCourses
        

        def has_cycle(v):
            if state[v] == 1: 
                return True
            if state[v] == 2:
                return False

            state[v] = 1

            for neighbor in graph[v]:
                if has_cycle(neighbor):
                    return True

            state[v] = 2
            return False

        for course in range(numCourses):
            if state[course] == 0:
                if has_cycle(course):
                    return False 
                    
        return True