using System.Runtime.InteropServices;
using System.Text;
using HeroAcademy.Models;

namespace HeroAcademy.Presentation;

// Le lecteur MCI intégré à Windows peut jouer la musique et un effet en même temps.
// Chaque fichier WAV reçoit un nom court, utilisé ensuite dans les commandes de lecture.
internal static class Sounds
{
    // DllImport permet d'appeler la fonction Windows depuis C#.
    [DllImport("winmm.dll", CharSet = CharSet.Unicode)]
    private static extern int mciSendString(string command, StringBuilder? answer, int answerSize, IntPtr window);

    // Les volumes MCI vont de 0 à 1000. Les clics doivent rester audibles sur la musique.
    private const int MusicVolume = 300;
    private const int EffectsVolume = 800;
    private static bool _opened;
    public static bool IsOn { get; private set; } = true;

    public static void StartMusic()
    {
        Open();
        if (IsOn)
        {
            Send("play music repeat");
        }
    }

    public static void Toggle()
    {
        IsOn = !IsOn;
        if (IsOn)
        {
            Send("play music repeat");
        }
        else
        {
            Send("pause music");
        }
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
        // Les noms des quatre effets correspondent aux classes écrites en minuscules.
        if (Enum.IsDefined(heroClass))
        {
            Play(heroClass.ToString().ToLowerInvariant());
        }
        else
        {
            Success();
        }
    }

    public static void Fanfare()
    {
        Play("fanfare");
    }

    private static void Play(string name)
    {
        if (!IsOn)
        {
            return;
        }
        Open();
        Send("play " + name + " from 0");
    }

    private static void Open()
    {
        // Ne pas rouvrir les fichiers à chaque clic.
        if (_opened)
        {
            return;
        }
        _opened = true;

        OpenFile("music", MusicVolume);
        OpenFile("click", EffectsVolume);
        OpenFile("success", EffectsVolume);
        OpenFile("fanfare", EffectsVolume);
        foreach (HeroClass heroClass in Enum.GetValues(typeof(HeroClass)))
        {
            OpenFile(heroClass.ToString().ToLowerInvariant(), EffectsVolume);
        }
    }

    private static void OpenFile(string name, int volume)
    {
        string path = Path.Combine(AppContext.BaseDirectory, "Sounds", name + ".wav");
        Send("open \"" + path + "\" type mpegvideo alias " + name);
        Send("setaudio " + name + " volume to " + volume);
    }

    public static void Close()
    {
        Send("close all");
        _opened = false;
    }

    private static void Send(string command)
    {
        try
        {
            mciSendString(command, null, 0, IntPtr.Zero);
        }
        catch (Exception)
        {
            // Si le lecteur multimédia est indisponible, l'académie reste utilisable sans son.
        }
    }
}
