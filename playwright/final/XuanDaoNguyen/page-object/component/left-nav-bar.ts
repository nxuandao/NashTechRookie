import { Element } from '../../core/element/element';
export class NavigateLeftCorner {

    private navigateTopLeftCorner: Element;
    private viewProfileBtn: Element;

    constructor() {
        this.navigateTopLeftCorner = new Element("//div[@data-testid='photos-route']//img[@role='presentation']");
        this.viewProfileBtn = new Element("//a[text()='View profile']");
    }

    async NavigateTopLeftCornerHover() {
        await this.navigateTopLeftCorner.hover();
    }

    async ViewProfile() {
        await this.viewProfileBtn.click();
    }

}