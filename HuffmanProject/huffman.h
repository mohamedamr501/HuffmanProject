#pragma once
struct TreeNode
{
    unsigned char character;
    int frequency;
    struct TreeNode* left;
    struct TreeNode* right;
};

struct listNode
{
    struct TreeNode* treeNode;
    struct listNode* next;
};

struct TreeNode* createTreeNode(unsigned char character, int frequency);

struct listNode* sorting(struct listNode* head, struct TreeNode* treeNode);

struct TreeNode* removeFirst(struct listNode** head);

struct TreeNode* buildHuffmanTree(struct listNode** head);

void generateCodes(struct TreeNode* root, char code[],
    int depth, char codes[256][256]);

void freeTree(struct TreeNode* root);

int getHuffmanCodes(const char* filename, int freq[256],
    char codes[256][256]);