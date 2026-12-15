namespace SlotGame.Assets
{
    /// <summary>
    /// Single place that maps game elements to the sprite files from the provided asset pack
    /// ("Slot Machine.zip"). Put the PNGs into Assets/Resources/SlotAssets/ (names unchanged).
    /// If an art file is missing, the game draws a clean placeholder so it always stays playable.
    /// </summary>
    public static class SlotAssetNames
    {
        public const string ResourcesFolder = "SlotAssets/";

        public const string Background = "bg_gradient";
        public const string MachineBody = "slot-machine1";
        public const string ReelWindow = "slot_machine_Middle_box";
        public const string SpinButton = "slot_machine_buttons-02";
        public const string BetDownButton = "slot_machine_buttons-03";
        public const string BetUpButton = "slot_machine_buttons-04";
        public const string Popup = "popup";
        public const string PopupButton = "Yes_No_Btn";

        public static readonly string[] Symbols = { "slot-symbol1", "slot-symbol2", "slot-symbol3", "slot-symbol4" };
    }
}
