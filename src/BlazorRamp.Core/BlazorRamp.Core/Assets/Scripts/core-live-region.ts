declare global {
    interface AriaNotifyOptions { priority?: "normal" | "high"; }
    interface Document { ariaNotify(announcement: string, options?: AriaNotifyOptions): void; }
    interface Element { ariaNotify(announcement: string, options?: AriaNotifyOptions): void; }
}

enum AnnouncementType {
    Info = "Info", OperationStarted = "OperationStarted", OperationCompleted = "OperationCompleted", OperationFailed = "OperationFailed",
    OperationCancelled = "OperationCancelled", SystemWarning = "SystemWarning", SystemError = "SystemError"
}
enum LiveRegionType { Polite = "Polite", Assertive = "Assertive" }
interface Announcement { message: string; announcementType: AnnouncementType; announcementTrigger?: string; liveRegionType: LiveRegionType; }
interface AnnouncementRecord extends Announcement { announcementRecordID: number; timestamp: string; page: string; }
interface QueueItem { element: HTMLElement; message: string };


const QUEUE_LENGTH = 20;

let _liveRegionPoliteOne = document.getElementById("blazor-ramp-live-region-polite_one");
let _liveRegionPoliteTwo = document.getElementById("blazor-ramp-live-region-polite_two");
let _liveRegionAssertiveOne = document.getElementById("blazor-ramp-live-region-assertive_one");
let _liveRegionAssertiveTwo = document.getElementById("blazor-ramp-live-region-assertive_two");
let _liveRegionPoliteToggle = false;
let _liveRegionsAssertiveToggle = false

const _messageQueue: QueueItem[] = [];
const _historyQueue: AnnouncementRecord[] = [];

let _isAnnouncing = false;
let _announceRegistered = false
let _messageCounter = 0;

let elementsForLocationChanged: { containerElement: HTMLElement | null, componentsElement: HTMLElement | null, popoverElement: HTMLElement | null, triggerElement: HTMLButtonElement | null };

/*
    * Bug in api spent see https://github.com/whatwg/html/issues/10890a 
    * Spnet a full day trying all combinations of things to have ligtht dismiss but with the button being clicked to both
    * open and close the popover. Its this toggling behavious that is the issue as the repoprted state is not correct.
    * The state flag is the best workaround I found.
*/
let _isPopoverOpen: boolean = false;


const isRightToLeftText = (locale: string = "en-GB"): boolean => {
    try {
        const intlLocale = new Intl.Locale(locale);
        // @ts-ignore - textInfo not in es2020 that I set in the cofig
        const textInfo = intlLocale.getTextInfo?.();
        return textInfo?.direction === 'rtl';

       
    } catch (e) {
        return false;
    }
};

const getLocalIsoTimestamp = () => {

    const now = new Date();
    const pad = (num) => String(num).padStart(2, "0");

    return (now.getFullYear() + "-" + pad(now.getMonth() + 1) + "-" + pad(now.getDate()) + "T" + pad(now.getHours()) + ":" + pad(now.getMinutes()) + ":" + pad(now.getSeconds()));
}


const delay = (ms: number) => new Promise(resolve => setTimeout(resolve, ms));

const getNextID = () => _messageCounter++;

const addToHistoryQueue = (announcementRecord: AnnouncementRecord): void => {

    if (_historyQueue.length >= QUEUE_LENGTH) _historyQueue.shift();

    _historyQueue.push(announcementRecord);
};



const createAnnouncementRecord = (announcement: Announcement): AnnouncementRecord => {

    const trigger = (announcement.announcementTrigger ?? "").trim();

    const announcementRecord: AnnouncementRecord = {
        announcementRecordID: getNextID(), timestamp: getLocalIsoTimestamp(), page: document.title,
        message: announcement.message, announcementType: announcement.announcementType, announcementTrigger: trigger, liveRegionType: announcement.liveRegionType
    }

    return announcementRecord;
};

const canUseAriaNotifyMacIos = (): boolean => {
    const ua = navigator.userAgent;

    const isMacOS = /Macintosh|Mac OS X/i.test(ua);
    const isIOS = /iPhone|iPad|iPod/i.test(ua);

    if (isMacOS && !isIOS) {
        // Safari
        const safari = ua.match(/Version\/(\d+).*Safari/);
        if (safari) return Number(safari[1]) >= 27;

        // Chrome
        const chrome = ua.match(/Chrome\/(\d+)/);
        if (chrome && !/Edg\//i.test(ua)) return Number(chrome[1]) > 155;
       
        // Firefox
        const firefox = ua.match(/Firefox\/(\d+)/);
        if (firefox) return Number(firefox[1]) > 158;
    }
   
    if (isIOS) {
        const firefox = ua.match(/FxiOS\/(\d+)/);
        if (firefox) return Number(firefox[1]) > 158;

        const chrome = ua.match(/CriOS\/(\d+)/);
        if (chrome) return Number(chrome[1]) > 155;

        const safari = ua.match(/Version\/(\d+).*Safari/);
        if (safari) return Number(safari[1]) >= 27;
    }

    return false;
};

const canUseAriaNotifyWinAndroid = (): boolean => {
    const ua = navigator.userAgent;

    const isWindows = /Windows NT/i.test(ua);
    const isAndroid = /Android/i.test(ua);

    // Firefox: Windows desktop and Android
    const firefox = ua.match(/Firefox\/(\d+)/);
    if (firefox) return Number(firefox[1]) > 158;

    // Edge: Windows desktop only
    const edge = ua.match(/Edg\/(\d+)/);
    if (edge) return isWindows && Number(edge[1]) > 155;

    // Chrome: Windows desktop only - December 2026 ariaNotif - talkback with chrome does not work
    const chrome = ua.match(/Chrome\/(\d+)/);
    if (chrome) return isWindows && Number(chrome[1]) > 155;

    return false;
};

const canUseAriaNotify = (): boolean => {

    const ua = navigator.userAgent;

    /*
        * this should be enough (especially for apple as they all go through webkit)
        * but keeping sepearate checks in case I need to refine things like the current chrome/talkback issue.
    */
    if (!("ariaNotify" in document)) return false;

    if (/Windows NT|Android/i.test(ua)) return canUseAriaNotifyWinAndroid();

    if (/Macintosh|Mac OS X|iPhone|iPad|iPod/i.test(ua)) return canUseAriaNotifyMacIos();

    return false;
};

const ariaAnnouncement = (ariaAnnounce: Announcement, replayable: boolean = true, elementId?: string): void => {

    if(!ariaAnnounce || !ariaAnnounce.message || ariaAnnounce.message.trim().length === 0) return;

    if (false === canUseAriaNotify()) {
        announcement(ariaAnnounce, replayable);
        return;
    }

    const notifyOptions: AriaNotifyOptions = {priority: ariaAnnounce.liveRegionType === LiveRegionType.Polite ? "normal" : "high"};

    const element = elementId ? document.getElementById(elementId.trim()) : null;

    const modals   = document.querySelectorAll("dialog:modal");
    const topModal = modals.length > 0 ? modals[modals.length - 1] : null;

    const canUseElement = element && element.checkVisibility() && !element.closest("[inert]") && (!topModal || topModal.contains(element));

    const callsite = canUseElement ? element : document;

    if (replayable) addToHistoryQueue(createAnnouncementRecord(ariaAnnounce));

    callsite.ariaNotify(ariaAnnounce.message, notifyOptions);
};

const announcement = (announcement: Announcement, replayable: boolean = true) => {

    if (!announcement || !_liveRegionPoliteOne || !_liveRegionAssertiveOne || !_liveRegionPoliteTwo || !_liveRegionAssertiveTwo || announcement.message?.trim().length === 0) return;

    let liveRegion: HTMLElement;

    if (announcement.liveRegionType === LiveRegionType.Polite) {
        _liveRegionPoliteToggle = !_liveRegionPoliteToggle;
        liveRegion = _liveRegionPoliteToggle ? _liveRegionPoliteOne : _liveRegionPoliteTwo;
    }
    else {
        _liveRegionsAssertiveToggle = !_liveRegionsAssertiveToggle;
        liveRegion = _liveRegionsAssertiveToggle ? _liveRegionAssertiveOne : _liveRegionAssertiveTwo;
    }

    const queueItem: QueueItem = { element: liveRegion, message: announcement.message };

    if (replayable) addToHistoryQueue(createAnnouncementRecord(announcement));

    _messageQueue.push(queueItem);

    if (!_isAnnouncing) processQueue();

};

const processQueue = async () => {
    _isAnnouncing = true;

    while (_messageQueue.length > 0) {

        const queueItem = _messageQueue.shift();

        if (queueItem) await makeAnnouncement(queueItem);
    }

    _isAnnouncing = false;
};


let _toggleChar: boolean = false;

const makeAnnouncement = async (queueItem: QueueItem): Promise<void> => {

    const { element, message } = queueItem;

    let messageText = (message === null || message === undefined) ? "" : message.trim();

    if (!element) return;

    const nbsp = "\u00A0";

    _toggleChar = !_toggleChar;

    //element.textContent = "\u200B";//change in safari 27 that now reads this character
    element.textContent = "";
    await delay(400)

    element.textContent = _toggleChar ? messageText : messageText + nbsp;

    await delay(400);

    element.setAttribute('aria-hidden', 'true');

    await delay(800);

    element.textContent = "";
    element.removeAttribute('aria-hidden');

}

type RelativeTimeUnit = 'year' | 'month' | 'day' | 'hour' | 'minute' | 'second';

const isNullOrWhitespace = (input: string): boolean => !input || input.trim().length === 0;

const formatTimestampLocalized = (isoTimestamp: string, locale: string = 'en-GB'): string => {

    const timeStamp = new Date(isoTimestamp);
    const timeNow = new Date();

    const diffMs = timeNow.getTime() - timeStamp.getTime();
    const diffSeconds = Math.round(diffMs / 1000); // Use round for better precision

    // Initialize the RelativeTimeFormat object
    const rtf = new Intl.RelativeTimeFormat(locale, { numeric: 'auto', style: 'long' });

    const diffMinutes = Math.floor(diffSeconds / 60);
    const diffHours = Math.floor(diffMinutes / 60);
    const diffDays = Math.floor(diffHours / 24);
    const diffMonths = Math.floor(diffDays / 30);
    const diffYears = Math.floor(diffDays / 365);

    // Note: We pass a NEGATIVE value to RTF to indicate time in the PAST ("ago")

    if (diffSeconds < 60) return rtf.format(-diffSeconds, 'second');

    if (diffMinutes < 60) return rtf.format(-diffMinutes, 'minute');

    if (diffHours < 24) return rtf.format(-diffHours, 'hour');

    if (diffDays < 30) return rtf.format(-diffDays, 'day');

    if (diffMonths < 12) return rtf.format(-diffMonths, 'month');

    return rtf.format(-diffYears, 'year');
};

const buildAnnouncementList = (ahContentElement: HTMLElement, locale: string) => {

    if (!ahContentElement || !ahContentElement.firstElementChild) return;

    locale = isNullOrWhitespace(locale) ? "en-GB" : locale.trim();

    const olElement   = ahContentElement.firstElementChild as HTMLElement;
    const paraElement = ahContentElement.lastElementChild as HTMLElement;
    const isRTL = isRightToLeftText(locale);

    olElement.setAttribute('dir', isRTL ? 'rtl' : 'ltr')

    paraElement.style.display = "none";
    olElement.innerHTML = "";

    for (const record of [..._historyQueue].reverse()) {

        const li = document.createElement("li");
        const time = formatTimestampLocalized(record.timestamp, locale);
        const page = record.page === "" ? "" : record.page.trim();
        const trigger = (!record.announcementTrigger || record.announcementTrigger.trim().length === 0) ? "" : record.announcementTrigger.trim();

        if (isRTL) {
            li.textContent = `${record.message}${trigger ? '; ' + trigger : ''}${page ? '; ' + page : ''}; ${time}`;
        } else {
            li.textContent = `${time}; ${page ? page + '; ' : ''}${trigger ? trigger + '; ' : ''}${record.message}`;
        }

        olElement.appendChild(li);
    }

    if (_historyQueue.length === 0) paraElement.style.display = "block";
};


const setPopoverState = (isOpen: boolean, triggerButton: HTMLButtonElement, popoverElement: HTMLElement): void => {

    if (isOpen) {
        popoverElement.showPopover();
    }
    else { popoverElement.hidePopover(); }

    _isPopoverOpen = isOpen;

    if (triggerButton) triggerButton.setAttribute("aria-expanded", isOpen.toString());
}

const clearHistoryAndClosePopover = (popoverElement: HTMLElement, triggerButton: HTMLButtonElement) => {

    _historyQueue.length = 0;
    setPopoverState(false, triggerButton, popoverElement);
};

const checkMoveComponentsElement = (componentsElement: HTMLElement, originalParentElement: HTMLElement) => {

    if (!componentsElement || !originalParentElement) return;

    const openDialogs = Array.from(document.querySelectorAll("dialog")).filter(dialog => dialog.open);

    if (openDialogs.length > 0) {
        const topDialog = openDialogs[openDialogs.length - 1];
        topDialog.appendChild(componentsElement);
        return;
    }

    if (componentsElement.parentElement !== originalParentElement) originalParentElement.appendChild(componentsElement);
}

const registerCloseButtonHandler = (closeButton: HTMLButtonElement, popoverElement: HTMLElement, triggerButton: HTMLButtonElement) => {

    if (!closeButton || !popoverElement || !triggerButton) return;

    closeButton.addEventListener("click", (_) => setPopoverState(false, triggerButton, popoverElement));
};

const registerClearButtonHandler = (clearButton: HTMLButtonElement, popoverElement: HTMLElement, triggerButton: HTMLButtonElement) => {

    if (!clearButton || !popoverElement || !triggerButton) return;

    clearButton.addEventListener("click", (_) => clearHistoryAndClosePopover(popoverElement, triggerButton));
};

const registerTriggerButtonHandler = (triggerButton: HTMLButtonElement, popoverElement: HTMLElement, contentElement: HTMLElement, locale: string = "en-GB") => {

    if (!triggerButton || !popoverElement || !contentElement) return;

    triggerButton.addEventListener("click", (event) => {

        if (_isPopoverOpen === true) {
            setPopoverState(false, triggerButton, popoverElement);
            return;
        }
        buildAnnouncementList(contentElement, locale);
        setPopoverState(true, triggerButton, popoverElement);
    });
}

const registerPopoverToggleHandler = (popoverElement: HTMLElement, triggerButton: HTMLButtonElement): void => {

    if (!popoverElement) return;

    popoverElement.addEventListener('toggle', (event: ToggleEvent) => {
        const isOpen = event.newState === 'open';

        triggerButton.setAttribute("aria-expanded", isOpen.toString());
        _isPopoverOpen = isOpen;
    });
};

const registerDocumentKeyDownHandler = (componentsElement: HTMLElement, originalParentElement: HTMLElement, contentElement: HTMLElement, popoverElement: HTMLElement,
    triggerButton: HTMLButtonElement, locale: string = "en-GB"): void => {

    document.addEventListener("keydown", (event) => {

        if (event.ctrlKey && event.shiftKey && event.key.toUpperCase() === "H") {
            event.preventDefault();
            if (_isPopoverOpen) return;
            checkMoveComponentsElement(componentsElement, originalParentElement);
            buildAnnouncementList(contentElement, locale);
            setPopoverState(true, triggerButton, popoverElement);
        }
    });
};

const registerMutationObserver = (containerElement: HTMLElement, componentsElement: HTMLElement, triggerButton: HTMLButtonElement, popoverElement: HTMLElement): void => {

    const observer = new MutationObserver((mutationsList) => {

        for (const mutation of mutationsList) {
            const target = mutation.target as HTMLElement;

            if (target.tagName === 'DIALOG' && mutation.attributeName === 'open') {
                const dialog = target as HTMLDialogElement;

                if (dialog.open) {
                    
                    dialog.appendChild(componentsElement);
                } else {

                   //Check if we are coming from nested dialogs i.e one closed but there is still one open so move to that one.
                    const remainingDialogs = Array.from(document.querySelectorAll("dialog")).filter(d => d.open && d !== dialog);
           
                    if (remainingDialogs.length > 0) {
                       
                        const topDialog = remainingDialogs[remainingDialogs.length - 1];
                        topDialog.appendChild(componentsElement);

                    } else {
                        
                        if (componentsElement.parentElement !== containerElement) containerElement.appendChild(componentsElement);

                    }
                    //Could close modal dialog framework with button while announcement history is open so need to close it.
                    setPopoverState(false, triggerButton, popoverElement);
                }
            }
        }
    });

    observer.observe(document.body, { attributes: true, subtree: true, attributeFilter: ['open'] });
};

const registerRefreshButtonHandler = (refreshButton: HTMLButtonElement, contentElement: HTMLElement, locale: string = "en-GB") => {

    if (!refreshButton || !contentElement) return;

    refreshButton.addEventListener("click", _ => {

        buildAnnouncementList(contentElement, locale);
        contentElement.focus();
    });
};

const getElementsForLocationChanged = () => {

    if (!elementsForLocationChanged) {
        elementsForLocationChanged = {
            containerElement: document.getElementById("blazor-ramp-announcement-history"),
            componentsElement: document.getElementById("blazor-ramp-announcement-history-components"),
            popoverElement: document.getElementById("blazor-ramp-announcement-history-dialog"),
            triggerElement: document.getElementById("blazor-ramp-announcement-history-trigger") as HTMLButtonElement,
        };
    }
    return elementsForLocationChanged;
};

function closePopoverOnLocationChanged(): void {

    const { containerElement, componentsElement, popoverElement, triggerElement } = getElementsForLocationChanged();

    if (popoverElement && triggerElement && _isPopoverOpen) setPopoverState(false, triggerElement, popoverElement);

    if (componentsElement && containerElement) checkResetComponentsLocation(componentsElement, containerElement);

};

const checkResetComponentsLocation = (componentsElement: HTMLElement, originalParentElement: HTMLElement): void => {

    if (!componentsElement || !originalParentElement) return;

    if (componentsElement.parentElement !== originalParentElement) originalParentElement.appendChild(componentsElement);

};

const checkMoveElementToBody = (containerElement: HTMLElement) => {
    /*
        * To simplify things the live regionss are also in the container.
    */
    if (!containerElement) return;

    if (containerElement.parentElement !== document.body) document.body.appendChild(containerElement);
};

const registerLiveRegionAndHistory = () => {

    if (_announceRegistered) return;

    _liveRegionPoliteOne = document.getElementById("blazor-ramp-live-region-polite_one");
    _liveRegionAssertiveOne = document.getElementById("blazor-ramp-live-region-assertive_one");
    _liveRegionPoliteTwo = document.getElementById("blazor-ramp-live-region-polite_two");
    _liveRegionAssertiveTwo = document.getElementById("blazor-ramp-live-region-assertive_two");

    const containerElement = document.getElementById("blazor-ramp-announcement-history") as HTMLElement;

    if (!containerElement) return;

    const componentsElement = document.getElementById("blazor-ramp-announcement-history-components") as HTMLElement;
    const popoverElement = document.getElementById("blazor-ramp-announcement-history-dialog") as HTMLDialogElement;
    const ahContentElement = document.getElementById("blazor-ramp-announcement-history-content") as HTMLElement;
    const closeButton = document.getElementById("blazor-ramp-announcement-history-close") as HTMLButtonElement;
    const clearButton = document.getElementById("blazor-ramp-announcement-history-clear") as HTMLButtonElement;
    const refreshButton = document.getElementById("blazor-ramp-announcement-history-refresh") as HTMLButtonElement;
    const triggerButton = document.getElementById("blazor-ramp-announcement-history-trigger") as HTMLButtonElement;

    const originalParent = componentsElement?.parentElement as HTMLElement;

    const locale = navigator.language || "en-GB";

    registerTriggerButtonHandler(triggerButton, popoverElement, ahContentElement, locale);

    registerCloseButtonHandler(closeButton, popoverElement, triggerButton);

    registerClearButtonHandler(clearButton, popoverElement, triggerButton);

    registerRefreshButtonHandler(refreshButton, ahContentElement, locale);

    registerPopoverToggleHandler(popoverElement, triggerButton);

    registerDocumentKeyDownHandler(componentsElement, originalParent, ahContentElement, popoverElement, triggerButton, locale);

    registerMutationObserver(containerElement, componentsElement, triggerButton, popoverElement);

    checkMoveElementToBody(containerElement);

    _announceRegistered = true;
}

export { announcement, closePopoverOnLocationChanged, ariaAnnouncement };

const tryRegister = (attemptsLeft = 600) => {

    if (_announceRegistered) return;

    registerLiveRegionAndHistory();

    if (!_announceRegistered && attemptsLeft > 0) setTimeout(() => tryRegister(attemptsLeft - 1), 1000);
};

const start = () => {

    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', () => tryRegister());
        return;
    }

    tryRegister();
}

start();