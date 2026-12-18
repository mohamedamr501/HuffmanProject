#include <stdio.h>
#include <stdlib.h>
#include <string.h>

struct TreeNode
{
	unsigned char character;         // 4 variables in tree node   \\change the unsieegned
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
	newNode->character = character;
	newNode->frequency = frequency;
	newNode->left = NULL;
	newNode->right = NULL;
	return newNode;

}


int checkArguments(int argc);
int checkCommand(char* command);


int main(int argc, char* argv[])
{
    if (checkArguments(argc) == 0)
    {
        return 1;
    }

    if (checkCommand(argv[1]) == 0)
    {
        return 1;
    }
    if (strcmp(argv[1], "-d") == 0)
    {
        printf("Decompression is not  applied yet.\n");
        return 1;
    }

    FILE* file = fopen(argv[2], "rb");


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

    return 0;
}