namespace Reminders.CoreLibrary.Helpers;
public static class PopUpHelpers //needs to be here just in case something private needs it.
{
    public static Action? OpenPopUp { get; set; }
    public static Action? ClosePopUp { get; set; }
}