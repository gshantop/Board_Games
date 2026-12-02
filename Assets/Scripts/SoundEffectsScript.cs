using UnityEngine;

public class SoundEffectsScript : MonoBehaviour
{
    // 0 - hover, 1 - click, 2 - dice shaking
    public AudioClip[] audioClips;
    public AudioSource effectsSource;

    [Header("Game sounds (Circus scene)")]
    public AudioClip diceHitClip;
    public AudioClip stepClip;
    public AudioClip goodTileClip;
    public AudioClip badTileClip;
    public AudioClip turnClip;
    public AudioClip winClip;
    public AudioClip loseClip;
    public AudioClip teleportClip;
    public AudioClip coinClip;

    void Awake()
    {
        // The volume that was chosen in the Settings scene
        if (effectsSource != null)
            effectsSource.volume = PlayerPrefs.GetFloat("EffectsVolume", effectsSource.volume);
    }

    // Settings can be opened on top of the game, so every effects source in every
    // open scene gets the new volume at once
    public static void SetVolumeEverywhere(float volume)
    {
        foreach (SoundEffectsScript sounds in FindObjectsByType<SoundEffectsScript>(FindObjectsSortMode.None))
        {
            if (sounds.effectsSource != null)
                sounds.effectsSource.volume = volume;
        }
    }

    void PlayIndex(int index)
    {
        if (audioClips != null && index < audioClips.Length)
            Play(audioClips[index]);
    }

    public void Play(AudioClip clip)
    {
        if (clip != null && effectsSource != null)
            effectsSource.PlayOneShot(clip);
    }

    public void Hover()
    {
        PlayIndex(0);
    }

    public void Click()
    {
        PlayIndex(1);
    }

    public void OnDice()
    {
        PlayIndex(2);
    }

    public void DiceHit()
    {
        Play(diceHitClip);
    }

    public void Step()
    {
        if (stepClip != null && effectsSource != null)
            effectsSource.PlayOneShot(stepClip, 0.6f);
    }

    public void GoodTile()
    {
        Play(goodTileClip);
    }

    public void BadTile()
    {
        Play(badTileClip);
    }

    public void Turn()
    {
        Play(turnClip);
    }

    public void Win()
    {
        Play(winClip);
    }

    public void Lose()
    {
        Play(loseClip);
    }

    public void Teleport()
    {
        Play(teleportClip);
    }

    public void Coin()
    {
        Play(coinClip);
    }
}
