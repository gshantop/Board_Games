using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Runs the game: whose turn it is, the dice, moving the characters, special tiles and the end of the game
public class GameManagerScript : MonoBehaviour
{
    public BoardScript board;
    public DiceRollScript dice;
    public PlayerScript playerSpawner;
    public GameHudScript hud;
    public GameOverScript gameOver;
    public SoundEffectsScript sounds;
    public TurnMarkerScript turnMarker;
    public ConfettiScript confetti;
    public CameraShakeScript cameraShake;
    // Coins on the board, the player who stops on the tile takes the coin
    public CoinScript[] coins;

    // How long one hop from tile to tile takes at normal speed (Settings > Move speed changes it)
    public float stepDuration = 0.32f;
    // How long a computer player "thinks" before it throws the dice
    public float botThinkTime = 0.9f;

    public Color normalMessageColor = Color.white;
    public Color goodMessageColor = new Color(0.55f, 1f, 0.35f);
    public Color badMessageColor = new Color(1f, 0.4f, 0.3f);

    List<PlayerPieceScript> players = new List<PlayerPieceScript>();
    int currentPlayer;
    int rolledNumber;
    bool waitingForDice;
    bool extraTurn;

    public bool IsGameOver { get; private set; }
    public float GameTime { get; private set; }

    void Start()
    {
        // After a Circus game the leaderboard opens with the Circus results
        PlayerPrefs.SetInt(LeaderboardScript.TabKey, (int)LeaderboardScript.Game.Circus);

        players = playerSpawner.SpawnPlayers(board);
        hud.Setup(players, board.LastIndex);

        dice.canRoll = false;
        dice.OnLanded += OnDiceLanded;

        StartCoroutine(GameLoop());
    }

    void OnDestroy()
    {
        if (dice != null)
            dice.OnLanded -= OnDiceLanded;
    }

    void Update()
    {
        // Time.deltaTime is 0 while the game is paused, so pauses are not counted
        if (!IsGameOver)
            GameTime += Time.deltaTime;

        hud.SetTime(GameTime);

        // The space key throws the dice too
        if (waitingForDice && dice.canRoll && !dice.IsRolling && !PauseScript.IsPaused &&
            Input.GetKeyDown(KeyCode.Space))
            dice.RollDice();
    }

    void OnDiceLanded(int number)
    {
        rolledNumber = number;
        waitingForDice = false;
    }

    IEnumerator GameLoop()
    {
        hud.ShowMessage("Get ready!", normalMessageColor);
        yield return new WaitForSeconds(1.2f);

        while (!IsGameOver)
        {
            PlayerPieceScript player = players[currentPlayer];
            hud.SetCurrentPlayer(currentPlayer);
            if (turnMarker != null)
                turnMarker.target = player.transform;

            if (player.skipTurns > 0)
            {
                player.skipTurns--;
                hud.ShowTurn(player.playerName + " is stuck", "This turn is skipped");
                hud.ShowMessage(player.playerName + " skips a turn", badMessageColor);
                player.SetAnimation("hurt");
                yield return new WaitForSeconds(1.5f);
                player.SetAnimation("idle");
                hud.RefreshPlayers();
                NextPlayer();
                continue;
            }

            yield return PlayTurn(player);

            if (!IsGameOver && !extraTurn)
                NextPlayer();
        }
    }

    void NextPlayer()
    {
        currentPlayer = (currentPlayer + 1) % players.Count;
    }

    IEnumerator PlayTurn(PlayerPieceScript player)
    {
        extraTurn = false;

        if (sounds != null)
            sounds.Turn();

        // The dice goes back above the board and waits for the throw
        dice.ResetDice();
        rolledNumber = 0;
        waitingForDice = true;

        if (player.isHuman)
        {
            hud.ShowTurn("Your turn, " + player.playerName + "!", "Click the dice (or press Space)");
            dice.canRoll = true;
        }
        else
        {
            hud.ShowTurn(player.playerName + "'s turn", "Throwing the dice...");
            dice.canRoll = false;
            yield return new WaitForSeconds(botThinkTime);
            dice.RollDice();
        }

        while (waitingForDice)
        {
            // The reset button can put the dice back while a computer player throws it
            if (!player.isHuman && !dice.IsRolling && !dice.isLanded)
                dice.RollDice();

            yield return null;
        }

        dice.canRoll = false;
        player.rolls++;
        hud.ShowTurn(player.playerName + " rolled " + rolledNumber, "Moving...");
        yield return new WaitForSeconds(0.4f);

        yield return MovePlayer(player, rolledNumber, false);

        if (player.tileIndex >= board.LastIndex)
        {
            yield return FinishGame(player);
            yield break;
        }

        yield return ApplyTile(player, board.GetTile(player.tileIndex));

        if (player.tileIndex >= board.LastIndex)
        {
            yield return FinishGame(player);
            yield break;
        }

        yield return CollectCoin(player);

        player.SetAnimation("idle");
        hud.RefreshPlayers();
        yield return new WaitForSeconds(0.3f);
    }

    // A coin on the tile where the player stopped goes to the player
    IEnumerator CollectCoin(PlayerPieceScript player)
    {
        if (coins == null)
            yield break;

        foreach (CoinScript coin in coins)
        {
            if (coin == null || coin.Collected || coin.tileIndex != player.tileIndex)
                continue;

            coin.Collect();
            player.coins++;
            if (sounds != null)
                sounds.Coin();
            Celebrate(player, 10);
            hud.ShowMessage(player.playerName + " found a coin! +" + ScoreScript.CoinPoints, goodMessageColor);
            hud.RefreshPlayers();
            yield return new WaitForSeconds(0.8f);
        }
    }

    // Positive steps go forward, negative steps go back. The player stops at the start and at the finish.
    IEnumerator MovePlayer(PlayerPieceScript player, int steps, bool run)
    {
        int direction = steps >= 0 ? 1 : -1;
        int count = Mathf.Abs(steps);

        // Move speed from Settings (1 = normal), read every time, so a change in the pause window works at once
        float duration = stepDuration / Mathf.Clamp(PlayerPrefs.GetFloat("MoveSpeed", 1f), 0.5f, 2f);
        if (run)
            duration *= 0.7f;

        player.SetAnimation(run ? "run" : "walk");

        for (int i = 0; i < count; i++)
        {
            int next = player.tileIndex + direction;
            if (next < 0 || next > board.LastIndex)
                break;

            yield return player.HopTo(board.GetTile(next), duration, sounds);
            hud.RefreshPlayers();

            if (player.tileIndex == board.LastIndex)
                break;
        }

        player.SetAnimation("idle");
    }

    IEnumerator ApplyTile(PlayerPieceScript player, TileScript tile)
    {
        switch (tile.type)
        {
            case TileType.Forward:
                player.goodTiles++;
                PlayGood();
                Celebrate(player, 18);
                hud.ShowMessage("Lucky clover! +" + tile.steps, goodMessageColor);
                player.SetAnimation("attack");
                yield return new WaitForSeconds(0.7f);
                yield return MovePlayer(player, tile.steps, true);
                break;

            case TileType.ExtraTurn:
                player.goodTiles++;
                PlayGood();
                Celebrate(player, 18);
                hud.ShowMessage("Magic crystal! Roll again", goodMessageColor);
                player.SetAnimation("attack");
                yield return new WaitForSeconds(0.9f);
                extraTurn = true;
                break;

            case TileType.Back:
                player.badTiles++;
                PlayBad();
                Shake(0.35f, 0.12f);
                hud.ShowMessage("Hot lava! -" + tile.steps, badMessageColor);
                player.SetAnimation("hurt");
                yield return new WaitForSeconds(0.8f);
                yield return MovePlayer(player, -tile.steps, false);
                break;

            case TileType.SkipTurn:
                player.badTiles++;
                PlayBad();
                Shake(0.35f, 0.1f);
                hud.ShowMessage("Bone trap! Skip the next turn", badMessageColor);
                player.skipTurns = 1;
                player.SetAnimation("hurt");
                yield return new WaitForSeconds(0.9f);
                break;

            case TileType.Portal:
                if (tile.portalTarget < 0 || tile.portalTarget > board.LastIndex)
                    break;

                // A portal forward is lucky, a portal back is not
                bool forward = tile.portalTarget > tile.index;
                if (forward)
                {
                    player.goodTiles++;
                    hud.ShowMessage("Portal! Jump to tile " + tile.portalTarget, goodMessageColor);
                }
                else
                {
                    player.badTiles++;
                    Shake(0.3f, 0.08f);
                    hud.ShowMessage("Portal! Back to tile " + tile.portalTarget, badMessageColor);
                }

                if (sounds != null)
                    sounds.Teleport();
                Celebrate(player, 12);
                yield return new WaitForSeconds(0.5f);
                yield return player.TeleportTo(board.GetTile(tile.portalTarget), 0.3f);
                Celebrate(player, 12);
                hud.RefreshPlayers();
                yield return new WaitForSeconds(0.4f);
                break;
        }

        player.SetAnimation("idle");
    }

    void PlayGood()
    {
        if (sounds != null)
            sounds.GoodTile();
    }

    void PlayBad()
    {
        if (sounds != null)
            sounds.BadTile();
    }

    void Celebrate(PlayerPieceScript player, int pieces)
    {
        if (confetti != null)
            confetti.Burst(player.transform.position + Vector3.up * 0.4f, pieces);
    }

    void Shake(float time, float amount)
    {
        if (cameraShake != null)
            cameraShake.Shake(time, amount);
    }

    // Several bursts of confetti over the winner
    IEnumerator WinConfetti(PlayerPieceScript winner)
    {
        for (int i = 0; i < 5; i++)
        {
            Celebrate(winner, 30);
            yield return new WaitForSeconds(0.45f);
        }
    }

    IEnumerator FinishGame(PlayerPieceScript winner)
    {
        IsGameOver = true;
        dice.canRoll = false;
        hud.RefreshPlayers();

        PlayerPieceScript human = players.Find(p => p.isHuman);
        bool humanWon = winner == human;
        StartCoroutine(WinConfetti(winner));

        foreach (PlayerPieceScript p in players)
            p.SetAnimation(p == winner ? "attack" : (p == human ? "hurt" : "idle"));

        if (sounds != null)
        {
            if (humanWon)
                sounds.Win();
            else
                sounds.Lose();
        }

        hud.ShowTurn(winner.playerName + " wins!", "Game over");
        hud.ShowMessage(winner.playerName + " wins!", humanWon ? goodMessageColor : badMessageColor);

        // The score is saved for the player who typed the name in the main menu
        int score = ScoreScript.Calculate(human.tileIndex, humanWon, human.goodTiles, human.badTiles, human.coins, GameTime);

        LeaderboardScript.Entry entry = new LeaderboardScript.Entry();
        entry.name = human.playerName;
        entry.score = score;
        entry.seconds = GameTime;
        entry.character = human.characterIndex;
        entry.won = humanWon;
        entry.goodTiles = human.goodTiles;
        entry.badTiles = human.badTiles;
        entry.coins = human.coins;
        int place = LeaderboardScript.AddResult(entry, LeaderboardScript.Game.Circus);

        yield return new WaitForSeconds(2.5f);

        if (human != winner)
            human.SetAnimation("idle");

        gameOver.Show(humanWon, winner.playerName,
            ScoreScript.Explain(human.tileIndex, humanWon, human.goodTiles, human.badTiles, human.coins, GameTime),
            score, place);
    }
}
