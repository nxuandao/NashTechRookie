import { BrowserManagement } from '../core/browser/browser-management';
import { Element } from '../core/element/element';

export class EditProfilePage {
    private editProfileTitle: Element;
    private txtUserName: Element;
    private updateAccount: Element;
    private firstName: Element;
    private lastName: Element;

    constructor() {
        this.editProfileTitle = new Element("//h1[text() = 'Edit profile']");
        this.txtUserName = new Element("#user_username");
        this.updateAccount = new Element("//input[@value='Update account']");
        this.firstName = new Element("#user_first_name");
        this.lastName = new Element("#user_last_name")
    }

    async IsEditProfilePageIsDisplay() {
        await this.editProfileTitle.verifyElementIsVisible(30000);
    }

    async editUserName(username: string): Promise<void> {
        await this.txtUserName.click();
        await this.txtUserName.enter(username);
        await this.updateAccount.click();
    }

    async getFullName(): Promise<string> {
        const first = await this.firstName.getAttribute('value');
        const last = await this.lastName.getAttribute('value');
        return `${first ?? ''} ${last ?? ''}`.trim();
    }

}