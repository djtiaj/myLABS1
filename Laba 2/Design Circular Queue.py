class MyCircularQueue(object):

    def __init__(self, k):

        self.k = k
        self.arr = [0] * k
        self.head = 0
        self.tail = 0
        self.count = 0

    def enQueue(self, value):

        if self.isFull():
            return False

        self.arr[self.tail] = value
        self.tail = (self.tail + 1) % self.k
        self.count += 1
        return True

    def deQueue(self):

        if self.isEmpty():
            return False
        self.head = (self.head + 1) % self.k
        self.count -= 1
        return True

    def Front(self):

        if self.isEmpty():
            return -1
        return self.arr[self.head]

    def Rear(self):

        if self.isEmpty():
            return -1
        last_index = (self.tail - 1 + self.k) % self.k
        return self.arr[last_index]

    def isEmpty(self):

        return self.count == 0

    def isFull(self):

        return self.count == self.k