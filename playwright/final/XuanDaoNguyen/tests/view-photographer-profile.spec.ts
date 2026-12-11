import { test } from '../fixture/base-test-fixture';
import { LoginWorkflow } from '../workflow/login-workflow';

test("Scenario 1: View photographer profile", async ({ loginPage, homePage, photographerProfilePage }) => {

        await LoginWorkflow.login( homePage, loginPage );

        await homePage.SecondPictureInfo();
        await homePage.navigateTopLeftCorner.NavigateTopLeftCornerHover();
        await homePage.navigateTopLeftCorner.ViewProfile();
        
        await photographerProfilePage.ClickOnMoreOptionButton();
        await photographerProfilePage.VerifyShareProfileAndReportIsDisplay();
        await photographerProfilePage.VerifyPhotographerProfilePageIsDisplay();
    }
);