#include <stdio.h>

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

    return 0;
}