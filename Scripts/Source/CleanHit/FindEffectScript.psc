ScriptName CleanHit:FindEffectScript Extends ActiveMagicEffect
{Clean Hit: applied by the player's cloak to nearby non-essential NPCs (conditions are on CleanHit_FindSpell).
Hands each one to the Targets collection. Unused since 0.1.7 (the scan in CleanHit:TargetsScript replaced the
cloak); kept so a save from 0.1.6 that still runs this effect compiles against the new AddTarget.}

CleanHit:TargetsScript Property Targets Auto Const Mandatory

Event OnEffectStart(ObjectReference akTarget, Actor akCaster, MagicEffect akBaseEffect, float afMagnitude, float afDuration)
	Actor target = akTarget as Actor
	If target && Targets.Find(target) < 0
		Targets.AddTarget(target)
	EndIf
EndEvent
