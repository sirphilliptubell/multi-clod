using System.IO;
using System.Media;

namespace MultiClod.App;

// The two audible cues for SessionActivity.NeedsInput/Done - see MainWindow's session.PropertyChanged
// subscription in LaunchSession for the focused/visible check that gates whether either actually
// plays. Players are constructed once and reused rather than per-call, since SoundPlayer.Load()
// reads the wav from disk.
internal static class SessionActivitySounds
{
    private static readonly SoundPlayer NeedsInputPlayer = Load("stomp.wav");
    private static readonly SoundPlayer DonePlayer = Load("coin.wav");

    // Which cue (if any) a session settling onto this Activity should play - the single place that
    // maps SessionActivity's cases to a sound, instead of each caller re-deriving it inline (see
    // TerminalSession.ShouldPersistActivity for the sibling "should this be persisted" mapping).
    internal enum ActivityCue
    {
        None,
        NeedsInput,
        Done,
    }

    // Split out from PlayForActivity so the mapping itself is unit-testable without touching the
    // real SoundPlayer, which needs Media/*.wav on disk relative to AppContext.BaseDirectory - see
    // Load.
    internal static ActivityCue CueFor(SessionActivity activity) => activity switch
    {
        // Error reuses the NeedsInput cue rather than getting its own sound asset - both mean "go
        // look at this session", just for different reasons.
        SessionActivity.NeedsInput or SessionActivity.Error => ActivityCue.NeedsInput,
        SessionActivity.Done => ActivityCue.Done,
        _ => ActivityCue.None,
    };

    public static void PlayForActivity(SessionActivity activity)
    {
        switch (CueFor(activity))
        {
            case ActivityCue.NeedsInput:
                NeedsInputPlayer.Play();
                break;
            case ActivityCue.Done:
                DonePlayer.Play();
                break;
        }
    }

    private static SoundPlayer Load(string fileName)
    {
        var player = new SoundPlayer(Path.Combine(AppContext.BaseDirectory, "Media", fileName));
        player.Load();
        return player;
    }
}
