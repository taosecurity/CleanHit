ScriptName CleanHit:DebugToggleEffectScript Extends ActiveMagicEffect
{On the old Clean Hit Debug Toggle's effect (0.1.8-0.1.10). Since 0.1.11 debug messages are a Gameplay Option and
the item is taken back on load; if someone uses one first, this points them to the setting.}

Event OnEffectStart(ObjectReference akTarget, Actor akCaster, MagicEffect akBaseEffect, Float afMagnitude, Float afDuration)
	If akTarget == Game.GetPlayer()
		Debug.Trace("CleanHit: old debug toggle used")
		Debug.Notification("Clean Hit debug messages are now in Settings > Gameplay Options > Clean Hit.")
	EndIf
EndEvent
