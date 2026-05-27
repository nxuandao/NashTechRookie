using OpenQA.Selenium;

public class RegisterForm
{
    WebObject btnForm = new WebObject("Forms", By.XPath("//div[@class = 'header-wrapper']//div[normalize-space()='Forms']"));
    WebObject btnPracticeForm = new WebObject("Practice Forms", By.XPath("//ul[@class = 'menu-list']//span[normalize-space()='Practice Form']"));
    WebObject txtPracticeForm = new WebObject("Practice Form Title", By.CssSelector("h1.text-center"));
    public void OpenPracticeForm()
    {
        btnForm.Click();
        btnPracticeForm.Click();
    }

    public string GetPracticeFormTitle()
    {
        return txtPracticeForm
            .WaitForElementToBeVisible()
            .Text
            .Trim();
    }
}