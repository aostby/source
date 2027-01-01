# source
Source archive for Kolibri

## Kolibri C64Sorter
Windows program for Commodore 64 files, and for the Ultimate 64 and Ultimate II+ on your network.

**[Download the latest version](https://github.com/aostby/source/releases/latest)** (64-bit Windows, .NET is included). Unzip the file and run the exe file. Keep the `Resources` folder next to it.

See the [User guide](#user-guide) for how to use the program, and the [Version history](#version-history) for what is new.

### Getting started
1. Turn on networking on the Ultimate.
2. Choose **File > Set C64U Hostname (IP)** and enter the IP address. User name and password can be left blank.

### Features
- **Sorting:** organizes C64 files by type and first letter, gathers files from many folders into one, deletes empty folders and sorts ZIP archives for the Amiga. Make a backup first: the files are moved, and "Single file categorizer" replaces files with the same name in the target folder.
- **Disk contents:** makes a CSV list of the contents of all D64 files in a folder, and searches for files in them.
- **Ultimate:** runs PRG, CRT and disk images, mounts disks, plays SID and MOD, shows video, controls the volume, and can restart, pause or power off the machine.
- **FTP TreeView:** shows the files on the Ultimate as a tree. Double-click to start a file.
- **Settings:** shows and changes the settings on the Ultimate, and applies cfg files.
- **Commands and scripts:** sends BASIC commands and scripts to the machine. Special characters and PETSCII are not supported.
- **FTP client:** the PC on one side and the Ultimate on the other. User name and password are optional.
- **Printouts to text:** reads PNG printouts from GEOS with text recognition, and puts the Norwegian letters æ, ø and å back.
- **geoWrite documents:** opens them from D64, D71 and D81, and saves them as TXT or RTF with GEOS-like fonts.
- **Tools and links:** your own menus, which you can edit in the program.

### User guide
UE2 is short for Ultimate Elite II. The screenshots are from version 1.0.0, so the menus have more items now.

#### File
![The File menu and the window for entering the IP address](Kolibri.net.C64Sorter/docs/images/file-hostname.jpg)

- **Set C64U Hostname (IP):** the address of the UE2 on your network. Use the IP address, as that is what has been tested. Only fill in user name and password if the UE2 requires them. The program is made for a home network behind a firewall, and has not been tried over WiFi.
- **Open Resourses folder:** opens the folder with settings, icons and scripts. You can replace the icons with your own.
- **Remove Empty Directories:** deletes all folders without files, including subfolders. Large folders take time.
- **Print...:** the UE2 can emulate a printer and save the printouts as PNG files. Here you get them from the UE2, and print them on a regular printer with a preview, or turn them into text.
- **FTP Client:** moves files between the PC and the UE2, for example the printouts. Transfers to and from the UE2 are slow.
- **FTP Client (external):** starts a separate FTP program from the Tools menu instead.

#### Organize Files
![The Organize Files menu](Kolibri.net.C64Sorter/docs/images/organize-files.jpg)

Sorts files on the PC. The files are moved, so make a backup first.
- **Single file categorizer (PC):** sorts the files in one folder into subfolders by type. Useful for a messy download folder. Subfolders are not included, and files with the same name in the target folder are replaced.
- **Extension Organizer (C64):** for large collections of C64 files. Includes all subfolders.

  ![Extension Organizer](Kolibri.net.C64Sorter/docs/images/extension-organizer.jpg)

  - *Current Folder* and *Files Found* show the selected folder and the number of files. *Select Folder* changes the folder.
  - *Organize files by C64 extensions* makes a folder for each file type, with subfolders by first letter.
  - *Alphabetize current folder by filenames* sorts all C64 files by first letter.
  - *Flatten C64 files to current folder* gathers all C64 files in the selected folder. Files with a name that is already taken are left where they are. Empty folders inside the selected folder are deleted.
  - Avoid this on folders where pictures and other files belong with the C64 files.
- **Show contents > D64 Folders:** makes a CSV file with the contents of all D64 disks in a folder. Useful when you have copied your floppy collection with UltiCopy on the UE2 and have files from `A01.d64` to `Z99.d64`. Open the CSV file in LibreOffice or another spreadsheet to sort and search.

  ![UltiCopy in the Ultimate 64-II menu](Kolibri.net.C64Sorter/docs/images/ulticopy.jpg)

- **Show contents > Search (in .d64 files):** searches for a file name, or part of one, on all D64 disks in a folder. The results can be shown as a CSV file or a table, or you can open the disks.

  ![Searching for files on D64 disks](Kolibri.net.C64Sorter/docs/images/search-d64.jpg)

- **Browse local files:** opens Explorer.
- **Amiga ZIP archives sorter:** sorts ZIP archives for the Amiga.

#### Ultimate Elite II
![The Ultimate Elite II menu](Kolibri.net.C64Sorter/docs/images/ultimate-menu.jpg)

- **Machine:** opens the menu on the UE2, and can restart (*Reset* and *Reboot*), pause, resume and power off the machine.
- **Configuration:** volume (also with the volume keys on the keyboard), video, settings and cfg files. The volume has only been tried with the internal speaker.
- **Run... > FTP TreeView:** shows the files on the UE2 as a tree. Double-click to start a program, a game or a song. The drives on the UE2 must be set up for it, for example with JiffyDOS or DolphinDOS. If you use an Action Replay, it must be active.

  ![The Run menu](Kolibri.net.C64Sorter/docs/images/run-menu.jpg)

- **Run... > All files, PRG or CRT, D64 …, SID or MOD:** starts a file from the PC. Disk images are first copied to the Temp folder on the UE2. They stay there until the machine is powered off, and you can find them in FTP TreeView.
- **Mount...:** inserts a disk image without starting it.
- **Ultimate 64-II HTTP Server:** opens the web page of the UE2.

#### Send Command
- **Command...:** sends one command, for example `RUN`, a `POKE` or `SYS 64738`.

  ![The window for sending a command](Kolibri.net.C64Sorter/docs/images/send-command.jpg)

- **Script:** sends several lines. Special characters and PETSCII are not supported, so keep it simple:

  ![The script window](Kolibri.net.C64Sorter/docs/images/script.jpg)

```basic
NEW
10 PRINT "URANUS GARAGE IS SO COOL ";
20 GOTO 10
RUN
```

Or test the SID chip:

```basic
NEW
1 POKE 54296,15
2 POKE 54296,0
3 GOTO 1
RUN
```

- **Saved scripts:** ready-made scripts that come with the program.

#### GEOS
- **GEOS disk as TXT/RTF:** opens geoWrite documents from a disk image, and saves or prints them.

#### Tools, Window and About
- **Tools:** starts other programs. The paths are examples. Change them with **Edit tools...**, or in `tools.json` in the Resources folder. Make a copy of the file before you edit it by hand.
- **Window:** controls how the windows are arranged in the program.
- **About:** about the program, and links to those who made what the program builds on.

### Version history
#### Next version (not released yet)
- **Saved scripts:** "Border cycle" is now machine code that fills the border with fast color stripes. Press RUN/STOP + RESTORE to stop it.

#### [3.20](https://github.com/aostby/source/releases/tag/Kolibri_C64Sorter_3.20) – January 1, 2027
- **Saved scripts:** two new scripts under Color. "Border cycle" steps the border through all 16 colors, and "Raster bars" rolls striped color bars over it. Press RUN/STOP to stop them.
- **Saved scripts:** "Summar paa Saetra" under Input prints a Norwegian rhyme.
- **Poke scripts:** "Count", "Sound" and "Keyboard test" are now sent as one program instead of being typed in, so characters cannot be lost and lines from an earlier program do not interfere.
- **Connection to the Ultimate:** connections are closed after use. Before, each script left one open, and after a few the Ultimate refused new ones until the program was closed.

#### [3.19](https://github.com/aostby/source/releases/tag/Kolibri_C64Sorter_3.19) – January 1, 2027
- **Flatten** in Extension Organizer and Amiga ZIP archives sorter only deletes empty folders inside the selected folder. Before, it also deleted empty folders next to it.

#### [3.18](https://github.com/aostby/source/releases/tag/Kolibri_C64Sorter_3.18) – January 1, 2027
- **Settings:** changes can be saved to flash, so they last after a restart. Cfg files are uploaded through the API.
- **GEOS:** its own menu, printing with a preview, and correct æ, ø and å in documents written with Norwegian GEOS fonts.
- **FTP client:** drag and drop from Explorer, sortable columns, and right-click to open GEOS disks or apply cfg files.
- The menu item "Set FTP address" is removed, because it did nothing.
- **About C64Sorter** opens the user guide on GitHub instead of the PDF manual.

#### [3.17](https://github.com/aostby/source/releases/tag/Kolibri_C64Sorter_3.17) – December 30, 2026
- **FTP client:** the PC side starts in the `LocalPrintPath` folder from the settings. If it is missing, the same path is tried on other drives, then the nearest parent folder, and finally Documents.

#### [3.16](https://github.com/aostby/source/releases/tag/Kolibri_C64Sorter_3.16) – December 30, 2026
- **Printouts to text:** File > Print > as TXT reads PNG printouts from GEOS.
- **FTP client:** new, built-in client with a PC side and an Ultimate side.
- **geoWrite documents:** opened from D64, D71 and D81, and saved as TXT or RTF.
- **Added since 2.0.0:** menu for saved scripts, editing of tools and links in the program, sorting of ZIP archives for the Amiga, and the move to .NET 10.

#### 2.0.0 – January 27, 2026
- **Settings:** show and change the settings on the Ultimate, and save them as a cfg file on the PC. Cfg files could be copied over, but had to be started on the machine.
- **Video:** the video stream from the Ultimate can be turned on and off.
- **Ultimate:** mounting of disks, a menu button and a shortcut to the machine's own web page.
- **Printing:** choice of printer.

#### 1.0.0 – January 3, 2026
- First version: sorting, contents and search in D64 files, remote control, volume, FTP TreeView, SID and MOD playback, commands and scripts, printing of PNG files and a simple FTP client.

### Building
Requires the .NET 10 SDK and the Kolibri.net repository in a folder next to this one. Kolibri.net is private, so others must use the finished version above.

### Fonts
Berkelium and Urban Renewal are made by Kreative Software and are included unmodified, with the [license](Kolibri.net.C64Sorter/Kolibri.net.C64Sorter/Resources/Fonts/Kreative%20Software/FreeLicense.txt). ChicagoFLF is made by Robin Casady and is free. Fonts taken from GEOS disks are not in the repository, because the rights are unclear.

## Moved to their own repositories
- **Kolibri.Etiketter** – make and print Lyreco labels (24 per A4 sheet, 70 x 37 mm): https://github.com/aostby/Kolibri.Etiketter
- **Kolibri.Kino** – movie and TV series library: https://github.com/aostby/Kolibri.Kino
