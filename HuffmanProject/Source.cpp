
#include <windows.h>

#define BROWSE_BUTTON 1

LRESULT CALLBACK WindowProc(HWND hwnd, UINT uMsg,
    WPARAM wParam, LPARAM lParam)
{
    switch (uMsg)
    {
    case WM_CREATE:
        CreateWindowA(
            "STATIC",
            "Huffman Compression Project",
            WS_VISIBLE | WS_CHILD,
            250, 70, 300, 30,
            hwnd, NULL, NULL, NULL
        );

        CreateWindowA(
            "BUTTON",
            "Browse",
            WS_VISIBLE | WS_CHILD | BS_PUSHBUTTON,
            300, 150, 150, 40,
            hwnd, (HMENU)BROWSE_BUTTON, NULL, NULL
        );
        return 0;

    case WM_COMMAND:
        if (LOWORD(wParam) == BROWSE_BUTTON)
        {
            MessageBoxA(hwnd,
                "Browse button clicked!",
                "Huffman",
                MB_OK);
        }
        return 0;

    case WM_DESTROY:
        PostQuitMessage(0);
        return 0;
    }

    return DefWindowProc(hwnd, uMsg, wParam, lParam);
}

int WINAPI WinMain(HINSTANCE hInstance,
    HINSTANCE hPrevInstance,
    LPSTR lpCmdLine,
    int nCmdShow)
{
    const char CLASS_NAME[] = "HuffmanWindow";

    WNDCLASSA wc = {};
    wc.lpfnWndProc = WindowProc;
    wc.hInstance = hInstance;
    wc.lpszClassName = CLASS_NAME;
    wc.hbrBackground = (HBRUSH)(COLOR_WINDOW + 1);

    RegisterClassA(&wc);

    HWND hwnd = CreateWindowExA(
        0, CLASS_NAME, "Huffman Compression",
        WS_OVERLAPPEDWINDOW,
        CW_USEDEFAULT, CW_USEDEFAULT,
        800, 500,
        NULL, NULL, hInstance, NULL
    );

    if (!hwnd) return 1;

    ShowWindow(hwnd, nCmdShow);

    MSG msg = {};
    while (GetMessage(&msg, NULL, 0, 0) > 0)
    {
        TranslateMessage(&msg);
        DispatchMessage(&msg);
    }

    return 0;
}
