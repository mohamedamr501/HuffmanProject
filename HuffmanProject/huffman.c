#include <stdio.h>
#include <stdlib.h>
#include <limits.h>
#include "huffman.h"


struct TreeNode* createTreeNode(unsigned char character, int frequency) {


    struct TreeNode* newNode = (struct TreeNode*)malloc(sizeof(struct TreeNode));

    if (newNode == NULL)
    {
        return NULL;
    }
    newNode->character = character;
    newNode->frequency = frequency;
    newNode->left = NULL;
    newNode->right = NULL;
    return newNode;

}

struct listNode* sorting(struct listNode* head, struct TreeNode* treeNode)
{
    struct listNode* newNode = (struct listNode*)malloc(sizeof(struct listNode));
    if (newNode == NULL)
    {
        return NULL;
    }


    newNode->treeNode = treeNode;
    newNode->next = NULL;



    if (head == NULL || head->treeNode->frequency >= newNode->treeNode->frequency)
    {
        newNode->next = head;
        return newNode;
    }
    struct listNode* current = head;
    while (current->next != NULL && current->next->treeNode->frequency < newNode->treeNode->frequency)
    {
        current = current->next;
    }
    newNode->next = current->next;
    current->next = newNode;
    return head;
}

struct TreeNode* removeFirst(struct listNode** head)
{
    if (*head == NULL)
    {
        return NULL;
    }

    struct listNode* temp = *head;

    struct TreeNode* treeNode = temp->treeNode;

    *head = temp->next;

    free(temp);

    return treeNode;
}

struct TreeNode* buildHuffmanTree(struct listNode** head)
{
    while (*head != NULL && (*head)->next != NULL)
    {
        struct TreeNode* left = removeFirst(head);
        struct TreeNode* right = removeFirst(head);

        int sum = left->frequency + right->frequency;

        struct TreeNode* parent = createTreeNode(0, sum);

        if (parent == NULL)
        {
            freeTree(left);
            freeTree(right);
            return NULL;
        }

        parent->left = left;
        parent->right = right;

        struct listNode* newHead = sorting(*head, parent);

        if (newHead == NULL)
        {
            freeTree(parent);
            return NULL;
        }

        *head = newHead;
    }

    return removeFirst(head);
}

void generateCodes(struct TreeNode* root, char code[],
    int depth, char codes[256][256])
{
    if (root == NULL)
    {
        return;
    }

    if (root->left == NULL && root->right == NULL)
    {
        if (depth == 0)
        {
            code[0] = '0';
            depth = 1;
        }

        for (int i = 0; i < depth; i++)
        {
            codes[root->character][i] = code[i];
        }

        codes[root->character][depth] = '\0';

        return;
    }

    code[depth] = '0';
    generateCodes(root->left, code, depth + 1, codes);

    code[depth] = '1';
    generateCodes(root->right, code, depth + 1, codes);
}

void freeTree(struct TreeNode* root)
{
    if (root == NULL)
    {
        return;
    }
    freeTree(root->left);
    freeTree(root->right);

    free(root);
}


void freeList(struct listNode** head)
{
    while (*head != NULL)
    {
        freeTree(removeFirst(head));
    }
}

int getHuffmanCodes(const char* filename, int freq[256],
    char codes[256][256])
{
    FILE* file = fopen(filename, "rb");

    if (file == NULL)
    {
        return 1;
    }

    for (int i = 0; i < 256; i++)
    {
        freq[i] = 0;
        codes[i][0] = '\0';
    }

    int total = 0;
    int c = fgetc(file);

    while (c != EOF)
    {
        if (total == INT_MAX)
        {
            fclose(file);
            return 1;
        }

        freq[c]++;
        total++;
        c = fgetc(file);
    }

    if (ferror(file))
    {
        fclose(file);
        return 1;
    }

    fclose(file);

    struct listNode* head = NULL;

    for (int i = 0; i < 256; i++)
    {
        if (freq[i] > 0)
        {
            struct TreeNode* node = createTreeNode(i, freq[i]);

            if (node == NULL)
            {
                freeList(&head);
                return 1;
            }

            struct listNode* newHead = sorting(head, node);

            if (newHead == NULL)
            {
                freeTree(node);
                freeList(&head);
                return 1;
            }

            head = newHead;
        }
    }

    if (head == NULL)
    {
        return 0;
    }

    struct TreeNode* root = buildHuffmanTree(&head);

    if (root == NULL)
    {
        freeList(&head);
        return 1;
    }

    char code[256];

    generateCodes(root, code, 0, codes);

    freeTree(root);

    return 0;
}
