import { BrowserManagement } from '../../core/browser/browser-management';
import { BrowserUtils } from '../../core/browser/browser-utils';
import { Element } from '../../core/element/element';

export class SideBar {
    private viewProfileBtn: Element;
    constructor(){
        this.viewProfileBtn = new Element("//span[text()='View profile']");
    }
    async NavigateToViewProfilePage() {
        await this.viewProfileBtn.click();
    }
}