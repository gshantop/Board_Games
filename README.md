# Board Games – "Cirks" un "Šahs" (Unity 2.5D galda spēles)

Divas galda spēles vienā Unity projektā (C#): kauliņu spēle **Cirks** 2–4 spēlētājiem un
**Šahs** ar maģiskajiem laukumiem – pret datoru vai diviem spēlētājiem pie viena datora.
Projekts turpina lekciju laikā iesākto Unity 2.5D projektu (tēmas noslēguma darbs).

Spēlētājs izvēlas vienu no 7 animētiem tēliem, ievada vārdu un pēc tam izvēlas spēli:

- **Cirks** – sacensība ar datora spēlētājiem: pirmais, kurš aizlec līdz laukumam **FINISH**, uzvar.
  Ceļā ir labie laukumi, kas palīdz, un kaitīgie laukumi, kas traucē.
- **Šahs** – šahs pēc visiem noteikumiem, kurā figūras ir animētie tēli, un izvēlētais tēls ir baltais karalis.
  Uz galdiņa ir maģiskie laukumi, kas spēli paātrina (atspere, kristāls) vai palēnina (lava, ledus).

Šaha aina, spēles izvēles izvēlne un atsevišķās sasniegumu tabulas ir izstrādātas zarā **`chess`**.

## Ainas

| Aina | Saturs |
|------|--------|
| **MainMenu** | Sākuma ekrāns ar pogām START / SETTINGS / LEADERBOARD / EXIT, tēla izvēle (7 tēli), vārda ievade, spēlētāju skaita izvēle (2–4), pēc tam **spēles izvēle**: CIRCUS / CHESS pret datoru / CHESS 2 spēlētājiem. Animēti mākoņi un konfektes, kratāms kauliņš. |
<img width="1103" height="557" alt="image" src="https://github.com/user-attachments/assets/6599ba03-980d-43ba-813a-9b5a8351b5d9" />

| **Settings** | Iestatījumi (sk. zemāk). Atveras no galvenās izvēlnes vai no spēles pauzes loga. |
<img width="1070" height="557" alt="image" src="https://github.com/user-attachments/assets/c9b210c7-eef7-4a2e-baa6-17dee902a53e" />

| **Leaderboard** | Labākās izspēles: vieta, tēla portrets, vārds, spēles laiks un punkti. **Cirka un Šaha rezultāti ir atsevišķi** (cilnes CIRCUS / CHESS), poga **RESET** pēc apstiprinājuma izdzēš izvēlētās spēles rezultātus. Atveras no galvenās izvēlnes, pauzes loga vai spēles beigu loga. |
<img width="1108" height="567" alt="image" src="https://github.com/user-attachments/assets/d8bcf67c-b284-47ba-b444-b399628e07ae" />

| **Circus** | Pati spēle: cirka arēna ūdenī – kvadrātveida trase no 36 laukumiem uz smilšu arēnas ar sarkanbaltu malu un stabiņiem stūros, portāli un monētas uz laukuma, 3D kauliņš ar fiziku uz pjedestāla arēnas vidū, 2D tēli 3D pasaulē (2.5D). |
<img width="1107" height="557" alt="image" src="https://github.com/user-attachments/assets/a9a27ab1-adc9-403e-908a-04df02de0fa2" />

| **Chess** | Šaha spēle uz tās pašas cirka arēnas ūdenī: 8×8 galdiņš no gaiša un tumša marmora laukumiem ar koka rāmi, burtiem a–h, cipariem 1–8 un stabiņiem stūros; figūras ir 2D tēli 3D pasaulē (2.5D) ar nozīmīti virs galvas; maģiskie laukumi ar kustīgām ikonām, monētas un kristāli; ekrāna malās spēlētāji, maģisko laukumu leģenda un pēdējie gājieni. |

## Spēles izvēle

Galvenajā izvēlnē: **START** → izvēlies tēlu, ievadi vārdu (vismaz 3 burti) un spēlētāju skaitu → **PLAY**.
Atveras jauna izvēlne ar virsrakstu `<vārds>, choose a game!`:

| Poga | Kas notiek |
|------|------------|
| **CIRCUS** | atver ainu Circus (kauliņu spēle, 2–4 spēlētāji) |
| **CHESS – against the computer** | atver ainu Chess: tu spēlē ar baltajiem pret datoru |
| **CHESS – 2 players on one computer** | atver ainu Chess: divi spēlētāji pēc kārtas spēlē ar vienu peli |
| **BACK** | atpakaļ uz tēla izvēli |

Pogām ir tie paši kursori, skaņas (uzbraucot un noklikšķinot) un viegla šūpošanās kā galvenās izvēlnes pogām.
Izvēlētais režīms tiek saglabāts `PlayerPrefs` (`ChessMode`: 0 – pret datoru, 1 – divi spēlētāji).

## Cirks – spēles noteikumi

1. Spēlētāji met kauliņu pēc kārtas. Savā gājienā noklikšķini uz kauliņa (vai nospied **Space**).
   Datora spēlētāji kauliņu met paši.
2. Tēls pārlec uz priekšu par uzmesto punktu skaitu (Walk animācija, soļu skaņa).
3. Ja tēls apstājas uz īpaša laukuma, notiek tā efekts:

| Laukums | Izskats | Efekts |
|---------|---------|--------|
| **+2 / +3** | zaļš āboliņš | labais: tēls aizskrien uz priekšu (Run animācija) |
| **AGAIN** | zils kristāls | labais: met kauliņu vēlreiz |
| **-3 / -5** | lava | kaitīgais: tēls atkāpjas atpakaļ (Hurt animācija) |
| **STOP** | kaulu lamatas | kaitīgais: nākamais gājiens tiek izlaists |
| **TO N** | violets portāls ar virpuli | aizved uz otru pāra portālu: uz priekšu – labais, atpakaļ – kaitīgais (2 portālu pāri: 7 ↔ 16 un 21 ↔ 30) |
| **START / FINISH** | zils / zelta | sākums un beigas |

4. Virs 5 laukumiem lidinās **monētas**. Kurš pirmais apstājas šādā laukumā, paņem monētu
   (+10 punkti); spēlētāju sarakstā redzams katra savākto monētu skaits.
5. Uzvar tas, kurš pirmais sasniedz laukumu FINISH. Spēles beigās parādās logs ar rezultātu,
   punktu aprēķinu un pogām PLAY AGAIN / LEADERBOARD / MAIN MENU.

**Vadība:** pele (pogas, kauliņš), **Space** – mest kauliņu, **ESC** – pauze / atpakaļ.

**Efekti:** konfeti (zvaigznes, sirdis, dimanti, monētas) uz labajiem laukumiem, portālos, paņemot
monētu un uzvarot; kameras trīcēšana uz kaitīgajiem laukumiem; teleportējoties tēls saraujas un parādās
otrā portālā; kauliņš tiek mests uz sarkanbalta pjedestāla arēnas vidū; plīvojošs karodziņš pie FINISH;
zvaigzne virs spēlētāja, kuram ir gājiens; laukumi iespiežas, kad uz tiem uzlec tēls. Spēles ainā ir spilgts
apgaismojums (SceneLightingScript), krāsu korekcija un viegls mirdzums (Global Volume ar CircusVolumeProfile) un FXAA.

### Punktu aprēķins (Cirks)

Punkti tiek aprēķināti spēlētājam, kurš ievadīja vārdu (`ScoreScript.cs`):

```
punkti = sasniegtais laukums × 3
       + 100, ja spēlētājs uzvarēja
       + 15 par katru labo laukumu (arī portāls uz priekšu)
       + 10 par katru savākto monētu
       − 10 par katru neveiksmīgo (kaitīgo) laukumu (arī portāls atpakaļ)
       − 1 par katrām 5 spēles sekundēm
```

Punkti nevar būt mazāki par 0. Pauzes laiks netiek skaitīts. Ar vienādiem punktiem
tabulā augstāk ir ātrākā spēle. Rezultāti tiek glabāti failā
`Application.persistentDataPath/leaderboard.json` (līdz 20 labākajiem), tabulā redzami 8 labākie.

## Šahs – spēles noteikumi

Spēlē darbojas **visi parastie šaha noteikumi**: visu figūru gājieni, šahs un mats, rokāde, sišana garāmejot
(*en passant*), bandinieka pārvēršanās (vienmēr par dāmu), pats, kā arī neizšķirts pēc 50 gājieniem bez sitiena
un bandinieka gājiena, pēc trīsreiz atkārtotas pozīcijas vai tad, ja nevienam nav pietiekami daudz figūru, lai
pieliktu matu. Gājiens nav atļauts, ja pēc tā (kopā ar maģiskā laukuma efektu) savs karalis atrodas šahā.

**Režīmi:**

- **Pret datoru** – tu spēlē ar baltajiem, dators ar melnajiem. Dators izmēģina savus gājienus un pretinieka
  atbildes uz galdiņa kopijām (minimax ar alfa-beta nogriešanu); kopijās darbojas arī maģiskie laukumi,
  tāpēc dators zina, ka lava atgrūž atpakaļ un kristāls dod vēl vienu gājienu. Datora vārds tiek izvēlēts nejauši.
- **2 spēlētāji** – abi spēlē pie viena datora pēc kārtas: baltos – spēlētājs ar ievadīto vārdu, melnos – "Player 2".
  Sasniegumu tabulā tiek ierakstīti abu spēlētāju rezultāti.

### Figūras – tēli

| Figūra | Tēls |
|--------|------|
| Baltais karalis | tēls, kuru izvēlējies galvenajā izvēlnē |
| Melnais karalis | cits tēls (EvilMan, Orc vai Golem) |
| Dāma | FallenAngel1 |
| Tornis | Golem |
| Laidnis | FallenAngel2 |
| Zirdziņš | Warrior2 |
| Bandinieks | Warrior1 |

Ja kāds no šiem tēliem jau ir karalis, figūra saņem citu tēlu, lai karaļus vienmēr var atšķirt.
Virs galvas katram tēlam ir apaļa nozīmīte ar figūras zīmi. Melnie tēli ir violetā nokrāsā un stāv
uz tumša pamata, baltie – uz gaiša. Nosistie tēli stāv galdiņa malās.

### Vadība

- **Klikšķis uz sava tēla** – tēls tiek izvēlēts un lēkā uz vietas: zaļi punkti rāda laukumus, kur tas var iet,
  sarkani apļi – pretinieka figūras, kuras var nosist.
- **Klikšķis uz atzīmētā laukuma** – gājiens. Klikšķis uz cita sava tēla izvēlas to.
- **Labā peles poga** – atceļ izvēli. **ESC** vai **PAUSE** – pauze.
- **Kursors** mainās virs tēla, ar kuru var iet, virs laukuma, kur var iet, un virs figūras, kuru var nosist.
  Uzbraucot uz maģiskā laukuma vai sasaluša tēla, augšā parādās paskaidrojums.
- Pēdējā gājiena laukumi ir iekrāsoti, karalis šahā mirgo sarkans, zvaigzne virs karaļa rāda, kuram ir gājiens.

### Animācijas

| Notikums | Animācija |
|----------|-----------|
| gājiens par 1–2 laukumiem | Walk |
| garāks gājiens (3 un vairāk laukumu) | Run |
| zirdziņš | lēciens pa loku pāri citām figūrām |
| sitiens | uzbrucējs pieskrien un uzbrūk (Attack), nosistais tēls nosarkst (Hurt), apgriežas gaisā un aizlido uz galdiņa malu; konfeti, kamera nodreb |
| rokāde | karalis aiziet, tornis pārlec pāri karalim |
| bandinieka pārvēršanās | tēls sagriežas un kļūst par dāmas tēlu |
| atspere | tēls aizlec uz priekšu |
| lava | tēlu atgrūž atpakaļ (Hurt), kamera nodreb |
| portāls | tēls saraujas un parādās otrā portālā |
| ledus | tēls kļūst zils un sastingst (animācija apstājas), virs galvas "ICE 2", "ICE 1" |
| spēles beigas | uzvarētāji uzbrūk (Attack), zaudētāji – Hurt, konfeti |

Galdiņa laukumi iespiežas, kad uz tiem nolec tēls, maģisko laukumu ikonas kustas (atspere lēkā, portāls griežas,
lava pulsē, ledus mirgo), monētas griežas, kristāli mirdz un, kad tos paņem, aizlido.

### Maģiskie laukumi – paātrina vai palēnina spēli

| Laukums | Kur | Efekts |
|---------|-----|--------|
| **Atspere** (zāle) | c4, f5 | labais: tēls uzreiz aizlec 2 laukumus uz priekšu (pāri figūrām); ja tur ir aizņemts – 1 laukumu, ja arī tur – paliek |
| **Lava** | f4, c5 | kaitīgais: tēlu atgrūž līdz 2 laukumiem atpakaļ (līdz pirmajam aizņemtajam laukumam); bandinieku neatgrūž uz pirmo rindu |
| **Portāls** (violets) | a4 ↔ h5 | tēls pārceļas uz otru portālu, ja tas ir brīvs; uz priekšu – labais, atpakaļ – kaitīgais |
| **Ledus** | d3, e6 | kaitīgais: tēls sasalst un nevar iet 2 sava spēlētāja gājienus (bet joprojām apdraud laukumus un var pieteikt šahu); karalis nesasalst |
| **Kristāls** | g4, b5 | labais: spēlētājs uzreiz izdara vēl vienu gājienu (ja gājiens nepieteica šahu) |
| **Monēta** | e4, d5, b3, g6 | +10 punkti tam, kurš to paņem |

Maģiskais laukums darbojas tam tēlam, kurš beidz gājienu uz tā (rokādē laukumi nedarbojas), un tikai vienu reizi
gājienā: ja atspere aizsūta tēlu uz lavu, lava vairs nedarbojas. Bandinieks, kuru atspere aizsūta uz pēdējo rindu,
kļūst par dāmu. Kristāls vai monēta pazūd, kad tēls apstājas uz tā laukuma. Laukumi izvietoti simetriski,
tāpēc abiem spēlētājiem ir vienādas iespējas.

### Punktu aprēķins (Šahs)

```
punkti = 100 par uzvaru (40 par neizšķirtu)
       + 5 × nosisto figūru vērtība (bandinieks 1, zirdziņš 3, laidnis 3, tornis 5, dāma 9)
       + 15 par katru labo laukumu (atspere, portāls uz priekšu, kristāls)
       + 10 par katru monētu
       − 10 par katru kaitīgo laukumu (lava, ledus, portāls atpakaļ)
       − 1 par katrām 10 spēles sekundēm
```

Punkti nevar būt mazāki par 0, pauzes laiks netiek skaitīts. Spēles beigu logā redzams, no kā sastāv punkti.

## Sasniegumu tabula

- Cilnes **CIRCUS** un **CHESS**: katrai spēlei sava tabula un savs fails
  (`Application.persistentDataPath/leaderboard.json` un `chess_leaderboard.json`, līdz 20 labākajiem, tabulā redzami 8).
- Pēc spēles tabula atveras ar tikko spēlētās spēles rezultātiem.
- **RESET** atver logu "*Delete all CHESS results?*" (vai CIRCUS): **YES** izdzēš tikai izvēlētās spēles
  rezultātus, **NO** aizver logu.
- Ar vienādiem punktiem augstāk ir ātrākā spēle, tavs vārds tabulā ir dzeltenā krāsā.

## Pauze

<img width="748" height="528" alt="image" src="https://github.com/user-attachments/assets/3decd939-9cf6-42a9-90ce-1f739b7e23cf" />

Spēles laikā poga **PAUSE** vai taustiņš **ESC** aptur spēli (`Time.timeScale = 0`).
Pauzes logā: **CONTINUE**, **SETTINGS**, **LEADERBOARD**, **RESTART**, **MAIN MENU**.
Settings un Leaderboard tiek atvērti virs apturētās spēles (additive aina), ar BACK / ESC
atgriežas pauzes logā, un spēle turpinās no tās pašas vietas.

## Iestatījumi

<img width="1070" height="557" alt="image" src="https://github.com/user-attachments/assets/c9b210c7-eef7-4a2e-baa6-17dee902a53e" />


| Iestatījums | Apraksts |
|-------------|----------|
| MUSIC | fona mūzikas skaļums |
| EFFECTS | skaņas efektu skaļums (mainās uzreiz arī spēlē) |
| SONG | fona dziesmas pārslēgšana (5 dziesmas) |
| RESOLUTION | ekrāna izšķirtspēja |
| FULLSCREEN | pilnekrāna režīms |
| QUALITY | grafikas kvalitātes līmenis (Low / Medium / High) |
| TEXTURES | tekstūru kvalitāte: FULL / HALF / QUARTER / EIGHTH |
| SKY | debesu izvēle (izmantotas arī spēlē) |
| MOVE SPEED | *paša izvēlēta funkcija:* cik ātri tēli pārvietojas pa laukumiem (0.5x–2x), arī šahā |

Visi iestatījumi tiek saglabāti `PlayerPrefs` un ielādēti, startējot spēli.

## Tēli

<img width="571" height="355" alt="image" src="https://github.com/user-attachments/assets/72534126-3db3-49a5-87a5-1807c40114ee" />
<img width="524" height="341" alt="image" src="https://github.com/user-attachments/assets/7339d13a-24dd-43c2-a391-a5d02c86b065" />
<img width="475" height="325" alt="image" src="https://github.com/user-attachments/assets/7467f460-66b6-41e3-a67d-9c3185019fa5" />
<img width="464" height="334" alt="image" src="https://github.com/user-attachments/assets/08f4926c-c9a1-4791-87f2-c56ee923e96d" />
<img width="465" height="328" alt="image" src="https://github.com/user-attachments/assets/0da0b3c5-369a-4d36-8001-2cc914d4976e" />
<img width="518" height="332" alt="image" src="https://github.com/user-attachments/assets/fa6ca934-dd24-4cb0-b665-0376cf312711" />
<img width="488" height="337" alt="image" src="https://github.com/user-attachments/assets/99e0d028-3983-4158-91b0-a6e520b5e60d" />

7 tēli, katram Animator Controller ar vienādiem parametriem (`walk`, `run`, `attack`, `hurt`):

| Tēls | Animācijas |
|------|-----------|
| EvilMan, FallenAngel1, FallenAngel2, Golem, Orc, Warrior1, Warrior2 | Idle, Walk, Run, Attack, Hurt |

Cirkā: Walk – pārvietojoties, Run – uz āboliņa laukuma, Hurt – uz kaitīgā laukuma,
Attack – uz labā laukuma un uzvarot. Datora spēlētāji saņem citus tēlus nekā cilvēks.
Šahā: Walk / Run – gājieni, Attack – sitiens un uzvara, Hurt – nosistais tēls, lava un zaudējums.
Lēcieni, atgrūšana, teleportācija, sasalšana un krišana ir veidota ar kodu (`ChessPieceScript.cs`).

## Skaņas

Peles klikšķi un uzbraukšana uz pogām, kauliņa kratīšana un atsitiens, soļi, labais / kaitīgais
laukums, gājiena maiņa, uzvara / zaudējums, fona mūzika.
Šahā arī: tēla izvēle, sitiens, šahs, nepareizs klikšķis, lēciens, sasalšana, bandinieka pārvēršanās,
portāls un monēta.

## Šaha kods

| Fails (`Assets/Scripts/Chess/`) | Ko dara |
|------|---------|
| `ChessTypes.cs` | kopīgie tipi: figūras, maģiskie laukumi, gājiens, gājiena rezultāts |
| `ChessBoardState.cs` | galdiņa stāvoklis un visi noteikumi (atļautie gājieni, šahs, rokāde, maģiskie laukumi) – bez Unity |
| `ChessGame.cs` | spēles gaita: gājienu vēsture, statistika, mats, pats un neizšķirts |
| `ChessBot.cs` | datora spēlētājs (minimax ar alfa-beta nogriešanu) |
| `ChessGameManagerScript.cs` | klikšķi, datora gājieni, animāciju secība, ziņas un spēles beigas |
| `ChessBoardScript.cs`, `ChessSquareScript.cs`, `ChessItemScript.cs` | galdiņš, laukumi (izgaismojums, ikonas, marķieri), monētas un kristāli |
| `ChessPieceScript.cs` | tēls-figūra: iešana, lēcieni, atgrūšana, teleportācija, sasalšana, nosišana |
| `ChessHudScript.cs`, `ChessScoreScript.cs` | teksti uz ekrāna un punktu aprēķins |

Noteikumi (`ChessTypes`, `ChessBoardState`, `ChessGame`, `ChessBot`) neizmanto Unity – Unity skripti tikai parāda
to, ko noteikumi izlēma (`ChessMoveResult`), tāpēc noteikumus var pārbaudīt ar automātiskiem testiem.

## Testi

`Tests/ChessRulesTests.cs` – 32 automātiskie testi šaha noteikumiem: gājienu skaits pazīstamās pozīcijās (*perft*),
mats, pats, pārvēršanās, sišana garāmejot, rokāde, neizšķirti, katrs maģiskais laukums, kristāli un monētas,
statistika, datora gājieni un pilnas datora pret datoru spēles. Palaišana (vajag Mono: `mcs` un `mono`):

```
sh Tests/run_tests.sh
```

Rezultāts: `Passed: 32   Failed: 0`. Testi atrodas ārpus mapes `Assets`, tāpēc Unity tos nekompilē.

## Palaišana un būvēšana

- Unity versija: **6000.0.49f1** (Universal Render Pipeline).
- Atver projektu Unity Hub, atver ainu `Assets/Scenes/MainMenu.unity` un spied Play.
- Būvēšana: *File → Build Profiles → Windows → Build*. Ainu secība (Build Settings):
  MainMenu, Settings, Circus, Chess, Leaderboard.
- Gatavā spēle (zip arhīvs ar būvi) tiek publicēta GitHub sadaļā **Releases**.

## Git zari

| Zars | Saturs |
|------|--------|
| `master` | spēle Cirks |
| `chess` | šaha aina, spēles izvēles izvēlne, atsevišķas Cirka un Šaha sasniegumu tabulas ar RESET |

## Izmantotie resursi

- 2D Casual UI HD (UI pogas, paneļi, ikonas)
- Sugar World (konfektes, piparkūku lācis, saldumu koki)
- Cartoon Clouds clip art (mākoņi)
- 25+ Free Stylized Textures – Game Buffs (laukumu, arēnas un ūdens tekstūras)
- Dice d6 game ready PBR (3D kauliņš)
- Pixel Cursors (kursori)
- Free UI Click Sound Pack (skaņu efekti), Casual & Relaxing Game Music (mūzika)
- Customizable skybox (debesis)
- 2D tēlu spraiti (EvilMan, Fallen Angels, Golem, Orc, Warrior)
- TextMeshPro, fonti Masa Boo un Bangers
- Šaha figūru nozīmītes, maģisko laukumu ikonas un gājienu marķieri – izveidoti šim projektam (`Assets/Sprites/Chess`)
