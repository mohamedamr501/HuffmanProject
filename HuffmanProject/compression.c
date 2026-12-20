
#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#include "compression.h"

int compressFile(const char* inputFile,
    const char* compressedFile,
    const char* codesFile)
{
    int freq[256] = { 0 };
    char codes[256][256] = { 0 };

    if (getHuffmanCodes(inputFile, freq, codes) != 0)
    {
        printf("Error generating Huffman codes.\n");
        return 1;
    }

    int uniqueBytes = 0;
    long long totalBits = 0;

    for (int i = 0; i < 256; i++)
    {
        if (freq[i] > 0)
        {
            uniqueBytes++;
            totalBits += (long long)freq[i] * strlen(codes[i]);
        }
    }

    int paddingBits = (8 - (totalBits % 8)) % 8;

    FILE* cod = fopen(codesFile, "w");

    if (cod == NULL)
    {
        printf("Error creating COD file.\n");
        return 1;
    }

    fprintf(cod, "%d\n", paddingBits);
    fprintf(cod, "%d\n", uniqueBytes);

    for (int i = 0; i < 256; i++)
    {
        if (freq[i] > 0)
        {
            fprintf(cod, "%d %s\n", i, codes[i]);
        }
    }

    if (fclose(cod) != 0)
    {
        printf("Error closing COD file.\n");
        return 1;
    }

    FILE* input = fopen(inputFile, "rb");

    if (input == NULL)
    {
        printf("Error opening input file.\n");
        return 1;
    }

    FILE* output = fopen(compressedFile, "wb");

    if (output == NULL)
    {
        printf("Error creating COM file.\n");
        fclose(input);
        return 1;
    }

    unsigned char buffer = 0;
    int bitcount = 0;
    int c;

    while ((c = fgetc(input)) != EOF)
    {
        char* code = codes[(unsigned char)c];

        for (int i = 0; code[i] != '\0'; i++)
        {
            buffer = (buffer << 1) | (code[i] - '0');
            bitcount++;

            if (bitcount == 8)
            {
                if (fputc(buffer, output) == EOF)
                {
                    printf("Error writing compressed data.\n");
                    fclose(input);
                    fclose(output);
                    return 1;
                }

                buffer = 0;
                bitcount = 0;
            }
        }
    }

    if (bitcount > 0)
    {
        buffer <<= (8 - bitcount);

        if (fputc(buffer, output) == EOF)
        {
            printf("Error writing compressed data.\n");
            fclose(input);
            fclose(output);
            return 1;
        }
    }

    fclose(input);

    if (fclose(output) != 0)
    {
        printf("Error closing COM file.\n");
        return 1;
    }

    return 0;
}
