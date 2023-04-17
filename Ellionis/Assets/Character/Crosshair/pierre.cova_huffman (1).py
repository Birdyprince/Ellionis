__license__ = 'Junior (c) EPITA'
__docformat__ = 'reStructuredText'
__revision__ = '$Id: huffman.py 2023-03-24'

"""
Huffman homework
2023-03
@author: pierre.cova
"""

from algo_py import bintree
#from algo_py import heap


###############################################################################
# Do not change anything above this line, except your login!
# Do not add any import

###############################################################################
## COMPRESSION

def build_frequency_list(dataIN):
    """
    Builds a tuple list of the character frequencies in the input.
    """
    # FIXME


def build_Huffman_tree(inputList):
    """
    Processes the frequency list into a Huffman tree according to the algorithm.
    """

    def test_build_Huffman_tree():
        # Test case 1
        inputList1 = [(2, 'a'), (3, 'b'), (1, 'c'), (4, 'd'), (1, 'e')]
        expectedTree1 = bintree.BinTree('.',
                                        bintree.BinTree('.',
                                                        bintree.BinTree('a'),
                                                        bintree.BinTree('c')),
                                        bintree.BinTree('.',
                                                        bintree.BinTree('.',
                                                                        bintree.BinTree('b'),
                                                                        bintree.BinTree('e')),
                                                        bintree.BinTree('d')))

        result1 = build_Huffman_tree(inputList1)
        if result1 == expectedTree1:
            print("Test case 1: Passed")
        else:
            raise Exception("Test case 1: Failed")

        # Add more test cases as needed

    test_build_Huffman_tree()






    pass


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
