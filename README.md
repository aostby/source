# source
Kildearkiv for Kolibri

## Kolibri C64Sorter
Windows-program for Commodore 64-filer, og for Ultimate 64 og Ultimate II+ på nettverket.

**[Last ned nyeste versjon](https://github.com/aostby/source/releases/latest)** (64-bits Windows, .NET følger med). Pakk ut zip-filen og kjør exe-filen. La mappen `Resources` ligge ved siden av.

Se [Brukerveiledning](#brukerveiledning) for hvordan programmet brukes, og [Versjonshistorikk](#versjonshistorikk) for hva som er nytt.

### Kom i gang
1. Slå på nettverk på Ultimate-maskinen.
2. Velg **File > Set C64U Hostname (IP)** og skriv inn IP-adressen. Brukernavn og passord kan stå tomme.

### Funksjoner
- **Sortering:** ordner C64-filer etter type og forbokstav, samler filer fra mange mapper i én, sletter tomme mapper og sorterer ZIP-arkiver for Amiga. Ta en sikkerhetskopi først: filene flyttes, og «Single file categorizer» erstatter filer med samme navn i målmappen.
- **Innhold på disker:** lager en CSV-liste over innholdet i alle D64-filene i en mappe, og søker etter filer i dem.
- **Ultimate:** starter PRG, CRT og diskfiler, monterer disker, spiller SID og MOD, viser video, styrer volumet og kan starte på nytt, pause eller slå av maskinen.
- **FTP TreeView:** viser filene på Ultimate som et tre. Dobbeltklikk for å starte en fil.
- **Innstillinger:** viser og endrer innstillingene på Ultimate, og tar i bruk cfg-filer.
- **Kommandoer og skript:** sender BASIC-kommandoer og skript til maskinen. Spesialtegn og PETSCII støttes ikke.
- **FTP-klient:** PC-en på den ene siden og Ultimate på den andre. Brukernavn og passord er valgfritt.
- **Utskrifter til tekst:** leser PNG-utskrifter fra GEOS med tekstgjenkjenning, og setter inn æ, ø og å.
- **geoWrite-dokumenter:** åpner dem fra D64, D71 og D81, og lagrer som TXT eller RTF med GEOS-lignende fonter.
- **Verktøy og lenker:** egne menyer som du kan endre i programmet.

### Brukerveiledning
UE2 er kort for Ultimate Elite II. Skjermbildene er fra versjon 1.0.0, så menyene har fått flere valg siden.

#### File
![File-menyen og vinduet der IP-adressen skrives inn](Kolibri.net.C64Sorter/docs/images/file-hostname.jpg)

- **Set C64U Hostname (IP):** adressen til UE2 på nettverket. Bruk IP-adressen, det er den som er testet. Brukernavn og passord fylles bare ut hvis UE2 krever det. Programmet er laget for et hjemmenett bak brannmur, og er ikke prøvd over WiFi.
- **Open Resourses folder:** åpner mappen med innstillinger, ikoner og skript. Ikonene kan byttes ut med dine egne.
- **Remove Empty Directories:** sletter alle mapper uten filer, også nedover i undermappene. Store mapper tar tid.
- **Print...:** UE2 kan etterligne en skriver og lagre utskriftene som PNG-filer. Her henter du dem fra UE2, og skriver dem ut på en vanlig skriver med forhåndsvisning eller gjør dem om til tekst.
- **FTP Client:** flytter filer mellom PC-en og UE2, for eksempel utskriftene. Overføring til og fra UE2 går sakte.
- **FTP Client (external):** starter et eget FTP-program fra Tools-menyen i stedet.

#### Organize Files
![Organize Files-menyen](Kolibri.net.C64Sorter/docs/images/organize-files.jpg)

Sortering av filer på PC-en. Filene flyttes, så ta en sikkerhetskopi først.
- **Single file categorizer (PC):** fordeler filene i én mappe på undermapper etter type. Nyttig for en rotete nedlastingsmappe. Undermapper blir ikke tatt med, og filer med samme navn i målmappen erstattes.
- **Extension Organizer (C64):** for store samlinger av C64-filer. Tar med alle undermapper.

  ![Extension Organizer](Kolibri.net.C64Sorter/docs/images/extension-organizer.jpg)

  - *Current Folder* og *Files Found* viser valgt mappe og antall filer. *Select Folder* bytter mappe.
  - *Organize files by C64 extensions* lager en mappe for hver filtype, med undermapper etter forbokstav.
  - *Alphabetize current folder by filenames* fordeler alle C64-filer etter forbokstav.
  - *Flatten C64 files to current folder* samler alle C64-filer i den valgte mappen. Filer med et navn som er brukt fra før, blir liggende. Tomme mapper slettes, også i mappene ved siden av den valgte.
  - Unngå dette på mapper der bilder og andre filer hører sammen med C64-filene.
- **Show contents > D64 Folders:** lager en CSV-fil med innholdet på alle D64-diskene i en mappe. Nyttig når du har kopiert diskettsamlingen med UltiCopy på UE2 og har filer fra `A01.d64` til `Z99.d64`. Åpne CSV-filen i LibreOffice eller et annet regneark for å sortere og søke.

  ![UltiCopy i menyen på Ultimate 64-II](Kolibri.net.C64Sorter/docs/images/ulticopy.jpg)

- **Show contents > Search (in .d64 files):** søker etter et filnavn, eller en del av det, på alle D64-diskene i en mappe. Treffene kan vises som CSV-fil eller tabell, eller du kan åpne diskene.

  ![Søk etter filer på D64-disker](Kolibri.net.C64Sorter/docs/images/search-d64.jpg)

- **Browse local files:** åpner Utforsker.
- **Amiga ZIP archives sorter:** sorterer ZIP-arkiver for Amiga.

#### Ultimate Elite II
![Ultimate Elite II-menyen](Kolibri.net.C64Sorter/docs/images/ultimate-menu.jpg)

- **Machine:** åpner menyen på UE2, og kan starte på nytt (*Reset* og *Reboot*), ta pause, fortsette og slå av maskinen.
- **Configuration:** volum (også med volumtastene på tastaturet), video, innstillinger og cfg-filer. Volumet er bare prøvd med den innebygde høyttaleren.
- **Run... > FTP TreeView:** viser filene på UE2 som et tre. Dobbeltklikk for å starte et program, et spill eller en sang. Diskstasjonene på UE2 må være satt opp for det, for eksempel med JiffyDOS eller DolphinDOS. Bruker du Action Replay, må den være aktiv.

  ![Run-menyen](Kolibri.net.C64Sorter/docs/images/run-menu.jpg)

- **Run... > All files, PRG or CRT, D64 …, SID or MOD:** starter en fil fra PC-en. Diskfiler legges først i Temp-mappen på UE2. Der ligger de til maskinen slås av, og du finner dem igjen i FTP TreeView.
- **Mount...:** setter inn en diskfil uten å starte den.
- **Ultimate 64-II HTTP Server:** åpner nettsiden til UE2.

#### Send Command
- **Command...:** sender én kommando, for eksempel `RUN`, en `POKE` eller `SYS 64738`.

  ![Vinduet for å sende en kommando](Kolibri.net.C64Sorter/docs/images/send-command.jpg)

- **Script:** sender flere linjer. Spesialtegn og PETSCII støttes ikke, så hold det enkelt:

  ![Skriptvinduet](Kolibri.net.C64Sorter/docs/images/script.jpg)

```basic
NEW
10 PRINT "URANUS GARAGE IS SO COOL ";
20 GOTO 10
RUN
```

Eller test SID-brikken:

```basic
NEW
1 POKE 54296,15
2 POKE 54296,0
3 GOTO 1
RUN
```

- **Saved scripts:** ferdige skript som følger med programmet.

#### GEOS
- **GEOS disk as TXT/RTF:** åpner geoWrite-dokumenter fra en diskfil, og lagrer eller skriver dem ut.

#### Tools, Window og About
- **Tools:** starter andre programmer. Stiene er eksempler. Rett dem med **Edit tools...**, eller i `tools.json` i Resources-mappen. Ta en kopi av filen før du endrer den for hånd.
- **Window:** bestemmer hvordan vinduene plasseres i programmet.
- **About:** om programmet, og lenker til dem som har laget det programmet bygger på.

### Versjonshistorikk
#### [3.18](https://github.com/aostby/source/releases/tag/Kolibri_C64Sorter_3.18) – 1. januar 2027
- **Innstillinger:** endringer kan lagres til flash, så de varer etter omstart. Cfg-filer lastes opp gjennom API-et.
- **GEOS:** egen meny, utskrift med forhåndsvisning, og riktig æ, ø og å i dokumenter skrevet med norske GEOS-fonter.
- **FTP-klient:** dra og slipp fra Utforsker, sorterbare kolonner, og høyreklikk for å åpne GEOS-disker eller ta i bruk cfg-filer.
- Menyvalget «Set FTP address» er fjernet, fordi det ikke gjorde noe.
- **About C64Sorter** åpner brukerveiledningen på GitHub i stedet for PDF-manualen.

#### [3.17](https://github.com/aostby/source/releases/tag/Kolibri_C64Sorter_3.17) – 30. desember 2026
- **FTP-klient:** PC-siden starter i mappen `LocalPrintPath` fra innstillingene. Finnes den ikke, prøves samme sti på andre disker, så nærmeste mappe over, og til slutt Dokumenter.

#### [3.16](https://github.com/aostby/source/releases/tag/Kolibri_C64Sorter_3.16) – 30. desember 2026
- **Utskrifter til tekst:** File > Print > as TXT leser PNG-utskrifter fra GEOS.
- **FTP-klient:** ny, innebygd klient med PC-side og Ultimate-side.
- **geoWrite-dokumenter:** åpnes fra D64, D71 og D81, og lagres som TXT eller RTF.
- **Kommet til siden 2.0.0:** meny for lagrede skript, redigering av verktøy og lenker i programmet, sortering av ZIP-arkiver for Amiga, og overgang til .NET 10.

#### 2.0.0 – 27. januar 2026
- **Innstillinger:** vise og endre innstillingene på Ultimate, og lagre dem som cfg-fil på PC-en. Cfg-filer kunne kopieres over, men måtte startes på maskinen.
- **Video:** videostrømmen fra Ultimate kan slås av og på.
- **Ultimate:** montering av disker, menyknapp og snarvei til maskinens egen nettside.
- **Utskrift:** valg av skriver.

#### 1.0.0 – 3. januar 2026
- Første versjon: sortering, innhold og søk i D64-filer, fjernstyring, volum, FTP TreeView, avspilling av SID og MOD, kommandoer og skript, utskrift av PNG-filer og en enkel FTP-klient.

### Bygging
Krever .NET 10 SDK og repoet Kolibri.net i en mappe ved siden av dette. Kolibri.net er privat, så andre må bruke den ferdige versjonen over.

### Fonter
Berkelium og Urban Renewal er laget av Kreative Software og følger med uendret, med [lisensen](Kolibri.net.C64Sorter/Kolibri.net.C64Sorter/Resources/Fonts/Kreative%20Software/FreeLicense.txt). ChicagoFLF er laget av Robin Casady og er fri. Fonter hentet fra GEOS-disker ligger ikke i repoet, fordi rettighetene er uavklart.

## Flyttet til egne repoer
- **Kolibri.Etiketter** – lag og skriv ut Lyreco-etiketter (24 per A4-ark, 70 x 37 mm): https://github.com/aostby/Kolibri.Etiketter
- **Kolibri.Kino** – film- og seriebibliotek: https://github.com/aostby/Kolibri.Kino
