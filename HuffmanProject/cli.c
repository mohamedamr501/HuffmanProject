#include <stdio.h>

void printguide(void)
{
	printf("available commands:\n");
	printf("application.exe -c filename\n");
	printf("application.exe -d filename\n");


}
int checkArguments(int argc)
{
	if (argc != 3)
	{
		printguide();
		return 0;
	}
	return 1;
 }


