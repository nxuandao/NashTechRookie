using System.Collections;
using OpenQA.Selenium;

public class RegisterTest : BaseTest
{

    [Test, TestCaseSource(typeof(RegisterAllDataSource), nameof(RegisterAllDataSource.GetRegisterAllData))]
    public void RegisterSuccessAllFields(RegisterData model)
    {
        RegisterPage registerPage = new RegisterPage();
        RegisterForm registerForm = new RegisterForm();
        registerForm.OpenPracticeForm();
        registerPage.RegisterSuccessWithAllFields(model.FirstName, model.LastName, model.Email, model.Gender, model.Phone, model.DateOfBirth, model.Subject, model.Hobbies, model.UploadFile, model.CurrentAddress, model.State, model.City);

        DateTime dob = DateTime.Parse(model.DateOfBirth);
        string expectedDob = dob.ToString("dd MMMM,yyyy");

        string expectedFileName = Path.GetFileName(model.UploadFile);

        Assert.That(registerPage.StudentNameResult(), Is.EqualTo($"{model.FirstName} {model.LastName}"));
        Assert.That(registerPage.StudentEmailResult(), Is.EqualTo(model.Email));
        Assert.That(registerPage.GenderResult(), Is.EqualTo(model.Gender));
        Assert.That(registerPage.PhoneNumberResult(), Is.EqualTo(model.Phone));
        Assert.That(registerPage.DateOfBirthResult(), Is.EqualTo(expectedDob));
        Assert.That(registerPage.SubjectResult(), Is.EqualTo(model.Subject));
        Assert.That(registerPage.HobbiesResult(), Is.EqualTo(model.Hobbies));
        Assert.That(registerPage.PictureResult(), Is.EqualTo(expectedFileName));
        Assert.That(registerPage.AddressResult(), Is.EqualTo(model.CurrentAddress));
        Assert.That(registerPage.StateAndCityResult(), Is.EqualTo($"{model.State} {model.City}"));


    }


    [Test, TestCaseSource(typeof(RegisterMandatoryDataSource), nameof(RegisterMandatoryDataSource.GetRegisterMandatoryData))]    public void RegisterSuccessMandatoryFields(RegisterMandatoryData model)
    {
        RegisterPage registerPage = new RegisterPage();
        RegisterForm registerForm = new RegisterForm();
        registerForm.OpenPracticeForm();
        registerPage.RegisterSuccessWithMandatoryFields(model.FirstName, model.LastName, model.Gender, model.Phone);

        Assert.That(registerPage.StudentNameResult(), Is.EqualTo($"{model.FirstName} {model.LastName}"));
        Assert.That(registerPage.GenderResult(), Is.EqualTo(model.Gender));
        Assert.That(registerPage.PhoneNumberResult(), Is.EqualTo(model.Phone));
    }


}