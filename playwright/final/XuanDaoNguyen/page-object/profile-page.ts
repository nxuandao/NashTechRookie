import { BrowserUtils } from '../core/browser/browser-utils';
import { Element } from '../core/element/element';

export class ProfilePage {
    private profileName: Element;
    private editProfileBtn: Element;

    constructor() {
        this.profileName = new Element("//div[contains(@class, 'name-')]");
        this.editProfileBtn = new Element("//a[text()='Edit profile']");

    }

    async verifyProfilePageIsDisplay() {
        await this.profileName.verifyElementIsVisible(120000);
    }

    async getProfileName() {
        return await this.profileName.getText();
    }

    async verifyProfilePageIsDisplayed(): Promise<void> {
        await this.profileName.verifyElementIsVisible();
    }

    async OpenEditProfile() {
        await this.editProfileBtn.click();
    }

    async openCollectionByName(collectionName: string) {
        const collection = new Element(`//div[text() = '${collectionName}']`);
        await BrowserUtils.reloadPage();
        await collection.verifyElementIsVisible(60000);
        await collection.click();
    }


}