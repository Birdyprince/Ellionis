__license__ = 'Junior (c) EPITA'
__docformat__ = 'reStructuredText'
__revision__ = '$Id: huffman.py 2023-03-24'

"""
Huffman homework
2023-03
@author: pierre.cova
"""
import sys
sys.path.append('C:\\Users\\pierr\\Downloads')

# -*- coding: utf-8 -*-
"""
Minimum Heap for students (first year)
@author: Nathalie

Heaps are represented using the hierarchical numbering
    H[1] contains the root
    if H[i] is the current node:
        H[2*i] contains its left child
        H[2*i+1] contains its right child
    H[0] is unused

Elements in heaps are pairs (value, elt) where 
    - value is used for the priority (numeral type)
    - elt can be of any type
"""


class Heap:
    def __init__(self):
        """Init heap."""

        self.elts = [None]

    def isempty(self):
        """Check whether heap is empty.

        Returns:
            bool: True if heap is empty, False otherwise.

        """
        return len(self.elts) == 1

    def push(self, x):
        """Add an element to the heap.

        Args:
            x (value, elt): pair to add.

        Returns:
            Heap: The updated heap.

        """
        self.elts.append(x)
        i = len(self.elts) - 1
        while (i > 1) and x[0] < self.elts[i // 2][0]:
            (self.elts[i], self.elts[i // 2]) = (self.elts[i // 2], self.elts[i])
            i = i // 2
        return self

    def pop(self):
        """Remove and return first element from the heap.

        Returns:
            (num, any): Element from the heap.

        Raises:
            IndexError: If heap is empty.

        """
        e = self.elts[1]
        self.elts[1] = self.elts[len(self.elts) - 1]
        self.elts.pop()
        n = len(self.elts) - 1
        ok = False
        i = 1
        while (i <= n // 2) and not ok:
            j = 2 * i
            if (j + 1 <= n) and (self.elts[j + 1][0] < self.elts[j][0]):
                j = j + 1
            if self.elts[i][0] > self.elts[j][0]:
                (self.elts[i], self.elts[j]) = (self.elts[j], self.elts[i])
                i = j
            else:
                ok = True
        return e


class BinTree:
    def __init__(self, key, left, right):
        """
        Init Tree
        """
        self.key = key
        self.left = left
        self.right = right

def __height(ref):
    """Compute height of Tree.

    Args:
        ref (BinTree).

    Returns:
        int: The maximum depth of any leaf.

    """

    if ref == None:
        return -1
    else:
        return 1 + max(__height(ref.left), __height(ref.right))

def prettyprint(root, digits=1):
    """
    display in ASCII the tree root
    digits: maximum nb digits of keys (when int)
    """
    nodes = [root]
    level = 1
    maxLevel = __height(root) + 1 + digits // 2
    while level <= (maxLevel-digits//2):
        floor = maxLevel - level
        edgeLines = 2 ** (max(floor - 1, 0))
        firstSpaces = 2 ** floor - 1
        betweenSpaces = 2 ** (floor + 1) - 1
        print(' ' * (firstSpaces - digits // 2), end='')
        newNodes = []
        for node in nodes:
            if node != None:
                if node.key != None:
                    print(node.key, end='')
                else:
                    print('.', end='')
                newNodes.append(node.left)
                newNodes.append(node.right)
            else:
                newNodes.append(None)
                newNodes.append(None)
                print(' ' * digits, end='')
            print(' ' * (betweenSpaces-digits+1), end='')
        print()
        if level < (maxLevel-digits//2):
            for i in range(1, edgeLines + 1):
                for node in nodes:
                    print(' ' * (firstSpaces - i), end='')
                    if node == None:
                        print(' ' * (2 * edgeLines + i + 1), end='')
                    else:
                        if node.left != None:
                            print('/', end='')
                        else:
                            print(' ', end='')
                        print(' ' * (2 * i - 1), end='')
                        if node.right != None:
                            print('\\', end='')
                        else:
                            print(' ', end='')
                        if node != nodes[-1]:
                            print(' ' * (2 * edgeLines - i), end='')
                print()
        nodes = newNodes
        level += 1

###############################################################################
# Do not change anything above this line, except your login!
# Do not add any import

###############################################################################
## COMPRESSION

def build_frequency_list(dataIN):
    """
    Builds a tuple list of the character frequencies in the input.
    """
    histogram = [0] * 256
    L = []

    for char in dataIN:
        found = False
        i = 0
        while not found and i < len(L):
            if L[i] == char:
                found = True
            else:
                i += 1

        if found:
            histogram[i] += 1
        else:
            L.append(char)
            histogram[len(L) - 1] = 1

    L1 = []
    for i in range(len(L)):
        L1.append((histogram[i], L[i]))
    return L1


def build_Huffman_tree(inputList):
    L = build_frequency_list(inputList)
    heap = Heap()
    for freq, char in L:
        heap.push((freq, BinTree(None, None, BinTree(char, None, None))))

    def build_tree(heaph):
        """
            Builds the huffman tree from a heap
        """

        Bleftfreq, Bleftnode = heaph.pop()
        if heaph.isempty():
            return Bleftnode
        else:
            Brightfreq, Brightnode = heaph.pop()
            combinedtree = BinTree(None, Bleftnode, Brightnode)
            heaph.push((Bleftfreq + Brightfreq, combinedtree))

        return build_tree(heaph)

    return build_tree(heap)


L = "babare"
HT = build_Huffman_tree(L)
prettyprint(HT)
def test_build_Huffman_tree():

    test_build_Huffman_tree()








def encode_data(huffmanTree, dataIN):
    """
    Encodes the input string to its binary string representation.
    """
    # FIXME
    pass


def encode_tree(huffmanTree):
    """
    Encodes a huffman tree to its binary representation using a preOrder traversal:
        * each leaf key is encoded into its binary representation on 8 bits preceded by '1'
        * each time we go left we add a '0' to the result
    """
    # FIXME
    pass


def to_binary(dataIN):
    """
    Compresses a string containing binary code to its real binary value.
    """
    # FIXME
    pass


def compress(dataIn):
    """
    The main function that makes the whole compression process.
    """
    
    # FIXME
    pass

    
################################################################################
## DECOMPRESSION

def decode_data(huffmanTree, dataIN):
    """
    Decode a string using the corresponding huffman tree into something more readable.
    """
    # FIXME
    pass

    
def decode_tree(dataIN):
    """
    Decodes a huffman tree from its binary representation:
        * a '0' means we add a new internal node and go to its left node
        * a '1' means the next 8 values are the encoded character of the current leaf         
    """
    # FIXME
    pass


def from_binary(dataIN, align):
    """
    Retrieve a string containing binary code from its real binary value (inverse of :func:`toBinary`).
    """
    # FIXME
    pass


def decompress(data, dataAlign, tree, treeAlign):
    """
    The whole decompression process.
    """
    # FIXME
    pass
