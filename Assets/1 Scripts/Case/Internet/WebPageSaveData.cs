
using System;
using System.Collections.Generic;

[Serializable]
public class WebPageSaveData
{
    public string id;
    public WebPage.Host host;
    public string title;
    public List<string> keywords;

    public WikItAllSaveData wikItAll;
    public FacekutSaveData facekut;
    public GarageSaleSaveData garageSale;
    public ArticleSaveData icstNews;
    public ArticleSaveData ghostWatch;
}

[Serializable]
public class WikItAllSaveData
{
    public string category;
    public string author;
    public string content;
    public List<string> topics;

    public List<string> pictures;
    public List<string> videos;
}

[Serializable]
public class FacekutSaveData
{
    public string name;
    public List<string> friends;
    public int age;
    public string school;
    public List<string> interests;
    public string aboutMe;
    public string city;
    public string status;

    public List<string> photos;
    public List<FacekutPostSaveData> posts;
}

[Serializable]
public class FacekutPostSaveData
{
    public string text;
}

[Serializable]
public class GarageSaleSaveData
{
    public string description;
    public float price;
    public string contactInfo;
    public string country;
    public string city;
    public string category;

    public List<string> pictures;
    public List<string> videos;
}

[Serializable]
public class ArticleSaveData
{
    public string author;
    public string date;
    public string content;

    public List<string> pictures;
    public List<string> videos;
}
