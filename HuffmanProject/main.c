#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#include "huffman.h"
#include "compression.h"
#include "decompression.h"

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

    char* filename = argv[2];
    char compressedFile[1100];
    char codesFile[1100];
    char outputFile[1100];

    // Decompression
    if (strcmp(argv[1], "-d") == 0)
    {
        char name[1100];

        if (strlen(filename) >= sizeof(name))
        {
            printf("Filename is too long.\n");
            return 1;
        }

        strcpy_s(name, sizeof(name), filename);

        int len = (int)strlen(name);

        if (len >= 4 && strcmp(name + len - 4, ".com") == 0)
        {
            name[len - 4] = '\0';
        }
        else
        {
            printf("Enter a .com file.\n");
            return 1;
        }

        if (snprintf(codesFile, sizeof(codesFile),
            "%s.cod", name) >= sizeof(codesFile) ||
            snprintf(outputFile, sizeof(outputFile),
                "%s.dec", name) >= sizeof(outputFile))
        {
            printf("Filename is too long.\n");
            return 1;
        }

        if (decompressFile(filename, codesFile, outputFile) != 0)
        {
            printf("Decompression failed.\n");
            return 1;
        }

        printf("Decompression successful!\n");
        printf("Output file: %s\n", outputFile);

        return 0;
    }


    // Compression
    snprintf(compressedFile, sizeof(compressedFile),
        "%s.com", filename);

    snprintf(codesFile, sizeof(codesFile),
        "%s.cod", filename);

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


    // Print frequency table
    printf("\nFrequency Table:\n");

    for (int i = 0; i < 256; i++)
    {
        if (freq[i] > 0)
        {
            printf("Byte %d : %d\n", i, freq[i]);
        }
    }


    // Print Huffman codes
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