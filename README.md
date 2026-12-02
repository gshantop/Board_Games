# Board Games – "Cirks" (Unity 2.5D galda spēle)

Kauliņu galda spēle 2–4 spēlētājiem, izveidota Unity dzinējā C# valodā.
Projekts turpina lekciju laikā iesākto Unity 2.5D projektu (tēmas noslēguma darbs).

Spēlētājs izvēlas vienu no 7 animētiem tēliem, ievada vārdu un spēlētāju skaitu,
un sacenšas ar datora spēlētājiem: pirmais, kurš aizlec līdz laukumam **FINISH**, uzvar.
Ceļā ir labie laukumi, kas palīdz, un kaitīgie laukumi, kas traucē.

## Ainas

| Aina | Saturs |
|------|--------|
| **MainMenu** | Sākuma ekrāns ar pogām START / SETTINGS / LEADERBOARD / EXIT, tēla izvēle (7 tēli), vārda ievade, spēlētāju skaita izvēle (2–4). Animēti mākoņi un konfektes, kratāms kauliņš. |
| **Settings** | Iestatījumi (sk. zemāk). Atveras no galvenās izvēlnes vai no spēles pauzes loga. |
| **Leaderboard** | Labākās izspēles: vieta, tēla portrets, vārds, spēles laiks un punkti. Atveras no galvenās izvēlnes, pauzes loga vai spēles beigu loga. |
| **Circus** | Pati spēle: cirka arēna ūdenī – kvadrātveida trase no 36 laukumiem uz smilšu arēnas ar sarkanbaltu malu un stabiņiem stūros, portāli un monētas uz laukuma, 3D kauliņš ar fiziku uz pjedestāla arēnas vidū, 2D tēli 3D pasaulē (2.5D). |

## Spēles noteikumi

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

### Punktu aprēķins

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

## Pauze

Spēles laikā poga **PAUSE** vai taustiņš **ESC** aptur spēli (`Time.timeScale = 0`).
Pauzes logā: **CONTINUE**, **SETTINGS**, **LEADERBOARD**, **RESTART**, **MAIN MENU**.
Settings un Leaderboard tiek atvērti virs apturētās spēles (additive aina), ar BACK / ESC
atgriežas pauzes logā, un spēle turpinās no tās pašas vietas.

## Iestatījumi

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
| MOVE SPEED | *paša izvēlēta funkcija:* cik ātri tēli pārvietojas pa laukumiem (0.5x–2x) |

Visi iestatījumi tiek saglabāti `PlayerPrefs` un ielādēti, startējot spēli.

## Tēli

7 tēli, katram Animator Controller ar vienādiem parametriem (`walk`, `run`, `attack`, `hurt`):

| Tēls | Animācijas |
|------|-----------|
| EvilMan, FallenAngel1, FallenAngel2, Golem, Orc, Warrior1, Warrior2 | Idle, Walk, Run, Attack, Hurt |

Spēlē: Walk – pārvietojoties, Run – uz āboliņa laukuma, Hurt – uz kaitīgā laukuma,
Attack – uz labā laukuma un uzvarot. Datora spēlētāji saņem citus tēlus nekā cilvēks.

## Skaņas

Peles klikšķi un uzbraukšana uz pogām, kauliņa kratīšana un atsitiens, soļi, labais / kaitīgais
laukums, gājiena maiņa, uzvara / zaudējums, fona mūzika.

## Projekta struktūra

```
Assets/
  Scenes/       MainMenu, Settings, Leaderboard, Circus
  Scripts/
    Circus/     GameManagerScript (gājieni), BoardScript + TileScript (laukumi),
                PlayerScript (tēlu izveide), PlayerPieceScript (kustība, animācijas),
                DiceRollScript + RolledNumberScript (kauliņš), GameHudScript (HUD),
                GameOverScript, PauseScript, ScoreScript, TurnMarkerScript,
                CameraFitScript, TextureScrollScript, NameScript
    Menu/       ChooseCharacterScript, FadeScript, SetActiveScript, DiceAnimationScript
    Settings/   SettingsScript
    Leaderboard/LeaderboardScript
    (kopīgie)   SceneChangerScript, OverlaySceneScript, MusicScript, SoundEffectsScript,
                CursorScript, SkyScript, CloudScript, JiggleScript, SaveLoadScript
  Prefabs/      7 spēlētāju prefabi
  Animation/    tēlu un UI animācijas
  Materials/    ūdens, arēnas, malas un laukumu materiāli
  Sprites/      tēli, portreti, UI, konfektes
```

## Palaišana un būvēšana

- Unity versija: **6000.0.49f1** (Universal Render Pipeline).
- Atver projektu Unity Hub, atver ainu `Assets/Scenes/MainMenu.unity` un spied Play.
- Būvēšana: *File → Build Profiles → Windows → Build*. Ainu secība (Build Settings):
  MainMenu, Settings, Circus, Leaderboard.
- Gatavā spēle (zip arhīvs ar būvi) tiek publicēta GitHub sadaļā **Releases**.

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
