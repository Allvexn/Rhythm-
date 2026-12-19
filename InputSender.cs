using System.Runtime.InteropServices;
namespace RhythmPlus;

public static class InputSender
{
    [StructLayout(LayoutKind.Sequential)] private struct INPUT { public uint type; public InputUnion U; }
    [StructLayout(LayoutKind.Explicit)] private struct InputUnion { [FieldOffset(0)] public KEYBDINPUT ki; }
    [StructLayout(LayoutKind.Sequential)] private struct KEYBDINPUT { public ushort wVk; public ushort wScan; public uint dwFlags; public uint time; public IntPtr dwExtraInfo; }
    [DllImport("user32.dll", SetLastError=true)] private static extern uint SendInput(uint nInputs, INPUT[] pInputs, int cbSize);
    private const uint INPUT_KEYBOARD=1, KEYEVENTF_KEYUP=0x0002;
    public static void SetKey(ushort virtualKey, bool down)
    {
        var input=new INPUT { type=INPUT_KEYBOARD, U=new InputUnion { ki=new KEYBDINPUT { wVk=virtualKey, dwFlags=down?0:KEYEVENTF_KEYUP } } };
        if(SendInput(1,new[]{input},Marshal.SizeOf<INPUT>())!=1) throw new InvalidOperationException("Windows rejected simulated keyboard input.");
    }
}
