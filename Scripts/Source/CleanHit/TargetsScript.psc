ScriptName CleanHit:TargetsScript Extends RefCollectionAlias
{Clean Hit: the non-essential NPCs near the player. While in this collection, each one has
CleanHit_FragileHeadSpell (from the alias), so a single head hit breaks its head. When a player hit leaves the
head broken and the NPC was already hostile to the player before that hit, the player casts CleanHit_KillSpell
on the target. The player's own damage kills it, so the game credits the player and awards the normal kill XP.
The shot that starts a fight never counts, so a surprise headshot on a friendly NPC doesn't take it out.
Hostility is checked again on each hit and at each scan (1.0.2): a target that is no longer hostile (it surrendered,
or guards forgave a paid bounty) loses its mark, and the hit doesn't take it out.
Only Unseen Enemies (Gameplay Option, 1.1.0, off by default): a takedown also needs a target that hadn't seen the
player before the hit. A target counts as seen once it fights the player (OnCombatStateChanged) or detects the player
(IsDetectedBy, read at each scan), and unseen again once it's out of combat and no longer detects the player. The mark
is ignored for SeenGrace seconds, because the takedown shot itself starts the fight and its combat event can arrive
before its hit event.
Helmets Protect (Gameplay Option, 1.2.0, off by default): a takedown also needs a target whose spacesuit helmet isn't
showing. The test is the game's own condition form ActorShouldShowSpacesuitHelmet (the default object the game uses to
show helmets), so a helmet the game hides in breathable air or a settlement doesn't protect, and hats never count.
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
GameplayOption Property CleanHit_Option_StealthOnly Auto Const Mandatory
{Settings > Gameplay Options > Clean Hit > Only Unseen Enemies: ON = only targets that hadn't seen the player (1.1.0).}
GameplayOption Property CleanHit_Option_HelmetsProtect Auto Const Mandatory
{Settings > Gameplay Options > Clean Hit > Helmets Protect: ON = no takedown while the target's helmet shows (1.2.0).}
ConditionForm Property ActorShouldShowSpacesuitHelmet Auto Const Mandatory
{Vanilla CNDF 0BEA53: a spacesuit helmet and suit are worn and the helmet isn't hidden (breathable air, settlement, forced).}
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
; Only Unseen Enemies: a seen mark younger than this (seconds) at the hit came from that same shot (1.1.0).
float Property SeenGrace = 1.0 Auto Const
; Only Unseen Enemies: player hits on one target closer together than this (seconds) come from one shot (1.2.0).
float Property SameShotGap = 0.15 Auto Const
int ScanTimerID = 1 Const

; The first scan after a start or load reports its count on screen; later ones only when the count changes (debug).
bool ReportNextScan = True
int LastFoundCount = -1

; Members that were hostile to the player before the current hit (0.1.6). Filled when a member is added while
; already hostile, when it enters combat with the player, and after any hit once it has turned hostile. A member that
; isn't hostile any more (IsHostileNow) loses its mark at the next scan or hit (1.0.2).
Actor[] Hostiles
; Members that have seen the player (1.1.0), with the real time each was marked (SeenAt[i] belongs to Seen[i]).
; Kept whether or not Only Unseen Enemies is on, so switching it on mid-fight reads the right state.
Actor[] Seen
float[] SeenAt
; The real time of each member's last handled player hit (1.2.0; HitAt[i] belongs to Hit[i]). Used so a burst's later
; shots don't get the seen grace that only the fight's first shot deserves.
Actor[] Hit
float[] HitAt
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
	; 1.1.0: GetCurrentRealTime starts again at each game launch, so a seen time saved in an earlier session could look
	; newer than any hit now. Everything marked before this start or load came before any hit after it: time 0.
	If SeenAt
		Int s = SeenAt.Length - 1
		While s >= 0
			SeenAt[s] = 0.0
			s -= 1
		EndWhile
	EndIf
	; 1.2.0: the same for the hit times; time 0 is older than any mark made after this start.
	If HitAt
		Int h = HitAt.Length - 1
		While h >= 0
			HitAt[h] = 0.0
			h -= 1
		EndWhile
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
		; 1.2.0: another event (OnUnload, OnDying, a takedown) can untrack members while this loop waits on an engine
		; call, so the collection may now be shorter than i (test 20261128, "Index 0 for GetAt is outside max range").
		ObjectReference member = None
		If i < GetCount()
			member = GetAt(i)
		EndIf
		If member && PlayerRef.GetDistance(member) > ScanRadius * 1.5
			Untrack(member)
		Else
			; 1.0.2: drop the mark of a member that isn't hostile any more, so the shot that would restart the fight
			; (after a surrender or a paid bounty) doesn't count either.
			Actor marked = member as Actor
			If marked && Hostiles && Hostiles.Find(marked) >= 0 && !IsHostileNow(marked)
				Unmark(marked)
				Debug.Trace("CleanHit: " + marked + " isn't hostile any more, mark dropped")
			EndIf
			; 1.1.0: keep the seen marks current for hostile members and for members already marked seen.
			If marked && ((Hostiles && Hostiles.Find(marked) >= 0) || (Seen && Seen.Find(marked) >= 0))
				UpdateSeen(marked)
			EndIf
		EndIf
		i -= 1
	EndWhile
EndFunction

; Only Unseen Enemies (1.1.0): True while the target fights the player or detects the player.
bool Function SeesPlayerNow(Actor akTarget)
	If akTarget.GetCombatState() != 0 && akTarget.GetCombatTarget() == PlayerRef
		Return True
	EndIf
	Return PlayerRef.IsDetectedBy(akTarget)
EndFunction

; The scan's update of one member's seen mark (1.1.0): marked once it sees the player, cleared once it has calmed down.
; "marked" is read before the engine calls, so a mark the combat event makes during them is never cleared here, and
; the time is read after them, so a late stamp only ever errs toward "unseen".
; 1.1.1: "calmed down" means out of combat (combat state 0) and no longer detecting the player. In 1.1.0 a mark was
; cleared whenever the enemy wasn't aiming at the player and couldn't see them, so in test 20261128 enemies in the
; middle of a fight (shooting a companion, or with the player behind cover) flipped to "unseen" every few seconds.
Function UpdateSeen(Actor akTarget)
	bool marked = Seen && Seen.Find(akTarget) >= 0
	If !marked
		If SeesPlayerNow(akTarget) && MarkSeen(akTarget, Utility.GetCurrentRealTime())
			Debug.Trace("CleanHit: " + akTarget + " has seen you")
		EndIf
	ElseIf akTarget.GetCombatState() == 0 && !PlayerRef.IsDetectedBy(akTarget) && !SeesPlayerNow(akTarget)
		; 1.2.0: SeesPlayerNow reads combat and detection again just before the mark is cleared. A fight that started
		; between the two calls above would otherwise lose its mark here, because MarkSeen skips an actor already marked.
		Unsee(akTarget)
		Debug.Trace("CleanHit: " + akTarget + " calmed down, unseen again")
	EndIf
EndFunction

; Returns True only when the actor wasn't marked seen yet; an existing mark keeps its first time (1.1.0).
bool Function MarkSeen(Actor akTarget, float afWhen)
	If akTarget == None
		Return False
	EndIf
	If Seen == None || SeenAt == None || Seen.Length != SeenAt.Length
		Seen = new Actor[0] ; saves from 1.0.2 and earlier
		SeenAt = new float[0]
	EndIf
	If Seen.Find(akTarget) >= 0
		Return False
	EndIf
	If Seen.Length >= 128
		Seen.Remove(0) ; arrays hold 128; the oldest entry is the least likely to still be nearby
		SeenAt.Remove(0)
	EndIf
	Seen.Add(akTarget)
	SeenAt.Add(afWhen)
	Return True
EndFunction

Function Unsee(Actor akTarget)
	If Seen && SeenAt
		Int i = Seen.Find(akTarget)
		If i >= 0
			Seen.Remove(i)
			If i < SeenAt.Length
				SeenAt.Remove(i)
			EndIf
		EndIf
	EndIf
EndFunction

; True when the target had seen the player before this hit: marked more than SeenGrace seconds before it (1.1.0).
; 1.2.0: a younger mark also counts when an earlier player hit landed within SeenGrace of the mark, because then that
; earlier hit started the fight (an automatic weapon's burst: a body hit, then a head hit within the grace).
bool Function HadSeenPlayer(Actor akTarget, float afHitTime)
	If Seen == None || SeenAt == None
		Return False
	EndIf
	Int i = Seen.Find(akTarget)
	If i < 0 || i >= SeenAt.Length
		Return False
	EndIf
	float markedAt = SeenAt[i]
	If markedAt < afHitTime - SeenGrace
		Return True
	EndIf
	; The earlier hit may be handled just before or just after the combat event that made the mark, so either side
	; counts. Hits less than SameShotGap apart are one shot (a shotgun's pellets), so they never refuse each other.
	float lastHit = LastHitTime(akTarget)
	Return lastHit > 0.0 && lastHit < afHitTime - SameShotGap && Math.Abs(markedAt - lastHit) <= SeenGrace
EndFunction

; The time of the last handled player hit on the target before this one, or 0 (1.2.0).
float Function LastHitTime(Actor akTarget)
	If Hit == None || HitAt == None
		Return 0.0
	EndIf
	Int i = Hit.Find(akTarget)
	If i < 0 || i >= HitAt.Length
		Return 0.0
	EndIf
	Return HitAt[i]
EndFunction

Function NoteHit(Actor akTarget, float afWhen)
	If Hit == None || HitAt == None || Hit.Length != HitAt.Length
		Hit = new Actor[0] ; saves from 1.1.1 and earlier
		HitAt = new float[0]
	EndIf
	Int i = Hit.Find(akTarget)
	If i >= 0
		HitAt[i] = afWhen
		Return
	EndIf
	If Hit.Length >= 128
		Hit.Remove(0) ; arrays hold 128; the oldest entry is the least likely to still be nearby
		HitAt.Remove(0)
	EndIf
	Hit.Add(akTarget)
	HitAt.Add(afWhen)
EndFunction

Function ForgetHit(Actor akTarget)
	If Hit && HitAt
		Int i = Hit.Find(akTarget)
		If i >= 0
			Hit.Remove(i)
			If i < HitAt.Length
				HitAt.Remove(i)
			EndIf
		EndIf
	EndIf
EndFunction

Function AddTarget(Actor akTarget)
	AddRef(akTarget)
	Bool hostile = akTarget.IsHostileToActor(PlayerRef)
	If hostile
		MarkHostile(akTarget)
	EndIf
	If hostile && SeesPlayerNow(akTarget)
		; 1.1.0: it had seen the player before it was tracked. Only hostile members: a seen mark on a friendly NPC can
		; never block a takedown, and townspeople who see you would only slow every scan.
		MarkSeen(akTarget, 0.0)
	EndIf
	If IsDebug()
		; Log file only: on screen, a crowd would flood the notifications (0.1.9).
		Debug.Trace("CleanHit: tracking " + akTarget + " at " + PlayerRef.GetDistance(akTarget) + " m, hostile " + hostile + ", race " + akTarget.GetRace() \
			+ ", head " + akTarget.GetValue(HealthAnimHeadCondition) + " / " + akTarget.GetBaseValue(HealthAnimHeadCondition) \
			+ ", helmet showing " + ActorShouldShowSpacesuitHelmet.IsTrue(akTarget))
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

; The same test the marks use: hostile to the player, or in combat with the player (1.0.2).
; 1.2.0: a marked member also stays hostile while it is in any fight. An actor that turned hostile only by being
; attacked (an angered neutral NPC) fails both tests while it fights the player's companion, so in 1.1.1 it lost its
; mark mid-fight. Only marked members are tested, so a guard fighting a creature never gains a mark this way.
bool Function IsHostileNow(Actor akTarget)
	Return akTarget.IsHostileToActor(PlayerRef) || akTarget.GetCombatTarget() == PlayerRef || akTarget.GetCombatState() != 0
EndFunction

Function Unmark(Actor akTarget)
	If Hostiles
		Int i = Hostiles.Find(akTarget)
		If i >= 0
			Hostiles.Remove(i)
		EndIf
	EndIf
EndFunction

Function Untrack(ObjectReference akTarget)
	RemoveRef(akTarget)
	Unmark(akTarget as Actor)
	Unsee(akTarget as Actor)
	ForgetHit(akTarget as Actor)
EndFunction

Event OnCombatStateChanged(ObjectReference akSenderRef, ObjectReference akTarget, int aeCombatState)
	If akTarget == PlayerRef && aeCombatState != 0
		Actor sender = akSenderRef as Actor
		If MarkHostile(sender) ; first, as quick as in 1.0.2
			Log("in combat with the player: " + akSenderRef)
		EndIf
		If MarkSeen(sender, Utility.GetCurrentRealTime())
			Debug.Trace("CleanHit: " + akSenderRef + " has seen you (in combat)")
		EndIf
	EndIf
EndEvent

Event OnHit(ObjectReference akTarget, ObjectReference akAggressor, Form akSource, Projectile akProjectile, bool abPowerAttack, bool abSneakAttack, bool abBashAttack, bool abHitBlocked, string asMaterialName)
	; Only Unseen Enemies: the time is read first (1.2.0; 1.1.x read it after RegisterHits, which can wait under load
	; and make a stealth shot look later than the combat event it started).
	float hitTime = Utility.GetCurrentRealTime()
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
	HandleHit(target, akSource, hitTime)
	If target
		If Find(target) >= 0
			NoteHit(target, hitTime) ; after HandleHit, so HandleHit sees only the hits before this one (1.2.0)
		EndIf
		Int b = Busy.Find(target)
		If b >= 0
			Busy.Remove(b)
		EndIf
	EndIf
EndEvent

Function HandleHit(Actor target, Form akSource, float afHitTime)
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
	If !IsHostileNow(target)
		; Marked earlier, but not hostile now (1.0.2): it surrendered, or guards forgave a paid bounty.
		Unmark(target)
		Log("player hit " + target + " with " + akSource + ": not hostile any more, no takedown")
		Return
	EndIf
	If IsStealthOnly() && HadSeenPlayer(target, afHitTime)
		; Only Unseen Enemies (1.1.0): this target had already seen the player or was fighting the player.
		Log("player hit " + target + " with " + akSource + ": it had seen you (only unseen enemies), no takedown")
		Return
	EndIf
	If IsHelmetsProtect() && ActorShouldShowSpacesuitHelmet.IsTrue(target)
		; Helmets Protect (1.2.0): the target's spacesuit helmet is showing. A helmet the game hides doesn't count.
		Log("player hit " + target + " with " + akSource + ": its helmet is on (helmets protect), no takedown")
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
	If IsHelmetsProtect()
		Log("player hit " + target + " with " + akSource + ", head condition " + head + ", no helmet showing")
	Else
		Log("player hit " + target + " with " + akSource + ", head condition " + head)
	EndIf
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

bool Function IsStealthOnly()
	Return CleanHit_Option_StealthOnly.GetValue() != 0.0
EndFunction

bool Function IsHelmetsProtect()
	Return CleanHit_Option_HelmetsProtect.GetValue() != 0.0
EndFunction
