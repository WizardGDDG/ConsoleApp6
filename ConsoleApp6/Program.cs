using System;
using System.Runtime.InteropServices;

class Program
{
    [DllImport("user32.dll")]
    static extern int MessageBox(IntPtr hWnd, string text, string caption, int type);

    static void Main()
    {
        MessageBox(IntPtr.Zero, "Имя: Никита", "Обо мне", 0);
        MessageBox(IntPtr.Zero, "Профессия: Программист", "Обо мне", 0);
        MessageBox(IntPtr.Zero, "Город: Чита", "Обо мне", 0);
    }
}


class SimpleWindowCloser
{
    [DllImport("user32.dll")]
    private static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

    [DllImport("user32.dll")]
    private static extern IntPtr SendMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

    private const uint WM_CLOSE = 0x0010;

    static void Main()
    {
        Console.WriteLine("Поиск окна 'Мое приложение'...");

        IntPtr window = FindWindow(null, "Мое приложение");

        if (window != IntPtr.Zero)
        {
            Console.WriteLine("Окно найдено! Закрываю...");
            SendMessage(window, WM_CLOSE, IntPtr.Zero, IntPtr.Zero);
        }
        else
        {
            Console.WriteLine("Окно не найдено!");
        }
    }
}