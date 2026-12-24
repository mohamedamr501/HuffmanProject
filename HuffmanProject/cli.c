#include <stdio.h>
#include <string.h>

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
int checkCommand(char* command)
{
	if (strcmp(command, "-c") == 0)
	{
		return 1;
	}
	if (strcmp(command, "-d") == 0)
	{
		return 1;
	}
	printf("Invalid command.\n");
	printguide();
	return 0;
}

