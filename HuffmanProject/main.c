#include <stdio.h>
#include <stdlib.h>

struct TreeNode
{
	unsigned char character;         // 4 variables in tree node   
	int frequency;                   // Frequency of the character
    struct TreeNode* left;
    struct TreeNode* right;
};


struct listNode
{
	struct TreeNode* treeNode;
	struct listNode* next;
};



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
            return NULL;
        }

        parent->left = left;
        parent->right = right;

        struct listNode* newHead = sorting(*head, parent);

        if (newHead == NULL)
        {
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






int main()
{
    FILE* file = fopen("test.txt", "rb");


    if (file == NULL)
    {
        printf("Error opening file.\n");
        return 1;
    }
    else
    {
        printf("File opened successfully.\n");
    }



    int freq[256] = { 0 };

    int c = fgetc(file);



    while (c != EOF)
    {
        printf("%c", c);
        freq[c]++;
        c = fgetc(file);
    }

    printf("\n\nFrequency Table:\n");

    for (int i = 0; i < 256; i++)
    {
        if (freq[i] > 0)
        {
            printf("%c : %d\n", i, freq[i]);
        }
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
                return 1;
            }

            struct listNode* newHead = sorting(head, node);

            if (newHead == NULL)
            {
                free(node);
                return 1;
            }

            head = newHead;
        }
    }

    printf("\nSorted Linked List:\n");

    struct listNode* current = head;

    while (current != NULL)
    {
        printf("%c : %d\n", current->treeNode->character,
            current->treeNode->frequency);

        current = current->next;
    }
    if (head == NULL)
    {
        printf("\nEmpty file.\n");
        return 0;
    }

    struct TreeNode* root = buildHuffmanTree(&head);

    if (root == NULL)
    {
        printf("Error building Huffman Tree.\n");
        return 1;
    }

    printf("\nHuffman Tree created successfully.\n");
    printf("Root Frequency: %d\n", root->frequency);
    char codes[256][256] = { 0 };
    char code[256];

    generateCodes(root, code, 0, codes);

    printf("\nHuffman Codes:\n");

    for (int i = 0; i < 256; i++)
    {
        if (freq[i] > 0)
        {
            printf("%c : %s\n", i, codes[i]);
        }
    }


    freeTree(root);

    return 0;
}       
 