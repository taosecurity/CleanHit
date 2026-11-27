ScriptName CleanHit:ProbeEffectScript Extends ActiveMagicEffect
{Clean Hit debug probe: runs only while CleanHit_Debug is 1. Logs each loaded, living actor the player's cloak
reaches, with the values CleanHit_FindSpell's conditions test, so the Papyrus log shows why an actor was or
wasn't picked as a target.}

Actor Property PlayerRef Auto Const Mandatory
ActorValue Property HealthAnimHeadCondition Auto Const Mandatory
Keyword Property CleanHit_Managed Auto Const Mandatory

Event OnEffectStart(ObjectReference akTarget, Actor akCaster, MagicEffect akBaseEffect, float afMagnitude, float afDuration)
	Actor target = akTarget as Actor
	If target == None
		Return
	EndIf
	Float head = target.GetValue(HealthAnimHeadCondition)
	Float headBase = target.GetBaseValue(HealthAnimHeadCondition)
	Debug.Trace("CleanHit probe: " + target + " at " + PlayerRef.GetDistance(target) + " m, race " + target.GetRace() + " hostile " + target.IsHostileToActor(PlayerRef) \
		+ " essential " + target.IsEssential() + " disabled " + target.IsDisabled() + " managed " + target.HasKeyword(CleanHit_Managed) \
		+ " head " + head + " / base " + headBase + " percent " + target.GetValuePercentage(HealthAnimHeadCondition))
EndEvent
