using OpenQA.Selenium;

public class WebObject
{
    public string Name { get; set; }
    public By By { get; set; }

    public WebObject(string name, By by)
    {
        Name = name;
        By = by;
    }

}