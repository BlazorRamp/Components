interface NotificationItem {
    id: string;
    title: string;
    message: string;
    categoryId: number;
    actionUrl?: string | null;
    actionText?: string | null;
    actionFocusId?: string | null;
    createdAt: string;
    displayTime: string;
    isDeleted: boolean;
}

interface StoredNotifications {
    userStoreKey: string;
    notificationItems: NotificationItem[];
}
interface CentreShortcut { key: string, alt: boolean, ctrl: boolean, shift: boolean, meta: boolean };

interface RegisteredService {
    serviceId: string;
    dotNetObjectReference: any;
    callbackName: string;
}

type NotificationFilter = "Active" | "Deleted" | "All";

const TRIGGER_ICON_SELECTOR = ".br-notification-trigger__icon";
const RING_CLASS = "br-notification-trigger__icon--ring";
const SESSION_STORAGE_KEY = "br-notifications";
const MAX_NOTIFICATIONS = 999;

const LOCALE = navigator.language || "en-GB";

let _userStoreKey = "";   // empty means memory only, nothing is saved to session storage
let _notificationItems: NotificationItem[] = [];
let _registeredServices: RegisteredService[] = [];
let _centreShortcut: CentreShortcut | null = null;
let _centreDialogId = "";
let _centreKeydownListenerAdded = false;


const pageIsNotUserScrollable = (): boolean => {
    const htmlOverflow = getComputedStyle(document.documentElement).overflowY;
    const effective = htmlOverflow !== "visible" ? htmlOverflow : getComputedStyle(document.body).overflowY;
    return effective === "hidden" || effective === "clip";
};

const matchesShortcut = (e: KeyboardEvent, s: CentreShortcut): boolean => {

    // Exact modifier match, which also rules out AltGr (reported as Ctrl + Alt) when Ctrl isn't wanted
    if (e.altKey !== s.alt || e.ctrlKey !== s.ctrl || e.shiftKey !== s.shift || e.metaKey !== s.meta) return false;

    const key = s.key.toLowerCase();
    const code = /^[a-z]$/.test(key) ? `Key${key.toUpperCase()}` : `Digit${key}`;

    // event.code is the physical key, so it still matches when Option/Alt types a different character on a Mac
    return e.code === code || e.key.toLowerCase() === key;
};

const setCentreShortcut = (centreShortcut: CentreShortcut): void => {
    _centreShortcut = centreShortcut;
};

const onDocumentKeyDown = (event: KeyboardEvent): void => {

    if (!_centreShortcut || event.repeat || !matchesShortcut(event, _centreShortcut)) return;

    const dialogElement = document.getElementById(_centreDialogId);

    // No centre on the page, a modal dialog (including the centre itself) or fullscreen element is open, or the page is inert:
    if (!dialogElement || document.querySelector(":modal") || dialogElement.closest("[inert]")) return;

    event.preventDefault();
    showNotificationCentre(_centreDialogId);
};


const ringNotificationTrigger = (): void => {

    document.querySelectorAll<HTMLElement>(TRIGGER_ICON_SELECTOR).forEach(icon => {

        icon.classList.remove(RING_CLASS);
        void icon.offsetWidth;                  // force reflow so the animation restarts
        icon.classList.add(RING_CLASS);
    });
};

const formatDisplayTime = (createdAt: string, locale: string = LOCALE): string => {

    const timeStamp = new Date(createdAt);
    const timeNow = new Date();

    const diffMs = timeNow.getTime() - timeStamp.getTime();
    const diffSeconds = Math.round(diffMs / 1000); // Use round for better precision

    // Initialize the RelativeTimeFormat object
    const rtf = new Intl.RelativeTimeFormat(locale, { numeric: 'auto', style: 'long' });

    const diffMinutes = Math.floor(diffSeconds / 60);
    const diffHours   = Math.floor(diffMinutes / 60);
    const diffDays    = Math.floor(diffHours / 24);
    const diffMonths  = Math.floor(diffDays / 30);
    const diffYears   = Math.floor(diffDays / 365);

    // Note: We pass a NEGATIVE value to RTF to indicate time in the PAST ("ago")

    if (diffSeconds < 60) return rtf.format(-diffSeconds, 'second');

    if (diffMinutes < 60) return rtf.format(-diffMinutes, 'minute');

    if (diffHours < 24) return rtf.format(-diffHours, 'hour');

    if (diffDays < 30) return rtf.format(-diffDays, 'day');

    if (diffMonths < 12) return rtf.format(-diffMonths, 'month');

    return rtf.format(-diffYears, 'year');
};

const refreshActiveDisplayTimes = (): void => {
    for (const item of _notificationItems.filter(item => !item.isDeleted)) {
        item.displayTime = formatDisplayTime(item.createdAt);
    }
};

const getAllNotifications = (filter: NotificationFilter = "Active"): NotificationItem[] => {
    const filtered = _notificationItems.filter(item => filter === "All" ? true : filter === "Deleted" ? item.isDeleted : !item.isDeleted);
    return filtered.sort((firstItem, secondItem) => Date.parse(secondItem.createdAt) - Date.parse(firstItem.createdAt));
}

const getActiveNotificationCount = (): number => {

    return _notificationItems.filter(item => !item.isDeleted).length;
};

const saveNotificationsToSessionStorage = (): void => {

    if (!_userStoreKey) return;

    try {
        const storedNotifications: StoredNotifications = { userStoreKey: _userStoreKey, notificationItems: _notificationItems };

        sessionStorage.setItem(SESSION_STORAGE_KEY, JSON.stringify(storedNotifications));

    }
    catch {// Session storage is blocked or full, the in memory copy carries on.
    }
};

const loadNotificationsFromSessionStorage = (): NotificationItem[] => {

    if (!_userStoreKey) return [];

    try {
        const storedJson = sessionStorage.getItem(SESSION_STORAGE_KEY);
        if (!storedJson) return [];

        const storedNotifications: StoredNotifications = JSON.parse(storedJson);

        return storedNotifications.userStoreKey === _userStoreKey ? storedNotifications.notificationItems ?? [] : [];
    }
    catch {// Stored data is corrupt or unavailable, start empty.
        return [];
    }
};


const sendNotificationsToServices = (singleService?: RegisteredService, focusId: string | null = null): void => {

    const currentNotifications = getAllNotifications();
    const servicesToNotify     = singleService ? [singleService] : [..._registeredServices];

    for (const service of servicesToNotify) {
        service.dotNetObjectReference.invokeMethodAsync(service.callbackName, currentNotifications, focusId)
            .catch(() => {
                // The service is gone, for example the Server circuit ended, so stop calling it.
                _registeredServices = _registeredServices.filter(registeredService => registeredService !== service);
            });
    }
};

const saveAndNotifyServices = (focusId: string | null = null): void => {
  
    saveNotificationsToSessionStorage();
    sendNotificationsToServices(undefined, focusId);
};


const addNotificationItemsToMemory = (notificationItems: NotificationItem[]): boolean => {

    let itemsAdded = false;

    for (const notificationItem of notificationItems) {
        if (_notificationItems.some(existingItem => existingItem.id === notificationItem.id)) continue;

        _notificationItems.push(notificationItem);
        itemsAdded = true;
    }

    refreshActiveDisplayTimes();

    if (itemsAdded) _notificationItems = getAllNotifications("All").slice(0, MAX_NOTIFICATIONS);

    return itemsAdded;
};

const addNotificationItems = (notificationItems: NotificationItem[]): boolean => {

    if (false === addNotificationItemsToMemory(notificationItems)) return false;
   
    saveAndNotifyServices();
    ringNotificationTrigger();

    return true;
};

const addNotificationItem = (notificationItem: NotificationItem): boolean => addNotificationItems([notificationItem]);

const markNotificationItemAsDeleted = (notificationItem: NotificationItem):void => {

    notificationItem.isDeleted = true;
    notificationItem.title = "";
    notificationItem.message = "";
    notificationItem.actionUrl = null;
    notificationItem.actionText = null;
    notificationItem.actionFocusId = null;
    notificationItem.displayTime = "";

};

const removeNotificationItem = (notificationItemId: string, moveFocus: boolean = true): void => {

    const existingItem = _notificationItems.find(item => item.id === notificationItemId);

    if (!existingItem || existingItem.isDeleted) return;

    markNotificationItemAsDeleted(existingItem);

    const itemIndex = _notificationItems.indexOf(existingItem);

    const nextItem = _notificationItems.slice(itemIndex + 1).find(item => !item.isDeleted) ??    
        _notificationItems.slice(0, itemIndex).reverse().find(item => !item.isDeleted);            

    const elementToFocus: HTMLElement | null = nextItem ? document.getElementById(nextItem.id)?.querySelector<HTMLElement>("h3") ?? null : null;

    saveAndNotifyServices(moveFocus ? (elementToFocus?.id ?? null) : null);
    
};

const removeNotificationItems = (): void => {

    if(!_notificationItems.some(item => !item.isDeleted)) return;

    _notificationItems.forEach(markNotificationItemAsDeleted);
    saveAndNotifyServices();
};

const clearNotificationStore = (): void => {

    _notificationItems = [];
    _userStoreKey = "";

    try {
        sessionStorage.removeItem(SESSION_STORAGE_KEY);
    }
    catch { // Ignore storage errors.
       
    }

    sendNotificationsToServices();
};

const purgeRemovedNotificationItems = (notificationItemIds: string[]): void => {

    const idsToPurge = new Set(notificationItemIds);
    const countBefore = _notificationItems.length;

    // Only removed items are discarded, so an active notification can never be lost by passing its ID.
    _notificationItems = _notificationItems.filter(item => !(item.isDeleted && idsToPurge.has(item.id)));

    if (_notificationItems.length !== countBefore) saveNotificationsToSessionStorage();
};

const setUserStoreKey = (userStoreKey: string): boolean => {

    if (!userStoreKey || userStoreKey === _userStoreKey) return false;

    // Notifications sent before any key was known are kept and added to the new store.
    const notificationItemsAddedBeforeKeyWasSet = _userStoreKey === "" ? _notificationItems : [];

    _userStoreKey = userStoreKey;
    _notificationItems = loadNotificationsFromSessionStorage();
    addNotificationItemsToMemory(notificationItemsAddedBeforeKeyWasSet);

    return true;
};

const initialiseNotificationStore = (userStoreKey: string | null, notificationItems: NotificationItem[] | null): void => {
    const userStoreKeyChanged = setUserStoreKey(userStoreKey ?? "");
    const notificationItemsAdded = addNotificationItemsToMemory(notificationItems ?? []);

    if (userStoreKeyChanged || notificationItemsAdded) saveAndNotifyServices();
};

const setFocus = (elementId: string, timeoutMs: number = 3000): void => {

    const tryFocus = (): boolean => {

        const elementToFocus = document.getElementById(elementId);

        if (!elementToFocus) return false;

        if (elementToFocus.tabIndex < 0 && !elementToFocus.hasAttribute("tabindex")) {
            elementToFocus.tabIndex = -1;
            elementToFocus.addEventListener("blur", () => elementToFocus.removeAttribute("tabindex"), { once: true });
        }
        elementToFocus.focus();
       
        if (pageIsNotUserScrollable()) {
            requestAnimationFrame(() => {
                document.documentElement.scrollTop = 0;
            });
        }

        return true;
    };

    if (tryFocus()) return;

    const observer = new MutationObserver(() => { if (tryFocus()) observer.disconnect(); });

    observer.observe(document.body, { childList: true, subtree: true });

    window.setTimeout(() => observer.disconnect(), timeoutMs);
};

const closeNotificationCentre = (dialogElementId: string): void => {

    const dialogElement = document.getElementById(dialogElementId) as HTMLDialogElement;

    if (!dialogElement) return;

    if (dialogElement.open) dialogElement.close();

};


const showNotificationCentre = (dialogElementId: string): void => {

    const dialogElement = document.getElementById(dialogElementId) as HTMLDialogElement;

    if (dialogElement) {

        dialogElement.removeEventListener("click", closeCentreOnLinkClick);
        dialogElement.addEventListener("click", closeCentreOnLinkClick);
        dialogElement.showModal();

        const heading = dialogElement.querySelector<HTMLElement>("h1, h2, h3, h4, h5, h6");
        if (heading) heading.focus();
    }

    refreshActiveDisplayTimes();
    sendNotificationsToServices();
};

const restoreStoreFromSessionStorage = (): void => {

    try {
        const storedJson = sessionStorage.getItem(SESSION_STORAGE_KEY);
        if (!storedJson) return;

        const storedNotifications: StoredNotifications = JSON.parse(storedJson);
        if (!storedNotifications.userStoreKey) return;

        _userStoreKey = storedNotifications.userStoreKey;
        _notificationItems = storedNotifications.notificationItems ?? [];

        refreshActiveDisplayTimes();
    }
    catch { // Stored data is corrupt or unavailable, start empty.
    }
};

// Closing here, during the click, happens before Blazor handles the link. Focus is back on the trigger before the new page
// renders, so the app can then move focus to its own heading.
const closeCentreOnLinkClick = (event: MouseEvent): void => {

    if (event.ctrlKey || event.metaKey || event.shiftKey || event.altKey || event.button !== 0) return;

    const link = (event.target as Element).closest("a[href]") as HTMLAnchorElement | null;

    if (!link || (link.target && link.target !== "_self") || link.hasAttribute("download")) return;

    (event.currentTarget as HTMLDialogElement).close();
};

const registerCentreShortcut = (dialogElementId: string, centreShortcut: CentreShortcut): void => {

    _centreDialogId = dialogElementId;
    _centreShortcut = centreShortcut;

    if (!_centreKeydownListenerAdded) {
        document.addEventListener("keydown", onDocumentKeyDown);
        _centreKeydownListenerAdded = true;
    }
};

const registerNotificationService = (serviceId: string, dotNetObjectReference: any, callbackName: string): void => {

    _registeredServices = _registeredServices.filter(registeredService => registeredService.serviceId !== serviceId);

    const newService: RegisteredService = { serviceId, dotNetObjectReference, callbackName };
    _registeredServices.push(newService);

    sendNotificationsToServices(newService);   // first list of notifications for this service only
};

const unregisterNotificationService = (serviceId: string): void => {
    _registeredServices = _registeredServices.filter(registeredService => registeredService.serviceId !== serviceId);
};


restoreStoreFromSessionStorage();//Needed incase we have items and user does a page refresh.

export {
    registerNotificationService, unregisterNotificationService, showNotificationCentre, closeNotificationCentre, 
    initialiseNotificationStore, addNotificationItem, removeNotificationItem, removeNotificationItems, addNotificationItems,
    getAllNotifications, clearNotificationStore, setFocus, registerCentreShortcut, setCentreShortcut, getActiveNotificationCount,
    purgeRemovedNotificationItems
};