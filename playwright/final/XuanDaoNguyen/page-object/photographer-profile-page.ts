import { Element } from '../core/element/element';

export class PhotographerProfilePage{
    private photographerName: Element;
    private avatar: Element;
    private moreBtn: Element;
    private shareProfile: Element;
    private shareProfileMenuItem: Element;
    private reportBtn: Element;
    private emailBtn: Element;
    private photoList: Element;
    private collectionList: Element;
    private intro: Element;
    private interests: Element;

    constructor(){
        this.photographerName = new Element("//div[contains(@class, 'name-')]");
        this.avatar = new Element("(//img[contains(@class, 'avatar-')])[last()]");
        this.moreBtn = new Element("//button[@aria-label='More Actions']");
        this.shareProfile = new Element("//div[text()='Share profile']");
        this.shareProfileMenuItem = new Element("//div[@data-side='inline-end' and @role = 'presentation']");
        this.reportBtn = new Element("//button[text()='Report']");
        this.emailBtn = new Element("//button[contains(@title, 'Message')]");
        this.photoList = new Element("//a[@data-testid='user-nav-link-photos']");
        this.collectionList = new Element("//a[@data-testid='user-nav-link-collections']");
        this.intro = new Element("//div[contains(@class, 'bio-')]");
        this.interests = new Element("//div[contains(@class, 'interestsListAndEditLink-')]");
    }

    async ClickOnMoreOptionButton(){
        await this.moreBtn.click();
    }

    async VerifyShareProfileAndReportIsDisplay(){
        await this.shareProfile.hover();
        await this.shareProfileMenuItem.verifyElementIsVisible();
        await this.reportBtn.verifyElementIsVisible();
    }

    async VerifyPhotographerProfilePageIsDisplay(){
        await this.photographerName.verifyElementIsVisible();
        await this.avatar.verifyElementIsVisible();
        await this.emailBtn.verifyElementIsVisible();
        await this.intro.verifyElementIsVisible();
        await this.interests.verifyElementIsVisible();
        await this.photoList.verifyElementIsVisible();
        await this.collectionList.verifyElementIsVisible();
    }


}