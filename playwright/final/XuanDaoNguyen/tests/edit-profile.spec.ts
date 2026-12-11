import { expect } from "@playwright/test";
import { BrowserUtils } from "../core/browser/browser-utils";
import { test } from "../fixture/base-test-fixture";
import { EditProfileWorkflow } from "../workflow/edit-profile-workflow";

test( "Scenario 2: Update the user in the Profile page", async ({ homePage, loginPage, profilePage, editProfilePage }) => {

        const result = await EditProfileWorkflow.updateUserName( homePage, loginPage, profilePage, editProfilePage );

        await BrowserUtils.navigateTo( `https://unsplash.com/@${result.newUsername}` );
        await profilePage.verifyProfilePageIsDisplay();

        const currentName = await profilePage.getProfileName();
        
        expect(currentName).toBe(result.expectedFullName);
    }
);