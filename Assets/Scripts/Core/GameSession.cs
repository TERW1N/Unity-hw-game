using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum GameState { Intro, Hint, Playing, Ending, Finished }

public sealed class GameSession : MonoBehaviour
{
    [Header("World")]
    public GameRules rules;
    public Cart cart;
    public ChestSpawner spawner;
    public PlayerMovement movement;
    public PlayerInventory inventory;
    public PlayerInteractor interactor;

    [Header("Presentation")]
    public InteractionPrompt prompt;
    public GameHud hud;
    public VisualNovelController novel;
    public GameHintPanel hint;
    public GameResultPanel results;
    public CanvasGroup screenFade;
    public AudioSource sfxSource;
    public AudioClip boomClip;
    public AudioSource musicSource;
    public AudioClip musicClip;
    [Range(0f, 1f)] public float musicVolume = 0.42f;

    public GameState State { get; private set; } = GameState.Intro;
    public bool IsPlaying => State == GameState.Playing;
    public float ElapsedRunTime { get; private set; }
    private bool isTransitioning;
    private bool explosionPlayed;

    private void Start()
    {
        Time.timeScale = 1f;
        if (prompt) prompt.Hide();
        if (!rules || !rules.IsValid() || !inventory || !movement || !interactor || !cart || !spawner)
        {
            SetupFailed();
            return;
        }

        inventory.Initialize(rules);
        movement.Initialize(this);
        interactor.Initialize(this, prompt);
        cart.Initialize(this);
        if (hud) hud.Initialize(this);
        if (!spawner.SpawnChests(rules))
        {
            SetupFailed();
            return;
        }

        if (novel) novel.Play(novel.intro, ShowHint);
        else ShowHint();

        // Прикрываем 3D-сцену фейдом, пока не проявится первый слайд вступления
        if (!screenFade) return;
        screenFade.alpha = 1f;
        screenFade.blocksRaycasts = true;
        screenFade.DOFade(0f, 0.3f).SetDelay(0.18f).SetLink(gameObject).SetUpdate(true)
            .OnComplete(() => screenFade.blocksRaycasts = false);
    }

    private void SetupFailed()
    {
        State = GameState.Finished;
        Debug.LogError("Invalid GameRules, missing scene references or insufficient valid chest positions.", this);
        if (screenFade)
        {
            screenFade.alpha = 0f;
            screenFade.blocksRaycasts = false;
        }
        if (results) results.Show(this, false, false, true);
    }

    private void ShowHint()
    {
        if (State != GameState.Intro) return;
        State = GameState.Hint;
        if (musicSource && musicClip)
        {
            musicSource.clip = musicClip;
            musicSource.loop = true;
            musicSource.volume = musicVolume;
            musicSource.Play();
        }
        if (hint) hint.Show(BeginRun);
        else BeginRun();
    }

    private void BeginRun()
    {
        if (State != GameState.Hint) return;
        State = GameState.Playing;
        if (hud) hud.PlayShowAnimation();
    }

    private void Update()
    {
        if (IsPlaying) ElapsedRunTime += Time.deltaTime;
    }

    public void HandleWin() => EndRun(true);
    public void HandleLose() => EndRun(false);

    private void EndRun(bool won)
    {
        if (!IsPlaying) return;
        State = GameState.Ending;
        if (musicSource) musicSource.Stop();
        bool record = won && RecordStorage.TrySaveRecord(ElapsedRunTime);
        if (hud) hud.Hide();
        if (prompt) prompt.Hide();

        void Finish()
        {
            if (won && !explosionPlayed) PlayExplosion();
            State = GameState.Finished;
            if (results) results.Show(this, won, record);
        }

        if (novel) novel.Play(won ? novel.win : novel.lose, Finish, won ? PlayExplosion : null);
        else Finish();
    }

    private void PlayExplosion()
    {
        if (explosionPlayed) return;
        explosionPlayed = true;
        if (cart) cart.PlayExplosion();
        if (sfxSource && boomClip) sfxSource.PlayOneShot(boomClip);
    }

    public void RestartGame() => FadeToScene("SampleScene");
    public void ReturnToMainMenu() => FadeToScene("MainMenu");

    private void FadeToScene(string sceneName)
    {
        if (State != GameState.Finished || isTransitioning) return;
        isTransitioning = true;
        if (results) results.SetInput(false);
        if (!screenFade) { LoadScene(sceneName); return; }
        screenFade.blocksRaycasts = true;
        screenFade.DOFade(1f, 0.3f).SetLink(gameObject).SetUpdate(true)
            .OnComplete(() => LoadScene(sceneName));
    }

    private void LoadScene(string sceneName)
    {
        try
        {
            if (SceneManager.LoadSceneAsync(sceneName) != null) return;
        }
        catch (Exception e) { Debug.LogWarning(e.Message, this); }

        isTransitioning = false;
        if (screenFade)
        {
            screenFade.alpha = 0f;
            screenFade.blocksRaycasts = false;
        }
        if (results) results.SetInput(true, true);
    }
}
