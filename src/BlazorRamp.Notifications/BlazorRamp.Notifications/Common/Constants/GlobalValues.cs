using BlazorRamp.Notifications.Common.Models;

namespace BlazorRamp.Notifications.Common.Constants;

internal class GlobalValues
{
    public const string Notification_Item_ID_Exception_Message = "A notification needs an ID, because it is used to stop the same notification being added twice.";
    public const string Notification_Item_Title_Exception_Message = "A notification needs a title, because it is used in the accessible name of its remove button.";

    public const string Notification_Label_In_Name_Exception_Message = "To satisfy WCAG 2.5.3 label in name, the ARIA label must contain the button text";

    public const string JS_Module_File_Path                   = "./_content/BlazorRamp.Notifications/assets/js/notifications.js";
    public const string JS_Register_Service_Func              = "registerNotificationService";// (serviceId: string, dotNetObjectReference: any, callbackName: string)
                                                              
    public const string JS_Register_Centre_Shortcut_Func      = "registerCentreShortcut";//(dialogElementId: string, centreShortcut: CentreShortcut):
                                                              
    public const string JS_Unregister_Service_Func            = "unregisterNotificationService"; // (serviceId: string)
    public const string JS_Add_Notification_Func              = "addNotificationItem"; //(notificationItem: NotificationItem)
    public const string JS_Add_Notifications_Func             = "addNotificationItems"; //(notificationItems: NotificationItem[]) returns bool
    public const string JS_Remove_Notification_Func           = "removeNotificationItem";//(notificationItemId: string)
    public const string JS_Remove_Notifications_Func          = "removeNotificationItems";
    public const string JS_Purge_Removed_Notifications_Func    = "purgeRemovedNotificationItems";
    public const string JS_Get_All_Notifications_Func         = "getAllNotifications";
    public const string JS_Get_Active_Notification_Count_Func = "getActiveNotificationCount";
    public const string JS_Clear_Notification_Store           = "clearNotificationStore";
    public const string JS_Show_Notification_Centre           = "showNotificationCentre";
    public const string JS_Close_Notification_Centre          = "closeNotificationCentre";
    public const string JS_Initialise_Notification_Store      = "initialiseNotificationStore";
    public const string JS_Set_Focus_Func                     = "setFocus";//elementId

    public const string JS_Set_Centre_Shortcut_Func = "setCentreShortcut";


    public const string Notification_Item_Title_ID_Suffix = "-title";
    public const string Blazor_Ramp_ID = "blazor-ramp";

    public const string Notification_Centre_Dialog_ID         = $"{Blazor_Ramp_ID}-notification-centre";
    public const string Notification_Centre_Dialog_Heading_ID = $"{Blazor_Ramp_ID}-notification-centre-heading";
    public const string Notification_Trigger_Name             = $"{Blazor_Ramp_ID}-notification-centre-trigger";


    public const string Notification_Centre_Heading_Text             = "Notifications";
    public const string Notification_Centre_Remove_All_Button_Text   = "Remove all";
    public const string Notification_Centre_Removed_All_Text         = "All notifications removed";
    public const string Notification_Centre_Close_Button_Text        = "Close";
    public const string Notification_Item_Remove_Button_AccName_Text = "Remove {title}";
    public const string Notification_Item_Remove_Button_Text         = "Remove";
    public const string Notification_Item_Removed_Text               = "Notification removed";
    public const string Notification_Centre_No_Notifications_Text    = "No notifications";
    public const string Notification_Item_New_Default_Text           = "New notification";
    public const string Notification_Item_Bulk_New_Default_Text      = "New notifications";
    public const string Notification_Trigger_Aria_Label_Text         = "Notifications {count}";
    public const string Notification_Trigger_Text                    = "Notifications";
    public const string Notification_Trigger_Popup_Text              = "Opens dialog";
    public const string Notification_Centre_Class                    = "br-notification-centre";

    public const string Notification_Centre_Content_Area_Class = $"{Notification_Centre_Class}__content-area";
    public const String Notification_Centre_Header_Class = $"{Notification_Centre_Class}__header";

    public const String Notification_Centre_Dialog_Actions_Class = $"{Notification_Centre_Class}__dialog-actions";
    public const string Notification_Centre_Content_Class = $"{Notification_Centre_Class}__content";

    public const string Notification_Centre_No_Items_Class = $"{Notification_Centre_Class}__no-items";
    public const string Notification_Centre_Footer_Class = $"{Notification_Centre_Class}__footer";
    public const string Notification_Centre_Button_Class = $"{Notification_Centre_Class}__button";
    public const string Notification_Centre_Remove_Icon_Class = $"{Notification_Centre_Class}__remove-icon";

    public const string Notification_Item_Class             = "br-notification-item";
    public const string Notification_Item_Modifier_Class    = $"{Notification_Item_Class}--removing";
    public const string Notification_Item_Title_Area_Class  = $"{Notification_Item_Class}__title-area";
    public const string Notification_Item_Title_Class       = $"{Notification_Item_Class}__title";
    public const string Notification_Item_Time_Class        = $"{Notification_Item_Class}__time";
    public const string Notification_Item_Content_Class     = $"{Notification_Item_Class}__content";
    public const string Notification_Item_Link_Class        = $"{Notification_Item_Class}__link";
    public const string Notification_Item_Footer_Area_Class = $"{Notification_Item_Class}__footer-area";
    public const string Notification_Item_Button_Class      = $"{Notification_Item_Class}__button";
    public const string Notification_Item_Remove_Icon_Class = $"{Notification_Item_Class}__remove-icon";
    public const string Notification_Trigger_Class          = "br-notification-trigger";

    public const string Notification_Item_Button_Modifier_Class = $"{Notification_Item_Button_Class}--icon-only";


    public const string Notification_Trigger_Icon_Area_Class = $"{Notification_Trigger_Class}__icon-area";
    public const string Notification_Trigger_Icon_Class = $"{Notification_Trigger_Class}__icon";
    public const string Notification_Trigger_Counter_Class = $"{Notification_Trigger_Class}__counter";

    public const string Notification_Trigger_Text_Class = $"{Notification_Trigger_Class}__text";

    public const string Notification_Trigger_Text_Inline_Modifier = $"{Notification_Trigger_Class}--text-inline-end";
    public const string Notification_Trigger_Text_Block_Modifier = $"{Notification_Trigger_Class}--text-block-end";
    public static readonly CentreShortcut Centre_Default_Shortcut_Model = new(Key: "x", Alt: true, Ctrl: false, Shift: false, Meta: false);

}
