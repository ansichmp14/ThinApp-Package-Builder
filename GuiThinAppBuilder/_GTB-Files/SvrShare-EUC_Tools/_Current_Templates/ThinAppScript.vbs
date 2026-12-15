' DECLARE VARIABLES
Dim WSHNetwork, WSHShell, objFSO

' SET GLOBAL VARIABLES
Set WSHNetwork = CreateObject("WScript.Network")
Set WSHShell = CreateObject("WScript.Shell")
Set objFSO = CreateObject("Scripting.FileSystemObject")
Set objShell = CreateObject("Shell.Application")

' DEFINE SCRIPT ENVIRONMENT VARIABLES
	Origin = GetEnvironmentVariable("TS_ORIGIN") ' What is the original launch path and executable of the ThinApp Packaged Application
	strComputerName = WSHShell.ExpandEnvironmentStrings("%COMPUTERNAME%")

' FIND THE EXE NAME
	LastSlash = InStrRev(Origin, "\")
	SourcePath = Left(Origin, LastSlash)
	ExeName = Mid(Origin, LastSlash + 1, Len(Origin))

' FIND THE SANDBOX PATH AND FOLDER
	SandboxParent = GetBuildOption("SandboxPath")
	SandboxName = GetBuildOption("SandboxName")
	If SandboxParent = "." Then
	    SandboxPath = SourcePath & SandboxName
	Else
	    SandboxPath = SandboxParent & Chr(92) & SandboxName
	End If

'ORACLE TNSNAMES REDIRECT (DO NOT REMOVE)
	If InStr(UCase(strComputerName), "CVSCPS") <> 0 Then
		Select Case ExeName
			Case "OracleClient_7.3.4.exe"
				WSHShell.RegWrite "HKLM\software\ORACLE\HOME0\TNS_ADMIN", "C:\ORAWIN\NETWORK\ADMIN", "REG_EXPAND_SZ"
			Case "OracleClient_8.1.7.exe"
				WSHShell.RegWrite "HKLM\software\ORACLE\HOME0\TNS_ADMIN", "C:\ORAWIN\NETWORK\ADMIN", "REG_EXPAND_SZ"
			Case "OracleClient_9i.exe"
				WSHShell.RegWrite "HKLM\software\ORACLE\HOME0\TNS_ADMIN", "C:\ORAWIN\NETWORK\ADMIN", "REG_EXPAND_SZ"
			Case "OracleClient_10g.exe"
				WSHShell.RegWrite "HKLM\software\ORACLE\KEY_OraHome10g\TNS_ADMIN", "C:\ORAWIN\NETWORK\ADMIN", "REG_EXPAND_SZ"
			Case "OracleClient_11g.exe"
				WSHShell.RegWrite "HKLM\software\ORACLE\KEY_OraHome11g\TNS_ADMIN", "C:\ORAWIN\NETWORK\ADMIN", "REG_EXPAND_SZ"
		End Case
	End If


'TEST MESSAGE BOX
	'MsgBox "Origin = " & Origin & vbCrLf & "Executable = " & ExeName & vbCrLf & "Sandbox Path = " & SandboxPath,,"Non-Callback Function Test Box"

'//////////////////////////////////////////////////////////////////////////////////////////////
'NOTE: Place all code within the script which IS NOT inside a callback function BELOW.
'//////////////////////////////////////////////////////////////////////////////////////////////


'//////////////////////////////////////////////////////////////////////////////////////////////
'NOTE: Place all code within the script which IS NOT inside a callback function ABOVE.
'//////////////////////////////////////////////////////////////////////////////////////////////

'OnFirstSandboxOwner Callback Function
	Function OnFirstSandboxOwner
	    'This launches ONLY ONCE at the point when the ThinApp sandbox is first locked.
	    
	End Function


'OnFirstParentStart Callback Function
	Function OnFirstParentStart
	    'This launches ONCE for each entry point within the ThinApp packaged application.
	    
	End Function


'OnFirstParentExit Callback Function
	Function OnFirstParentExit
	    'This launches ONLY ONCE at the point when the 1st entry point (who locked the sandbox) exits. This does not unlock the sandbox.
	    
	End Function


'OnLastProcessExit Callback Function
	Function OnLastProcessExit
	    'This launches ONLY ONCE for the very last process (not entry point) that exits from within the ThinApp packaged application, shutting down the virtual OS.
	    
	End Function 
	