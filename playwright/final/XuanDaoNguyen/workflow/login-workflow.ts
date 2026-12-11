import { BASE_URL } from "../constant/url";
import { BrowserUtils } from "../core/browser/browser-utils";
import { CSVHelper } from "../core/utils/csv";
import { LoginData } from "../data-object/ui/login-data";
import { HomePage } from "../page-object/home-page";
import { LoginPage } from "../page-object/login-page";

export class LoginWorkflow {

    static async login( homePage: HomePage, loginPage: LoginPage): Promise<LoginData> {

        const account = CSVHelper.readCSVFile("login-data.csv")[0] as LoginData;

        await BrowserUtils.navigateTo(BASE_URL);
        await homePage.verifyHomePageIsDisplayed();
        await homePage.goToLoginPage();
        await loginPage.VerifyLoginPage();
        await loginPage.login( account.email, account.password );
        await homePage.verifyHomePageIsDisplayed();

        return account;
    }
}