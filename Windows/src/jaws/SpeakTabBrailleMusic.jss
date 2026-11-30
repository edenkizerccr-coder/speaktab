include "hjconst.jsh"

; Each native edit holds one complete signature, hand, or expression line.
void function FocusChangedEvent(handle focusWindow, handle previousWindow)
    if GetObjectName() == "Braille music display line" then
        BrailleSetProfileState(brlComputerInComputerOut, wdFocus)
    endIf
    FocusChangedEvent(focusWindow, previousWindow)
endFunction

int function BrailleBuildLine()
    if GetObjectName() == "Braille music display line" then
        BrailleAddFocusItem(1, 1)
        return 1
    endIf
    return 0
endFunction

