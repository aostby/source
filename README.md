# source
Kildearkiv for Kolibri

## Kolibri C64Sorter
Windows-program for Commodore 64-filer, og for Ultimate 64 og Ultimate II+ på nettverket.

**[Last ned nyeste versjon](https://github.com/aostby/source/releases/latest)** (64-bits Windows, .NET følger med). Pakk ut zip-filen og kjør exe-filen. La mappen `Resources` ligge ved siden av.

**[Brukermanual (PDF, engelsk)](https://www.problembar.net/uranus/BeerXML/uploads/APPS/Kolibri.net.C64Sorter_UserManual.pdf)** er skrevet for versjon 1.0.0. Det som er kommet til senere, står under [Versjonshistorikk](#versjonshistorikk).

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

### Versjonshistorikk
#### Neste versjon (ikke utgitt ennå)
- **Innstillinger:** endringer kan lagres til flash, så de varer etter omstart. Cfg-filer lastes opp gjennom API-et.
- **GEOS:** egen meny, utskrift med forhåndsvisning, og riktig æ, ø og å i dokumenter skrevet med norske GEOS-fonter.
- **FTP-klient:** dra og slipp fra Utforsker, sorterbare kolonner, og høyreklikk for å åpne GEOS-disker eller ta i bruk cfg-filer.
- Menyvalget «Set FTP address» er fjernet, fordi det ikke gjorde noe.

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
- Første versjon, den som er beskrevet i brukermanualen: sortering, innhold og søk i D64-filer, fjernstyring, volum, FTP TreeView, avspilling av SID og MOD, kommandoer og skript, utskrift av PNG-filer og en enkel FTP-klient.

### Bygging
Krever .NET 10 SDK og repoet Kolibri.net i en mappe ved siden av dette. Kolibri.net er privat, så andre må bruke den ferdige versjonen over.

### Fonter
Berkelium og Urban Renewal er laget av Kreative Software og følger med uendret, med [lisensen](Kolibri.net.C64Sorter/Kolibri.net.C64Sorter/Resources/Fonts/Kreative%20Software/FreeLicense.txt). ChicagoFLF er laget av Robin Casady og er fri. Fonter hentet fra GEOS-disker ligger ikke i repoet, fordi rettighetene er uavklart.

## Flyttet til egne repoer
- **Kolibri.Etiketter** – lag og skriv ut Lyreco-etiketter (24 per A4-ark, 70 x 37 mm): https://github.com/aostby/Kolibri.Etiketter
- **Kolibri.Kino** – film- og seriebibliotek: https://github.com/aostby/Kolibri.Kino
