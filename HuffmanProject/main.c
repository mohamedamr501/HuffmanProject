#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#include "huffman.h"
#include "compression.h"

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
        printf("Decompression is not applied yet.\n");
        return 1;
    }
    char* filename = argv[2];
    char compressedFile[1100];
    char codesFile[1100];

    snprintf(compressedFile, sizeof(compressedFile), "%s.com", filename);
    snprintf(codesFile, sizeof(codesFile), "%s.cod", filename);

    if (compressFile(filename, compressedFile, codesFile) != 0)
    {
        printf("Compression failed.\n");
        return 1;
    }

    printf("Compression successful!\n");
    int freq[256] = { 0 };
    char codes[256][256] = { 0 };

    if (getHuffmanCodes(filename, freq, codes) != 0)
    {
        printf("Error processing file.\n");
        return 1;
    }

    printf("\nFrequency Table:\n");

    for (int i = 0; i < 256; i++)
    {
        if (freq[i] > 0)
        {
            printf("Byte %d : %d\n", i, freq[i]);
        }
    }

    printf("\nHuffman Codes:\n");

    for (int i = 0; i < 256; i++)
    {
        if (freq[i] > 0)
        {
            printf("Byte %d : %s\n", i, codes[i]);
        }
    }

    return 0;
}