from bintree import BinTree
from bintree_prettyprint import prettyprint

HT = BinTree(None,
             BinTree(None, 
                     BinTree(None, 
                             BinTree('m', None, None),
                             BinTree(None,
                                     BinTree(None, 
                                             BinTree('s', None, None),
                                             BinTree('i', None, None)
                                             ),
                                     BinTree('u', None, None)
                                     )
                            ),
                     BinTree('a', None, None)
                     ),
             BinTree(None,
                     BinTree(' ', None, None),
                     BinTree(None,
                             BinTree(None,
                                     BinTree('n', None, None),
                                     BinTree('f', None, None)
                                     ),
                             BinTree('h', None, None)
                             )
                    )
            )

prettyprint(HT,1)

def encode_data(huffmanTree, dataIN):
    map=[]
    def __build_mapping_table(huffmanTree,code,map):
        if(huffmanTree.left):
            __build_mapping_table(huffmanTree.left,code+"0",map)
        if(huffmanTree.right):
            __build_mapping_table(huffmanTree.right,code+"1",map)
        if(huffmanTree.left==None and huffmanTree.right==None):
            map.append((huffmanTree.key,code))
    __build_mapping_table(huffmanTree,"",map)

    res="";
    for i in range(len(dataIN)):
        char = dataIN[i]
        j = 0
        while j < len(map) and map[j][0]  != char:
            j+=1
        str=map[j][1]
        res+=str
    return res

encoded_data = encode_data(HT, 'um ah human huffman is fun i am a fan ha ha ha ha ha ha')
print(encoded_data)
if encoded_data == '001100010011111011100110000111001011100111101110100001110010001010010010110100111100100010110010001001101101011100101110110111011011101101110110111011011101':
    print('OK')
else:
    print ('KO')
