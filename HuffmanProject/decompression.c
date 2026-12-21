#include <stdio.h>
#include <stdlib.h>
#include "huffman.h"
#include "decompression.h"



// 1 Insert Code Function
// Inserts each character into the Huffman Tree


static int insertCode(struct TreeNode* root,
    unsigned char ch, const char* code)
{
    struct TreeNode* temp = root;

    if (root == NULL || code == NULL || code[0] == '\0')
        return 1;

    for (int i = 0; code[i] != '\0'; i++)
    {
        if (temp->frequency == 1)
            return 1;

        if (code[i] == '0')
        {
            if (temp->left == NULL)
                temp->left = createTreeNode(0, 0);

            temp = temp->left;
        }

        else if (code[i] == '1')
        {
            if (temp->right == NULL)
                temp->right = createTreeNode(0, 0);

            temp = temp->right;
        }

        else
            return 1;

        if (temp == NULL)
            return 1;
    }

    if (temp->frequency == 1 ||
        temp->left != NULL || temp->right != NULL)
        return 1;

    temp->character = ch;
    temp->frequency = 1;

    return 0;
}



// 2. Read Codes File Function
// Reads the COD file and builds the tree


static int readCodesFile(const char* codesFile,
    struct TreeNode** root,
    int* padding)
{
    int n, ch;
    char code[256];
    int seen[256] = { 0 };

    *root = NULL;

    FILE* file = fopen(codesFile, "r");

    if (file == NULL)
    {
        printf("Cannot open COD file.\n");
        return 1;
    }

    if (fscanf_s(file, "%d", padding) != 1 ||
        *padding < 0 || *padding > 7)
    {
        fclose(file);
        return 1;
    }

    if (fscanf_s(file, "%d", &n) != 1 ||
        n < 0 || n > 256)
    {
        fclose(file);
        return 1;
    }

    *root = createTreeNode(0, 0);

    if (*root == NULL)
    {
        fclose(file);
        return 1;
    }

    for (int i = 0; i < n; i++)
    {
        if (fscanf_s(file, "%d %255s",
            &ch, code, 256u) != 2 ||
            ch < 0 || ch > 255 ||
            seen[ch] == 1)
        {
            freeTree(*root);
            *root = NULL;
            fclose(file);
            return 1;
        }

        seen[ch] = 1;

        if (insertCode(*root, (unsigned char)ch, code) != 0)
        {
            freeTree(*root);
            *root = NULL;
            fclose(file);
            return 1;
        }
    }

    fclose(file);

    return 0;
}


// 3. Decode File Function
// Converts compressed bits into original characters

static int decodeFile(const char* compressedFile,
    const char* outputFile,
    struct TreeNode* root, int padding)
{
    FILE* input = fopen(compressedFile, "rb");

    if (input == NULL)
    {
        printf("Cannot open COM file.\n");
        return 1;
    }

    int byte = fgetc(input);

    if (ferror(input) || (byte == EOF && padding != 0))
    {
        fclose(input);
        return 1;
    }

    FILE* output = fopen(outputFile, "wb");

    if (output == NULL)
    {
        printf("Cannot create output file.\n");
        fclose(input);
        return 1;
    }

    struct TreeNode* temp = root;

    int nextByte, bit, lastBit;
    int error = 0;

    while (byte != EOF)
    {
        nextByte = fgetc(input);

        if (ferror(input))
        {
            error = 1;
            break;
        }

        lastBit = 0;

        if (nextByte == EOF)
            lastBit = padding;

        for (int i = 7; i >= lastBit; i--)
        {
            bit = (byte >> i) & 1;

            if (bit == 0)
                temp = temp->left;
            else
                temp = temp->right;

            if (temp == NULL)
            {
                error = 1;
                break;
            }

            if (temp->frequency == 1)
            {
                if (fputc(temp->character, output) == EOF)
                {
                    error = 1;
                    break;
                }

                temp = root;
            }
        }

        if (error == 1)
            break;

        byte = nextByte;
    }

    if (temp != root)
        error = 1;

    fclose(input);

    if (fclose(output) != 0)
        error = 1;

    if (error == 1)
    {
        remove(outputFile);
        printf("Error during decompression.\n");
    }

    return error;
}



// 4. Decompress File Function
// Controls the whole decompression process


int decompressFile(const char* compressedFile,
    const char* codesFile,
    const char* outputFile)
{
    struct TreeNode* root = NULL;
    int padding = 0;
    int result;

    if (readCodesFile(codesFile, &root, &padding) != 0)
    {
        printf("Error reading Huffman codes.\n");
        return 1;
    }

    result = decodeFile(compressedFile, outputFile,
        root, padding);

    freeTree(root);

    return result;
}