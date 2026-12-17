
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
        Cryptic = 1 << 10,
        Short = 1 << 11,
        Medium = 1 << 12,
        Long = 1 << 13,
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
    public List<WebPage> CaseWebSites;

    [Header("Dialogue")]
    public List<Message> CaseMessages;

    [Header("Sounds and Events")]
    public List<CaseSound> CaseSounds;
    public List<CaseEvent> CaseEvents;

    [Header("Culprit")]
    public Suspect theCulprit;

    #region lookups

    public AudioRecordings GetRecording(string id) =>
        CaseRecordings?.Find(x => x != null && x.id == id);

    public VideoRecordings GetVideo(string id) =>
        CaseVideos?.Find(x => x != null && x.id == id);

    public Reports GetReport(string id) =>
        CaseReports?.Find(x => x != null && x.id == id);

    public WebPage GetWebSite(string id) =>
        CaseWebSites?.Find(x => x != null && x.id == id);

    public Message GetMessage(string id) =>
        CaseMessages?.Find(x => x != null && x.id == id);

    public CaseSound GetSound(string id) =>
        CaseSounds?.Find(x => x != null && x.id == id);

    // All events that fire for this trigger.
    public List<CaseEvent> GetEvents(
        CaseEvent.TriggerType type,
        string triggerId)
    {
        if (CaseEvents == null)
            return new List<CaseEvent>();

        return CaseEvents.FindAll(e =>
            e != null &&
            e.trigger == type &&
            e.triggerId == triggerId);
    }

    #endregion
}

#region custom classes

[Serializable]
public class AudioRecordings
{
    public string id;
    public string recordingName;
    public AudioClip theRecording;
    public bool unlockedByDefault = true;
}

[Serializable]
public class VideoRecordings
{
    public string id;
    public string recordingName;
    public VideoClip theRecording;
    public bool unlockedByDefault = true;
}

[Serializable]
public class Reports
{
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

    public Sprite paperBackground;
    public TMP_FontAsset font;

    public string title;

    [TextArea(3, 10)]
    public List<string> texts;

    public bool unlockedByDefault = true;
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

    [TextArea(2, 6)]
    public string notes;

    public bool isGuilty;
}

[Serializable]
public class WebPage
{
    public enum Host
    {
        WikItAll,
        Facekut,
        GarageSale,
        ICSTNews,
        GhostWatch
    }

    public string id;
    public Host host;
    public string title;

    // All web pages are available by default.
    public WikItAllData wikItAll;
    public FacekutData facekut;
    public GarageSaleData garageSale;
    public ArticleData icstNews;
    public ArticleData ghostWatch;

    [Header("Search Keywords")]
    public List<string> keywords;

    public string GetTitle()
    {
        if (host == Host.Facekut &&
            facekut != null &&
            !string.IsNullOrEmpty(facekut.name))
        {
            return facekut.name;
        }

        return title;
    }
}

#region website data

[Serializable]
public class MediaPageData
{
    public List<Sprite> pictures;
    public List<VideoClip> videos;
}

[Serializable]
public class WikItAllData : MediaPageData
{
    public string category;
    public string author;

    [TextArea(3, 10)]
    public string content;

    public List<string> topics;
}

[Serializable]
public class FacekutData
{
    public string name;
    public List<string> friends;
    public int age;
    public string school;
    public List<string> interests;
    public List<Sprite> photos;

    [TextArea(2, 6)]
    public string aboutMe;

    public string city;
    public string status;
    public List<FacekutPost> posts;
}

[Serializable]
public class FacekutPost
{
    [TextArea(2, 6)]
    public string text;

    public VideoClip video;
    public Sprite image;
}

[Serializable]
public class GarageSaleData : MediaPageData
{
    [TextArea(2, 6)]
    public string description;

    public float price;
    public string contactInfo;
    public string country;
    public string city;
    public string category;
}

[Serializable]
public class ArticleData : MediaPageData
{
    public string author;
    public string date;

    [TextArea(3, 10)]
    public string content;
}

#endregion

#region dialogue tree

[Serializable]
public class Unlocks
{
    public List<string> recordingIds;
    public List<string> videoIds;
    public List<string> reportIds;
    public List<string> webSiteIds;
    public List<string> messageIds;
}

[Serializable]
public class Message
{
    public string id;
    public bool unlockedByDefault;

    [TextArea(2, 5)]
    public string message;

    public Response response;
}

[Serializable]
public class Response
{
    public Correspondent correspondent;

    [TextArea(2, 6)]
    public string text;

    public float responseTime = 3f;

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
    public string customName;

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

    [Range(0f, 1f)]
    public float volume = 1f;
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

    [Header("Trigger")]
    public TriggerType trigger;
    public string triggerId;

    [Header("Evidence Unlocked")]
    public Unlocks unlocks = new Unlocks();

    [Header("Sounds")]
    public List<string> soundIds;

    public bool onlyOnce = true;
}

#endregion
