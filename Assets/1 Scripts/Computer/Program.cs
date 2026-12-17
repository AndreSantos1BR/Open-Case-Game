using System;
using UnityEngine;
using UnityEngine.Localization;

[Serializable]
public class Program
{
    public LocalizedString programName;
    public Sprite programIcon;
    public Vector2 defaultWindowSize;
    public Vector2 defaultSmallerWindowSize;
    public Vector2 maxWindowSize;

    public bool IsSameAs(Program other)
    {
        if (other == null) return false;
        if (ReferenceEquals(this, other)) return true;
        if (programName == null || other.programName == null) return false;

        return programName.TableReference.Equals(other.programName.TableReference)
            && programName.TableEntryReference.Equals(other.programName.TableEntryReference);
    }
}