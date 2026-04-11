class MyQueue(object):

    def __init__(self):
        self.in_stack = []
        self.out_stack = []

    def push(self, x):
        self.in_stack.append(x)

    def _move_if_needed(self):

        if not self.out_stack:
            while self.in_stack:
                self.out_stack.append(self.in_stack.pop())

    def pop(self):

        self._move_if_needed()
        return self.out_stack.pop()

    def peek(self):

        self._move_if_needed()
        return self.out_stack[-1]

    def empty(self):
        
        return (not self.in_stack) and (not self.out_stack)