ScriptName CleanHit:TargetsScript Extends RefCollectionAlias
{Clean Hit: the non-essential NPCs near the player. While in this collection, each one has
CleanHit_FragileHeadSpell (from the alias), so a single head hit breaks its head. When a player hit leaves the
head broken and the NPC was already hostile to the player before that hit, the player casts CleanHit_KillSpell
on the target. The player's own damage kills it, so the game credits the player and awards the normal kill XP.
The shot that starts a fight never counts, so a surprise headshot on a friendly NPC doesn't take it out.
NPCs are found by a scan every ScanInterval seconds: it restarts CleanHit_FinderQuest, whose Found collection the
game fills with the closest living, loaded, non-essential humans and creatures (0.1.9). The 0.1.6 cloak missed the
NPCs close to the player (test 20261030d), and the 0.1.7 FindAllReferencesWithKeyword scan found nobody at all
(test 20261102c), because the human/creature keywords sit on the races.}

Actor Property PlayerRef Auto Const Mandatory
ActorValue Property HealthAnimHeadCondition Auto Const Mandatory
Keyword Property WeaponTypeEM Auto Const Mandatory
Spell Property CleanHit_KillSpell Auto Const Mandatory
GameplayOption Property CleanHit_Option_Debug Auto Const Mandatory
{Settings > Gameplay Options > Clean Hit > Show Debug Messages: ON = log lines also show on screen (0.1.11).}
Spell Property CleanHit_CloakSpell Auto Const Mandatory
{The 0.1.6 cloak; removed from the player in saves that still have it.}
Quest Property CleanHit_FinderQuest Auto Const Mandatory
{Restarted by every scan; the game fills its Found collection.}
RefCollectionAlias Property CleanHit_Found Auto Const Mandatory
{CleanHit_FinderQuest's Found collection: the nearby actors the conditions picked.}

; Seconds to wait for the kill spell before falling back to Kill().
float Property KillSpellWait = 0.5 Auto Const
; Seconds to wait before reading the head again after a hit that wasn't from a weapon.
float Property HeadRecheckWait = 0.2 Auto Const
; The scan: how far members may be before they're dropped (meters, as GetDistance reports) and how often (seconds).
float Property ScanRadius = 200.0 Auto Const
float Property ScanInterval = 2.0 Auto Const
int ScanTimerID = 1 Const

; The first scan after a start or load reports its count on screen; later ones only when the count changes (debug).
bool ReportNextScan = True
int LastFoundCount = -1

; Members that were hostile to the player before the current hit (0.1.6). Filled when a member is added while
; already hostile, when it enters combat with the player, and after any hit once it has turned hostile.
Actor[] Hostiles
; Targets whose hit is being handled right now (0.1.10).
Actor[] Busy

Event OnAliasInit()
	Debug.Trace("CleanHit: started")
	Hostiles = new Actor[0]
	Start()
EndEvent

Event Actor.OnPlayerLoadGame(Actor akSender)
	Start() ; also moves saves from 0.1.6 and earlier off the cloak
EndEvent

Function Start()
	RegisterForRemoteEvent(PlayerRef, "OnPlayerLoadGame")
	If PlayerRef.HasSpell(CleanHit_CloakSpell)
		PlayerRef.RemoveSpell(CleanHit_CloakSpell)
		Log("removed the old cloak")
	EndIf
	RegisterHits()
	(GetOwningQuest() as CleanHit:QuestScript).Announce() ; "running" notice + debug toggle item (0.1.8)
	ReportNextScan = True
	CancelTimer(ScanTimerID)
	StartTimer(ScanInterval, ScanTimerID)
EndFunction

; Hit events fire once per registration (vanilla DefaultCollectionAliasParent does the same).
Function RegisterHits()
	RegisterForHitEvent(Self, PlayerRef)
EndFunction

Event OnTimer(int aiTimerID)
	If aiTimerID == ScanTimerID
		Scan()
		StartTimer(ScanInterval, ScanTimerID)
	EndIf
EndEvent

; Adds every nearby, living, non-essential human or creature whose head can break (the finder quest's conditions
; pick them), and drops members that are far away (OnUnload drops the rest).
Function Scan()
	If CleanHit_FinderQuest.IsRunning()
		CleanHit_FinderQuest.Stop()
	EndIf
	Int wait = 0
	While CleanHit_FinderQuest.IsStopping() && wait < 20
		Utility.Wait(0.1)
		wait += 1
	EndWhile
	If !CleanHit_FinderQuest.Start()
		If ReportNextScan
			Log("scan: the finder quest didn't start")
			ReportNextScan = False
		EndIf
		Return
	EndIf
	Int count = CleanHit_Found.GetCount()
	Int added = 0
	Int i = 0
	While i < count
		Actor a = CleanHit_Found.GetAt(i) as Actor
		If a && a != PlayerRef && Find(a) < 0 && !a.IsDead() && PlayerRef.GetDistance(a) <= ScanRadius
			AddTarget(a)
			added += 1
		EndIf
		i += 1
	EndWhile
	CleanHit_FinderQuest.Stop()
	string text = "CleanHit: scan found " + count + " nearby, tracking " + GetCount()
	If ReportNextScan
		; The first scan after a start or load is always logged; on screen only with debug messages on (0.1.11).
		Log("scan found " + count + " nearby, tracking " + GetCount())
		ReportNextScan = False
	ElseIf count != LastFoundCount && IsDebug()
		Debug.Trace(text + " (" + added + " new)")
		Debug.Notification(text)
	EndIf
	LastFoundCount = count
	i = GetCount() - 1
	While i >= 0
		ObjectReference member = GetAt(i)
		If member && PlayerRef.GetDistance(member) > ScanRadius * 1.5
			Untrack(member)
		EndIf
		i -= 1
	EndWhile
EndFunction

Function AddTarget(Actor akTarget)
	AddRef(akTarget)
	Bool hostile = akTarget.IsHostileToActor(PlayerRef)
	If hostile
		MarkHostile(akTarget)
	EndIf
	If IsDebug()
		; Log file only: on screen, a crowd would flood the notifications (0.1.9).
		Debug.Trace("CleanHit: tracking " + akTarget + " at " + PlayerRef.GetDistance(akTarget) + " m, hostile " + hostile + ", race " + akTarget.GetRace() \
			+ ", head " + akTarget.GetValue(HealthAnimHeadCondition) + " / " + akTarget.GetBaseValue(HealthAnimHeadCondition))
	Else
		Debug.Trace("CleanHit: tracking " + akTarget + " at " + PlayerRef.GetDistance(akTarget) + " m, hostile " + hostile)
	EndIf
	RegisterHits()
EndFunction

; Returns True only when the actor wasn't marked yet (0.1.10: "in combat" is logged once per actor).
bool Function MarkHostile(Actor akTarget)
	If Hostiles == None
		Hostiles = new Actor[0] ; saves from 0.1.5 and earlier
	EndIf
	If Hostiles.Find(akTarget) >= 0
		Return False
	EndIf
	If Hostiles.Length >= 128
		Hostiles.Remove(0) ; arrays hold 128; the oldest entry is the least likely to still be fighting
	EndIf
	Hostiles.Add(akTarget)
	Return True
EndFunction

Function Untrack(ObjectReference akTarget)
	RemoveRef(akTarget)
	If Hostiles
		Int i = Hostiles.Find(akTarget as Actor)
		If i >= 0
			Hostiles.Remove(i)
		EndIf
	EndIf
EndFunction

Event OnCombatStateChanged(ObjectReference akSenderRef, ObjectReference akTarget, int aeCombatState)
	If akTarget == PlayerRef && aeCombatState != 0 && MarkHostile(akSenderRef as Actor)
		Log("in combat with the player: " + akSenderRef)
	EndIf
EndEvent

Event OnHit(ObjectReference akTarget, ObjectReference akAggressor, Form akSource, Projectile akProjectile, bool abPowerAttack, bool abSneakAttack, bool abBashAttack, bool abHitBlocked, string asMaterialName)
	RegisterHits()
	Actor target = akTarget as Actor
	; One hit at a time per target (0.1.10): two events from one shot (the weapon plus a legendary effect, or pellets)
	; were both handled in test 20261102d, so one NPC was "eliminated" twice. The check and the Add below run with no
	; call in between, so another OnHit thread can't slip in. The first event's head re-check covers the others.
	If target && Busy && Busy.Find(target) >= 0
		Debug.Trace("CleanHit: hit event " + akTarget + " with " + akSource + " (already being handled)")
		Return
	EndIf
	If Busy == None
		Busy = new Actor[0]
	EndIf
	If target
		Busy.Add(target)
	EndIf
	Debug.Trace("CleanHit: hit event " + akTarget + " by " + akAggressor + " with " + akSource) ; always, since 0.1.7
	HandleHit(target, akSource)
	If target
		Int b = Busy.Find(target)
		If b >= 0
			Busy.Remove(b)
		EndIf
	EndIf
EndEvent

Function HandleHit(Actor target, Form akSource)
	; Find() also drops extra hits (shotgun pellets) on a target that's already being killed.
	If target == None || Find(target) < 0 || target.IsDead()
		Return
	EndIf
	If akSource && akSource.HasKeyword(WeaponTypeEM)
		Return ; EM weapons stay non-lethal
	EndIf
	If target.IsEssential()
		Untrack(target) ; no longer a valid target: give it its normal head back
		Return
	EndIf
	If Hostiles == None || Hostiles.Find(target) < 0
		; Not hostile before this hit. If this hit started the fight, the next one counts.
		If target.IsHostileToActor(PlayerRef)
			MarkHostile(target)
		EndIf
		Log("player hit " + target + " with " + akSource + ": wasn't hostile before this hit, no takedown")
		Return
	EndIf
	Float head = target.GetValue(HealthAnimHeadCondition)
	If head > 0.0 && !(akSource as Weapon)
		; A spell riding on the shot (a legendary spacesuit effect such as Speedster, for example) can raise its hit
		; first and use up the registration, so the weapon's own hit event never arrives (test 20261030b, Beowulf).
		; Read the head again once the shot has landed.
		Utility.Wait(HeadRecheckWait)
		If target.IsDead() || Find(target) < 0
			Return
		EndIf
		head = target.GetValue(HealthAnimHeadCondition)
	EndIf
	Log("player hit " + target + " with " + akSource + ", head condition " + head)
	If head <= 0.0
		Untrack(target)
		CleanHit_KillSpell.Cast(PlayerRef, target)
		Utility.Wait(KillSpellWait)
		If target.IsDead()
			Log("eliminated " + target + " with " + akSource)
		Else
			Log("kill spell didn't kill " + target + ", used Kill() (kill XP may be missing)")
			target.Kill(PlayerRef)
		EndIf
	EndIf
EndFunction

Event OnUnload(ObjectReference akSenderRef)
	Untrack(akSenderRef)
EndEvent

Event OnDying(ObjectReference akSenderRef, ObjectReference akKiller)
	Untrack(akSenderRef)
EndEvent

Function Log(string asText)
	Debug.Trace("CleanHit: " + asText)
	If IsDebug()
		Debug.Notification("CleanHit: " + asText)
	EndIf
EndFunction

bool Function IsDebug()
	Return CleanHit_Option_Debug.GetValue() != 0.0
EndFunction
