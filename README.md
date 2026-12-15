# Board Games – "Cirks" un "Šahs" (Unity 2.5D galda spēles)

Divas galda spēles vienā Unity projektā (C#): kauliņu spēle **Cirks** 2–4 spēlētājiem un
**Šahs** uz melnbalta galdiņa – pret datoru vai diviem spēlētājiem pie viena datora.
Projekts turpina lekciju laikā iesākto Unity 2.5D projektu (tēmas noslēguma darbs).

Spēlētājs izvēlas vienu no 7 animētiem tēliem, ievada vārdu un pēc tam izvēlas spēli:

- **Cirks** – sacensība ar datora spēlētājiem: pirmais, kurš aizlec līdz laukumam **FINISH**, uzvar.
  Ceļā ir labie laukumi, kas palīdz, un kaitīgie laukumi, kas traucē.
- **Šahs** – šahs pēc visiem noteikumiem: izvēlētais tēls ir baltais karalis, visas pārējās figūras ir vienkāršas 3D šaha figūras.
  Divu spēlētāju spēlē arī otrais spēlētājs ievada savu vārdu un izvēlas tēlu – tas ir melnais karalis.
  Pēc noklusējuma tas ir parasts šahs uz melnbalta galdiņa bez bonusiem. Maģiskos laukumus un bonusus, kas spēli
  paātrina (atspere, kristāls) vai palēnina (lava, ledus), var ieslēgt inspektorā (**Magic Squares**).

Šaha aina, spēles izvēles izvēlne un atsevišķās sasniegumu tabulas ir izstrādātas zarā **`chess`**.

## Ainas

| Aina | Saturs |
|------|--------|
| **MainMenu** | Sākuma ekrāns ar pogām START / SETTINGS / LEADERBOARD / EXIT, tēla izvēle (7 tēli), vārda ievade, spēlētāju skaita izvēle (2–4), pēc tam **spēles izvēle**: CIRCUS / CHESS pret datoru / CHESS 2 spēlētājiem (tad arī otrā spēlētāja vārds un tēls). Animēti mākoņi un konfektes, kratāms kauliņš. |
<img width="1103" height="557" alt="image" src="https://github.com/user-attachments/assets/6599ba03-980d-43ba-813a-9b5a8351b5d9" />

| **Settings** | Iestatījumi (sk. zemāk). Atveras no galvenās izvēlnes vai no spēles pauzes loga. |
<img width="1070" height="557" alt="image" src="https://github.com/user-attachments/assets/c9b210c7-eef7-4a2e-baa6-17dee902a53e" />

| **Leaderboard** | Labākās izspēles: vieta, tēla portrets, vārds, spēles laiks un punkti. **Cirka un Šaha rezultāti ir atsevišķi** (cilnes CIRCUS / CHESS), poga **RESET** pēc apstiprinājuma izdzēš izvēlētās spēles rezultātus. Atveras no galvenās izvēlnes, pauzes loga vai spēles beigu loga. |
<img width="1108" height="567" alt="image" src="https://github.com/user-attachments/assets/d8bcf67c-b284-47ba-b444-b399628e07ae" />

| **Circus** | Pati spēle: cirka arēna ūdenī – kvadrātveida trase no 36 laukumiem uz smilšu arēnas ar sarkanbaltu malu un stabiņiem stūros, portāli un monētas uz laukuma, 3D kauliņš ar fiziku uz pjedestāla arēnas vidū, 2D tēli 3D pasaulē (2.5D). |
<img width="1107" height="557" alt="image" src="https://github.com/user-attachments/assets/a9a27ab1-adc9-403e-908a-04df02de0fa2" />

| **Chess** | Šaha spēle uz tās pašas cirka arēnas ūdenī: melnbalts 8×8 galdiņš no balta un melna marmora laukumiem ar koka rāmi, burtiem a–h, cipariem 1–8 un stabiņiem stūros; baltais karalis ir izvēlētais 2D tēls 3D pasaulē (2.5D) ar kroni virs galvas (divu spēlētāju spēlē arī melnais karalis ir otrā spēlētāja tēls), pārējās figūras ir vienkāršas 3D šaha figūras (baltās – gaiša koka krāsā); galdiņš aizņem lielāko ekrāna daļu; ekrāna malās spēlētāji un pēdējie gājieni; maģiskie laukumi ar kustīgām ikonām, monētas, kristāli un to leģenda – tikai, ja tie ieslēgti. |

## Spēles izvēle

<img width="1710" height="834" alt="image" src="https://github.com/user-attachments/assets/895677a7-4a88-4821-8953-8278e1a45782" />


Galvenajā izvēlnē: **START** → izvēlies tēlu, ievadi vārdu (vismaz 3 burti) un spēlētāju skaitu → **PLAY**.
Atveras jauna izvēlne ar virsrakstu `<vārds>, choose a game!`:

| Poga | Kas notiek |
|------|------------|
| **CIRCUS** | atver ainu Circus (kauliņu spēle, 2–4 spēlētāji) |
| **CHESS – against the computer** | atver ainu Chess: tu spēlē ar baltajiem pret datoru |
| **CHESS – 2 players on one computer** | vispirms otrais spēlētājs ievada vārdu un izvēlas tēlu (sk. zemāk), tad atver ainu Chess: divi spēlētāji pēc kārtas spēlē ar vienu peli |
| **BACK** | atpakaļ uz tēla izvēli |

Pogām ir tie paši kursori, skaņas (uzbraucot un noklikšķinot) un viegla šūpošanās kā galvenās izvēlnes pogām.
**Otrais spēlētājs.** Pēc pogas **CHESS – 2 players on one computer** atveras tā pati tēlu izvēle, tikai virs tās ir
uzraksts `Player 2 - the black king`, vārda laukā – `Player 2 name...`, un spēlētāju skaita izvēle ir paslēpta (tā ir
tikai Cirkam). Otrais spēlētājs ievada savu vārdu un ar bultiņām izvēlas tēlu – tas būs melnais karalis:

- pirmā spēlētāja tēls ar bultiņām tiek izlaists, tāpēc abi karaļi vienmēr ir dažādi;
- vārdā jābūt vismaz 3 burtiem, un tas nedrīkst būt tāds pats kā pirmajam spēlētājam (arī "Anna" un "anna" ir
  viens vārds) – citādi uzraksts parāda `Player 2 - the name needs 3 letters` vai `Player 2 - choose another name`;
- **PLAY** atver šahu, **X** – atpakaļ uz spēles izvēli (pirmā spēlētāja vārds, tēls un spēlētāju skaits paliek);
- nākamreiz tiek piedāvāts iepriekšējais otrais spēlētājs (vārds un tēls).

Izvēlētais režīms tiek saglabāts `PlayerPrefs` (`ChessMode`: 0 – pret datoru, 1 – divi spēlētāji), otrā spēlētāja
vārds un tēls – `Player2Name` un `Player2Character`.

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

<img width="1714" height="833" alt="image" src="https://github.com/user-attachments/assets/23590342-b5e3-4492-8f17-bd4436b6b4ba" />


Spēlē darbojas **visi parastie šaha noteikumi**: visu figūru gājieni, šahs un mats, rokāde, sišana garāmejot
(*en passant*), bandinieka pārvēršanās (vienmēr par dāmu), pats, kā arī neizšķirts pēc 50 gājieniem bez sitiena
un bandinieka gājiena, pēc trīsreiz atkārtotas pozīcijas vai tad, ja nevienam nav pietiekami daudz figūru, lai
pieliktu matu. Gājiens nav atļauts, ja pēc tā (kopā ar maģiskā laukuma efektu) savs karalis atrodas šahā.

**Režīmi:**

- **Pret datoru** – tu spēlē ar baltajiem, dators ar melnajiem. Dators izmēģina savus gājienus un pretinieka
  atbildes uz galdiņa kopijām (minimax ar alfa-beta nogriešanu); kopijās darbojas arī maģiskie laukumi, kristāli un
  monētas (ja tie ieslēgti), tāpēc dators zina, ka kristāls dod vēl vienu gājienu un lava atgrūž atpakaļ. Datora vārds tiek izvēlēts nejauši.
- **2 spēlētāji** – abi spēlē pie viena datora pēc kārtas: baltos – pirmais spēlētājs, melnos – otrais spēlētājs ar
  savu vārdu; abi karaļi ir spēlētāju izvēlētie tēli. Sasniegumu tabulā tiek ierakstīti abu spēlētāju rezultāti
  (katram ar sava tēla portretu).
  Pēc katra gājiena **galdiņš pagriežas pret to spēlētāju, kuram ir gājiens**: kamera aiziet apkārt galdiņam
  (1,2 sekundēs), tāpēc baltie galdiņu redz no balto puses, bet melnie – no melno puses, un savas figūras
  vienmēr ir tuvāk. Burti a–h un cipari 1–8 uz rāmja pāriet uz spēlētāja pusi, lai tos varētu izlasīt.
  Pret datoru kamera vienmēr paliek balto pusē.
  <img width="1705" height="831" alt="image" src="https://github.com/user-attachments/assets/379914a9-88e6-4052-97b7-be10e44ca920" />

  <img width="1718" height="826" alt="image" src="https://github.com/user-attachments/assets/3c9c700f-a955-4c38-aa96-02a5b86b9e30" />


### Figūras

| Figūra | Izskats |
|--------|---------|
| Baltais karalis | tēls, kuru izvēlējies galvenajā izvēlnē: animēts 2D tēls uz gaišas apaļas pamatnes ar gaišu ženkliņu (kronis) virs galvas |
| Melnais karalis divu spēlētāju spēlē | otrā spēlētāja izvēlētais tēls: uz tumšas pamatnes ar tumšu ženkliņu (kronis) virs galvas |
| Visas pārējās figūras (arī melnais karalis spēlē pret datoru) | vienkāršas 3D šaha figūras – gaiša koka krāsā (baltie, lai tie labi izceltos uz baltajiem laukumiem) vai tumšas (melnie) |

Ženkliņš ar kroni vienmēr paliek redzams zem uzraksta par gājienu: ja karalis-tēls stāv galdiņa tālākajā malā,
ženkliņš noslīd zemāk, uz galvas (`ChessPieceScript` → **Badge Screen Top**: ne augstāk par 80 % no ekrāna augstuma).

3D figūras ir saliktas no Unity pamatformām (cilindri, lodes, kubi, kapsulas) skriptā `ChessPieceModels.cs`:

| Figūra | Kā to atpazīt |
|--------|---------------|
| Bandinieks | apaļa galva uz šauras kājas |
| Zirdziņš | zirga galva ar krēpēm un ausīm, skatās uz sāniem |
| Laidnis | smaila galva ar mazu bumbiņu augšā |
| Tornis | plats tornis ar 4 zobiem augšā |
| Dāma | kronis no mazām bumbiņām |
| Karalis | augstākā figūra ar krustu augšā |

Visām figūrām ir vienāda apaļa pamatne. Nosistās figūras aizlido uz galdiņa malām un tur stāv mazākas un pelēkas.

### Vadība

- **Klikšķis uz savas figūras** – figūra tiek izvēlēta, iekrāsojas dzeltena un lēkā uz vietas: zaļi punkti rāda laukumus, kur tas var iet,
  sarkani apļi – pretinieka figūras, kuras var nosist.
- **Klikšķis uz atzīmētā laukuma** – gājiens. Klikšķis uz citas savas figūras izvēlas to.
- **Labā peles poga** – atceļ izvēli. **ESC** vai **PAUSE** – pauze.
- **Kursors** mainās virs figūras, ar kuru var iet, virs laukuma, kur var iet, un virs figūras, kuru var nosist.
  Ja maģiskie laukumi ir ieslēgti, uzbraucot uz monētas, kristāla, maģiskā laukuma vai sasalušas figūras, augšā parādās paskaidrojums.
  Laukums zem peles kļūst gaišāks.
- Pēdējā gājiena laukumi ir iekrāsoti, karalis šahā mirgo sarkans. Kad ir balto gājiens, virs baltā karaļa (tava tēla)
  lidinās zvaigzne (divu spēlētāju spēlē, kad galdiņš pagriezts pret melnajiem, tā lidinās virs melnā karaļa);
  kuram ir gājiens, rāda arī uzraksts ekrāna augšā un iekrāsotā spēlētāja rinda.
- Kamēr galdiņš griežas, klikšķi netiek pieņemti; pauzes laikā griešanās apstājas.


### Punktu aprēķins (Šahs)

punkti = 100 par uzvaru (40 par neizšķirtu)
       + 5 × nosisto figūru vērtība (bandinieks 1, zirdziņš 3, laidnis 3, tornis 5, dāma 9)
       − 1 par katrām 10 spēles sekundēm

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
| MOVE SPEED | *paša izvēlēta funkcija:* cik ātri tēli un šaha figūras pārvietojas pa laukumiem (0.5x–2x) |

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
Šahā tās izmanto baltais karalis (izvēlētais tēls): Walk / Run – gājieni, Attack – sitiens un uzvara, Hurt – šahs, lava un zaudējums.
Lēcieni, atgrūšana, teleportācija, sasalšana un krišana ir veidota ar kodu (`ChessPieceScript.cs`).
