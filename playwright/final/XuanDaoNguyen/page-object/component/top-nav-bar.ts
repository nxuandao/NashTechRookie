import { Element } from '../../core/element/element';
export class NavigateLoginPage {
    private navigateLoginBtn: Element;
    constructor() {
        this.navigateLoginBtn = new Element("//a[text()='Log in']");
    }
    async NavigateToLoginPage() {
        await this.navigateLoginBtn.click();
    }
}