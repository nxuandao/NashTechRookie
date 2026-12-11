import { BrowserUtils } from '../core/browser/browser-utils';
import { test } from '../fixture/base-test-fixture';
import { CollectionWorkflow } from '../workflow/collection-workflow';
import { UserService } from '../services/user-service';
import { LoginWorkflow } from '../workflow/login-workflow';

test("Scenario 3: List of liked photos", async ({ homePage, loginPage, profilePage, collectionPage}) => {

    await LoginWorkflow.login(homePage, loginPage);

    const collection = await CollectionWorkflow.createCollectionWith3Photos();

    const username = await UserService.getCurrentUserName();

    await BrowserUtils.navigateTo(`https://unsplash.com/@${username}/collections`);

    await profilePage.verifyProfilePageIsDisplay();
    await profilePage.openCollectionByName(collection.collectionName);

    await collectionPage.VerifyNumberImages();
    await collectionPage.VerifyImageIsDisplay();
    
    await CollectionWorkflow.deleteCollection(collection.collectionId);
});



