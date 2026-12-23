#ifndef COMPRESSION_H
#define COMPRESSION_H

#include "huffman.h"

int compressFile(const char* inputFile, const char* compressedFile, const char* codesFile);

int decompressFile(const char* compressedFile, const char* codesFile, const char* outputFile);

#endif