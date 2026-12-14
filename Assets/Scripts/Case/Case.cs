using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Video;

[CreateAssetMenu(fileName = "Case", menuName = "Scriptable Objects/Case")]
public class Case : ScriptableObject
{
    [Header("Case ID")]
    public string caseTitle;
    [TextArea(3, 8)] public string caseDescription;

    [Flags]
    public enum TriggerWarning
    {
        None = 0,
        Murder = 1 << 0,
        Assault = 1 << 1,
        DomesticViolence = 1 << 2,
        Kidnapping = 1 << 3,
        Torture = 1 << 4,
        MassViolence = 1 << 5,
        Arson = 1 << 6,
        SexualAssault = 1 << 7,
        HumanTrafficking = 1 << 8,
        ChildAbuse = 1 << 9,
        Stalking = 1 << 10,
        Terrorism = 1 << 11,
        DrugTrafficking = 1 << 12,
        SuicideSelfHarm = 1 << 13,
        GraphicCrimeScene = 1 << 14,
        DeadBodies = 1 << 15,
        PoliceBrutality = 1 << 16,
        HateCrime = 1 << 17
    }

    [Flags]
    public enum CaseType
    {
        None = 0,
        Mystery = 1 << 0,
        TrueCrime = 1 << 1,
        FictionBased = 1 << 2,
        Horror = 1 << 3,
        Suspense = 1 << 4,
        Thriller = 1 << 5,
        PsychologicalThriller = 1 << 6,
        Noir = 1 << 7,
        Supernatural = 1 << 8,
        MissingPerson = 1 << 9,
        Conspiracy = 1 << 10,
        Heist = 1 << 11,
        LocalLegend = 1 << 12,
        Historical = 1 << 13,
        SciFi = 1 << 14,
        Cozy = 1 << 15
    }

    [Flags]
    public enum CaseTags
    {
        None = 0,

        // content
        ReadingHeavy = 1 << 0,
        StoryHeavy = 1 << 1,
        Puzzle = 1 << 2,
        Jumpscare = 1 << 3,
        Funny = 1 << 4,
        Dark = 1 << 5,
        Gore = 1 << 6,
        Emotional = 1 << 7,
        Atmospheric = 1 << 8,
        PlotTwist = 1 << 9,
        Cryptic = 1 << 10,      // ciphers, codes

        // length
        Short = 1 << 11,
        Medium = 1 << 12,
        Long = 1 << 13,

        // mood
        Relaxing = 1 << 14,
        Tense = 1 << 15,
        Creepy = 1 << 16
    }

    public enum Language
    {
        English,
        Português,
        Español,
        简体中文,
        Deutsch,
        한국어,
        Русский,
        தமிழ்
    }

    public Language choosenLanguage;
    public CaseType caseType;
    public CaseTags caseTags;
    public TriggerWarning triggerWarnings;

    [Header("Case Content")]
    public List<Sprite> CasePhotos;
    public List<AudioRecordings> CaseRecordings;
    public List<VideoRecordings> CaseVideos;
    public List<Reports> CaseReports;
    public List<Suspect> CaseSuspects;
    public List<WebSite> CaseWebSites;

    // dialogue tree (flat list, messages link to each other by id)
    [Header("Dialogue")]
    public List<Message> CaseMessages;

    // sounds to be triggered by events
    [Header("Sounds and Events")]
    public List<CaseSound> CaseSounds;

    // events can be triggered by listening to AudioRecordings, watching VideoRecordings,
    // reading Reports or websites and getting responses
    public List<CaseEvent> CaseEvents;

    [Header("Culprit")]
    public Suspect theCulprit;

    #region lookups

    public AudioRecordings GetRecording(string id) => CaseRecordings.Find(x => x.id == id);
    public VideoRecordings GetVideo(string id) => CaseVideos.Find(x => x.id == id);
    public Reports GetReport(string id) => CaseReports.Find(x => x.id == id);
    public WebSite GetWebSite(string id) => CaseWebSites.Find(x => x.id == id);
    public Message GetMessage(string id) => CaseMessages.Find(x => x.id == id);
    public CaseSound GetSound(string id) => CaseSounds.Find(x => x.id == id);

    // all events that fire for this trigger
    public List<CaseEvent> GetEvents(CaseEvent.TriggerType type, string triggerId)
    {
        return CaseEvents.FindAll(e => e.trigger == type && e.triggerId == triggerId);
    }

    #endregion
}

#region custom classes

[Serializable]
public class AudioRecordings
{
    public string id; // unique, used by unlocks and events
    public string recordingName;
    public AudioClip theRecording;
    public bool unlockedByDefault;
}

[Serializable]
public class VideoRecordings
{
    public string id;
    public string recordingName;
    public VideoClip theRecording;
    public bool unlockedByDefault;
}

[Serializable]
public class Reports
{
    // template decides the paper background and font
    public enum Template
    {
        None,
        MorgueReport,
        LabReport,
        NewspaperClipping,
        PoliceReport,
        Letter,
        HandwrittenNote
    }

    public string id;
    public Template template;

    // look of the paper
    public Sprite paperBackground;
    public TMP_FontAsset font;

    public string title;

    // might be multiple depending on the template (ex: lab report: result + notes)
    [TextArea(3, 10)] public List<string> texts;

    public bool unlockedByDefault;
}

#endregion

[Serializable]
public class Suspect
{
    public enum Gender
    {
        Unknown,
        Male,
        Female,
        NonBinary,
        Other
    }

    public string id;
    public string suspectName;
    public Sprite photo;
    public int age;
    public Gender gender;
    public string race;
    public string nationality;
    public string occupation;
    [TextArea(2, 6)] public string notes;
    public bool isGuilty;
}

[Serializable]
public class WebSite
{
    public enum Host
    {
        WikItAll,
        FaceLook,
        GarageSale,
        ICSTNews,
        GhostWatch
    }

    public string id;
    public Host host;
    public string title;
    [TextArea(3, 10)] public string textContent;
    public VideoClip video;
    public Sprite image;
    public bool unlockedByDefault;
}

#region dialogue tree

// what a message / response unlocks, by id
[Serializable]
public class Unlocks
{
    public List<string> recordingIds;
    public List<string> videoIds;
    public List<string> reportIds;
    public List<string> webSiteIds;
    public List<string> messageIds; // more messages the player can send
}

[Serializable]
public class Message
{
    public string id;
    public bool unlockedByDefault; // initial messages
    [TextArea(2, 5)] public string message;
    public Response response; // the response it gets
}

[Serializable]
public class Response
{
    public Correspondent correspondent;
    [TextArea(2, 6)] public string text;

    // time it takes to get the response (seconds)
    public float responseTime = 3f;

    // what the response unlocks (including possible next messages)
    public Unlocks unlocks;
}

[Serializable]
public class Correspondent
{
    public enum Type
    {
        CSI,
        Detective,
        Coroner,
        Custom
    }

    public Type type;
    public string customName; // only used if type is Custom

    public string GetName()
    {
        return type == Type.Custom ? customName : type.ToString();
    }
}

#endregion

#region events and sounds

[Serializable]
public class CaseSound
{
    public string id;
    public AudioClip clip;
    [Range(0f, 1f)] public float volume = 1f;
}

[Serializable]
public class CaseEvent
{
    public enum TriggerType
    {
        ListenedRecording,
        WatchedVideo,
        ReadReport,
        VisitedWebSite,
        GotResponse
    }

    public string eventName;

    // what triggers it: the type + the id of the item
    public TriggerType trigger;
    public string triggerId;

    // what happens
    public Unlocks unlocks;
    public List<string> soundIds;
    public bool onlyOnce = true;
}

#endregion