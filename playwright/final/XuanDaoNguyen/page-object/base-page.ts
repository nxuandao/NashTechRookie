import { NavigateLoginPage } from './component/top-nav-bar';
import { Page, Locator, expect } from '@playwright/test';
import { HomePage } from './home-page';
import { SideBar } from './component/side-bar';

export abstract class BasePage {
    
    private navigateLoginPage: NavigateLoginPage;
    private navigateProfilePage: SideBar;

    constructor() {
        this.navigateLoginPage = new NavigateLoginPage();
        this.navigateProfilePage = new SideBar();
    }
    async goToLoginPage() {
        this.navigateLoginPage.NavigateToLoginPage();
    }

    async goToProfilePage(){
        this.navigateProfilePage.NavigateToViewProfilePage();
    }

}