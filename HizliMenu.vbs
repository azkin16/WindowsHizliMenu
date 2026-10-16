Dim objShell, i, argStr, arg, cmd
Set objShell = CreateObject("WScript.Shell")
argStr = ""
For i = 0 To WScript.Arguments.Count - 1
    If i > 0 Then argStr = argStr & ", "
    arg = Replace(WScript.Arguments(i), "'", "''")
    Do While Left(arg, 1) = "-"
        arg = Mid(arg, 2)
    Loop
    argStr = argStr & "'" & arg & "'"
Next
cmd = "powershell.exe -NoProfile -InputFormat None -ExecutionPolicy Bypass -STA -Command ""[System.Reflection.Assembly]::Load([byte[]][System.IO.File]::ReadAllBytes('C:\HizliMenu\HizliMenu.exe')); [HizliMenuApp.Program]::Main([string[]]@(" & argStr & "))"""
objShell.Run cmd, 0, False