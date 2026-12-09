# Clipboard Manager user guide

Clipboard Manager keeps the logins you type every day in an encrypted vault on your PC, and copies any of them
with one click or a keyboard shortcut. This guide is also built into the app: press `F1` in any window.

<!-- topic: getting-started -->
## Getting started

### Create your master PIN

The first time you start the app, it asks you to create a **master PIN**. It protects everything you save.

- Use at least 4 characters. Any characters are allowed, and a longer PIN or a short phrase is much safer.
- Type it twice, then click **Create and open**.
- **Remember it.** A forgotten PIN can't be recovered. The only way out is to reset the vault, which deletes all your presets.

The app asks for the PIN once each time it starts. After that it opens straight to your presets until you exit it.

### Fill in your first preset

A **preset** holds the logins of one account, for example the email and password of your work account.
A new vault starts with two sample presets, "Work account" and "Personal account".

1. Select a preset in the list on the left.
2. Click **Edit** (or press `Ctrl+E`), type your email and password, and click **Save**.
3. Click **Copy** next to a field, or press `Ctrl+1` for the first field, `Ctrl+2` for the second, and so on.
4. Paste it where you need it with `Ctrl+V`.

### The app lives in the system tray

Closing or minimizing the window, or pressing `Esc`, hides it to the **system tray** (the icons next to the clock),
and the app keeps running. Click the tray icon to open it again. Right-click it for quick settings, Help, and
**Exit (close completely)**.

When you create your vault, the app also turns on **Start with Windows**, so it is ready in the tray after you sign in.
You can turn this off in Settings.

> **Tip:** Open this guide at any time with `F1`, the **Help** button in the main window, **Help** in the tray menu,
> or **How does this work?** on the PIN screen. Help never asks for your PIN.

<!-- topic: presets -->
## Managing presets

### What a preset contains

- A **name**, such as "Work account" or "Bank".
- A **color**, to tell presets apart at a glance.
- Optionally, a **group** it belongs to.
- Optional **notes**, for example the website address or a reminder.
- **Fields**: the values you copy. Each field has a name (like Email), a value, and a **Hidden** checkbox.

### Create a preset

Click **New preset** or press `Ctrl+N`. A new preset starts with an Email field and a hidden Password field.
Add more with **+ Email**, **+ Username**, **+ Password** or **+ Other field**, and remove a field with **✕**.

Fields keep the order in which you add them. The first nine get the shortcuts `Ctrl+1` to `Ctrl+9`,
so put the field you copy most often first.

Every preset needs a name, and every field needs a name. The editor tells you if one is missing.

### Edit or delete a preset

- **Edit:** select the preset and click **Edit**, press `Ctrl+E`, or double-click it in the list.
- **Delete:** select the preset and click **Delete**. The app asks first, because this can't be undone.

Every change is saved to the vault right away. There is no separate save step.

### Group your presets

Groups keep related presets together, for example Work, Personal and Banking. The side menu on the left lists
**All presets** and your groups, with the number of presets in each. Click one to see only its presets.

- **Create a group:** click **New group** below the side menu and type a name.
- **Put a preset in a group:** edit the preset and pick it under **Group**. A preset can be in one group.
  A new preset starts in the group you have selected.
- **Rename or delete a group:** select it and click the pencil or the trash can below the side menu.
  Deleting a group keeps its presets; they are just no longer in a group.

Group names are stored in your encrypted vault, like your presets.

### Find a preset

The list is sorted by name. Press `Ctrl+F` and type part of a preset's name or notes to filter the list.
The search looks only in the selected group, so choose **All presets** to search everything.
Press `Esc` to clear the search. The app reopens on the group and preset you used last.

### Resize the columns and windows

Drag the divider to the right of the side menu or of the preset list to make that column wider or narrower, for
example to read long preset names. A divider that has the keyboard focus also moves with the arrow keys.

The app remembers both column widths and where you left each of its windows. For the main window, Help and the
preset editor it also remembers their size and whether they were maximized. In a small window the columns are shown
narrower and return to your widths when there is room again.

<!-- topic: copying -->
## Copying and keyboard shortcuts

Click **Copy** next to a field to put its value on the clipboard. A short message at the bottom of the window confirms
which field was copied. A field with no value isn't copied. The app tells you to edit the preset and fill it in.

Values of **hidden** fields are shown as dots. Click **👁** to reveal one. It is hidden again when you click **🙈**, when you
select another preset, or by itself after 30 seconds. You can change that time or turn it off in Settings.

### Keyboard shortcuts

These work in the main window:

| Keys | What it does |
| --- | --- |
| `Ctrl+1` … `Ctrl+9` | Copy field 1 to 9 of the selected preset (top row or numeric keypad) |
| `Ctrl+Shift+C` | Copy all of the selected preset (hidden fields are left out) |
| `Ctrl+F` | Search presets |
| `Esc` | Clear the search, or hide the window to the tray |
| `Ctrl+N` | New preset |
| `Ctrl+E` | Edit the selected preset (double-click works too) |
| `Ctrl+Plus` | Make text and controls bigger (`Ctrl` + mouse wheel works too) |
| `Ctrl+Minus` | Make text and controls smaller |
| `Ctrl+0` | Back to the normal size |
| `F1` | Open this guide, on the topic that fits the window you are in (works in every window) |

### Copy all

**📋 Copy all** (or `Ctrl+Shift+C`) copies the whole selected preset as text: its name on the first line, then the
label of each field with its value on the next line, and a blank line in between. It pastes cleanly into a chat, an
email or a text file. In a narrow window the button shows only **📋**, so the preset name keeps its room.

The **📋** button under the groups copies every preset of the selected group, or of **All presets**, in the order of the
list, with a line of four dashes (----) between presets. The search box doesn't limit what it copies.

Hidden fields and fields without a value are **never** included, so a password never ends up in the text, and the text
can go to Windows clipboard history like anything else you copy. A preset with only hidden fields is skipped. The
message at the bottom tells you when hidden fields were left out.

<!-- topic: security -->
## Security and privacy

### How your data is protected

- Your presets are stored in an encrypted file, `vault.dat`. It is encrypted with AES-256 using a key made from your
  master PIN, and also locked to your Windows account. A copy of the file is useless on another PC or Windows account.
- Your PIN itself is never stored anywhere.
- After 5 wrong PINs in a row, the PIN screen locks for 30 seconds.
- The app never connects to the internet. Your data never leaves your PC.

### Why hidden fields skip clipboard history

Windows can keep a list of everything you copy (`Win+V`) and sync it to your other devices. A password in that list
could be seen by anyone who uses your PC later. When you copy a **hidden** field, the app marks the copy so that
clipboard history, cloud clipboard and clipboard tools skip it. Mark every password and PIN field as **Hidden**.

Like anything you copy, the value stays on the clipboard until you copy something else.

### If you forget your PIN

A forgotten PIN **can't be recovered**. There is no back door, by design. On the PIN screen, click
**Forgot your PIN? Reset the vault**. This deletes all your presets and the audit log, and you create a new PIN and
start over.

### Stay safe

- The PIN is asked once per run. When you step away from your PC, lock Windows with `Win+L`, or exit the app
  from the tray menu so the PIN is asked again.
- Change your PIN at any time in **Settings → Change master PIN**.
- Nothing protects you from malware that runs on your own account. Keep Windows and your antivirus up to date.

<!-- topic: audit-log -->
## Audit log

The audit log is a list of the changes made in the app: what changed, when, and from what to what. Open it with
**Settings → 📜 Audit log**. The newest change is at the top. Select an entry to see every change in it, one per line.
The log is view only: entries can't be edited or deleted by hand.

### What is recorded

- **Presets:** created, edited and deleted. An edit lists each change: name, color, notes, group, fields added, removed
  or renamed, values, a field made hidden or visible, and a new field order. A deleted preset's entry shows what it
  contained.
- **Groups:** created, renamed and deleted. A deleted group's entry lists the presets that were left without a group.
- **Settings:** theme, language, display size, always on top, Start with Windows, hiding revealed values and its
  seconds, and how long the audit log is kept, each with the old and the new value. Quick changes to the same setting
  within 10 seconds, like several `Ctrl` + mouse wheel steps, become one entry. A change made in the tray menu before
  you unlock is recorded once you unlock.
- **Security:** the vault being created and the master PIN being changed.

Window positions, window sizes, column widths, searches and selections are not recorded.

### What is never recorded

- **Values of hidden fields.** An entry only says that a hidden value changed, for example "Password: value changed".
  This also applies when a field is made hidden, or made visible with a new value. The log shows values in plain text,
  so it must never become a second place where your passwords can be read.
- **Your PIN**, and anything you copy or reveal. Copying and revealing don't change anything, so they aren't changes.

### How the log is protected

The log is stored in `audit.dat`, next to the vault. It is encrypted with a key that is kept inside the vault, and also
locked to your Windows account, so it can only be read after you unlock the app with your PIN. Resetting the vault
deletes the log too.

The log keeps old notes and old values of fields that aren't hidden until they are older than the time set in Settings,
even after you change or delete them. Mark anything sensitive as **Hidden**.

### Search and filter

Type in the search box to find entries by name or by what changed. The buttons above the list show only one kind of
entry: **Presets**, **Groups**, **Settings** or **Security**. **All** shows everything again.

### History of one preset or group

Right-click a preset in the list, or a group in the side menu, and choose **🕘 History**. The audit log opens with only
the entries about that item, including the ones made under an earlier name. For a preset this includes the deletion of
a group it was in. The top of the window says which item is shown. Click **✕ Show all** to see every entry again.

### How long entries are kept

Entries older than 365 days are removed. Change this in **Settings → Keep audit log entries for**, from 30 to 3650 days.
Old entries are removed when you unlock and every time a change is recorded, so a shorter time removes them right away.
The change of this setting is itself recorded.

### "The audit log could not be opened, so a new one was started."

The file `audit.dat` is damaged or can't be read. The app starts a new, empty log and keeps the old file in the data
folder with `.damaged-` and the date added to its name. Your presets are not affected. If you see
**Saved, but the audit log could not be updated.**, your change was saved but the log couldn't be written, for example
because the disk is full.

<!-- topic: settings -->
## Settings

Open Settings with the **⚙ Settings** button in the main window. Every change is saved and applied at once. The options
are in three sections. If the window doesn't fit on your screen, scroll it.

**Appearance**

- **Theme:** Light, Dark, or Auto to follow the Windows setting. The ☀ / 🌙 button in the main window switches
  between Light and Dark in one click.
- **Language:** Automatic (follows the Windows display language), English or Filipino. The change applies right away,
  even to open windows. The Yes and No buttons of confirmation messages are drawn by Windows, so they stay in the
  Windows language.
- **Text and display size:** 90% to 150%. In the main window, `Ctrl+Plus`, `Ctrl+Minus` and `Ctrl+0` work too.

**Window**

- **Always on top of other windows:** keeps the app in view while you log in somewhere else.
- **Start with Windows:** starts the app hidden in the tray when you sign in.

**Privacy and security**

- **Hide revealed values again by themselves:** on by default. A hidden value you reveal with **👁** in the main window
  is covered with dots again after the number of seconds you set (5 to 300, 30 by default). Type the number and press
  `Enter` or click elsewhere. A new time applies the next time you reveal a value. Turn it off to keep revealed values
  visible until you click **🙈** or select another preset.
- **Keep audit log entries for:** how many days the audit log keeps an entry (30 to 3650, 365 by default). It works
  like the seconds box above, and is explained under **Audit log** in this guide.
- **Audit log:** opens the list of changes made in the app.
- **Change master PIN:** type your current PIN once and the new PIN twice.

Theme, display size, language and Start with Windows are also in the tray menu.

Your settings are stored in `settings.json`, next to the vault. That file isn't encrypted, but it never contains your
logins, only preferences like the theme, window positions and column widths.

<!-- topic: troubleshooting -->
## Troubleshooting

### "Can't open the vault. Was it created under another Windows account or on another PC?"

The vault is locked to the Windows account that created it. Open it in that account on that PC. A vault copied to a
new PC or a new account can't be opened there. If that is no longer possible, the only option is to reset the vault.

### "The vault file is damaged or not recognized."

The file `vault.dat` is not a valid vault. If you have a backup of it from the same PC and Windows account, exit the
app, put the backup back in the data folder, and start the app again. Otherwise reset the vault and start over.
Help shows where the data folder is, under **About**.

### The window disappeared

It is hidden in the system tray. Click the Clipboard Manager icon next to the clock. If you don't see it, click the
**^** arrow to show the hidden icons. Starting the app again also brings the running copy to the front.

### "Couldn't copy"

Another program was using the clipboard. Wait a moment and copy again.

### A password shows up in clipboard history

Only **hidden** fields are kept out of clipboard history. Edit the preset and tick **Hidden** for that field.
Some third-party clipboard tools ignore the Windows "don't record" mark.

### The Help window doesn't respond

While Settings, the preset editor or a message is open, Windows blocks clicks in the app's other windows,
including Help. Close that window first, or press `F1` inside it to open Help on top of it.

### "Windows protected your PC" when starting the app

The app isn't code-signed, so Microsoft Defender SmartScreen warns about it the first time.
Click **More info**, then **Run anyway**.

### Uninstall

Turn off **Start with Windows**, choose **Exit (close completely)** in the tray menu, and delete the app's `.exe` file.
To also delete your data, delete the data folder shown under **About** in Help.

### Report a problem

Report bugs and ideas on the project's [issue tracker](https://github.com/lejhak44/ClipboardManagerApp/issues).
Please never include your logins or your vault file.
