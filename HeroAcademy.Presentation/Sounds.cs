// Presentation / Sounds.cs
// Pilote les fichiers audio via le lecteur multimédia Windows. Musique et effets peuvent se
// superposer.

using System.Runtime.InteropServices;
using System.Text;
using HeroAcademy.Models;

namespace HeroAcademy.Presentation;

/// <summary>
/// Background music and sound effects (files of the Sounds folder, next to the executable).
///
/// Sound effects share the same mute setting.
/// It uses MCI, the media player built into Windows (winmm.dll), because it can play
/// several sounds at the same time: the music keeps playing during the clicks.
/// The simpler SoundPlayer class plays only one sound at a time: each click would stop the music.
/// </summary>
internal static class Sounds
{
    // Declaration of a Windows function written in C (this is called "P/Invoke").
    // We send it text commands: "play music", "pause music"...
    [DllImport("winmm.dll", CharSet = CharSet.Unicode)]
    private static extern int mciSendString(string command, StringBuilder? answer, int answerSize, IntPtr window);

    private const int MusicVolume = 300; // from 0 to 1000
    private const int EffectsVolume = 800;

    private static bool _opened;

    /// <summary>False when the player has turned the sound off.</summary>
    public static bool IsOn { get; private set; } = true;

    /// <summary>Starts the background music, which plays in a loop.</summary>
    public static void StartMusic()
    {
        Open();
        if (IsOn)
            Send("play music repeat");
    }

    public static void Click()
    {
        Play("click");
    }

    public static void Success()
    {
        Play("success");
    }

    public static void TrainingScheduled(HeroClass heroClass)
    {
        Play(heroClass switch
        {
            HeroClass.Warrior => "warrior",
            HeroClass.Mage => "mage",
            HeroClass.Ranger => "ranger",
            HeroClass.Cleric => "cleric",
            _ => "success"
        });
    }

    public static void Fanfare()
    {
        Play("fanfare");
    }

    /// <summary>Turns the music and the effects off or back on.</summary>
    public static void Toggle()
    {
        IsOn = !IsOn;
        if (IsOn)
            Send("play music repeat");
        else
            Send("pause music");
    }

    /// <summary>Releases the sounds (call it when the application closes).</summary>
    public static void Close()
    {
        Send("close all");
        _opened = false;
    }

    private static void Play(string name)
    {
        if (!IsOn)
            return;
        Open();
        Send("play " + name + " from 0");
    }

    // Each file is opened only once, under a short name (an "alias").
    private static void Open()
    {
        if (_opened)
            return;
        _opened = true;

        OpenFile("music.wav", "music", MusicVolume);
        OpenFile("click.wav", "click", EffectsVolume);
        OpenFile("success.wav", "success", EffectsVolume);
        OpenFile("fanfare.wav", "fanfare", EffectsVolume);
        OpenFile("warrior.wav", "warrior", EffectsVolume);
        OpenFile("mage.wav", "mage", EffectsVolume);
        OpenFile("ranger.wav", "ranger", EffectsVolume);
        OpenFile("cleric.wav", "cleric", EffectsVolume);
    }

    private static void OpenFile(string file, string name, int volume)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Sounds", file);
        Send("open \"" + path + "\" type mpegvideo alias " + name);
        Send("setaudio " + name + " volume to " + volume);
    }

    // Sound must never crash the application (no speaker, missing file,
    // computer not running Windows...): errors are simply ignored.
    private static void Send(string command)
    {
        try
        {
            mciSendString(command, null, 0, IntPtr.Zero);
        }
        catch (Exception)
        {
        }
    }
}
