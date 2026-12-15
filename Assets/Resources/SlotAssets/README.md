# Slot art (from the provided "Slot Machine.zip")

Copy every PNG from the asset pack into this folder **without renaming**:

bg_gradient.png, popup.png, slot-machine1.png … slot-machine5.png, slot-symbol1.png … slot-symbol4.png,
slot_machine_buttons-02.png … -04.png, slot_machine_Middle_box.png, Yes_No_Btn.png

They are imported automatically as UI sprites (see `Assets/Editor/SlotGameEditorTools.cs → SlotAssetImporter`).
Which file is used where is defined in one place: `Assets/Scripts/Assets/SlotAssetNames.cs`.
If a file is missing the game draws a clean vector-style placeholder, so it always stays playable.
