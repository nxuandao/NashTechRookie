import { test as baseTest, expect as baseExpect } from '../core/fixture/base-fixture';
import { CollectionPage } from '../page-object/collection-page';
import { EditProfilePage } from '../page-object/edit-profile-page';
import { HomePage } from '../page-object/home-page';
import { LoginPage } from "../page-object/login-page";
import { PhotographerProfilePage } from '../page-object/photographer-profile-page';
import { ProfilePage } from '../page-object/profile-page';

type MyFixtures = {
    loginPage: LoginPage;
    homePage: HomePage;
    photographerProfilePage: PhotographerProfilePage;
    editProfilePage: EditProfilePage;
    profilePage: ProfilePage;
    collectionPage: CollectionPage;
};

export const test = baseTest.extend<MyFixtures>({
    homePage: async ({ }, use) => {
        await use(new HomePage());
    },
    loginPage: async ({ }, use) => {
        await use(new LoginPage());
    },
    photographerProfilePage: async ({ }, use) => {
        await use(new PhotographerProfilePage());
    },
    editProfilePage: async ({ }, use) => {
        await use(new EditProfilePage())
    },
    profilePage: async ({ }, use) => {
        await use(new ProfilePage())
    },
    collectionPage: async ({ }, use) => {
        await use(new CollectionPage())
    },
});

export const expect = baseExpect;
