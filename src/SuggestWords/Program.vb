Option Strict On
Option Explicit On

Imports System
Imports System.Windows.Forms

''' <summary>نقطهٔ شروع برنامه.</summary>
Friend Module Program

    <STAThread()>
    Friend Sub Main()
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)
        Application.Run(New MainForm())
    End Sub

End Module
