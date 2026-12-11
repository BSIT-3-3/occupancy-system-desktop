# UI-FIX-06 manual regression guide

Use an isolated backend database, test administrator accounts, and test rooms/devices. Keep physical emergency hardware disconnected. Record **PASS** or **FAIL**, screenshots, and server/client logs for each check. Do not use production records.

## Room Management

- [ ] Select rooms with and without an assigned device. The grid and View Details show the authoritative device or “No device assigned”; occupancy, connectivity, and timestamps cannot be edited.
- [ ] Add a room, then edit its number, name, and Active value. Cancel a changed dialog and confirm no request is sent; repeat with its window close button.
- [ ] With a device assigned, decline the Edit deactivation warning and confirm the editor remains open. Confirm deactivation through Edit, then through the dedicated Deactivate action on a separate room. The assigned device becomes DEACTIVATED; reactivating the room does not reactivate it.
- [ ] Repeat while search, status filter, sort, page, and a room selection are active. Open View Details by double-click and context menu. Confirm authoritative values after save.
- [ ] On an isolated backend, interrupt REST during the reload *after* a committed room save. Record whether the UI distinguishes the saved change from the failed reload.

## Device Management

- [ ] Add a device with a unique ID/code, optional name, and eligible room. It appears as REGISTERED; connectivity is shown separately.
- [ ] Edit code, name, room, and each offered registration option. ID and registration time remain read-only; ONLINE/OFFLINE/UNKNOWN cannot be set in the editor.
- [ ] Cancel changed input and confirm the prior selection and values return. Trigger a navigation refresh during Add/Edit and confirm unsaved input remains; cancel and confirm deferred data loads.
- [ ] Save with search, registration filter, sort, and pagination active. Verify selection when the record still matches; verify a failed save retains input and a failed post-save reload gives a distinct warning.
- [ ] Deactivate a test device and confirm its history remains.

## Users and Profiles

- [ ] Add a test ADMIN with username, password (at least eight characters), first/last name, optional middle/contact, and account status. Confirm the generated full name and profile fields.
- [ ] Edit each permitted field. Leave password blank and verify the existing password still works. If an existing `full_name` differs from profile names, verify unrelated edits preserve it.
- [ ] Cancel changed input; repeat with search, role filter, sort, page, and selection active. Navigate away during Edit and confirm input is retained. Double-click Save and confirm one mutation sequence.
- [ ] In an isolated test environment, reject the profile request after a successful account update. Confirm the UI says account changes were saved, reloads records, and preserves recoverable draft input. Separately test a rejected account request and an uncertain network outcome. Do not automatically replay mutations.
- [ ] Confirm deleting a test user requires confirmation and reloads the list.

## Assistance, details, and dialogs

- [ ] Assistance says **Edit Notes**, prepopulates notes, and warns before discarding changed notes. Device remarks, IDs, and timestamps remain read-only. Acknowledge and Resolve remain separate status actions.
- [ ] Device Details/History and Emergency View Details show REST-backed read-only information. Room dialogs open centered on the parent. Close an active Device or Users editor and verify the sign-out warning; decline it once.

## Notifications and session lifecycle

- [ ] At login, compare the bell’s initial unseen indicator with authoritative unread records. Open the popup after a successful refresh: the badge clears, while individual unread styling and the panel unread count remain. Reopen: the badge stays clear.
- [ ] Create a test notification while closed, then while open. Check the badge and panel in each case. Send duplicate and rapid `notification.created` events for the same test IDs; counts must not inflate.
- [ ] Let the 30-second REST timer run, reconnect Socket.IO, and renew the access token. Confirm seen records stay seen and missed new records appear. Fail a popup refresh and verify the badge is retained until a successful presentation.
- [ ] Mark one notification read and delete another. Check panel unread count, unseen count, and repeated refresh. Test more than 100 initial unread records if feasible; record how many are actually displayed when the badge clears.
- [ ] Log out and log in as a second test administrator. Confirm unread state is administrator-specific and unseen state does not carry over. Repeat a login/logout cycle and close during a pending REST request.

## Record results

For each failed step, record the module, test IDs, exact actions, expected/actual UI, REST response, Socket.IO event (if applicable), timestamp, and screenshot. Restore test network settings and delete isolated test records when finished. Leave authentication policy, backend contracts, and physical hardware untouched.
