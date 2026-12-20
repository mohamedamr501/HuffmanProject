#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#include "huffman.h"
#include "compression.h"

int main()
{
    char filename[1024];

    printf("Enter file name or path: ");

    if (fgets(filename, sizeof(filename), stdin) == NULL)
    {
        return 1;
    }

    filename[strcspn(filename, "\n")] = '\0';
    
    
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