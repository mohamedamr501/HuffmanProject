#include <stdio.h>
#include <stdlib.h>
#include "compression.h"

int compressFile(const char* inputFile, const char* outputFile)
{
	int freq[256] = { 0 };
	char codes[256][256] = { 0 };

	if (getHuffmanCodes(inputFile, freq, codes) != 0)
	{
		printf("Error generating Huffman codes. \n");
		return 1;
	}
	FILE* input = fopen(inputFile, "rb");

	if (input == NULL) 
	{
		printf("Error openning input file.\n");
		return 1;
	}

	FILE* output = fopen(outputFile, "wb");

	if (output == NULL)
	{
		printf("Error creating output file.\n");
		fclose(input);
		return 1;
	}

	if (fwrite(freq, sizeof(int), 256, output) != 256)
	{
		printf("Error writing frequency table.\n");
		fclose(input);
		fclose(output);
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

	if (fclose(input) != 0)
	{
		printf("Error closing input file.\n");
		fclose(output);
		return 1;
	}

	if (fclose(output) != 0)
	{
		printf("Error closing output file.\n");
		return 1;
	}


	return 0;
}