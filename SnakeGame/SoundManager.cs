using NAudio.Wave;

namespace SnakeGame
{
    #region Интерфейсы
    
public interface ISoundManager
{
    void PlayRandomBackgroundMusic();
    void PlayRandomOpeningMusic();
    void PlayRandomHelloSound();
    void PlayRandomByeSound();
    void PlayRandomEatSound();
    void PlayRandomLaughSound();
    void PlayRandomBadSound();
    void PlayRandomGoodSound();
    void PlayRandomStartSound();
}
    #endregion

public class SoundManager : ISoundManager
{
    #region Поля и свойства
    
    private List<string> backgroundMusic;
    private List<string> openingMusic;
    private List<string> helloSounds;
    private List<string> byeSounds;
    private List<string> eatSounds;
    private List<string> laughSounds;
    private List<string> badSounds;
    private List<string> goodSounds;
    private List<string> startSounds;
    
    private Random random;
    public int CurrentTrackLength { get; private set; }
    public SoundManager()
    {
        LoadSounds();
        random = new Random();
    }
    
    #endregion
    
    #region Методы
    
    public void PlayRandomBackgroundMusic() => PlayRandomSound(backgroundMusic);
    public void PlayRandomOpeningMusic() => PlayRandomSound(openingMusic);
    public void PlayRandomEatSound() => PlayRandomSound(eatSounds);
    
    public void PlayRandomHelloSound() => PlayRandomSound(helloSounds);
    public void PlayRandomByeSound() => PlayRandomSound(byeSounds);
    
    public void PlayRandomLaughSound() => PlayRandomSound(laughSounds);
    
    public void PlayRandomBadSound() => PlayRandomSound(badSounds);
    
    public void PlayRandomGoodSound() => PlayRandomSound(goodSounds);
    
    public void PlayRandomStartSound() => PlayRandomSound(startSounds);
    
    /// <summary>
    /// Воспроизведение трека.
    /// </summary>
    /// <param name="filePath">Путь к треку</param>
    private async Task PlaySound(string filePath)
    {
        using (var soundPlayer = new WaveOutEvent())
        using (var soundReader = new AudioFileReader(filePath))
        {
            CurrentTrackLength = (int)soundReader.TotalTime.TotalMilliseconds;
            soundPlayer.Init(soundReader);
            soundPlayer.Play();
            while (soundPlayer.PlaybackState == PlaybackState.Playing)
            {
                await Task.Delay(100);
            }
        }
    }
     /// <summary>
     /// Выбор случайного трека выбранной тематики с дальнейшим воспроизведением.
     /// </summary>
     /// <param name="sounds">Список треков.</param>
    private void PlayRandomSound(List<string> sounds)
    {
        if (sounds.Count > 0)
        {
            int index = random.Next(sounds.Count);
            Task.Run(() => PlaySound(sounds[index]));
        }
    }
    
     /// <summary>
     /// Загрузка треков.
     /// </summary>
    private void LoadSounds()
    {
        backgroundMusic = Directory.GetFiles("Music/Background", "*.wav").ToList();
        openingMusic = Directory.GetFiles("Music/Opening", "*.wav").ToList();
        eatSounds = Directory.GetFiles("Sound/Eat", "*.wav").ToList();
        helloSounds = Directory.GetFiles("Sound/Hello", "*.mp3").ToList();
        byeSounds = Directory.GetFiles("Sound/Bye", "*.mp3").ToList();
        laughSounds = Directory.GetFiles("Sound/Laugh", "*.mp3").ToList();
        badSounds = Directory.GetFiles("Sound/Bad", "*.mp3").ToList();
        goodSounds = Directory.GetFiles("Sound/Good", "*.mp3").ToList();
        startSounds = Directory.GetFiles("Sound/Start", "*.mp3").ToList();
    }
    
    #endregion
}
}