ScriptName CleanHit:QuestScript Extends Quest
{Clean Hit: the "running" notice. Debug messages are switched in Settings > Gameplay Options > Clean Hit.}

GameplayOption Property CleanHit_Option_Debug Auto Const Mandatory
{Settings > Gameplay Options > Clean Hit > Show Debug Messages (default OFF).}
GameplayOption Property CleanHit_Option_StealthOnly Auto Const Mandatory
{Settings > Gameplay Options > Clean Hit > Only Unseen Enemies (default OFF, 1.1.0); named in the "running" line.}
GameplayOption Property CleanHit_Option_HelmetsProtect Auto Const Mandatory
{Settings > Gameplay Options > Clean Hit > Helmets Protect (default OFF, 1.2.0); named in the "running" line.}

string Property ModVersion = "1.2.1" Auto Const

bool Function IsDebug()
	Return CleanHit_Option_Debug.GetValue() != 0.0
EndFunction

; CleanHit:TargetsScript calls this when the mod starts and after every load. The notice is always logged and shows
; on screen only with debug messages on.
Function Announce()
	bool debugOn = IsDebug()
	string text = "CleanHit: " + ModVersion + " running, debug messages " + debugOn + ", only unseen " + (CleanHit_Option_StealthOnly.GetValue() != 0.0) \
		+ ", helmets protect " + (CleanHit_Option_HelmetsProtect.GetValue() != 0.0)
	Debug.Trace(text)
	If debugOn
		Debug.Notification(text)
	EndIf
EndFunction
