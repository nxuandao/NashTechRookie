import { BrowserUtils } from '../core/browser/browser-utils';
import { Element } from '../core/element/element';
import { BasePage } from './base-page';
import { NavigateLeftCorner } from './component/left-nav-bar';

export class HomePage extends BasePage {

    private overall: Element;
    private secondPicture: Element;
    private profileBtn: Element;
    public navigateTopLeftCorner = new NavigateLeftCorner;

    constructor() {
        super();
        this.overall = new Element("//div[@data-testid='photos-feed-route']");
        this.secondPicture = new Element("(//img[@data-testid='asset-grid-masonry-img'])[2]");
        this.profileBtn = new Element("//button[@aria-label = 'Profile']");
    }

    async verifyHomePageIsDisplayed(): Promise<void> {
        await this.overall.verifyElementIsVisible(60000);
    }

    async SecondPictureInfo() {
        this.secondPicture.click();
    }

    async OpenProfilePage() {
        await BrowserUtils.waitForTimeout(5000);
        await this.profileBtn.click();
        await this.goToProfilePage();

    }





}