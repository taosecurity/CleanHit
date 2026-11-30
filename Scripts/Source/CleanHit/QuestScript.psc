ScriptName CleanHit:QuestScript Extends Quest
{Clean Hit: the "running" notice. Debug messages are switched in Settings > Gameplay Options > Clean Hit (0.1.11).
History: the console can't find a mod's quest by name ("cqf CleanHit_Quest SetDebug 1" answered "Item not found",
test 20261102a), so 0.1.8-0.1.10 used a Clean Hit Debug Toggle Aid item; 0.1.11 takes that item back.}

GameplayOption Property CleanHit_Option_Debug Auto Const Mandatory
{Settings > Gameplay Options > Clean Hit > Show Debug Messages (default OFF).}
Potion Property CleanHit_DebugToggle Auto Const Mandatory
{The 0.1.8-0.1.10 Aid item; removed from the player on start and load.}
GameplayOption Property CleanHit_Option_StealthOnly Auto Const Mandatory
{Settings > Gameplay Options > Clean Hit > Only Unseen Enemies (default OFF, 1.1.0); named in the "running" line.}
GameplayOption Property CleanHit_Option_HelmetsProtect Auto Const Mandatory
{Settings > Gameplay Options > Clean Hit > Helmets Protect (default OFF, 1.2.0); named in the "running" line.}

string Property ModVersion = "1.2.0" Auto Const

bool Function IsDebug()
	Return CleanHit_Option_Debug.GetValue() != 0.0
EndFunction

; CleanHit:TargetsScript calls this when the mod starts and after every load. The notice is always logged and shows
; on screen only with debug messages on.
Function Announce()
	Actor player = Game.GetPlayer()
	Int count = player.GetItemCount(CleanHit_DebugToggle)
	If count > 0
		player.RemoveItem(CleanHit_DebugToggle, count, True)
		Debug.Trace("CleanHit: removed the old Clean Hit Debug Toggle (debug messages are a Gameplay Option now)")
	EndIf
	bool debugOn = IsDebug()
	string text = "CleanHit: " + ModVersion + " running, debug messages " + debugOn + ", only unseen " + (CleanHit_Option_StealthOnly.GetValue() != 0.0) \
		+ ", helmets protect " + (CleanHit_Option_HelmetsProtect.GetValue() != 0.0)
	Debug.Trace(text)
	If debugOn
		Debug.Notification(text)
	EndIf
EndFunction
