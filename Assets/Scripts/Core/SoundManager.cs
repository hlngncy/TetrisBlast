using UnityEngine;
using UnityEngine.UI;

public class SoundManager : MonoBehaviour
{
    [SerializeField] private AudioClip[] clips;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioSource comboAudio;
    [SerializeField] private Image soundButtonImage;
    [SerializeField] private Sprite[] soundButtonSprites;
    [SerializeField] private AudioClip tapClip;
    [SerializeField] private GameIcon soundIcon;
    private static SoundManager instance;
    private bool soundOn;
    private void Awake()
    {
        instance=this;
        soundOn=PlayerPrefs.GetInt("SoundEnabled",1)==1;
        EventBus.Subscribe<GameOverEvent>(OnGameOver);
        EventBus.Subscribe<PiecePlacedEvent>(OnPiecePlaced);
        EventBus.Subscribe<LinesClearedEvent>(OnLinesCleared);
        EventBus.Subscribe<ShuffleEvent>(OnShuffle);
        EventBus.Subscribe<PieceRotateEvent>(OnRotate);
        EventBus.Subscribe<ComboEvent>(OnCombo);
        EventBus.Subscribe<BombPlacedEvent>(OnBomb);
        Refresh();
    }
    private void OnDestroy()
    {
        EventBus.Unsubscribe<GameOverEvent>(OnGameOver);
        EventBus.Unsubscribe<PiecePlacedEvent>(OnPiecePlaced);
        EventBus.Unsubscribe<LinesClearedEvent>(OnLinesCleared);
        EventBus.Unsubscribe<ShuffleEvent>(OnShuffle);
        EventBus.Unsubscribe<PieceRotateEvent>(OnRotate);
        EventBus.Unsubscribe<ComboEvent>(OnCombo);
        EventBus.Unsubscribe<BombPlacedEvent>(OnBomb);
        if(instance==this) instance=null;
    }
    public void OnSoundButtonClicked()
    {
        soundOn=!soundOn;
        PlayerPrefs.SetInt("SoundEnabled",soundOn?1:0);
        if(!soundOn) {audioSource.Stop();comboAudio.Stop();}
        Refresh(); PlayerPrefs.Save();
    }
    private void Refresh()
    {
        if(soundIcon!=null) soundIcon.Kind=soundOn?GameIcon.Symbol.SoundOn:GameIcon.Symbol.SoundOff;
    }
    public static void PlayTap()
    {
        if(instance!=null && instance.soundOn && instance.tapClip!=null)
            instance.audioSource.PlayOneShot(instance.tapClip,.55f);
    }
    private void Play(int index,float volume=1)
    {
        if(soundOn && index<clips.Length && clips[index]!=null) audioSource.PlayOneShot(clips[index],volume);
    }
    private void OnPiecePlaced(PiecePlacedEvent e)=>Play(2,.8f);
    private void OnRotate(PieceRotateEvent e)=>Play(4,.65f);
    private void OnLinesCleared(LinesClearedEvent e)=>Play(1,.8f);
    private void OnShuffle(ShuffleEvent e)=>Play(0,.7f);
    private void OnBomb(BombPlacedEvent e)=>Play(5,.8f);
    private void OnGameOver(GameOverEvent e)=>Play(3,.7f);
    private void OnCombo(ComboEvent e)
    {
        if(!soundOn || e.ComboCount<2) return;
        comboAudio.pitch=1+Mathf.Min(e.ComboCount-2,6)*.035f;
        comboAudio.volume=.48f;
        comboAudio.Play();
    }
}
