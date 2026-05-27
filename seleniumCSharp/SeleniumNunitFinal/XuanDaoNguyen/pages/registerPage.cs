using DocumentFormat.OpenXml.Drawing;
using OpenQA.Selenium;

public class RegisterPage
{

    WebObject textFirstName = new WebObject("First name", By.Id("firstName"));
    WebObject textLastName = new WebObject("Last name", By.Id("lastName"));
    WebObject textEmail = new WebObject("Email", By.Id("userEmail"));
    WebObject textPhone = new WebObject("Phone Number", By.Id("userNumber"));
    WebObject txtDateOfBirth = new WebObject("Date of birth", By.Id("dateOfBirthInput"));
    WebObject txtSubject = new WebObject("Subject Text", By.Id("subjectsInput"));
    WebObject uploadFile = new WebObject("Upload File", By.Id("uploadPicture"));
    WebObject txtCurrentAddress = new WebObject("Current Address", By.Id("currentAddress"));
    WebObject SelectState = new WebObject("Select State", By.XPath("//div[@id= 'state']//input[@id='react-select-3-input']"));
    WebObject SelectCity = new WebObject("Select State", By.XPath("//div[@id= 'city']//input[@id='react-select-4-input']"));
    WebObject btnSubmit = new WebObject("Submit", By.Id("submit"));

    public void HobbiesCheckbox(string hobbies)
    {
        WebObject hobbie = new WebObject($"Hobbies {hobbies}",
            By.XPath($"//input[@type = 'checkbox'] /following-sibling:: label[text()='{hobbies}']"));
        hobbie.Click();
    }
    public void GenderRadio(string gender)
    {
        WebObject genderRadio = new WebObject(
            $"{gender} radio button",
            By.XPath($"//label[normalize-space()='{gender}']")
        );

        genderRadio.Click();
    }

    public void StateCheckBox(string state)
    {
        WebObject states = new WebObject($"State {state}",
            By.XPath($"//div[@role = 'listbox'] // div[text()='{state}']"));
        states.Click();
    }

    public void CityCheckBox(string city)
    {
        WebObject City = new WebObject($"State {city}",
            By.XPath($"//div[@role = 'listbox'] // div[text()='{city}']"));
        City.Click();
    }





    public string StudentNameResult()
    {
        return new WebObject(
            "Student name ", By.XPath("//div[@class = 'modal-content']//td[text()='Student Name']/following-sibling::td")).WaitForElementToBeVisible().Text.Trim();
    }

    public string StudentEmailResult()
    {
        return new WebObject(
            "Student email ", By.XPath("//div[@class = 'modal-content']//td[text()='Student Email']/following-sibling::td")).WaitForElementToBeVisible().Text.Trim();
    }

    public string GenderResult()
    {
        return new WebObject(
            "Gender ", By.XPath("//div[@class = 'modal-content']//td[text()='Gender']/following-sibling::td")).WaitForElementToBeVisible().Text.Trim();
    }

    public string DateOfBirthResult()
    {
        return new WebObject(
            "Date of birth ", By.XPath("//div[@class = 'modal-content']//td[text()='Date of Birth']/following-sibling::td")).WaitForElementToBeVisible().Text.Trim();
    }

    public string SubjectResult()
    {
        return new WebObject(
            "Subject ", By.XPath("//div[@class = 'modal-content']//td[text()='Subjects']/following-sibling::td")).WaitForElementToBeVisible().Text.Trim();
    }

    public string HobbiesResult()
    {
        return new WebObject(
            "Hobbies ", By.XPath("//div[@class = 'modal-content']//td[text()='Hobbies']/following-sibling::td")).WaitForElementToBeVisible().Text.Trim();
    }

    public string PictureResult()
    {
        return new WebObject(
            "Picture ", By.XPath("//div[@class = 'modal-content']//td[text()='Picture']/following-sibling::td")).WaitForElementToBeVisible().Text.Trim();
    }

    public string AddressResult()
    {
        return new WebObject(
            "Address ", By.XPath("//div[@class = 'modal-content']//td[text()='Address']/following-sibling::td")).WaitForElementToBeVisible().Text.Trim();
    }

    public string PhoneNumberResult()
    {
        return new WebObject(
            "Phone number", By.XPath("//div[@class = 'modal-content']//td[text()='Mobile']/following-sibling::td")).WaitForElementToBeVisible().Text.Trim();
    }

    public string StateAndCityResult()
    {
        return new WebObject(
            "State and City", By.XPath("//div[@class = 'modal-content']//td[text()='State and City']/following-sibling::td")).WaitForElementToBeVisible().Text.Trim();
    }





    public void RegisterSuccessWithAllFields(string firstname, string lastname, string email, string gender, string mobilenumber, string dod, string subject, string hobbies, string filepath, string address, string state, string city)
    {
        textFirstName.EnterText(firstname);
        textLastName.EnterText(lastname);
        textEmail.EnterText(email);
        GenderRadio(gender);
        textPhone.EnterText(mobilenumber);
        WebObjectExtension.SelectDate(txtDateOfBirth, dod);
        txtSubject.EnterText(subject);
        txtSubject.SendKey(Keys.Enter);
        HobbiesCheckbox(hobbies);
        uploadFile.EnterText(filepath);
        txtCurrentAddress.EnterText(address);
        SelectState.Click();
        StateCheckBox(state);
        SelectCity.Click();
        CityCheckBox(city);
        btnSubmit.Click();

    }

    public void RegisterSuccessWithMandatoryFields(string firstname, string lastname, string gender, string mobilenumber)
    {
        textFirstName.EnterText(firstname);
        textLastName.EnterText(lastname);
        GenderRadio(gender);
        textPhone.EnterText(mobilenumber);
        btnSubmit.Click();

    }

}